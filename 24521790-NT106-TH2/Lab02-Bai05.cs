using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24521790_NT106_TH2
{
    public partial class Lab02_Bai05 : Form
    {
        public Lab02_Bai05()
        {
            InitializeComponent();
            btnReadFile.Click += BtnReadFile_Click;
            btnWriteFile.Click += BtnWriteFile_Click;
            btnExit.Click += BtnExit_Click;
        }

        private List<Movie> movies = new List<Movie>();

        private void BtnReadFile_Click(object sender, EventArgs e)
        {
            try
            {
                string inputPath = "input5.txt";

                if (!File.Exists(inputPath))
                {
                    MessageBox.Show("Không tìm thấy file input5.txt!");
                    return;
                }

                rtbInput.Clear();
                movies.Clear();

                string[] lines = File.ReadAllLines(inputPath);
                foreach (string line in lines)
                    rtbInput.AppendText(line + "\n");

                // Đọc dữ liệu (theo format: tên phim | giá vé | phòng chiếu | vé bán | vé tồn)
                movies = ParseMovies(lines);

                MessageBox.Show($"Đã đọc {movies.Count} phim từ file input5.txt.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private List<Movie> ParseMovies(string[] lines)
        {
            List<Movie> list = new List<Movie>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length < 5) continue;

                Movie m = new Movie
                {
                    Name = parts[0].Trim(),
                    Price = double.Parse(parts[1]),
                    Room = parts[2].Trim(),
                    Sold = int.Parse(parts[3]),
                    Remaining = int.Parse(parts[4])
                };

                m.CalculateRevenue();
                list.Add(m);
            }
            return list;
        }

        private async void BtnWriteFile_Click(object sender, EventArgs e)
        {
            if (movies.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu phim nào để ghi!");
                return;
            }

            progressBar.Value = 0;
            lbStatus.Text = "Đang xử lý...";

            string outputPath = "output5.txt";

            await Task.Run(() => GenerateReport(outputPath));

            progressBar.Value = 100;
            lbStatus.Text = "Hoàn tất ghi file output5.txt!";
            MessageBox.Show("Đã xuất kết quả ra file output5.txt.");

            rtbOutput.Text = File.ReadAllText(outputPath);
        }

        private void GenerateReport(string outputPath)
        {
            // Xếp hạng doanh thu giảm dần
            var ranked = movies.OrderByDescending(m => m.Revenue).ToList();

            using (StreamWriter sw = new StreamWriter(outputPath))
            {
                sw.WriteLine("THỐNG KÊ DOANH THU PHIM\n");
                sw.WriteLine("Tên phim | Số vé bán | Số vé tồn | Tỉ lệ bán (%) | Doanh thu | Hạng");

                for (int i = 0; i < ranked.Count; i++)
                {
                    Movie m = ranked[i];
                    double ratio = m.TotalTickets == 0 ? 0 : (double)m.Sold / m.TotalTickets * 100;

                    sw.WriteLine($"{m.Name} | {m.Sold} | {m.Remaining} | {ratio:F2}% | {m.Revenue:#,##0}đ | #{i + 1}");

                    int percent = (int)(((double)(i + 1) / ranked.Count) * 100);
                    Invoke(new Action(() => progressBar.Value = percent));
                    System.Threading.Thread.Sleep(300); // tạo hiệu ứng tiến trình
                }
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnReadFile_Click_1(object sender, EventArgs e)
        {

        }
    }



}
