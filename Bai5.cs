using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Lap._2
{
    public partial class Bai5 : Form
    {
        public class ThongKePhim
        {
            public string TenPhim { get; set; } = "";
            public int SoLuongVeBan { get; set; } = 0;
            public double DoanhThu { get; set; } = 0;
        }
        
        Dictionary<string, (int giaVe, List<string> phongChieu)> dsPhim =
            new Dictionary<string, (int, List<string>)>();

        Dictionary<string, ThongKePhim> dsThongKe = new Dictionary<string, ThongKePhim>();

        Dictionary<string, double> giaGhe = new Dictionary<string, double>()
        {
            { "A1", 0.25 }, { "A2", 1 }, { "A3", 1 }, { "A4", 1 }, { "A5", 0.25 },
            { "B1", 1 }, { "B2", 2 }, { "B3", 2 }, { "B4", 2 }, { "B5", 1 },
            { "C1", 0.25 }, { "C2", 1 }, { "C3", 1 }, { "C4", 1 }, { "C5", 0.25 }
        };

        public Bai5()
        {
            InitializeComponent();
            foreach (string tenGhe in giaGhe.Keys)
            {
                checkedListBox1.Items.Add(tenGhe);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "All Files|*.*";
                ofd.Title = "Chọn file dữ liệu phim";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;

                    dsPhim.Clear();
                    comboBox1.Items.Clear();
                    comboBox1.Text = "";
                    comboBox2.Items.Clear();
                    comboBox2.Text = "";
                    foreach (int i in checkedListBox1.CheckedIndices)
                    {
                        checkedListBox1.SetItemChecked(i, false);
                    }

                    LoadPhimData(filePath);
                    PopulatePhimComboBox();
                }
            }
        }

        private void LoadPhimData(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"Không tìm thấy file: {filePath}", "Lỗi Tải Dữ Liệu");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);

                for (int i = 0; i < lines.Length; i += 4)
                {
                    if (i + 2 < lines.Length)
                    {
                        string tenPhim = lines[i].Trim();
                        if (int.TryParse(lines[i + 1].Trim(), out int giaVe))
                        {
                            List<string> phongChieu = lines[i + 2].Split(',')
                                                              .Select(p => p.Trim())
                                                              .ToList();
                            if (!string.IsNullOrEmpty(tenPhim) && !dsPhim.ContainsKey(tenPhim))
                            {
                                dsPhim.Add(tenPhim, (giaVe, phongChieu));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đọc file dữ liệu. Đảm bảo file đúng định dạng.\r\nLỗi: {ex.Message}", "Lỗi");
            }
        }

        private void PopulatePhimComboBox()
        {
            comboBox1.Items.Clear();
            foreach (string tenPhim in dsPhim.Keys)
            {
                comboBox1.Items.Add(tenPhim);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox2.Text = "";
            foreach (int i in checkedListBox1.CheckedIndices)
            {
                checkedListBox1.SetItemChecked(i, false);
            }

            if (comboBox1.SelectedItem != null)
            {
                string? phim = comboBox1.SelectedItem.ToString();

                if (phim != null && dsPhim.ContainsKey(phim))
                {
                    List<string> phongChieuList = dsPhim[phim].phongChieu;
                    comboBox2.Items.AddRange(phongChieuList.ToArray());
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ten = textBox1.Text ?? "";
            string phim = comboBox1.Text ?? "";
            string phong = comboBox2.Text ?? "";

            if (string.IsNullOrEmpty(phim) || !dsPhim.ContainsKey(phim))
            {
                MessageBox.Show("Vui lòng chọn phim hợp lệ!"); return;
            }
            if (comboBox2.Text == "")
            {
                MessageBox.Show("Vui lòng chọn phòng chiếu!"); return;
            }
            if (string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập họ tên!"); return;
            }
            var gheChon = checkedListBox1.CheckedItems.Cast<string>().ToList();
            if (gheChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!"); return;
            }
            if (gheChon.Count > 2)
            {
                MessageBox.Show("Bạn chỉ được chọn tối đa 2 ghế!"); return;
            }

            double gia = dsPhim[phim].giaVe;
            double tongTien = 0;
            foreach (var ghe in gheChon)
            {
                if (giaGhe.ContainsKey(ghe))
                {
                    tongTien += gia * giaGhe[ghe];
                }
            }

            if (!dsThongKe.ContainsKey(phim))
            {
                dsThongKe[phim] = new ThongKePhim { TenPhim = phim };
            }

            dsThongKe[phim].SoLuongVeBan += gheChon.Count;
            dsThongKe[phim].DoanhThu += tongTien;

            MessageBox.Show($"Đã ghi nhận {gheChon.Count} vé cho phim '{phim}'.", "Thành Công");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        
        private async void button3_Click(object sender, EventArgs e)
        {
            if (dsThongKe.Count == 0)
            {
                MessageBox.Show("Chưa có vé nào được bán, không có gì để xuất.", "Thông Báo");
                return;
            }

            try
            {
                List<ThongKePhim> thongKeList = dsThongKe.Values
                                                .OrderByDescending(tk => tk.DoanhThu)
                                                .ToList();

                progressBarExport.Minimum = 0;
                progressBarExport.Maximum = Math.Max(1, thongKeList.Count);
                progressBarExport.Value = 0;
                textBoxOutput.Clear();
                textBoxOutput.AppendText("--- BÁO CÁO DOANH THU PHÒNG VÉ ---\r\n");

                StringBuilder fullSb = new StringBuilder();

                var progress = new Progress<(int, string)>(p =>
                {
                    (int count, string fragment) = p;
                    if (count >= progressBarExport.Minimum && count <= progressBarExport.Maximum)
                        progressBarExport.Value = count;
                    textBoxOutput.AppendText(fragment);
                });

                await Task.Run(() =>
                {
                    int processed = 0;
                    foreach (var tk in thongKeList)
                    {
                        processed++;
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine($"Hạng: {processed}");
                        sb.AppendLine($"Tên phim: {tk.TenPhim}");
                        sb.AppendLine($"Số lượng vé bán: {tk.SoLuongVeBan}");
                        int totalSeats = 0;
                        if (dsPhim.TryGetValue(tk.TenPhim, out var info))
                        {
                            totalSeats = info.phongChieu.Count * 15;
                        }
                        sb.AppendLine($"Số lượng vé còn lại: {totalSeats - tk.SoLuongVeBan}");
                        sb.AppendLine($"Tỉ lệ vé đã bán: {(double)tk.SoLuongVeBan / Math.Max(1, totalSeats):P2}");
                        sb.AppendLine($"Doanh thu: {tk.DoanhThu:n0} đ");
                        sb.AppendLine("----------------------------------------");

                        string fragment = sb.ToString();
                        fullSb.Append(fragment);
                        ((IProgress<(int, string)>)progress).Report((processed, fragment));

                        Task.Delay(50).Wait();
                    }
                });

                string finalContent = $"--- BÁO CÁO DOANH THU PHÒNG VÉ ---\r\n{fullSb}";
                File.WriteAllText("baocao_doanhthu.txt", finalContent);

                progressBarExport.Value = progressBarExport.Maximum;
                textBoxOutput.AppendText($"\r\nExport finished. File saved to baocao_doanhthu.txt\r\n");
                MessageBox.Show($"Đã xuất báo cáo của {dsThongKe.Count} phim thành công!\r\nLưu tại file: baocao_doanhthu.txt", "Hoàn Tất");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu file: {ex.Message}", "Lỗi");
            }
        }
    }
}