namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel mainLayout;
        private FlowLayoutPanel actionPanel;
        private FlowLayoutPanel comparisonActionPanel;
        private TableLayoutPanel previewLayout;
        private PictureBox imagePreview;
        private PictureBox comparisonImagePreview;
        private FlowLayoutPanel statusPanel;
        private Label statusLabel;
        private Label trainingSummaryLabel;
        private Label comparisonResultLabel;
        private Button selectDatasetButton;
        private Button trainButton;
        private Button selectImageButton;
        private Button saveReferenceButton;
        private Button selectComparisonImageButton;
        private Button compareImagesButton;
        private Button startCameraButton;
        private Button stopCameraButton;
        private TextBox referenceNameTextBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mainLayout = new TableLayoutPanel();
            actionPanel = new FlowLayoutPanel();
            comparisonActionPanel = new FlowLayoutPanel();
            previewLayout = new TableLayoutPanel();
            imagePreview = new PictureBox();
            comparisonImagePreview = new PictureBox();
            statusPanel = new FlowLayoutPanel();
            statusLabel = new Label();
            trainingSummaryLabel = new Label();
            comparisonResultLabel = new Label();
            selectDatasetButton = new Button();
            trainButton = new Button();
            selectImageButton = new Button();
            saveReferenceButton = new Button();
            selectComparisonImageButton = new Button();
            compareImagesButton = new Button();
            startCameraButton = new Button();
            stopCameraButton = new Button();
            referenceNameTextBox = new TextBox();
            var referenceNameLabel = new Label();
            mainLayout.SuspendLayout();
            actionPanel.SuspendLayout();
            comparisonActionPanel.SuspendLayout();
            previewLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imagePreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comparisonImagePreview).BeginInit();
            statusPanel.SuspendLayout();
            SuspendLayout();

            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(actionPanel, 0, 0);
            mainLayout.Controls.Add(comparisonActionPanel, 0, 1);
            mainLayout.Controls.Add(previewLayout, 0, 2);
            mainLayout.Controls.Add(statusPanel, 0, 3);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 4;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));

            actionPanel.AutoScroll = true;
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.FlowDirection = FlowDirection.LeftToRight;
            actionPanel.Padding = new Padding(10, 10, 8, 4);
            actionPanel.WrapContents = false;
            actionPanel.Controls.AddRange(
            [
                selectDatasetButton,
                trainButton,
                startCameraButton,
                stopCameraButton
            ]);

            ConfigureButton(selectDatasetButton, "Choose samples", 130);
            ConfigureButton(trainButton, "Train labels", 115);
            ConfigureButton(startCameraButton, "Start camera", 125);
            ConfigureButton(stopCameraButton, "Stop camera", 115);

            comparisonActionPanel.AutoScroll = true;
            comparisonActionPanel.Dock = DockStyle.Fill;
            comparisonActionPanel.FlowDirection = FlowDirection.LeftToRight;
            comparisonActionPanel.Padding = new Padding(10, 10, 8, 4);
            comparisonActionPanel.WrapContents = false;
            comparisonActionPanel.Controls.AddRange(
            [
                selectImageButton,
                referenceNameLabel,
                referenceNameTextBox,
                saveReferenceButton,
                selectComparisonImageButton,
                compareImagesButton
            ]);

            ConfigureButton(selectImageButton, "Add image 1", 125);
            ConfigureButton(saveReferenceButton, "Save face", 105);
            ConfigureButton(selectComparisonImageButton, "Add image 2", 125);
            ConfigureButton(compareImagesButton, "Compare", 100);

            referenceNameLabel.AutoSize = false;
            referenceNameLabel.Margin = new Padding(4, 9, 2, 0);
            referenceNameLabel.Text = "Name:";
            referenceNameLabel.TextAlign = ContentAlignment.MiddleRight;
            referenceNameLabel.Width = 48;
            referenceNameTextBox.Margin = new Padding(0, 4, 8, 0);
            referenceNameTextBox.PlaceholderText = "Person's name";
            referenceNameTextBox.Width = 160;

            previewLayout.ColumnCount = 2;
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            previewLayout.Controls.Add(CreatePreviewTitle("Reference image"), 0, 0);
            previewLayout.Controls.Add(CreatePreviewTitle("Image to compare"), 1, 0);
            previewLayout.Controls.Add(imagePreview, 0, 1);
            previewLayout.Controls.Add(comparisonImagePreview, 1, 1);
            previewLayout.Dock = DockStyle.Fill;
            previewLayout.RowCount = 2;
            previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            previewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            imagePreview.BackColor = Color.FromArgb(25, 28, 32);
            imagePreview.Dock = DockStyle.Fill;
            imagePreview.Margin = new Padding(4);
            imagePreview.SizeMode = PictureBoxSizeMode.Zoom;
            imagePreview.TabStop = false;

            comparisonImagePreview.BackColor = Color.FromArgb(25, 28, 32);
            comparisonImagePreview.Dock = DockStyle.Fill;
            comparisonImagePreview.Margin = new Padding(4);
            comparisonImagePreview.SizeMode = PictureBoxSizeMode.Zoom;
            comparisonImagePreview.TabStop = false;

            statusPanel.Dock = DockStyle.Fill;
            statusPanel.FlowDirection = FlowDirection.TopDown;
            statusPanel.Padding = new Padding(12, 5, 8, 3);
            statusPanel.WrapContents = false;
            statusPanel.Controls.Add(statusLabel);
            statusPanel.Controls.Add(trainingSummaryLabel);
            statusPanel.Controls.Add(comparisonResultLabel);

            statusLabel.AutoEllipsis = true;
            statusLabel.Dock = DockStyle.Top;
            statusLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            statusLabel.Text = "Choose a cascade XML model to begin.";
            statusLabel.Width = 1120;
            statusLabel.Height = 23;

            trainingSummaryLabel.AutoEllipsis = true;
            trainingSummaryLabel.Dock = DockStyle.Top;
            trainingSummaryLabel.Text = "Recognition uses local sample folders; images are not uploaded.";
            trainingSummaryLabel.Width = 1120;
            trainingSummaryLabel.Height = 22;

            comparisonResultLabel.AutoEllipsis = true;
            comparisonResultLabel.Dock = DockStyle.Top;
            comparisonResultLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            comparisonResultLabel.ForeColor = Color.SteelBlue;
            comparisonResultLabel.Text = "No image comparison yet.";
            comparisonResultLabel.Width = 1120;
            comparisonResultLabel.Height = 24;

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 820);
            MinimumSize = new Size(1000, 680);
            Controls.Add(mainLayout);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Local Face Detection and Image Comparison";

            statusPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)comparisonImagePreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)imagePreview).EndInit();
            previewLayout.ResumeLayout(false);
            comparisonActionPanel.ResumeLayout(false);
            comparisonActionPanel.PerformLayout();
            actionPanel.ResumeLayout(false);
            mainLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static Label CreatePreviewTitle(string title)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Text = title,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private static void ConfigureButton(Button button, string text, int width)
        {
            button.Height = 34;
            button.Margin = new Padding(0, 0, 8, 0);
            button.Text = text;
            button.UseVisualStyleBackColor = true;
            button.Width = width;
        }

        #endregion
    }
}
