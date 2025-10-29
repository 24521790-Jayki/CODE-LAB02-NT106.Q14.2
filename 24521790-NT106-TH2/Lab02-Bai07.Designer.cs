namespace _24521790_NT106_TH2
{
    partial class Lab02_Bai07
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tvDirectories = new TreeView();
            txtContent = new TextBox();
            lblPath = new Label();
            pbImageDisplay = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pbImageDisplay).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tvDirectories
            // 
            tvDirectories.Dock = DockStyle.Left;
            tvDirectories.Location = new Point(0, 0);
            tvDirectories.Name = "tvDirectories";
            tvDirectories.Size = new Size(258, 450);
            tvDirectories.TabIndex = 0;
            tvDirectories.AfterSelect += tvDirectories_AfterSelect;
            // 
            // txtContent
            // 
            txtContent.Dock = DockStyle.Fill;
            txtContent.Location = new Point(0, 0);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.ScrollBars = ScrollBars.Both;
            txtContent.Size = new Size(542, 430);
            txtContent.TabIndex = 1;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Dock = DockStyle.Bottom;
            lblPath.Location = new Point(258, 430);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(35, 20);
            lblPath.TabIndex = 2;
            lblPath.Text = "Link";
            lblPath.Click += lblPath_Click;
            // 
            // pbImageDisplay
            // 
            pbImageDisplay.Dock = DockStyle.Fill;
            pbImageDisplay.Location = new Point(0, 0);
            pbImageDisplay.Name = "pbImageDisplay";
            pbImageDisplay.Size = new Size(542, 430);
            pbImageDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            pbImageDisplay.TabIndex = 3;
            pbImageDisplay.TabStop = false;
            pbImageDisplay.Click += pbImageDisplay_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(pbImageDisplay);
            panel1.Controls.Add(txtContent);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(258, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(542, 430);
            panel1.TabIndex = 4;
            // 
            // Lab02_Bai07
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(lblPath);
            Controls.Add(tvDirectories);
            Name = "Lab02_Bai07";
            Text = "Lab02_Bai07";
            ((System.ComponentModel.ISupportInitialize)pbImageDisplay).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView tvDirectories;
        private TextBox txtContent;
        private Label lblPath;
        private PictureBox pbImageDisplay;
        private Panel panel1;
    }
}