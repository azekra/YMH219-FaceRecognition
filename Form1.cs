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
        private string? _cascadeFilePath;
        private string? _datasetFolderPath;

        public Form1()
        {
            InitializeComponent();

            selectCascadeButton.Click += SelectCascadeButton_Click;
            selectDatasetButton.Click += SelectDatasetButton_Click;
            trainButton.Click += TrainButton_Click;
            selectImageButton.Click += SelectImageButton_Click;
            startCameraButton.Click += StartCameraButton_Click;
            stopCameraButton.Click += StopCameraButton_Click;

            selectDatasetButton.Enabled = false;
            trainButton.Enabled = false;
            selectImageButton.Enabled = false;
            startCameraButton.Enabled = false;
            stopCameraButton.Enabled = false;
            _cameraTimer.Tick += CameraTimer_Tick;
            FormClosed += Form1_FormClosed;
        }

        private void SelectCascadeButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Filter = "Haar cascade XML (*.xml)|*.xml|All files (*.*)|*.*",
                Title = "Select a face detection cascade model"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                var newService = new FaceRecognitionService(dialog.FileName);
                StopCamera();
                _recognitionService?.Dispose();
                _recognitionService = newService;
                _cascadeFilePath = dialog.FileName;
                selectDatasetButton.Enabled = true;
                selectImageButton.Enabled = true;
                startCameraButton.Enabled = true;
                UpdateTrainingAvailability();
                statusLabel.Text = $"Cascade model loaded: {Path.GetFileName(_cascadeFilePath)}";
                trainingSummaryLabel.Text = "Choose a local sample folder and train at least two labels for recognition.";
            }
            catch (Exception exception)
            {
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

        private void SelectImageButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Filter = "Image files|*.bmp;*.jpeg;*.jpg;*.png;*.tif;*.tiff|All files (*.*)|*.*",
                Title = "Select an image for local face analysis"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            StopCamera();
            try
            {
                using var image = Cv2.ImRead(dialog.FileName, ImreadModes.Color);
                if (image.Empty())
                {
                    throw new InvalidDataException("The selected file could not be read as an image.");
                }

                var results = _recognitionService!.Recognize(image);
                DisplayFrame(image, results);
                statusLabel.Text = results.Count == 0
                    ? "No faces were detected in the selected image."
                    : $"Detected {results.Count} face(s) in {Path.GetFileName(dialog.FileName)}.";
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void UpdateTrainingAvailability()
        {
            trainButton.Enabled = _recognitionService is not null && _datasetFolderPath is not null;
        }

        private void DisplayFrame(Mat frame, IReadOnlyList<FaceRecognitionResult> results)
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

            var previousImage = imagePreview.Image;
            imagePreview.Image = displayImage;
            previousImage?.Dispose();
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
                DisplayFrame(frame, results);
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
        }
    }
}
