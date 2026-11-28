namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel mainLayout;
        private FlowLayoutPanel actionPanel;
        private PictureBox imagePreview;
        private FlowLayoutPanel statusPanel;
        private Label statusLabel;
        private Label trainingSummaryLabel;
        private Button selectCascadeButton;
        private Button selectDatasetButton;
        private Button trainButton;
        private Button selectImageButton;
        private Button startCameraButton;
        private Button stopCameraButton;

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
            imagePreview = new PictureBox();
            statusPanel = new FlowLayoutPanel();
            statusLabel = new Label();
            trainingSummaryLabel = new Label();
            selectCascadeButton = new Button();
            selectDatasetButton = new Button();
            trainButton = new Button();
            selectImageButton = new Button();
            startCameraButton = new Button();
            stopCameraButton = new Button();
            mainLayout.SuspendLayout();
            actionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imagePreview).BeginInit();
            statusPanel.SuspendLayout();
            SuspendLayout();

            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(actionPanel, 0, 0);
            mainLayout.Controls.Add(imagePreview, 0, 1);
            mainLayout.Controls.Add(statusPanel, 0, 2);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 3;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));

            actionPanel.AutoScroll = true;
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.FlowDirection = FlowDirection.LeftToRight;
            actionPanel.Padding = new Padding(10, 12, 8, 4);
            actionPanel.WrapContents = false;
            actionPanel.Controls.AddRange(
            [
                selectCascadeButton,
                selectDatasetButton,
                trainButton,
                selectImageButton,
                startCameraButton,
                stopCameraButton
            ]);

            ConfigureButton(selectCascadeButton, "Choose cascade XML", 150);
            ConfigureButton(selectDatasetButton, "Choose samples", 130);
            ConfigureButton(trainButton, "Train labels", 115);
            ConfigureButton(selectImageButton, "Choose image", 125);
            ConfigureButton(startCameraButton, "Start camera", 125);
            ConfigureButton(stopCameraButton, "Stop camera", 115);

            imagePreview.BackColor = Color.FromArgb(25, 28, 32);
            imagePreview.Dock = DockStyle.Fill;
            imagePreview.SizeMode = PictureBoxSizeMode.Zoom;
            imagePreview.TabStop = false;

            statusPanel.Dock = DockStyle.Fill;
            statusPanel.FlowDirection = FlowDirection.TopDown;
            statusPanel.Padding = new Padding(12, 7, 8, 4);
            statusPanel.WrapContents = false;
            statusPanel.Controls.Add(statusLabel);
            statusPanel.Controls.Add(trainingSummaryLabel);

            statusLabel.AutoEllipsis = true;
            statusLabel.Dock = DockStyle.Top;
            statusLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            statusLabel.Text = "Choose a cascade XML model to begin.";
            statusLabel.Width = 1080;
            statusLabel.Height = 25;

            trainingSummaryLabel.AutoEllipsis = true;
            trainingSummaryLabel.Dock = DockStyle.Top;
            trainingSummaryLabel.Text = "Recognition uses local sample folders; images are not uploaded.";
            trainingSummaryLabel.Width = 1080;
            trainingSummaryLabel.Height = 24;

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 760);
            MinimumSize = new Size(900, 600);
            Controls.Add(mainLayout);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Local Face Detection and Recognition";

            statusPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)imagePreview).EndInit();
            actionPanel.ResumeLayout(false);
            mainLayout.ResumeLayout(false);
            ResumeLayout(false);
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
