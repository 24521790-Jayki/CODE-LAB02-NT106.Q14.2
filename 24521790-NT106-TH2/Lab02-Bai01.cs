using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
//file input.txt da duoc dat san trong C:\Users\jayki\source\repos\24521790-NT106-TH2\24521790-NT106-TH2\bin\Debug\net8.0-windows

namespace _24521790_NT106_TH2
{
    public partial class Lab02_Bai01 : Form
    {
        public Lab02_Bai01()
        {
            InitializeComponent();
            
            EnsureInputFileExists();
        }

       
        private void EnsureInputFileExists()
        {
            string inputFilePath = "input1.txt";

            // Chỉ tạo file nếu nó chưa tồn tại
            if (!File.Exists(inputFilePath))
            {
                try
                {
                    // Tạo file và ghi nội dung mẫu
                    using (StreamWriter sw = new StreamWriter(inputFilePath, false, Encoding.UTF8))
                    {
                        sw.WriteLine("Day la noi dung cua file input1.txt.");
                        sw.WriteLine("Chuong trinh se doc file nay va chuyen thanh chu HOA.");
                    }
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể tạo file 'input1.txt': " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ===============================================
        // CHỨC NĂNG 1: ĐỌC FILE (input1.txt) và hiển thị lên RichTextBox
        // Gán cho nút "Đọc File"
        // ===============================================
        private void btnDocFile_Click(object sender, EventArgs e)
        {
            string inputFilePath = "input1.txt";

            // Dù đã có EnsureInputFileExists, vẫn kiểm tra lại để chắc chắn
            if (!File.Exists(inputFilePath))
            {
                MessageBox.Show("Lỗi: File 'input1.txt' không tìm thấy.", "Lỗi File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Thử nghiệm với Encoding.Default hoặc UTF8
                using (StreamReader sr = new StreamReader(inputFilePath, Encoding.Default))
                {
                    string content = sr.ReadToEnd();

                    // Hiển thị nội dung lên RichTextBox
                    rtbOutPut.Text = content;
                }
                // MessageBox.Show("Đã đọc thành công nội dung từ file 'input1.txt'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Nếu vẫn bị lỗi, thông báo lỗi cụ thể
                MessageBox.Show("LỖI ĐỌC FILE: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        // CHỨC NĂNG 2: GHI FILE (output1.txt)
        // Lấy nội dung từ RichTextBox, chuyển IN HOA, và ghi ra file
        // Gán cho nút "Ghi File"
       
        private void btnGhiFile_Click(object sender, EventArgs e)
        {
            string outputFilePath = "output1.txt";

            try
            {
                // 1. Lấy nội dung hiện tại từ RichTextBox
                string originalContent = rtbOutPut.Text;

                // 2. Chuyển toàn bộ nội dung sang kiểu in hoa
                string upperContent = originalContent.ToUpper();

                // 3. Ghi dữ liệu vào file (tự động tạo hoặc ghi đè)
                using (StreamWriter sw = new StreamWriter(outputFilePath, false, Encoding.UTF8))
                {
                    sw.Write(upperContent);
                }

                MessageBox.Show("Đã ghi thành công nội dung IN HOA xuống file 'output1.txt'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}