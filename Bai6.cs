using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;   // dùng SQLite thôi, không cần SqlClient
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lap._2
{
    public partial class Bai6 : Form
    {
        private string connStr = "Data Source=ChonMon.db;Version=3;"; // đổi path nếu DB ở chỗ khác
        private Random rnd = new Random();

        public Bai6()
        {
            InitializeComponent();
        }

        // ----------------- LOAD DỮ LIỆU -----------------
        private void LoadMonAn()
        {
            listView1.Items.Clear();
            listView1.Columns.Clear();
            listView1.Columns.Add("Tên món", 200);
            listView1.Columns.Add("Người đóng góp", 150);
            listView1.Columns.Add("HìnhAnh", 0); // ẩn cột đường dẫn ảnh

            using (var conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string sql = @"SELECT MonAn.IDMA, TenMonAn, HinhAnh, HoVaTen
                               FROM MonAn LEFT JOIN NguoiDung 
                               ON MonAn.IDNCC = NguoiDung.IDNCC";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var ten = rdr["TenMonAn"]?.ToString();
                        var nguoi = rdr["HoVaTen"]?.ToString();
                        var hinh = rdr["HinhAnh"]?.ToString();

                        var item = new ListViewItem(ten);
                        item.SubItems.Add(nguoi);
                        item.SubItems.Add(hinh ?? "");
                        listView1.Items.Add(item);
                    }
                }
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {

            LoadMonAn();
            MessageBox.Show("Đã tải danh sách món ăn!");
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count == 0)
            {
                MessageBox.Show("Chưa có món ăn nào. Hãy nhấn 'Load' trước!");
                return;
            }

            int idx = rnd.Next(listView1.Items.Count);
            var item = listView1.Items[idx];

            string ten = item.Text;
            string nguoi = item.SubItems[1].Text;
            string pathImg = item.SubItems[2].Text;

            textBox4.Text = ten;
            textBox2.Text = nguoi;

            // Hiển thị ảnh
            if (!string.IsNullOrEmpty(pathImg))
            {
                try
                {
                    pictureBox1.ImageLocation = pathImg;
                }
                catch
                {
                    pictureBox1.Image = null;
                    MessageBox.Show("Không load được ảnh: " + pathImg);
                }
            }
            else
            {
                pictureBox1.Image = null;
            }

            
            foreach (ListViewItem it in listView1.Items)
                it.BackColor = SystemColors.Window;

            item.BackColor = Color.LightGreen;
        }

        
        private void Bai6_Load(object sender, EventArgs e)
        {
          
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Bai6_Load_1(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
