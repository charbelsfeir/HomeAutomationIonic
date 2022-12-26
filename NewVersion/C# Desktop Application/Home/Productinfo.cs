using System;
//using System.Collections.Generic;
using System.ComponentModel;
//using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Windows;
namespace Home
{
    public partial class Productinfo : Form
    {
        public Productinfo(string newversion)
        {
            InitializeComponent();
            label4.BackColor = Color.FromArgb(5, 0, 0, 0);
            versionLabel.Text = "Version "+newversion;

        }
        private string rootpath;
        static string appzip;
        private void updateAPP()
        {
            WebClient webClient = new WebClient();
            webClient.DownloadFileCompleted += new AsyncCompletedEventHandler(Completed);
            webClient.DownloadProgressChanged += new DownloadProgressChangedEventHandler(ProgressChanged);
            rootpath = Directory.GetCurrentDirectory();
            appzip = Path.Combine(rootpath, "New folder (3).zip");
            webClient.DownloadFileAsync(new Uri("https://drive.google.com/u/0/uc?id=1OtEkIbEoEgmH2bgEiww7agKvov15WA7O&export=download"), appzip);
        }

        private void ProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Completed(object sender, AsyncCompletedEventArgs e)
        {
            ZipFile.ExtractToDirectory(appzip, rootpath);
            File.Delete(appzip);

        }


        private void Productinfo_Load(object sender, EventArgs e)
        {

        }
    }
}
