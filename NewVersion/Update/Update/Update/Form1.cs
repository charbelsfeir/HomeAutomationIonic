using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace Update
{
    public partial class Form1 : Form
    {
        private int next_download = 0;
        private FileDownloader fileDownloader = new FileDownloader();
        public Form1()
        {
            InitializeComponent();
            download_update();
        }
        public System.Windows.Forms.Timer Showlabel = new System.Windows.Forms.Timer();

        private int done = 0;
        private void FileDownloader_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            switch (next_download)
            {
                case 0:
                    //Process.Start("C:\\Users\\automation\\Documents\\shared\\C# Desktop Application\\Home.exe");
                    FileInfo fi = new FileInfo(@"Home.exe");
                    fi.CopyTo("D:\\shared\\C# Desktop Application\\Home.exe", true);
                    // fi.CopyTo("C:\\Users\\rsele\\Documents\\New folder (3)\\Home.exe", true);
                    next_download++;
                    download_update();
                    //Thread.Sleep(1000);
                    break;
                case 1:
                    //Process.Start("C:\\Users\\automation\\Documents\\shared\\C# Desktop Application\\Home.pdb");
                    FileInfo fitwo = new FileInfo(@"Home.pdb");
                    fitwo.CopyTo("D:\\shared\\C# Desktop Application\\Home.pdb", true);
                    // fitwo.CopyTo("C:\\Users\\rsele\\Documents\\New folder (3)\\Home.pdb", true);
                    next_download++;
                    download_update();
                    //Thread.Sleep(1000);
                    break;
                case 2:
                    
                        FileInfo fitthree = new FileInfo(@"Home.exe.config");
                        fitthree.CopyTo("D:\\shared\\C# Desktop Application\\Home.exe.config", true);
                    if (done == 0)
                    {
                        done = 1;
                        Showlabel.Interval = 1500; // 3 seconds.
                        Showlabel.Tick += Showlabel_Ticks;
                        Showlabel.Start();
                        //fitthree.CopyTo("C:\\Users\\rsele\\Documents\\New folder (3)\\Home.exe.config", true);
                        
                    }
                    break;
                default: break;
            }

        }

        private void Showlabel_Ticks(object sender, EventArgs e)
        {
            Showlabel.Stop();
            Process.Start("D:\\shared\\C# Desktop Application\\Home.exe");
            //Thread.Sleep(1000);
            
            this.Close();

        }

        private void download_update()
        {
            if (next_download == 0)
            {
                label2.Text = "1/3";
                fileDownloader.DownloadFileAsync("https://drive.google.com/file/d/1tS2QeYrV7Pyzpu6_UgWgQnl0BEAbS8aC/view?usp=share_link", @"Home.exe");

            }
            if (next_download == 1)
            {
                label2.Text = "2/3";
                fileDownloader.DownloadFileAsync("https://drive.google.com/file/d/1aqEsImcDPTj-CYHjXRaLgRWiOGMwSIO-/view?usp=share_link", @"Home.pdb");
            }
            if (next_download == 2)
            {
                label2.Text = "3/3";
                fileDownloader.DownloadFileAsync("https://drive.google.com/file/d/1s4dNsixiDiNP-AaDhgsjn4CE-h5J2gqA/view?usp=share_link", @"Home.exe.config");
            }
            fileDownloader.DownloadProgressChanged += FileDownloader_DownloadProgressChanged;

            fileDownloader.DownloadFileCompleted += FileDownloader_DownloadFileCompleted;
        }

        private void FileDownloader_DownloadProgressChanged(object sender, FileDownloader.DownloadProgress progress)
        {
            progressBar1.Visible = true;
            label1.Visible = true;
            progressBar1.Value = (progress.ProgressPercentage);
            label1.Text = progress.ProgressPercentage.ToString() + "%";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            //download_update();
        }
    }
}
