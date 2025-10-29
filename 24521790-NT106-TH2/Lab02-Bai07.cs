using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _24521790_NT106_TH2 // Namespace CHÍNH XÁC của bạn
{
    public partial class Lab02_Bai07 : Form
    {
        public Lab02_Bai07()
        {
            InitializeComponent();

            // Gán các sự kiện cần thiết
            this.Load += Lab02_Bai07_Load;
            tvDirectories.BeforeExpand += TvDirectories_BeforeExpand;
            tvDirectories.NodeMouseClick += TvDirectories_NodeMouseClick;
            tvDirectories.NodeMouseDoubleClick += TvDirectories_NodeMouseDoubleClick;

            // Thiết lập ban đầu cho các control trong Panel
            txtContent.Visible = false;
            pbImageDisplay.Visible = false;
        }

        // ====================================================================
        // A. HÀM TẢI DỮ LIỆU BAN ĐẦU (LOAD Ổ ĐĨA)
        // ====================================================================

        private void Lab02_Bai07_Load(object sender, EventArgs e)
        {
            lblPath.Text = "Chọn ổ đĩa hoặc thư mục để duyệt...";
            LoadDrives();
        }

        private void LoadDrives()
        {
            try
            {
                tvDirectories.Nodes.Clear();
                string[] drives = Directory.GetLogicalDrives();

                foreach (string drive in drives)
                {
                    TreeNode driveNode = new TreeNode(drive);
                    driveNode.Tag = drive; // Lưu đường dẫn đầy đủ vào Tag
                    tvDirectories.Nodes.Add(driveNode);
                    LoadSubDirectories(driveNode, drive);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải ổ đĩa: {ex.Message}", "Lỗi I/O", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // B. HÀM LOAD ON DEMAND (TẢI DỮ LIỆU KHI MỞ RỘNG)
        // ====================================================================

        private void TvDirectories_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode parentNode = e.Node;

            if (parentNode.Nodes.Count == 1 && parentNode.Nodes[0].Text == "...")
            {
                parentNode.Nodes.Clear();

                string fullPath = parentNode.Tag?.ToString();
                if (string.IsNullOrEmpty(fullPath)) return;

                LoadDirectoriesAndFiles(parentNode, fullPath);
            }
        }

        private void LoadDirectoriesAndFiles(TreeNode parentNode, string path)
        {
            // Tải thư mục con
            try
            {
                string[] directories = Directory.GetDirectories(path);
                foreach (string directory in directories)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(directory);
                    if ((dirInfo.Attributes & FileAttributes.System) != 0 ||
                        (dirInfo.Attributes & FileAttributes.Hidden) != 0)
                    {
                        continue;
                    }

                    TreeNode subNode = new TreeNode(dirInfo.Name);
                    subNode.Tag = directory + (directory.EndsWith(@"\") ? "" : @"\");
                    parentNode.Nodes.Add(subNode);

                    try
                    {
                        // Kiểm tra nếu thư mục có nội dung thì thêm node giả
                        if (Directory.GetDirectories(directory).Length > 0 || Directory.GetFiles(directory).Length > 0)
                        {
                            subNode.Nodes.Add(new TreeNode("..."));
                        }
                    }
                    catch { /* Bỏ qua lỗi truy cập */ }
                }
            }
            catch (UnauthorizedAccessException)
            {
                parentNode.Nodes.Add(new TreeNode("Truy cập thư mục bị từ chối."));
            }
            catch { /* Lỗi khác */ }

            // Tải tệp tin
            try
            {
                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    TreeNode fileNode = new TreeNode(fileInfo.Name);
                    fileNode.Tag = file;
                    parentNode.Nodes.Add(fileNode);
                }
            }
            catch { /* Lỗi khi lấy tệp tin */ }
        }

        private void LoadSubDirectories(TreeNode parentNode, string path)
        {
            try
            {
                if (Directory.GetDirectories(path).Length > 0 || Directory.GetFiles(path).Length > 0)
                {
                    parentNode.Nodes.Add(new TreeNode("..."));
                }
            }
            catch { /* Bỏ qua lỗi truy cập */ }
        }

        // ====================================================================
        // C. XỬ LÝ SỰ KIỆN (CLICK)
        // ====================================================================

        private void TvDirectories_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode selectedNode = e.Node;

            if (selectedNode.Tag == null) return;

            string fullPath = selectedNode.Tag.ToString();
            lblPath.Text = fullPath;

            // Xóa nội dung cũ
            pbImageDisplay.Image = null;
            txtContent.Text = "";

            if (File.Exists(fullPath))
            {
                string extension = Path.GetExtension(fullPath).ToLower();

                // Kiểm tra tệp hình ảnh
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".gif" || extension == ".bmp")
                {
                    txtContent.Visible = false;
                    pbImageDisplay.Visible = true;
                    DisplayImage(fullPath);
                }
                else // Tệp văn bản hoặc tệp khác
                {
                    pbImageDisplay.Visible = false;
                    txtContent.Visible = true;
                    DisplayFileContent(fullPath);
                }
            }
            else // Node là Thư mục hoặc Ổ đĩa
            {
                // Khi chọn thư mục, hiển thị TextBox với thông tin đường dẫn
                pbImageDisplay.Visible = false;
                txtContent.Visible = true;
                txtContent.Text = $"Đang duyệt thư mục: {fullPath}";
            }
        }

        private void TvDirectories_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode selectedNode = e.Node;
            string fullPath = selectedNode.Tag?.ToString();

            if (Directory.Exists(fullPath) && !selectedNode.IsExpanded)
            {
                selectedNode.Expand();
            }
        }

        // ====================================================================
        // D. HÀM HIỂN THỊ HÌNH ẢNH VÀ VĂN BẢN
        // ====================================================================

        private void DisplayImage(string fullPath)
        {
            try
            {
                // Tạo bản sao của ảnh để ngăn chặn lỗi khóa tệp (GDI+ error)
                using (Image originalImage = Image.FromFile(fullPath))
                {
                    pbImageDisplay.Image = new Bitmap(originalImage);
                }
            }
            catch (Exception ex)
            {
                // Nếu lỗi, hiển thị lỗi trong TextBox và ẩn PictureBox
                pbImageDisplay.Image = null;
                txtContent.Visible = true;
                pbImageDisplay.Visible = false;
                txtContent.Text = $"LỖI TẢI HÌNH ẢNH: {ex.Message}";
            }
        }

        private void DisplayFileContent(string fullPath)
        {
            FileInfo fileInfo = new FileInfo(fullPath);

            if (fileInfo.Length < 1024 * 1024)
            {
                try
                {
                    txtContent.Text = File.ReadAllText(fullPath);
                }
                catch (IOException)
                {
                    txtContent.Text = "Không thể đọc tệp. Tệp đang được sử dụng hoặc không phải định dạng văn bản.";
                }
                catch (Exception ex)
                {
                    txtContent.Text = $"Lỗi đọc tệp: {ex.Message}";
                }
            }
            else
            {
                txtContent.Text = $"Tệp quá lớn ({fileInfo.Length / 1024 / 1024} MB). Không hiển thị nội dung.";
            }
        }

        // (Các hàm không sử dụng)
        private void tvDirectories_AfterSelect(object sender, TreeViewEventArgs e) { }
        private void lblPath_Click(object sender, EventArgs e) { }

        private void pbImageDisplay_Click(object sender, EventArgs e)
        {

        }
    }
}