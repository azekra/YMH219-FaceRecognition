using OpenCvSharp;
using YMH219_FaceRecognition.Models;

namespace YMH219_FaceRecognition.Services;

public sealed class FaceDetectionService : IDisposable
{
    private const string CascadeFileName = "haarcascade_frontalface_default.xml";
    private readonly CascadeClassifier _faceCascade;
    private bool _disposed;

    public FaceDetectionService()
    {
        var cascadeFilePath = Path.Combine(AppContext.BaseDirectory, "Models", CascadeFileName);

        if (!File.Exists(cascadeFilePath))
        {
            throw new FileNotFoundException(
                "The bundled face detector is missing. Rebuild or reinstall the application files.",
                cascadeFilePath);
        }

        var classifier = new CascadeClassifier(cascadeFilePath);
        if (classifier.Empty())
        {
            classifier.Dispose();
            throw new InvalidDataException("The face detection cascade model could not be loaded.");
        }

        _faceCascade = classifier;
    }

    public IReadOnlyList<FaceDetectionResult> DetectFaces(string imageFilePath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(imageFilePath);

        if (!File.Exists(imageFilePath))
        {
            throw new FileNotFoundException("The image file was not found.", imageFilePath);
        }

        using var image = ImageFileLoader.LoadColor(imageFilePath);
        return DetectFaces(image);
    }

    public IReadOnlyList<FaceDetectionResult> DetectFaces(Mat image)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(image);

        if (image.Empty())
        {
            throw new InvalidDataException("The frame does not contain a readable image.");
        }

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

        Cv2.EqualizeHist(grayscale, grayscale);

        var detectedFaces = _faceCascade.DetectMultiScale(
            grayscale,
            scaleFactor: 1.1,
            minNeighbors: 5,
            flags: HaarDetectionTypes.ScaleImage,
            minSize: new OpenCvSharp.Size(30, 30));

        return detectedFaces.Select(bounds => new FaceDetectionResult(bounds)).ToArray();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _faceCascade.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
