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
    public partial class Bai2 : Form
    {
        Lap2 lap2 = null!;

        public Bai2(Lap2 l)
        {
            InitializeComponent();
            lap2 = l;
        }
        public Bai2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files|*.txt|All Files|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    
                    string filePath = ofd.FileName;

                    
                    string fileContent = File.ReadAllText(filePath);

                    
                    textBox1.Text = fileContent;

                   
                    FileInfo fileInfo = new FileInfo(filePath);
                    textBox2.Text = fileInfo.Name;          
                    textBox3.Text = fileInfo.Length.ToString(); 
                    textBox4.Text = fileInfo.FullName;      

                    

                    
                    textBox5.Text = fileContent.Length.ToString();

                    
                    char[] separators = new char[] { ' ', '\r', '\n', '\t' };
                    string[] words = fileContent.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    textBox6.Text = words.Length.ToString();

                    
                    string[] lines = fileContent.Split(new[] { '\n' }, StringSplitOptions.None);
                    textBox7.Text = lines.Length.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi khi đọc file: " + ex.Message);
                }

            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            lap2?.Show();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
