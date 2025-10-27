namespace Lap._2
{
    partial class Bai7
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            treeViewFolders = new TreeView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            textBoxContent = new TextBox();
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            pictureBoxPreview = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            SuspendLayout();

            treeViewFolders.Dock = DockStyle.Fill;
            treeViewFolders.Location = new System.Drawing.Point(0, 0);
            treeViewFolders.Margin = new Padding(3, 4, 3, 4);
            treeViewFolders.Name = "treeViewFolders";
            treeViewFolders.Size = new System.Drawing.Size(420, 720);
            treeViewFolders.TabIndex = 0;
            treeViewFolders.AfterSelect += TreeViewFolders_AfterSelect;
            treeViewFolders.BackColor = System.Drawing.Color.FromArgb(245, 250, 255);
            treeViewFolders.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
            treeViewFolders.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            columnHeader1.Text = "Tên";
            columnHeader1.Width = 200;

            columnHeader2.Text = "Kích thước";
            columnHeader2.Width = 100;

            columnHeader3.Text = "Loại";
            columnHeader3.Width = 100;

            textBoxContent.Dock = DockStyle.Fill;
            textBoxContent.Location = new System.Drawing.Point(0, 0);
            textBoxContent.Margin = new Padding(6);
            textBoxContent.Multiline = true;
            textBoxContent.Name = "textBoxContent";
            textBoxContent.ReadOnly = true;
            textBoxContent.ScrollBars = ScrollBars.Both;
            textBoxContent.Size = new System.Drawing.Size(760, 280);
            textBoxContent.TabIndex = 2;
            textBoxContent.BackColor = System.Drawing.Color.WhiteSmoke;
            textBoxContent.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
            textBoxContent.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new System.Drawing.Point(0, 0);
            splitContainer1.Margin = new Padding(3, 4, 3, 4);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Size = new System.Drawing.Size(1200, 720);
            splitContainer1.SplitterDistance = 420;
            splitContainer1.TabIndex = 3;

            splitContainer1.Panel1.Controls.Add(treeViewFolders);

            splitContainer1.Panel2.Controls.Add(splitContainer2);

            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new System.Drawing.Point(0, 0);
            splitContainer2.Margin = new Padding(3, 4, 3, 4);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            splitContainer2.Size = new System.Drawing.Size(776, 720);
            splitContainer2.SplitterDistance = 420;
            splitContainer2.SplitterWidth = 5;
            splitContainer2.TabIndex = 0;

            splitContainer2.Panel1.BackColor = System.Drawing.Color.FromArgb(34, 34, 34);
            splitContainer2.Panel1.Controls.Add(pictureBoxPreview);

            splitContainer2.Panel2.Controls.Add(textBoxContent);

            pictureBoxPreview.Dock = DockStyle.Fill;
            pictureBoxPreview.Location = new System.Drawing.Point(0, 0);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new System.Drawing.Size(776, 420);
            pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPreview.TabIndex = 0;
            pictureBoxPreview.TabStop = false;
            pictureBoxPreview.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 720);
            Controls.Add(splitContainer1);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new System.Drawing.Size(900, 600);
            Name = "Bai7";
            Text = "Bài 7 - File Browser";
            Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            BackColor = System.Drawing.Color.FromArgb(250, 251, 253);
            Load += Bai7_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TreeView treeViewFolders;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.TextBox textBoxContent;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
    }
}