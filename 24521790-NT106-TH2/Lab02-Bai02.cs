    using System;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;

    namespace _24521790_NT106_TH2
    {
        public partial class Lab02_Bai02 : Form
        {
            public Lab02_Bai02()
            {
                InitializeComponent();
            }

            private void bntReadFile_Click(object sender, EventArgs e)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = "Chọn file cần đọc";
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    FileInfo fi = new FileInfo(ofd.FileName);

                    // Thông tin cơ bản
                    tbTenFile.Text = ofd.SafeFileName;
                    tbKichThuoc.Text = fi.Length.ToString() + " bytes";
                    tbURL.Text = fi.FullName;

                    string content = "";
                    using (StreamReader sr = new StreamReader(ofd.FileName))
                    {
                        content = sr.ReadToEnd();
                    }

                    // Tính toán
                    int lineCount = content.Split('\n').Length;
                    int wordCount = content.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
                    int charCount = content.Length;

                    // Hiển thị kết quả
                    tbSoDong.Text = lineCount.ToString();
                    tbSoTu.Text = wordCount.ToString();
                    tbSoKiTu.Text = charCount.ToString();
                    rtbFileContent.Text = content;
                }
            }
        }
    }
