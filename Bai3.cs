using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lap._2
{
    public partial class Bai3 : Form
    {

        string currentInputPath = "";
        public Bai3()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn file input3.txt";
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(ofd.FileName);
                if (fileName.ToLower() != "input3.txt")
                {
                    MessageBox.Show("⚠️ Bạn phải chọn file có tên là input3.txt!");
                    return;
                }

                currentInputPath = ofd.FileName;
                textBox1.Clear();

                string[] lines = File.ReadAllLines(currentInputPath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // ----- Bắt đầu tính toán luôn tại đây -----
                    Stack<double> values = new Stack<double>();
                    Stack<char> ops = new Stack<char>();
                    int i = 0;
                    string s = line;

                    while (i < s.Length)
                    {
                        if (s[i] == ' ')
                        {
                            i++;
                            continue;
                        }

                        // Số âm
                        if (s[i] == '-' && (i == 0 || "+-*/(".Contains(s[i - 1])))
                        {
                            i++;
                            string num = "-";
                            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.'))
                            {
                                num += s[i];
                                i++;
                            }
                            values.Push(double.Parse(num));
                            continue;
                        }

                        // Số dương
                        if (char.IsDigit(s[i]))
                        {
                            string num = "";
                            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.'))
                            {
                                num += s[i];
                                i++;
                            }
                            values.Push(double.Parse(num));
                            continue;
                        }

                        // Dấu ngoặc
                        if (s[i] == '(')
                            ops.Push('(');
                        else if (s[i] == ')')
                        {
                            while (ops.Count > 0 && ops.Peek() != '(')
                            {
                                char op = ops.Pop();
                                double b = values.Pop();
                                double a = values.Pop();
                                if (op == '+') values.Push(a + b);
                                else if (op == '-') values.Push(a - b);
                                else if (op == '*') values.Push(a * b);
                                else if (op == '/') values.Push(b == 0 ? double.NaN : a / b);
                            }
                            if (ops.Count > 0) ops.Pop();
                        }
                        else if ("+-*/".Contains(s[i]))
                        {
                            while (ops.Count > 0 &&
                                  (ops.Peek() == '*' || ops.Peek() == '/' ||
                                   ((s[i] == '+' || s[i] == '-') && (ops.Peek() == '+' || ops.Peek() == '-'))))
                            {
                                char op = ops.Pop();
                                double b = values.Pop();
                                double a = values.Pop();
                                if (op == '+') values.Push(a + b);
                                else if (op == '-') values.Push(a - b);
                                else if (op == '*') values.Push(a * b);
                                else if (op == '/') values.Push(b == 0 ? double.NaN : a / b);
                            }
                            ops.Push(s[i]);
                        }
                        i++;
                    }

                    while (ops.Count > 0)
                        {
                        char op = ops.Pop();
                        double b = values.Pop();
                        double a = values.Pop();
                        if (op == '+') values.Push(a + b);
                        else if (op == '-') values.Push(a - b);
                        else if (op == '*') values.Push(a * b);
                        else if (op == '/') values.Push(b == 0 ? double.NaN : a / b);
                    }


                    double result = values.Pop();
                    textBox1.AppendText($"{line} = {result}\r\n");
                }

                MessageBox.Show("✅ Đọc và tính xong!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("⚠️ Chưa có dữ liệu để ghi. Hãy nhấn 'Đọc & Tính' trước!");
                return;
            }

            string outputPath;
            if (!string.IsNullOrEmpty(currentInputPath))
                outputPath = Path.Combine(Path.GetDirectoryName(currentInputPath) ?? "", "output3.txt");
            else
                outputPath = "output3.txt";

            File.WriteAllText(outputPath, textBox1.Text);
            MessageBox.Show($"💾 Đã ghi kết quả ra file:\n{outputPath}");
        }
    }
}
