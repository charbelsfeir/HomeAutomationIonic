using Home.Repositories;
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

namespace Home
{
    public partial class Exitlogin : Form
    {
        Process process = new Process();
        public Exitlogin(LoginClass logged)
        {
            InitializeComponent();
            logClicked(logged);
            passbox.Select();
            process.StartInfo.FileName = ("C:\\windows\\system32\\osk.exe");
            process.Start();
            passbox.KeyUp += new KeyEventHandler(
                (sender, e) => Exit_KeyUp(sender, e, logged));
            //  Process myprocess = Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void Exit_KeyUp(object sender, KeyEventArgs e, LoginClass logged)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!File.Exists("D:\\shared\\C# Desktop Application\\Login.json"))
                {
                    logged.password = "admin";
                }
                if (passbox.Text == logged.password)
                {
                    this.Close();
                    logged.isExited = true;
                    process.Kill();
                    Environment.Exit(1);
                }
                else if (passbox.Text != logged.password)
                {
                    if (passbox.Text == "")
                    {
                        Passerror.Text = "You have to enter the Password";
                        Passerror.Show();
                    }
                    else
                    {
                        Passerror.Text = "You have entered the wrong Password";
                        Passerror.Show();
                    }
                }
            }
        }

        private void OpenMain(object sender, EventArgs e)
        {

        }

        private void Smallwindow_Load(object sender, EventArgs e)
        {

        }
        private void logClicked(LoginClass logged)
        {
            log.Click += new EventHandler(
                (sender, e) => Log_Click(sender, e, logged)
            );
        }
        private void Log_Click(object sender, EventArgs e, LoginClass logged)
        {
            if (!File.Exists("D:\\shared\\C# Desktop Application\\Login.json"))
            {
                logged.password = "admin";
            }
            if (passbox.Text == logged.password)
            {
                this.Close();
                logged.isExited = true;
                process.Kill();
                Environment.Exit(1);
            }
            else if (passbox.Text != logged.password)
            {

                if (passbox.Text == "")
                {
                    Passerror.Text = "You have to enter the Password";
                    Passerror.Show();
                }
                else
                {
                    Passerror.Text = "You have entered the wrong Password";
                    Passerror.Show();
                }
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            process.Kill();
            this.Close();
        }

        private void Log_Click(object sender, EventArgs e)
        {

        }
    }
}
