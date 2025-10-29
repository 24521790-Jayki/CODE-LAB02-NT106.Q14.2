using System;
using System.Collections.Generic;
// SỬA LỖI: Chỉ dùng Microsoft.Data.SQLite
using Microsoft.Data.Sqlite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _24521790_NT106_TH2
{
    public partial class Lab02_Bai06 : Form
    {
        // --- 1. KHAI BÁO VÀ KẾT NỐI ---
        // Chuỗi kết nối KHÔNG CẦN thay đổi
        private string connectionString = "Data Source=HomNayAnGi.db;";
        private List<MonAn>? tatCaMonAn;
        private Random rnd = new Random();

        public Lab02_Bai06()
        {
            InitializeComponent();
            btnChonNgauNhien.Text = "Hôm nay ăn gì?";
            // Gán sự kiện cho nút (đã sửa tên hàm)
            btnChonNgauNhien.Click += BtnChonNgauNhien_Click;
        }

        // --- 2. HÀM TRUY VẤN DỮ LIỆU ---
        public List<MonAn> LayDanhSachMonAn()
        {
            List<MonAn> danhSach = new List<MonAn>();

            string sql = @"
                SELECT 
                    MA.IDMA, MA.TenMonAn, MA.HinhAnh, ND.HoVaTen AS TenNguoiDongGop
                FROM 
                    MonAn MA
                INNER JOIN 
                    NguoiDung ND ON MA.IDNCC = ND.IDNCC;";

            // SỬA LỖI: Dùng SqliteConnection (chữ 'S' thường)
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // SỬA LỖI: Dùng SqliteCommand (chữ 'S' thường)
                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add(new MonAn
                            {
                                IDMA = reader.GetInt32(0),
                                TenMonAn = reader.GetString(1),
                                HinhAnh = reader.GetString(2),
                                TenNguoiDongGop = reader.GetString(3)
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"LỖI KẾT NỐI CSDL. Vui lòng kiểm tra file HomNayAnGi.db đã ở bin\\Debug chưa.\nChi tiết: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return danhSach;
        }

        // --- 3. SỰ KIỆN FORM LOAD ---
        private void Lab02_Bai06_Load(object sender, EventArgs e)
        {
            dgvMonAn.AutoGenerateColumns = true;

            tatCaMonAn = LayDanhSachMonAn();

            if (tatCaMonAn != null && tatCaMonAn.Count > 0)
            {
                dgvMonAn.DataSource = tatCaMonAn;

                // Cài đặt hiển thị cột
                if (dgvMonAn.Columns.Contains("IDMA")) dgvMonAn.Columns["IDMA"].Visible = false;
                if (dgvMonAn.Columns.Contains("IDNCC")) dgvMonAn.Columns["IDNCC"].Visible = false;
                if (dgvMonAn.Columns.Contains("HinhAnh")) dgvMonAn.Columns["HinhAnh"].Visible = false;

                if (dgvMonAn.Columns.Contains("TenMonAn")) dgvMonAn.Columns["TenMonAn"].HeaderText = "Tên Món Ăn";
                if (dgvMonAn.Columns.Contains("TenNguoiDongGop")) dgvMonAn.Columns["TenNguoiDongGop"].HeaderText = "Người Đóng Góp";
            }
            else
            {
                lblNguoiDongGop.Text = "Không tìm thấy món ăn nào trong CSDL.";
            }
        }

        // --- 4. SỰ KIỆN BUTTON CLICK (btnChonNgauNhien) ---
        private void BtnChonNgauNhien_Click(object sender, EventArgs e)
        {
            if (tatCaMonAn == null || tatCaMonAn.Count == 0)
            {
                lblNguoiDongGop.Text = "Không có món ăn để chọn!";
                pbHinh.Image = null;
                return;
            }

            // A. Chọn ngẫu nhiên một món ăn
            int indexNgauNhien = rnd.Next(tatCaMonAn.Count);
            MonAn monAnChon = tatCaMonAn[indexNgauNhien];

            // B. Hiển thị thông tin
            lblNguoiDongGop.Text = $"🎉 Món ăn hôm nay: {monAnChon.TenMonAn}\nĐược đóng góp bởi: {monAnChon.TenNguoiDongGop}";

            // C. Hiển thị hình ảnh
            try
            {
                // monAnChon.HinhAnh có thể là null, cần kiểm tra
                if (string.IsNullOrEmpty(monAnChon.HinhAnh))
                {
                    pbHinh.Image = null;
                    lblNguoiDongGop.Text += "\n(Không có đường dẫn ảnh)";
                    return;
                }

                string imagePath = Path.Combine(Application.StartupPath, monAnChon.HinhAnh);

                if (File.Exists(imagePath))
                {
                    // Tạo bản sao của ảnh để tránh lỗi GDI+ khi tệp gốc bị khóa
                    using (Image originalImage = Image.FromFile(imagePath))
                    {
                        pbHinh.Image = new Bitmap(originalImage);
                    }
                    pbHinh.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pbHinh.Image = null;
                    lblNguoiDongGop.Text += $"\n(Lỗi: Không tìm thấy file ảnh tại: {imagePath})";
                }
            }
            catch (Exception ex)
            {
                pbHinh.Image = null;
                MessageBox.Show($"Lỗi tải ảnh: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMonAn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Giữ nguyên hoặc xoá nếu không cần thiết
        }

        private void pbHinh_Click(object sender, EventArgs e)
        {

        }
    }
}