using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lap._2
{
    public partial class Bai4 : Form
    {
        private List<string[]> danhSach = new List<string[]>(); // danh sách các cá nhân
        private int currentIndex = 0;

        private void HienThiCaNhan(int index)
        {
            string[] caNhan = danhSach[index];
            textBox14.Text = caNhan[0]; // Tên
            textBox13.Text = caNhan[1]; // Mã số
            textBox12.Text = caNhan[2]; // Phone
            textBox11.Text = caNhan[3]; // Điểm 1
            textBox10.Text = caNhan[4]; // Điểm 2
            textBox9.Text = caNhan[5];  // Điểm 3

            int diem1 = int.Parse(caNhan[3]);
            int diem2 = int.Parse(caNhan[4]);
            int diem3 = int.Parse(caNhan[5]);
            textBox8.Text = ((diem1 + diem2 + diem3) / 3).ToString();
        }

        public Bai4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            File.WriteAllText("input.txt", textBox7.Text);
            MessageBox.Show("Đã ghi xong file!");
            textBox7.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.TextLength != 8)
            {
                MessageBox.Show("Mã số phải là 8 kí tự");
                return;
            }
            if (textBox3.TextLength != 10)
            {
                MessageBox.Show("Số điện thoại phải là 10 kí tự");
                return;
            }
            if (textBox3.Text[0] != '0')
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng số 0");
                return;
            }

            string num1 = textBox4.Text;
            string num2 = textBox5.Text;
            string num3 = textBox6.Text;
            if (int.Parse(num1) < 0 || int.Parse(num1) > 10 || int.Parse(num2) < 0 || int.Parse(num2) > 10 || int.Parse(num3) < 0 || int.Parse(num3) > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10");
                return;
            }

            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin vào tất cả các ô.");
            }
            else
                try
                {
                    textBox7.Text += textBox1.Text + "\r\n";
                    textBox7.Text += textBox2.Text + "\r\n";
                    textBox7.Text += textBox3.Text + "\r\n";
                    textBox7.Text += textBox4.Text + "\r\n";
                    textBox7.Text += textBox5.Text + "\r\n";
                    textBox7.Text += textBox6.Text + "\r\n";

                    // ✅ Tính trung bình trước khi clear
                    double tb = (int.Parse(num1) + int.Parse(num2) + int.Parse(num3)) / 3.0;
                    textBox7.Text += tb.ToString("0.00") + "\r\n";
                    textBox7.Text += "\r\n"; // Dòng trống ngăn cách các cá nhân

                    // Sau khi ghi xong mới clear
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
                }
        }

        
            private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string contentt = File.ReadAllText(ofd.FileName);
                textBox7.Text = contentt;
            }

            string content = textBox7.Text.Trim();

            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("TextBox trống! Hãy nhập dữ liệu trước");
                return;
            }

            // Tách từng cá nhân (ngăn bởi 1 dòng trống)
            string[] persons = content.Split(
                new string[] { "\r\n\r\n", "\n\n" },
                StringSplitOptions.RemoveEmptyEntries
            );

            danhSach.Clear();
            int soLoi = 0; // đếm lỗi format

            foreach (string p in persons)
            {
                string[] lines = p.Split(
                    new string[] { "\r\n", "\n" },
                    StringSplitOptions.RemoveEmptyEntries
                );

                if (lines.Length == 7)
                {
                    danhSach.Add(lines);
                }
                else
                {
                    soLoi++;
                }
            }

            if (soLoi > 0)
            {
                MessageBox.Show($"Có {soLoi} cá nhân bị lỗi format, vui lòng kiểm tra lại file.",
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (danhSach.Count > 0)
            {
                currentIndex = 0;
                HienThiCaNhan(currentIndex);
                label8.Text = (currentIndex + 1).ToString() + "/" + danhSach.Count.ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy cá nhân hợp lệ!");
                label8.Text = "0/0";
            }
        }

        

        private void button5_Click(object sender, EventArgs e)
        {
            if (danhSach.Count == 0) return;

            currentIndex++;
            if (currentIndex >= danhSach.Count)
                currentIndex = 0;

            HienThiCaNhan(currentIndex);
            label8.Text = (currentIndex + 1).ToString() + "/" + danhSach.Count.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (danhSach.Count == 0) return;

            currentIndex--;
            if (currentIndex < 0)
                currentIndex = danhSach.Count - 1;

            HienThiCaNhan(currentIndex);
            label8.Text = (currentIndex + 1).ToString() + "/" + danhSach.Count.ToString();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
        private void Bai4_Load(object sender, EventArgs e) { }

        private void label8_Click(object sender, EventArgs e) {
        
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
