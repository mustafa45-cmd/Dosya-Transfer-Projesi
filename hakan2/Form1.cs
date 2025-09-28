using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hakan2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = ofd.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Lütfen önce bir dosya seçin!");
                return;
            }

            try
            {
                TcpClient client = new TcpClient("127.0.0.1", 12345);
                NetworkStream stream = client.GetStream();

                // Dosya adını gönder
                string fileName = Path.GetFileName(textBox1.Text);
                byte[] fileNameBytes = System.Text.Encoding.UTF8.GetBytes(fileName);
                stream.Write(BitConverter.GetBytes(fileNameBytes.Length), 0, 4);
                stream.Write(fileNameBytes, 0, fileNameBytes.Length);

                // Dosyayı gönder

                byte[] fileBytes = File.ReadAllBytes(textBox1.Text);
                stream.Write(BitConverter.GetBytes(fileBytes.Length), 0, 4);
                stream.Write(fileBytes, 0, fileBytes.Length);

                MessageBox.Show("Dosya gönderildi: " + fileName);
                client.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 serverForm = new Form2();
            serverForm.Show();
        }
    }
}
