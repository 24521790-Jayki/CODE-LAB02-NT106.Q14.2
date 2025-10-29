namespace _24521790_NT106_TH2
{
    partial class Lab02_Bai02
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
            bntReadFile = new Button();
            rtbFileContent = new RichTextBox();
            lbTenFile = new Label();
            lbKichThuoc = new Label();
            lbUrl = new Label();
            lbSoDong = new Label();
            lbSoTu = new Label();
            lbSoKyTu = new Label();
            tbTenFile = new TextBox();
            tbKichThuoc = new TextBox();
            tbURL = new TextBox();
            tbSoDong = new TextBox();
            tbSoTu = new TextBox();
            tbSoKiTu = new TextBox();
            SuspendLayout();
            // 
            // bntReadFile
            // 
            bntReadFile.Location = new Point(0, 12);
            bntReadFile.Name = "bntReadFile";
            bntReadFile.Size = new Size(284, 29);
            bntReadFile.TabIndex = 0;
            bntReadFile.Text = "Read from file";
            bntReadFile.UseVisualStyleBackColor = true;
            bntReadFile.Click += bntReadFile_Click;
            // 
            // rtbFileContent
            // 
            rtbFileContent.Dock = DockStyle.Bottom;
            rtbFileContent.Location = new Point(0, 289);
            rtbFileContent.Name = "rtbFileContent";
            rtbFileContent.Size = new Size(800, 161);
            rtbFileContent.TabIndex = 1;
            rtbFileContent.Text = "";
            // 
            // lbTenFile
            // 
            lbTenFile.AutoSize = true;
            lbTenFile.Location = new Point(12, 60);
            lbTenFile.Name = "lbTenFile";
            lbTenFile.Size = new Size(57, 20);
            lbTenFile.TabIndex = 2;
            lbTenFile.Text = "Tên file";
            // 
            // lbKichThuoc
            // 
            lbKichThuoc.AutoSize = true;
            lbKichThuoc.Location = new Point(12, 100);
            lbKichThuoc.Name = "lbKichThuoc";
            lbKichThuoc.Size = new Size(79, 20);
            lbKichThuoc.TabIndex = 3;
            lbKichThuoc.Text = "Kích thước";
            // 
            // lbUrl
            // 
            lbUrl.AutoSize = true;
            lbUrl.Location = new Point(12, 140);
            lbUrl.Name = "lbUrl";
            lbUrl.Size = new Size(124, 20);
            lbUrl.TabIndex = 4;
            lbUrl.Text = "Đường dẫn (URL)";
            // 
            // lbSoDong
            // 
            lbSoDong.AutoSize = true;
            lbSoDong.Location = new Point(12, 180);
            lbSoDong.Name = "lbSoDong";
            lbSoDong.Size = new Size(65, 20);
            lbSoDong.TabIndex = 5;
            lbSoDong.Text = "Số dòng";
            // 
            // lbSoTu
            // 
            lbSoTu.AutoSize = true;
            lbSoTu.Location = new Point(559, 180);
            lbSoTu.Name = "lbSoTu";
            lbSoTu.Size = new Size(59, 20);
            lbSoTu.TabIndex = 6;
            lbSoTu.Text = "Số kí tự";
            // 
            // lbSoKyTu
            // 
            lbSoKyTu.AutoSize = true;
            lbSoKyTu.Location = new Point(286, 180);
            lbSoKyTu.Name = "lbSoKyTu";
            lbSoKyTu.Size = new Size(44, 20);
            lbSoKyTu.TabIndex = 7;
            lbSoKyTu.Text = "Số từ";
            // 
            // tbTenFile
            // 
            tbTenFile.Location = new Point(136, 47);
            tbTenFile.Name = "tbTenFile";
            tbTenFile.ReadOnly = true;
            tbTenFile.Size = new Size(125, 27);
            tbTenFile.TabIndex = 8;
            // 
            // tbKichThuoc
            // 
            tbKichThuoc.Location = new Point(136, 93);
            tbKichThuoc.Name = "tbKichThuoc";
            tbKichThuoc.ReadOnly = true;
            tbKichThuoc.Size = new Size(125, 27);
            tbKichThuoc.TabIndex = 9;
            // 
            // tbURL
            // 
            tbURL.Location = new Point(136, 137);
            tbURL.Name = "tbURL";
            tbURL.Size = new Size(634, 27);
            tbURL.TabIndex = 10;
            // 
            // tbSoDong
            // 
            tbSoDong.Location = new Point(136, 180);
            tbSoDong.Name = "tbSoDong";
            tbSoDong.ReadOnly = true;
            tbSoDong.Size = new Size(125, 27);
            tbSoDong.TabIndex = 11;
            // 
            // tbSoTu
            // 
            tbSoTu.Location = new Point(366, 180);
            tbSoTu.Name = "tbSoTu";
            tbSoTu.ReadOnly = true;
            tbSoTu.Size = new Size(125, 27);
            tbSoTu.TabIndex = 12;
            // 
            // tbSoKiTu
            // 
            tbSoKiTu.Location = new Point(645, 180);
            tbSoKiTu.Name = "tbSoKiTu";
            tbSoKiTu.ReadOnly = true;
            tbSoKiTu.Size = new Size(125, 27);
            tbSoKiTu.TabIndex = 13;
            // 
            // Lab02_Bai02
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tbSoKiTu);
            Controls.Add(tbSoTu);
            Controls.Add(tbSoDong);
            Controls.Add(tbURL);
            Controls.Add(tbKichThuoc);
            Controls.Add(tbTenFile);
            Controls.Add(lbSoKyTu);
            Controls.Add(lbSoTu);
            Controls.Add(lbSoDong);
            Controls.Add(lbUrl);
            Controls.Add(lbKichThuoc);
            Controls.Add(lbTenFile);
            Controls.Add(rtbFileContent);
            Controls.Add(bntReadFile);
            Name = "Lab02_Bai02";
            Text = "Lab02_Bai02";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bntReadFile;
        private RichTextBox rtbFileContent;
        private Label lbTenFile;
        private Label lbKichThuoc;
        private Label lbUrl;
        private Label lbSoDong;
        private Label lbSoTu;
        private Label lbSoKyTu;
        private TextBox tbTenFile;
        private TextBox tbKichThuoc;
        private TextBox tbURL;
        private TextBox tbSoDong;
        private TextBox tbSoTu;
        private TextBox tbSoKiTu;
    }
}