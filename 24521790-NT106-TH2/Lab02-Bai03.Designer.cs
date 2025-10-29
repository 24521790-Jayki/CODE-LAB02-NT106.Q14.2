namespace _24521790_NT106_TH2
{
    partial class Lab02_Bai03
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
            btnReadFile = new Button();
            btnWriteFile = new Button();
            rtbInput = new RichTextBox();
            rtbOutPut = new RichTextBox();
            lbInput = new Label();
            lbOutput = new Label();
            SuspendLayout();
            // 
            // btnReadFile
            // 
            btnReadFile.Location = new Point(12, 12);
            btnReadFile.Name = "btnReadFile";
            btnReadFile.Size = new Size(350, 29);
            btnReadFile.TabIndex = 0;
            btnReadFile.Text = "Đọc file";
            btnReadFile.UseVisualStyleBackColor = true;
            btnReadFile.Click += btnReadFile_Click_1;
            // 
            // btnWriteFile
            // 
            btnWriteFile.Location = new Point(438, 12);
            btnWriteFile.Name = "btnWriteFile";
            btnWriteFile.Size = new Size(350, 29);
            btnWriteFile.TabIndex = 1;
            btnWriteFile.Text = "Ghi file";
            btnWriteFile.UseVisualStyleBackColor = true;
            // 
            // rtbInput
            // 
            rtbInput.Location = new Point(-3, 162);
            rtbInput.Name = "rtbInput";
            rtbInput.Size = new Size(365, 288);
            rtbInput.TabIndex = 2;
            rtbInput.Text = "";
            // 
            // rtbOutPut
            // 
            rtbOutPut.Location = new Point(438, 162);
            rtbOutPut.Name = "rtbOutPut";
            rtbOutPut.Size = new Size(366, 288);
            rtbOutPut.TabIndex = 3;
            rtbOutPut.Text = "";
            // 
            // lbInput
            // 
            lbInput.AutoSize = true;
            lbInput.Location = new Point(134, 89);
            lbInput.Name = "lbInput";
            lbInput.Size = new Size(96, 20);
            lbInput.TabIndex = 4;
            lbInput.Text = "Nội dung file";
            lbInput.Click += lbInput_Click;
            // 
            // lbOutput
            // 
            lbOutput.AutoSize = true;
            lbOutput.Location = new Point(526, 89);
            lbOutput.Name = "lbOutput";
            lbOutput.Size = new Size(172, 20);
            lbOutput.TabIndex = 5;
            lbOutput.Text = "Kết quả sau khi tính toán";
            // 
            // Lab02_Bai03
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbOutput);
            Controls.Add(lbInput);
            Controls.Add(rtbOutPut);
            Controls.Add(rtbInput);
            Controls.Add(btnWriteFile);
            Controls.Add(btnReadFile);
            Name = "Lab02_Bai03";
            Text = "Lab02_Bai03";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnReadFile;
        private Button btnWriteFile;
        private RichTextBox rtbInput;
        private RichTextBox rtbOutPut;
        private Label lbInput;
        private Label lbOutput;
    }
}