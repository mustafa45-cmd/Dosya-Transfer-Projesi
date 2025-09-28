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
    public partial class Form4 : Form
    {
        private string filePath;
        public Form4(string path)
        {
            InitializeComponent();
            filePath = path;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.Text = "Medya Önizleme - " + Path.GetFileName(filePath);
            axWindowsMediaPlayer2.URL = filePath;
            axWindowsMediaPlayer2.Ctlcontrols.play();
        }
    }
}
