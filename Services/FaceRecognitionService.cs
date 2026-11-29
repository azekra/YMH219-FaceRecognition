using OpenCvSharp;
using YMH219_FaceRecognition.Models;

namespace YMH219_FaceRecognition.Services;

public sealed class FaceRecognitionService : IDisposable
{
    private const int FeatureSize = 128;
    private const int GridSize = 8;
    private const double UnknownThreshold = 50;
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".avif", ".bmp", ".jpeg", ".jpg", ".png", ".tif", ".tiff"
    };

    private readonly FaceDetectionService _faceDetector;
    private List<FaceSample> _samples = [];
    private FaceSample? _referenceSample;
    private bool _disposed;

    public FaceRecognitionService()
    {
        _faceDetector = new FaceDetectionService();
    }

    public (int LabelCount, int SampleCount, int SkippedImageCount) Train(string datasetRootPath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(datasetRootPath);

        if (!Directory.Exists(datasetRootPath))
        {
            throw new DirectoryNotFoundException($"The dataset folder was not found: {datasetRootPath}");
        }

        var candidateSamples = new List<FaceSample>();
        var skippedImageCount = 0;

        foreach (var labelDirectory in Directory.EnumerateDirectories(datasetRootPath))
        {
            var label = Path.GetFileName(labelDirectory);
            foreach (var imagePath in Directory.EnumerateFiles(labelDirectory)
                         .Where(path => SupportedExtensions.Contains(Path.GetExtension(path))))
            {
                Mat image;
                try
                {
                    image = ImageFileLoader.LoadColor(imagePath);
                }
                catch (InvalidDataException)
                {
                    skippedImageCount++;
                    continue;
                }

                using (image)
                {
                    var faces = _faceDetector.DetectFaces(image);
                    if (faces.Count == 0)
                    {
                        skippedImageCount++;
                        continue;
                    }

                    var faceBounds = faces.MaxBy(face => face.Bounds.Width * face.Bounds.Height)!.Bounds;
                    candidateSamples.Add(new FaceSample(label, ExtractFeatures(image, faceBounds)));
                }
            }
        }

        var labelCount = candidateSamples.Select(sample => sample.Label).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        if (labelCount < 2)
        {
            throw new InvalidDataException(
                "Training requires usable face images in at least two label folders. Existing training data was kept.");
        }

        _samples = candidateSamples;
        return (labelCount, _samples.Count, skippedImageCount);
    }

    public IReadOnlyList<FaceRecognitionResult> Recognize(Mat frame)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(frame);

        return _faceDetector.DetectFaces(frame)
            .Select(face => RecognizeFace(frame, face.Bounds))
            .ToArray();
    }

    public IReadOnlyList<FaceDetectionResult> DetectFaces(Mat image)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(image);
        return _faceDetector.DetectFaces(image);
    }

    public string SaveReferenceFace(string label, Mat image)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentNullException.ThrowIfNull(image);

        var normalizedLabel = label.Trim();
        if (normalizedLabel.Length == 0)
        {
            throw new ArgumentException("Enter a name before saving the face.", nameof(label));
        }

        var faceBounds = FindLargestFace(image);
        _referenceSample = new FaceSample(normalizedLabel, ExtractFeatures(image, faceBounds));
        return normalizedLabel;
    }

    public FaceComparisonResult CompareWithReference(Mat image)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(image);

        if (_referenceSample is null)
        {
            throw new InvalidOperationException("Save a face from image 1 before comparing.");
        }

        var faceBounds = FindLargestFace(image);
        var features = ExtractFeatures(image, faceBounds);
        var distance = ChiSquareDistance(features, _referenceSample.Features);
        var similarity = Math.Clamp((1 - distance / 64) * 100, 0, 100);

        return new FaceComparisonResult(
            _referenceSample.Label,
            similarity >= UnknownThreshold,
            similarity,
            faceBounds);
    }

    private Rect FindLargestFace(Mat image)
    {
        var faces = _faceDetector.DetectFaces(image);
        if (faces.Count == 0)
        {
            throw new InvalidDataException("No face was detected in the selected image. Choose a clear, front-facing photo.");
        }

        return faces.MaxBy(face => face.Bounds.Width * face.Bounds.Height)!.Bounds;
    }

    private FaceRecognitionResult RecognizeFace(Mat image, Rect bounds)
    {
        if (_samples.Count == 0)
        {
            return new FaceRecognitionResult(bounds, "Not trained", 0);
        }

        var features = ExtractFeatures(image, bounds);
        var nearest = _samples
            .Select(sample => (Sample: sample, Distance: ChiSquareDistance(features, sample.Features)))
            .MinBy(match => match.Distance);

        var similarity = Math.Clamp((1 - nearest.Distance / 64) * 100, 0, 100);
        var label = similarity >= UnknownThreshold ? nearest.Sample.Label : "Unknown";
        return new FaceRecognitionResult(bounds, label, similarity);
    }

    private static double[] ExtractFeatures(Mat image, Rect bounds)
    {
        using var grayscale = new Mat();
        switch (image.Channels())
        {
            case 1:
                image.CopyTo(grayscale);
                break;
            case 3:
                Cv2.CvtColor(image, grayscale, ColorConversionCodes.BGR2GRAY);
                break;
            case 4:
                Cv2.CvtColor(image, grayscale, ColorConversionCodes.BGRA2GRAY);
                break;
            default:
                throw new InvalidDataException("The image has an unsupported color format.");
        }

        using var faceRegion = new Mat(grayscale, bounds);
        using var normalized = new Mat();
        Cv2.EqualizeHist(faceRegion, faceRegion);
        Cv2.Resize(faceRegion, normalized, new OpenCvSharp.Size(FeatureSize, FeatureSize));

        var histograms = new double[GridSize * GridSize * 256];
        var cellCounts = new int[GridSize * GridSize];
        ReadOnlySpan<(int X, int Y)> neighbors =
        [
            (-1, -1), (0, -1), (1, -1), (1, 0),
            (1, 1), (0, 1), (-1, 1), (-1, 0)
        ];

        for (var y = 1; y < FeatureSize - 1; y++)
        {
            for (var x = 1; x < FeatureSize - 1; x++)
            {
                var center = normalized.At<byte>(y, x);
                var pattern = 0;
                for (var bit = 0; bit < neighbors.Length; bit++)
                {
                    var neighbor = neighbors[bit];
                    if (normalized.At<byte>(y + neighbor.Y, x + neighbor.X) >= center)
                    {
                        pattern |= 1 << bit;
                    }
                }

                var cellX = x * GridSize / FeatureSize;
                var cellY = y * GridSize / FeatureSize;
                var cellIndex = cellY * GridSize + cellX;
                histograms[cellIndex * 256 + pattern]++;
                cellCounts[cellIndex]++;
            }
        }

        for (var cell = 0; cell < cellCounts.Length; cell++)
        {
            var offset = cell * 256;
            for (var bin = 0; bin < 256; bin++)
            {
                histograms[offset + bin] /= cellCounts[cell];
            }
        }

        return histograms;
    }

    private static double ChiSquareDistance(double[] left, double[] right)
    {
        var distance = 0d;
        for (var index = 0; index < left.Length; index++)
        {
            var sum = left[index] + right[index];
            if (sum > 0)
            {
                var difference = left[index] - right[index];
                distance += difference * difference / sum;
            }
        }

        return distance / 2;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _faceDetector.Dispose();
        _samples.Clear();
        _referenceSample = null;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private sealed record FaceSample(string Label, double[] Features);
}
