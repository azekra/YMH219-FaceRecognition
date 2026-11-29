using System.Drawing.Drawing2D;
using OpenCvSharp;
using YMH219_FaceRecognition.Models;
using YMH219_FaceRecognition.Services;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer _cameraTimer = new() { Interval = 33 };
        private FaceRecognitionService? _recognitionService;
        private VideoCapture? _capture;
        private string? _datasetFolderPath;
        private string? _referenceImagePath;
        private string? _comparisonImagePath;
        private bool _referenceFaceSaved;

        public Form1()
        {
            InitializeComponent();

            selectDatasetButton.Click += SelectDatasetButton_Click;
            trainButton.Click += TrainButton_Click;
            selectImageButton.Click += SelectReferenceImageButton_Click;
            saveReferenceButton.Click += SaveReferenceButton_Click;
            selectComparisonImageButton.Click += SelectComparisonImageButton_Click;
            compareImagesButton.Click += CompareImagesButton_Click;
            referenceNameTextBox.TextChanged += ReferenceNameTextBox_TextChanged;
            startCameraButton.Click += StartCameraButton_Click;
            stopCameraButton.Click += StopCameraButton_Click;

            selectDatasetButton.Enabled = false;
            trainButton.Enabled = false;
            saveReferenceButton.Enabled = false;
            compareImagesButton.Enabled = false;
            referenceNameTextBox.Enabled = false;
            startCameraButton.Enabled = false;
            stopCameraButton.Enabled = false;
            _cameraTimer.Tick += CameraTimer_Tick;
            FormClosed += Form1_FormClosed;
            InitializeRecognitionService();
        }

        private void InitializeRecognitionService()
        {
            try
            {
                _recognitionService = new FaceRecognitionService();
                referenceNameTextBox.Enabled = true;
                selectDatasetButton.Enabled = true;
                startCameraButton.Enabled = true;
                UpdateTrainingAvailability();
                UpdateComparisonAvailability();
                comparisonResultLabel.Text = "Add image 1, enter a name, and save the face before comparing.";
                comparisonResultLabel.ForeColor = Color.SteelBlue;
                statusLabel.Text = "Face detector ready. Add image 1 to begin.";
                trainingSummaryLabel.Text = "Choose a local sample folder and train at least two labels for recognition.";
            }
            catch (Exception exception)
            {
                statusLabel.Text = "The bundled face detector could not be loaded.";
                ShowError(exception);
            }
        }

        private void SelectDatasetButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select a folder containing one subfolder per consenting volunteer or sample label.",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _datasetFolderPath = dialog.SelectedPath;
            trainingSummaryLabel.Text = $"Sample folder: {_datasetFolderPath}";
            UpdateTrainingAvailability();
        }

        private void TrainButton_Click(object? sender, EventArgs e)
        {
            if (_recognitionService is null || _datasetFolderPath is null)
            {
                return;
            }

            try
            {
                var summary = _recognitionService.Train(_datasetFolderPath);
                trainingSummaryLabel.Text =
                    $"Trained {summary.LabelCount} labels from {summary.SampleCount} face images; skipped {summary.SkippedImageCount} image(s).";
                statusLabel.Text = "Training completed. Similarity scores are approximate, not identity verification.";
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void SelectReferenceImageButton_Click(object? sender, EventArgs e)
        {
            var imagePath = SelectImagePath("Select the reference image");
            if (imagePath is null)
            {
                return;
            }

            if (!EnsureRecognitionService())
            {
                return;
            }

            StopCamera();
            try
            {
                var (image, faces) = ReadImageAndDetectFaces(imagePath);
                using (image)
                {
                    DisplayDetections(imagePreview, image, faces);
                }

                if (faces.Count == 0)
                {
                    _referenceImagePath = null;
                    _referenceFaceSaved = false;
                    comparisonResultLabel.Text = "Image 1 is displayed, but no face was detected. Try a clear, front-facing photo.";
                    comparisonResultLabel.ForeColor = Color.Firebrick;
                    statusLabel.Text = $"Displayed {Path.GetFileName(imagePath)}; no face was detected.";
                    UpdateComparisonAvailability();
                    return;
                }

                _referenceImagePath = imagePath;
                _referenceFaceSaved = false;
                comparisonResultLabel.Text = "Face detected in image 1. Enter a name and select Save face.";
                comparisonResultLabel.ForeColor = Color.SteelBlue;
                statusLabel.Text = $"Detected {faces.Count} face(s) in reference image {Path.GetFileName(imagePath)}.";
                UpdateComparisonAvailability();
            }
            catch (Exception exception)
            {
                ShowComparisonError(exception);
            }
        }

        private void SelectComparisonImageButton_Click(object? sender, EventArgs e)
        {
            var imagePath = SelectImagePath("Select the image to compare");
            if (imagePath is null)
            {
                return;
            }

            if (!EnsureRecognitionService())
            {
                return;
            }

            StopCamera();
            try
            {
                var (image, faces) = ReadImageAndDetectFaces(imagePath);
                using (image)
                {
                    DisplayDetections(comparisonImagePreview, image, faces);
                }

                if (faces.Count == 0)
                {
                    _comparisonImagePath = null;
                    comparisonResultLabel.Text = "Image 2 is displayed, but no face was detected. Try a clear, front-facing photo.";
                    comparisonResultLabel.ForeColor = Color.Firebrick;
                    statusLabel.Text = $"Displayed {Path.GetFileName(imagePath)}; no face was detected.";
                    UpdateComparisonAvailability();
                    return;
                }

                _comparisonImagePath = imagePath;
                comparisonResultLabel.Text = _referenceFaceSaved
                    ? "Face detected in image 2. Select Compare."
                    : "Face detected in image 2. Save the reference face, then compare.";
                comparisonResultLabel.ForeColor = Color.SteelBlue;
                statusLabel.Text = $"Detected {faces.Count} face(s) in comparison image {Path.GetFileName(imagePath)}.";
                UpdateComparisonAvailability();
            }
            catch (Exception exception)
            {
                ShowComparisonError(exception);
            }
        }

        private void SaveReferenceButton_Click(object? sender, EventArgs e)
        {
            if (_referenceImagePath is null || _recognitionService is null)
            {
                return;
            }

            try
            {
                using var image = ImageFileLoader.LoadColor(_referenceImagePath);
                var savedName = _recognitionService.SaveReferenceFace(referenceNameTextBox.Text, image);
                _referenceFaceSaved = true;
                comparisonResultLabel.Text = $"Saved face features for {savedName} in memory. They are cleared when the app closes.";
                comparisonResultLabel.ForeColor = Color.SeaGreen;
                statusLabel.Text = "Reference face saved successfully.";
                UpdateComparisonAvailability();
                MessageBox.Show(this, $"The face for {savedName} was saved in memory.", "Face saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                ShowComparisonError(exception);
            }
        }

        private void CompareImagesButton_Click(object? sender, EventArgs e)
        {
            if (_comparisonImagePath is null || _recognitionService is null || !_referenceFaceSaved)
            {
                return;
            }

            try
            {
                using var image = ImageFileLoader.LoadColor(_comparisonImagePath);
                var result = _recognitionService.CompareWithReference(image);
                var faceLabel = result.IsMatch ? result.PersonName : "Not a match";
                DisplayFrame(
                    comparisonImagePreview,
                    image,
                    [new FaceRecognitionResult(result.ComparedFaceBounds, faceLabel, result.SimilarityPercent)]);

                comparisonResultLabel.Text = result.IsMatch
                    ? $"MATCH — {result.PersonName} — {result.SimilarityPercent:F0}% similarity (approximate)"
                    : $"NO MATCH — {result.SimilarityPercent:F0}% similarity (approximate)";
                comparisonResultLabel.ForeColor = result.IsMatch ? Color.SeaGreen : Color.Firebrick;
                statusLabel.Text = "Image comparison completed locally.";
            }
            catch (Exception exception)
            {
                ShowComparisonError(exception);
            }
        }

        private void ReferenceNameTextBox_TextChanged(object? sender, EventArgs e)
        {
            _referenceFaceSaved = false;
            UpdateComparisonAvailability();
        }

        private string? SelectImagePath(string title)
        {
            using var dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Filter = "Image files|*.avif;*.bmp;*.jpeg;*.jpg;*.png;*.tif;*.tiff|All files (*.*)|*.*",
                Title = title
            };

            return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
        }

        private bool EnsureRecognitionService()
        {
            if (_recognitionService is not null)
            {
                return true;
            }

            statusLabel.Text = "The bundled face detector is unavailable. Rebuild or reinstall the application.";
            return false;
        }

        private (Mat Image, IReadOnlyList<FaceDetectionResult> Faces) ReadImageAndDetectFaces(string imagePath)
        {
            if (_recognitionService is null)
            {
                throw new InvalidOperationException("Select a cascade XML model before loading images.");
            }

            var image = ImageFileLoader.LoadColor(imagePath);
            try
            {
                var faces = _recognitionService.DetectFaces(image);
                if (faces.Count == 0)
                {
                    throw new InvalidDataException("No face was detected in the selected image. Choose a clear, front-facing photo.");
                }

                return (image, faces);
            }
            catch
            {
                image.Dispose();
                throw;
            }
        }

        private void UpdateTrainingAvailability()
        {
            trainButton.Enabled = _recognitionService is not null && _datasetFolderPath is not null;
        }

        private void UpdateComparisonAvailability()
        {
            saveReferenceButton.Enabled =
                _recognitionService is not null &&
                _referenceImagePath is not null &&
                !string.IsNullOrWhiteSpace(referenceNameTextBox.Text);
            compareImagesButton.Enabled = _referenceFaceSaved && _comparisonImagePath is not null;
        }

        private void DisplayDetections(PictureBox preview, Mat frame, IReadOnlyList<FaceDetectionResult> faces)
        {
            var results = faces
                .Select(face => new FaceRecognitionResult(face.Bounds, "Face", 0))
                .ToArray();
            DisplayFrame(preview, frame, results);
        }

        private void DisplayFrame(PictureBox preview, Mat frame, IReadOnlyList<FaceRecognitionResult> results)
        {
            if (!Cv2.ImEncode(".bmp", frame, out var encodedImage))
            {
                throw new InvalidDataException("The processed frame could not be displayed.");
            }

            using var stream = new MemoryStream(encodedImage);
            using var decodedImage = Image.FromStream(stream);
            var displayImage = new Bitmap(decodedImage);

            try
            {
                using var graphics = Graphics.FromImage(displayImage);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var font = new Font("Segoe UI", Math.Clamp(displayImage.Width / 55f, 10f, 22f), FontStyle.Bold);
                using var outline = new Pen(Color.LimeGreen, Math.Max(2, displayImage.Width / 500f));
                using var background = new SolidBrush(Color.FromArgb(190, 0, 0, 0));
                using var foreground = new SolidBrush(Color.White);

                foreach (var result in results)
                {
                    var bounds = result.Bounds;
                    graphics.DrawRectangle(outline, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                    var text = result.SimilarityPercent > 0
                        ? $"{result.Label} ({result.SimilarityPercent:F0}%)"
                        : result.Label;
                    var textSize = graphics.MeasureString(text, font);
                    var textY = Math.Max(0, bounds.Y - textSize.Height - 4);
                    graphics.FillRectangle(background, bounds.X, textY, textSize.Width + 8, textSize.Height + 4);
                    graphics.DrawString(text, font, foreground, bounds.X + 4, textY + 2);
                }
            }
            catch
            {
                displayImage.Dispose();
                throw;
            }

            var previousImage = preview.Image;
            preview.Image = displayImage;
            previousImage?.Dispose();
        }

        private static void ClearPreview(PictureBox preview)
        {
            var previousImage = preview.Image;
            preview.Image = null;
            previousImage?.Dispose();
        }

        private void ShowComparisonError(Exception exception)
        {
            comparisonResultLabel.Text = exception.Message;
            comparisonResultLabel.ForeColor = Color.Firebrick;
            ShowError(exception);
        }

        private void ShowError(Exception exception)
        {
            statusLabel.Text = exception.Message;
            MessageBox.Show(this, exception.Message, "Face recognition", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void CameraTimer_Tick(object? sender, EventArgs e)
        {
            if (_capture is null || _recognitionService is null)
            {
                StopCamera();
                return;
            }

            try
            {
                using var frame = new Mat();
                if (!_capture.Read(frame) || frame.Empty())
                {
                    throw new InvalidOperationException("The camera stopped returning frames.");
                }

                var results = _recognitionService.Recognize(frame);
                DisplayFrame(imagePreview, frame, results);
                statusLabel.Text = $"Camera running locally — {results.Count} face(s) detected.";
            }
            catch (Exception exception)
            {
                StopCamera();
                ShowError(exception);
            }
        }

        private void StartCameraButton_Click(object? sender, EventArgs e)
        {
            if (_recognitionService is null)
            {
                return;
            }

            try
            {
                StopCamera();
                _capture = OpenCamera();
                startCameraButton.Enabled = false;
                stopCameraButton.Enabled = true;
                statusLabel.Text = "Camera running. Frames are processed locally on this device.";
                _cameraTimer.Start();
            }
            catch (Exception exception)
            {
                StopCamera();
                ShowError(exception);
            }
        }

        private static VideoCapture OpenCamera()
        {
            Exception? lastError = null;
            var backends = new[]
            {
                VideoCaptureAPIs.DSHOW,
                VideoCaptureAPIs.MSMF,
                VideoCaptureAPIs.ANY
            };

            foreach (var backend in backends)
            {
                VideoCapture? candidate = null;
                try
                {
                    candidate = new VideoCapture(0, backend);
                    if (candidate.IsOpened())
                    {
                        return candidate;
                    }
                }
                catch (Exception exception)
                {
                    lastError = exception;
                }

                candidate?.Dispose();
            }

            const string message = "No camera is accessible at index 0. In a UTM Windows VM, the MacBook's built-in camera is usually not passed through automatically. Attach a supported USB camera to the VM, confirm it appears in Windows Device Manager or the Camera app, and allow desktop apps to access the camera.";
            throw new InvalidOperationException(message, lastError);
        }

        private void StopCameraButton_Click(object? sender, EventArgs e)
        {
            StopCamera();
            statusLabel.Text = "Camera stopped.";
        }

        private void StopCamera()
        {
            _cameraTimer.Stop();
            var capture = _capture;
            _capture = null;
            if (capture is not null)
            {
                capture.Release();
                capture.Dispose();
            }

            startCameraButton.Enabled = _recognitionService is not null;
            stopCameraButton.Enabled = false;
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            StopCamera();
            _cameraTimer.Dispose();
            _recognitionService?.Dispose();
            imagePreview.Image?.Dispose();
            comparisonImagePreview.Image?.Dispose();
        }
    }
}
