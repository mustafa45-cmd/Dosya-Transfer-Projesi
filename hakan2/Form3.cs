using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hakan2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private string filePath;

        public Form3(string path)
        {
            InitializeComponent();
            filePath = path;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.Text = "Resim Önizleme - " + Path.GetFileName(filePath);
            pictureBox1.Image = Image.FromFile(filePath);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}
