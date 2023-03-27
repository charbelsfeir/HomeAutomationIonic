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
           // label2.Image = new Bitmap("C:\\Users\\rsele\\Pictures\\sign.png");
            download_update();
        }
        public System.Windows.Forms.Timer Showlabel = new System.Windows.Forms.Timer();

        private int done = 0;
        private bool entered_timer = false;
        private void FileDownloader_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            switch (next_download)
            {
                case 0:
                    //Process.Start("C:\\Users\\automation\\Documents\\shared\\C# Desktop Application\\Home.exe");
                    if (entered_timer == false)
                    {
                        entered_timer = true;
                        Showlabel.Interval = 3000; // 3 seconds.
                        Showlabel.Tick += Showlabel_Ticks_one;
                        Showlabel.Start();
                    }
                    //Thread.Sleep(1000);
                    break;
                case 1:
                    //Process.Start("C:\\Users\\automation\\Documents\\shared\\C# Desktop Application\\Home.pdb");

                    if (entered_timer == false)
                    {
                        entered_timer = true;
                        Showlabel.Interval = 3000; // 3 seconds.
                        Showlabel.Tick += Showlabel_Ticks_two;
                        Showlabel.Start();
                    }
                    //Thread.Sleep(1000);
                    break;
                case 2:

                    // FileInfo fitthree = new FileInfo(@"Home.exe.config");
                    //fitthree.CopyTo("D:\\shared\\C# Desktop Application\\Home.exe.config", true);
                    Debug.WriteLine("here 1");
                    if (done == 0)
                    {
                        done = 1;
                        Showlabel.Interval = 1000; // 3 seconds.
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
             FileInfo fit = new FileInfo(@"Home.exe.config");
            //fit.CopyTo("D:\\shared\\C# Desktop Application\\Home.exe.config", true);
            fit.CopyTo("C:\\automat\\C# Desktop Application\\Home.exe.config", true);
           // fit.CopyTo("C:\\Users\\rsele\\Documents\\New folder 4\\Home.exe.config", true);
            //Process.Start("D:\\shared\\C# Desktop Application\\Home.exe");
            //Thread.Sleep(1000);
            Debug.WriteLine("here");
            fileDownloader.Dispose();

            this.Close();

        }
        private void Showlabel_Ticks_one(object sender, EventArgs e)
        {
            Showlabel.Stop();
            entered_timer = false;
            FileInfo fi = new FileInfo(@"Home.exe");
            //fi.CopyTo("D:\\shared\\C# Desktop Application\\Home.exe", true);
            fi.CopyTo("C:\\automat\\C# Desktop Application\\Home.exe", true);
            // fi.CopyTo("C:\\Users\\rsele\\Documents\\New folder 4\\Home.exe", true);
            this.fileDownloader.Dispose();

            next_download++;
            download_update();


        }
        private void Showlabel_Ticks_two(object sender, EventArgs e)
        {
            Showlabel.Stop();
            FileInfo fitwo = new FileInfo(@"Home.pdb");
            fitwo.CopyTo("C:\\automat\\C# Desktop Application\\Home.pdb", true);
           //fitwo.CopyTo("C:\\Users\\rsele\\Documents\\New folder 4\\Home.pdb", true);
            this.fileDownloader.Dispose();
            Process.Start("C:\\automat\\C# Desktop Application\\Home.exe");
            this.Close();
            // next_download++;
            // download_update();
        }

        private void download_update()
        {
            if (next_download == 0)
            {
                label2.Text = "1/2";
                this.fileDownloader.DownloadFileAsync("https://drive.google.com/u/0/uc?id=1oYX7bB0IBsNQkd_cBHfS3amqN7JtQn1K&export=download", @"Home.exe");

            }
            if (next_download == 1)
            {
                label2.Text = "2/2";
                this.fileDownloader.DownloadFileAsync("https://drive.google.com/u/0/uc?id=1tes4YyGt7YmjEX0lggqsYNeGZ3fsPeM9&export=download", @"Home.pdb");
            }
            if (next_download == 2)
            {
               // label2.Text = "3/3";
                Debug.WriteLine("here 2");
                //this.fileDownloader.DownloadFileAsync("https://drive.google.com/u/0/uc?id=1c3FA3qrAw_uZ9fEfBo3h9Y8Kg0ntF9ta&export=download", @"Home.exe.config");
            }
            this.fileDownloader.DownloadProgressChanged += FileDownloader_DownloadProgressChanged;
            this.fileDownloader.DownloadFileCompleted += FileDownloader_DownloadFileCompleted;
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

        private void Label2_Click(object sender, EventArgs e)
        {
            
        }
    }
}
