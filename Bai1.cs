using System.IO;
using System.Text;

namespace Lap._2 
{
    public partial class Bai1 : Form
    {
        Lap2 lap2 = null!;

        public Bai1(Lap2 l)
        {
            InitializeComponent();
            lap2 = l;
        }
        public Bai1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.ShowDialog();
            FileStream fs = new FileStream(ofd.FileName, FileMode.OpenOrCreate);
            StreamReader sr = new StreamReader(fs);
            string s = sr.ReadToEnd();
            textBox1.Text = s;
            sr.Close();
            fs.Close();
            MessageBox.Show("Doc file thanh cong");


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.ShowDialog();
            FileStream fs = new FileStream(sfd.FileName, FileMode.OpenOrCreate);
            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine(textBox1.Text);
            sw.Close();
            fs.Close();
            MessageBox.Show("Ghi file thanh cong");


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
