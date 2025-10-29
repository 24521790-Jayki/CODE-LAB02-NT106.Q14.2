namespace _24521790_NT106_TH2
{
    partial class Lab02_Bai06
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Lab02_Bai06));
            dgvMonAn = new DataGridView();
            pbHinh = new PictureBox();
            btnChonNgauNhien = new Button();
            lblNguoiDongGop = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbHinh).BeginInit();
            SuspendLayout();
            // 
            // dgvMonAn
            // 
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAn.Location = new Point(12, 12);
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.RowHeadersWidth = 51;
            dgvMonAn.Size = new Size(300, 188);
            dgvMonAn.TabIndex = 0;
            dgvMonAn.CellContentClick += dgvMonAn_CellContentClick;
            // 
            // pbHinh
            // 
            pbHinh.Image = (Image)resources.GetObject("pbHinh.Image");
            pbHinh.Location = new Point(535, 12);
            pbHinh.Name = "pbHinh";
            pbHinh.Size = new Size(253, 188);
            pbHinh.SizeMode = PictureBoxSizeMode.Zoom;
            pbHinh.TabIndex = 1;
            pbHinh.TabStop = false;
            pbHinh.Click += pbHinh_Click;
            // 
            // btnChonNgauNhien
            // 
            btnChonNgauNhien.Location = new Point(367, 95);
            btnChonNgauNhien.Name = "btnChonNgauNhien";
            btnChonNgauNhien.Size = new Size(94, 70);
            btnChonNgauNhien.TabIndex = 2;
            btnChonNgauNhien.Text = "Random";
            btnChonNgauNhien.UseVisualStyleBackColor = true;
            // 
            // lblNguoiDongGop
            // 
            lblNguoiDongGop.AutoSize = true;
            lblNguoiDongGop.Location = new Point(151, 328);
            lblNguoiDongGop.Name = "lblNguoiDongGop";
            lblNguoiDongGop.Size = new Size(109, 20);
            lblNguoiDongGop.TabIndex = 3;
            lblNguoiDongGop.Text = "Người lên món";
            // 
            // Lab02_Bai06
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblNguoiDongGop);
            Controls.Add(btnChonNgauNhien);
            Controls.Add(pbHinh);
            Controls.Add(dgvMonAn);
            Name = "Lab02_Bai06";
            Text = "Lab02_Bai06";
            Load += Lab02_Bai06_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbHinh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMonAn;
        private PictureBox pbHinh;
        private Button btnChonNgauNhien;
        private Label lblNguoiDongGop;
    }
}