using Home.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class Exitlogin : Form
    {
        private string passwordDecrypt;
        Process process = new Process();
        public Exitlogin(LoginClass logged)
        {
            InitializeComponent();
            logClicked(logged);
            if (File.Exists("D:\\shared\\C# Desktop Application\\Login.json"))
            {
                Decrypt(logged.password);
            }
            passbox.Select();
            process.StartInfo.FileName = ("C:\\windows\\system32\\osk.exe");
            process.Start();
            //passbox.BackColor = Color.FromArgb(247, 101, 10, 1);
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
                if (passbox.Text == passwordDecrypt)
                {
                    this.Close();
                    logged.isExited = true;
                    process.Kill();
                    Environment.Exit(1);
                }
                //else if (passbox.Text != logged.password)
                //{
                //    if (passbox.Text == "")
                //    {
                //        Passerror.Text = "You have to enter the Password";
                //        Passerror.Show();
                //    }
                //    else
                //    {
                //        Passerror.Text = "You have entered the wrong Password";
                //        Passerror.Show();
                //    }
                //}
            }
        }
        public string Decrypt(string cipherText)
        {
            string EncryptionKey = "012312d56789ABM1OOAHIJKLMNOPQRSTUVWXYZ";
            //string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            passwordDecrypt = cipherText;
            //Debug.WriteLine(cipherText);
            return cipherText;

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
            if (passbox.Text == passwordDecrypt)
            {
                this.Close();
                logged.isExited = true;
                process.Kill();
                Environment.Exit(1);
            }
            //else if (passbox.Text != logged.password)
            //{

            //    if (passbox.Text == "")
            //    {
            //        Passerror.Text = "You have to enter the Password";
            //        Passerror.Show();
            //    }
            //    else
            //    {
            //        Passerror.Text = "You have entered the wrong Password";
            //        Passerror.Show();
            //    }
            //}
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
