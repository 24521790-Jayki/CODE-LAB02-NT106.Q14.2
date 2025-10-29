using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace _24521790_NT106_TH2
{
    public partial class Lab02_Bai03 : Form
    {
        public Lab02_Bai03()
        {
            InitializeComponent();
            btnReadFile.Click += btnReadFile_Click;
            btnWriteFile.Click += btnWriteFile_Click;
        }

        private void btnReadFile_Click(object sender, EventArgs e)
        {
            string inputPath = "input3.txt";
            if (!File.Exists(inputPath))
            {
                MessageBox.Show("Không tìm thấy file input3.txt", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] lines = File.ReadAllLines(inputPath);
            rtbInput.Text = string.Join(Environment.NewLine, lines);

            List<string> results = new List<string>();

            foreach (string line in lines)
            {
                string expr = line.Trim();
                if (string.IsNullOrWhiteSpace(expr)) continue;

                try
                {
                    double value = EvaluateExpression(expr);
                    results.Add($"{expr} = {value}");
                }
                catch
                {
                    results.Add($"{expr} = Lỗi cú pháp");
                }
            }

            rtbOutPut.Text = string.Join(Environment.NewLine, results);
        }

        private void btnWriteFile_Click(object sender, EventArgs e)
        {
            string outputPath = "output3.txt";
            File.WriteAllText(outputPath, rtbOutPut.Text);
            MessageBox.Show("Đã ghi kết quả xuống file output3.txt", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Hàm đánh giá biểu thức toán học (cộng, trừ, nhân, chia, ngoặc)
        private double EvaluateExpression(string expression)
        {
            var tokens = Tokenize(expression);
            int index = 0;
            return ParseExpression(tokens, ref index);
        }

        // Tách biểu thức thành danh sách token (số, toán tử, ngoặc)
        private List<string> Tokenize(string expr)
        {
            List<string> tokens = new List<string>();
            string number = "";

            foreach (char c in expr)
            {
                if (char.IsDigit(c) || c == '.')
                {
                    number += c;
                }
                else if ("+-*/()".Contains(c))
                {
                    if (number != "")
                    {
                        tokens.Add(number);
                        number = "";
                    }
                    tokens.Add(c.ToString());
                }
                else if (char.IsWhiteSpace(c))
                {
                    if (number != "")
                    {
                        tokens.Add(number);
                        number = "";
                    }
                }
            }

            if (number != "") tokens.Add(number);
            return tokens;
        }

        // Hàm phân tích và tính giá trị (đệ quy theo mức ưu tiên)
        private double ParseExpression(List<string> tokens, ref int index)
        {
            double value = ParseTerm(tokens, ref index);

            while (index < tokens.Count)
            {
                string op = tokens[index];
                if (op == "+" || op == "-")
                {
                    index++;
                    double nextValue = ParseTerm(tokens, ref index);
                    value = op == "+" ? value + nextValue : value - nextValue;
                }
                else break;
            }

            return value;
        }

        private double ParseTerm(List<string> tokens, ref int index)
        {
            double value = ParseFactor(tokens, ref index);

            while (index < tokens.Count)
            {
                string op = tokens[index];
                if (op == "*" || op == "/")
                {
                    index++;
                    double nextValue = ParseFactor(tokens, ref index);
                    value = op == "*" ? value * nextValue : value / nextValue;
                }
                else break;
            }

            return value;
        }

        private double ParseFactor(List<string> tokens, ref int index)
        {
            string token = tokens[index];
            double value;

            if (token == "(")
            {
                index++;
                value = ParseExpression(tokens, ref index);
                if (tokens[index] == ")") index++;
            }
            else
            {
                value = double.Parse(token);
                index++;
            }

            return value;
        }

        private void lbInput_Click(object sender, EventArgs e)
        {
        }

        private void btnReadFile_Click_1(object sender, EventArgs e)
        {

        }
    }
}
