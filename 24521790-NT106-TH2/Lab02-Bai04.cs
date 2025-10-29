    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.Text.Json;
    using System.Windows.Forms;

    namespace _24521790_NT106_TH2
    {
        public partial class Lab02_Bai04 : Form
        {
            private List<Student> students = new List<Student>();
            private int currentIndex = 0;

            public Lab02_Bai04()
            {
                InitializeComponent();
                btnAdd.Click += BtnAdd_Click;
                btnWriteFile.Click += BtnWriteFile_Click;
                btnReadFile.Click += BtnReadFile_Click;
                btnNext.Click += BtnNext_Click;
                btnPrev.Click += BtnPrev_Click;
            }

            private void BtnAdd_Click(object sender, EventArgs e)
            {
                if (!ValidateInput()) return;

                Student s = new Student
                {
                    Name = txtName.Text,
                    ID = int.Parse(txtID.Text),
                    Phone = txtPhone.Text,
                    Course1 = float.Parse(txtCourse1.Text),
                    Course2 = float.Parse(txtCourse2.Text),
                    Course3 = float.Parse(txtCourse3.Text)
                };
                s.CalculateAverage();
                students.Add(s);

                txtAverage.Text = s.Average.ToString("F2");
                MessageBox.Show("Added successfully!");
                ClearInput();
            }

            private void BtnWriteFile_Click(object sender, EventArgs e)
            {
                if (students.Count == 0)
                {
                    MessageBox.Show("No student to write!");
                    return;
                }

                string filePath = "input4.txt";

                // Serialize to binary (BinaryFormatter)
    #pragma warning disable SYSLIB0011
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, students);
                }
    #pragma warning restore SYSLIB0011

                MessageBox.Show($"Saved {students.Count} students to input4.txt");
            }

            private void BtnReadFile_Click(object sender, EventArgs e)
            {
                string inputFile = "input4.txt";
                string outputFile = "output4.txt";

                if (!File.Exists(inputFile))
                {
                    MessageBox.Show("File input4.txt not found!");
                    return;
                }

    #pragma warning disable SYSLIB0011
                using (FileStream fs = new FileStream(inputFile, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    students = (List<Student>)bf.Deserialize(fs);
                }
    #pragma warning restore SYSLIB0011

                foreach (var s in students)
                    s.CalculateAverage();

                // Save output as JSON for easier reading
                string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(outputFile, json);

                MessageBox.Show($"Read {students.Count} students and saved averages to output4.txt");

                currentIndex = 0;
                DisplayStudent(currentIndex);
            }

            private void DisplayStudent(int index)
            {
                if (students.Count == 0) return;

                Student s = students[index];

                // --- Đây chính là đoạn bạn nói ---
                txtName2.Text = s.Name;
                txtID2.Text = s.ID.ToString();
                txtPhone2.Text = s.Phone;
                txtCourse1_2.Text = s.Course1.ToString();
                txtCourse2_2.Text = s.Course2.ToString();
                txtCourse3_2.Text = s.Course3.ToString();
                txtAverage2.Text = s.Average.ToString("F2");

                rtbDisplay.Text = $"Name: {s.Name}\nID: {s.ID}\nPhone: {s.Phone}\n" +
                                  $"Course1: {s.Course1}\nCourse2: {s.Course2}\nCourse3: {s.Course3}\nAVG: {s.Average:F2}";

                lblPage.Text = $"Page {index + 1}/{students.Count}";
            }

            private void BtnNext_Click(object sender, EventArgs e)
            {
                if (students.Count == 0) return;
                if (currentIndex < students.Count - 1)
                {
                    currentIndex++;
                    DisplayStudent(currentIndex);
                }
            }

            private void BtnPrev_Click(object sender, EventArgs e)
            {
                if (students.Count == 0) return;
                if (currentIndex > 0)
                {
                    currentIndex--;
                    DisplayStudent(currentIndex);
                }
            }

            private bool ValidateInput()
            {
                if (txtPhone.Text.Length != 10 || !txtPhone.Text.StartsWith("0"))
                {
                    MessageBox.Show("Phone must start with 0 and have 10 digits!");
                    return false;
                }
                if (txtID.Text.Length != 8)
                {
                    MessageBox.Show("Student ID must have 8 digits!");
                    return false;
                }
                if (!float.TryParse(txtCourse1.Text, out float c1) || c1 < 0 || c1 > 10 ||
                    !float.TryParse(txtCourse2.Text, out float c2) || c2 < 0 || c2 > 10 ||
                    !float.TryParse(txtCourse3.Text, out float c3) || c3 < 0 || c3 > 10)
                {
                    MessageBox.Show("Each score must be between 0 and 10!");
                    return false;
                }
                return true;
            }

            private void ClearInput()
            {
                txtName.Clear();
                txtID.Clear();
                txtPhone.Clear();
                txtCourse1.Clear();
                txtCourse2.Clear();
                txtCourse3.Clear();
                txtAverage.Clear();
            }

            private void btnReadFile_Click_1(object sender, EventArgs e)
            {

            }
        }
    }
