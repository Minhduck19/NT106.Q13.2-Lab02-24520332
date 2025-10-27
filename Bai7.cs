using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lap._2
{
    public partial class Bai7 : Form
    {
        private static readonly string[] ImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".webp" };

        public Bai7()
        {
            InitializeComponent();
        }

        private void Bai7_Load(object sender, EventArgs e)  
        {
            
            foreach (var drive in DriveInfo.GetDrives())
            {
                var node = new TreeNode(drive.Name) { Tag = drive.RootDirectory.FullName };
                node.Nodes.Add("..."); // expandable marker
                treeViewFolders.Nodes.Add(node);
            }

            treeViewFolders.BeforeExpand += TreeViewFolders_BeforeExpand;
            treeViewFolders.NodeMouseDoubleClick += treeViewFolders_NodeMouseDoubleClick;
        }

        private void TreeViewFolders_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            try
            {
                e.Node.Nodes.Clear();
                var path = e.Node.Tag?.ToString();
                if (string.IsNullOrEmpty(path)) return;

                foreach (var dir in Directory.EnumerateDirectories(path))
                {
                    var child = new TreeNode(Path.GetFileName(dir)) { Tag = dir };
                    child.Nodes.Add("...");
                    e.Node.Nodes.Add(child);
                }

                foreach (var file in Directory.EnumerateFiles(path))
                {
                    var child = new TreeNode(Path.GetFileName(file)) { Tag = file };
                    e.Node.Nodes.Add(child);
                }
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void TreeViewFolders_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var path = e.Node.Tag?.ToString() ?? string.Empty;
            if (File.Exists(path))
            {
                if (IsImageFile(path))
                {
                    textBoxContent.Clear();
                    ShowImage(path);
                }
                else
                {
                    ClearImage();
                    try
                    {
                        textBoxContent.Text = File.ReadAllText(path);
                    }
                    catch
                    {
                        textBoxContent.Text = "Không thể đọc file này.";
                    }
                }
            }
            else
            {
                textBoxContent.Clear();
                ClearImage();
            }
        }

        private void treeViewFolders_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var path = e.Node.Tag?.ToString() ?? string.Empty;
            if (Directory.Exists(path)) e.Node.Expand();
        }

        private static bool IsImageFile(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return Array.IndexOf(ImageExtensions, ext) >= 0;
        }

        private void ShowImage(string path)
        {
            try
            {
                ClearImage();

               
                var bytes = File.ReadAllBytes(path);
                using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms, useEmbeddedColorManagement: true, validateImageData: true);
                pictureBoxPreview.Image = new Bitmap(img); 
            }
            catch
            {
                pictureBoxPreview.Image = null;
            }
        }

        private void ClearImage()
        {
            var old = pictureBoxPreview.Image;
            if (old != null)
            {
                pictureBoxPreview.Image = null;
                try { old.Dispose(); } catch { }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ClearImage();
            base.OnFormClosing(e);
        }
    }
}