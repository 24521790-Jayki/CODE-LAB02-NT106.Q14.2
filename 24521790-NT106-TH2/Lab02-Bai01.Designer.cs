namespace _24521790_NT106_TH2
{
    partial class Lab02_Bai01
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
            btnDocFile = new Button();
            btnGhiFile = new Button();
            rtbOutPut = new RichTextBox();
            SuspendLayout();
            // 
            // btnDocFile
            // 
            btnDocFile.Location = new Point(42, 31);
            btnDocFile.Name = "btnDocFile";
            btnDocFile.Size = new Size(197, 129);
            btnDocFile.TabIndex = 0;
            btnDocFile.Text = "Đọc file";
            btnDocFile.UseVisualStyleBackColor = true;
            btnDocFile.Click += btnDocFile_Click;
            // 
            // btnGhiFile
            // 
            btnGhiFile.Location = new Point(42, 254);
            btnGhiFile.Name = "btnGhiFile";
            btnGhiFile.Size = new Size(197, 129);
            btnGhiFile.TabIndex = 1;
            btnGhiFile.Text = "Ghi file";
            btnGhiFile.UseVisualStyleBackColor = true;
            btnGhiFile.Click += btnGhiFile_Click; 
            // 
            // rtbOutPut
            // 
            rtbOutPut.Location = new Point(379, 31);
            rtbOutPut.Name = "rtbOutPut";
            rtbOutPut.Size = new Size(372, 352);
            rtbOutPut.TabIndex = 2;
            rtbOutPut.Text = "";
            // 
            // Lab02_Bai01
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbOutPut);
            Controls.Add(btnGhiFile);
            Controls.Add(btnDocFile);
            Name = "Lab02_Bai01";
            Text = "Lab02_Bai01 - Đọc và ghi file";
            ResumeLayout(false);
        }

        #endregion

        private Button btnDocFile;
        private Button btnGhiFile;
        private RichTextBox rtbOutPut;
    }
}
    