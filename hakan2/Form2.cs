using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hakan2
{
    public partial class Form2 : Form
    {
      
        public Form2()
        {
            InitializeComponent(); // Tasarımda eklediklerini yükler
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Task.Run(() => StartServer());
            listBox2.Items.Add("Server başlatıldı, 12345 portunda dinliyor...");
        }
         private void StartServer()
        {
            try
            {
                TcpListener server = new TcpListener(IPAddress.Any, 12345);
                server.Start();

                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    NetworkStream stream = client.GetStream();

                    // Dosya adını al
                    byte[] lengthBuffer = new byte[4];
                    stream.Read(lengthBuffer, 0, 4);
                    int fileNameLen = BitConverter.ToInt32(lengthBuffer, 0);

                    byte[] fileNameBuffer = new byte[fileNameLen];
                    stream.Read(fileNameBuffer, 0, fileNameLen);
                    string fileName = System.Text.Encoding.UTF8.GetString(fileNameBuffer);

                    // Dosyayı al
                    stream.Read(lengthBuffer, 0, 4);
                    int fileLen = BitConverter.ToInt32(lengthBuffer, 0);

                    byte[] fileBuffer = new byte[fileLen];
                    int totalRead = 0;
                    while (totalRead < fileLen)
                    {
                        int read = stream.Read(fileBuffer, totalRead, fileLen - totalRead);
                        if (read == 0) break;
                        totalRead += read;
                    }

                    string savePath = @"C:\ServerFiles\" + fileName;
                    Directory.CreateDirectory(@"C:\ServerFiles");
                    File.WriteAllBytes(savePath, fileBuffer);

                    Invoke((MethodInvoker)(() =>
                    {
                        listBox2.Items.Add(fileName);
                    }));

                    client.Close();
                }
            }
            catch (Exception ex)
            {
                Invoke((MethodInvoker)(() =>
                {
                    listBox2.Items.Add("Hata: " + ex.Message);
                }));
            }
        }


        private void btnÖnizle_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem == null) return;

            string fileName = listBox2.SelectedItem.ToString();
            string fullPath = Path.Combine(@"C:\ServerFiles", fileName);

            if (!File.Exists(fullPath)) return;

            // Uzantıya göre önizleme formunu aç
            string ext = Path.GetExtension(fullPath).ToLower();

            if (ext == ".jpg" || ext == ".png" || ext == ".jpeg" || ext == ".bmp")
            {
                Form3 imagePreview = new Form3(fullPath);
                imagePreview.Show();
            }
            else if (ext == ".mp3" || ext == ".wav" || ext == ".mp4" || ext == ".avi")
            {
                Form4 mediaPreview = new Form4(fullPath);
                mediaPreview.Show();
            }
            else
            {
                MessageBox.Show("Bu dosya türü için önizleme desteklenmiyor.");
            }
        }
    }
}
