namespace _24521790_NT106_TH2
{
    partial class Lab02_Bai05
    {
        private System.ComponentModel.IContainer components = null;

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
            btnReadFile = new Button();
            btnWriteFile = new Button();
            rtbInput = new RichTextBox();
            rtbOutput = new RichTextBox();
            lbInput = new Label();
            lbOutput = new Label();
            progressBar = new ProgressBar();
            lbStatus = new Label();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnReadFile
            // 
            btnReadFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReadFile.Location = new Point(100, 25);
            btnReadFile.Name = "btnReadFile";
            btnReadFile.Size = new Size(250, 40);
            btnReadFile.TabIndex = 0;
            btnReadFile.Text = "Đọc file input5.txt";
            btnReadFile.UseVisualStyleBackColor = true;
            btnReadFile.Click += btnReadFile_Click_1;
            // 
            // btnWriteFile
            // 
            btnWriteFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnWriteFile.Location = new Point(450, 25);
            btnWriteFile.Name = "btnWriteFile";
            btnWriteFile.Size = new Size(250, 40);
            btnWriteFile.TabIndex = 1;
            btnWriteFile.Text = "Xuất file output5.txt";
            btnWriteFile.UseVisualStyleBackColor = true;
            // 
            // rtbInput
            // 
            rtbInput.Font = new Font("Consolas", 10F);
            rtbInput.Location = new Point(50, 120);
            rtbInput.Name = "rtbInput";
            rtbInput.Size = new Size(300, 300);
            rtbInput.TabIndex = 4;
            rtbInput.Text = "";
            // 
            // rtbOutput
            // 
            rtbOutput.Font = new Font("Consolas", 10F);
            rtbOutput.Location = new Point(450, 120);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.Size = new Size(300, 300);
            rtbOutput.TabIndex = 5;
            rtbOutput.Text = "";
            // 
            // lbInput
            // 
            lbInput.AutoSize = true;
            lbInput.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbInput.Location = new Point(160, 90);
            lbInput.Name = "lbInput";
            lbInput.Size = new Size(116, 23);
            lbInput.TabIndex = 2;
            lbInput.Text = "Nội dung file";
            // 
            // lbOutput
            // 
            lbOutput.AutoSize = true;
            lbOutput.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbOutput.Location = new Point(545, 90);
            lbOutput.Name = "lbOutput";
            lbOutput.Size = new Size(149, 23);
            lbOutput.TabIndex = 3;
            lbOutput.Text = "Kết quả thống kê";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(100, 450);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(450, 25);
            progressBar.TabIndex = 6;
            // 
            // lbStatus
            // 
            lbStatus.AutoSize = true;
            lbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lbStatus.Location = new Point(570, 450);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(91, 20);
            lbStatus.TabIndex = 7;
            lbStatus.Text = "Trạng thái: ...";
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExit.Location = new Point(660, 490);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(90, 30);
            btnExit.TabIndex = 8;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // Lab02_Bai05
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(btnExit);
            Controls.Add(lbStatus);
            Controls.Add(progressBar);
            Controls.Add(lbOutput);
            Controls.Add(lbInput);
            Controls.Add(rtbOutput);
            Controls.Add(rtbInput);
            Controls.Add(btnWriteFile);
            Controls.Add(btnReadFile);
            Name = "Lab02_Bai05";
            Text = "Lab02_Bai05 - Quản lý phòng vé (ver 2)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnReadFile;
        private Button btnWriteFile;
        private RichTextBox rtbInput;
        private RichTextBox rtbOutput;
        private Label lbInput;
        private Label lbOutput;
        private ProgressBar progressBar;
        private Label lbStatus;
        private Button btnExit;
    }
}
