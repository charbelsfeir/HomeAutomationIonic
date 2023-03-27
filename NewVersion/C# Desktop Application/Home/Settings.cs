using Home.Repositories;
using Newtonsoft.Json;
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
    public partial class Settings : Form
    {
        private Config config;
        private Mainform mainform;

        public Settings(List<Device> devices, LoginClass logged, Config config, Mainform mainform)
        {
            InitializeComponent();
            this.config = config;
            this.mainform = mainform;
            label4.MouseEnter += Label4_MouseEnter;
            label4.MouseLeave += Label4_MouseLeave;
            //label6.Text = DateTime.Now.ToString();
            if (config == null)
            {
                label4.Enabled = false;
                groupBox1.Visible = false;
            }
            else
            {
                solarbox.Text = Convert.ToString(config.SolarCurrentLimit);
                moteurbox.Text = Convert.ToString(config.MotorCurrentLimit);
                dawlebox.Text = Convert.ToString(config.EdlCurrentLimit);
                heatertempbox.Text = Convert.ToString(config.HeaterTempLimit);
            }
            if (logged.shutdown_datetime != null)
            {
                ShutdownBox.Text = logged.shutdown_datetime.ToString("HH:mm");
            }
            if (logged.disable_shutdown == true)
            {
                disableshutdowncheckbox.Checked = true;
            }
            else
            {
                disableshutdowncheckbox.Checked = false;

            }
            CenterToScreen();
            Loginsaveclicked(logged);
            saveclicked(logged);

        }

        private void Label4_MouseLeave(object sender, EventArgs e)
        {
            label4.ForeColor = Color.Black;
        }

        private void Label4_MouseEnter(object sender, EventArgs e)
        {
            label4.ForeColor = Color.Red;
        }

        public void encrypt(string encryptString, LoginClass logged)
        {
            string EncryptionKey = "012312d56789ABM1OOAHIJKLMNOPQRSTUVWXYZ";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            logged.username = encryptString;
            string strResulatJson = JsonConvert.SerializeObject(logged);
            File.WriteAllText(address+"Login.json", strResulatJson);
        }
        public void encryptSecond(string encryptString, LoginClass logged)
        {
            string EncryptionKey = "012312d56789ABM1OOAHIJKLMNOPQRSTUVWXYZ";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            logged.password = encryptString;
            string strResulatJson = JsonConvert.SerializeObject(logged);
            File.WriteAllText(address+ "Login.json", strResulatJson);
        }
        private string address = "C:\\automat\\C# Desktop Application\\";
        private void Settings_Load(object sender, EventArgs e)
        {

        }

        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();

        private void Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }

        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            label12.Visible = false;
            timerHideLabel.Stop();
        }



        private void moteurlimit(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void dawlelimit(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;

        }

        private void heaterlimit(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;

        }

        private void GroupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void One_Click_1(object sender, EventArgs e)
        {
            SendKeys.Send("{1}");
        }

        private void Eight_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{8}");
        }

        private void Two_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{2}");
        }

        private void Three_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{3}");
        }

        private void Enter_Click(object sender, EventArgs e)
        {
            //groupBox3.Visible = false;
            // SendKeys.Send("{}");
        }

        private void Pm_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{P}");
            SendKeys.Send("{M}");
        }

        private void Six_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{6}");
        }

        private void Five_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{5}");
        }

        private void Four_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{4}");
        }

        private void Seven_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{7}");
        }

        private void Nine_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{9}");
        }

        private void Am_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{A}");
            SendKeys.Send("{M}");
        }

        private void Slash_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{BACKSPACE}");
        }

        private void Doubledot_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{:}");
        }

        private void Dot_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{.}");
        }

        private void Zero_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{0}");
        }

        private void Heatertempbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void Dawlebox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }
        private void TabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Savebtn_Click(object sender, EventArgs e)
        {

        }
        private void saveclicked(LoginClass logged)
        {
            savelimit.Click += new EventHandler((sender, e) => Savelimit_Click(sender, e, logged));
        }
        private void Savelimit_Click(object sender, EventArgs e, LoginClass logged)
        {
            bool isAllConfigEntered = true;
            if (ShutdownBox.Text != logged.shutdown_datetime.ToString("HH:mm"))
            {
                Form form = new Exitlogin(logged);
                form.ShowDialog();
                if (logged.isExited == true)
                {
                    logged.shutdown_datetime = Convert.ToDateTime(ShutdownBox.Text);
                    string strResulatJson = JsonConvert.SerializeObject(logged);
                    File.WriteAllText(address+"Login.json", strResulatJson);
                    //File.WriteAllText("D:\\shared\\C# Desktop Application\\Login.json", strResulatJson);
                    logged.isExited = false;
                }
            }
            if(disableshutdowncheckbox.Checked)
            {
                logged.disable_shutdown = true;
                string strResulatJson = JsonConvert.SerializeObject(logged);
                //File.WriteAllText("D:\\shared\\C# Desktop Application\\Login.json", strResulatJson);
                File.WriteAllText(address+"Login.json", strResulatJson);
            }
            else
            {
                logged.disable_shutdown = false;
                string strResulatJson = JsonConvert.SerializeObject(logged);
                //File.WriteAllText("D:\\shared\\C# Desktop Application\\Login.json", strResulatJson);
                File.WriteAllText(address+"Login.json", strResulatJson);

            }
            if (this.dawlebox.Text != "")
            {
                this.config.EdlCurrentLimit = (float)Convert.ToDouble(this.dawlebox.Text);
            }
            else
            {
                isAllConfigEntered = false;
            }
            if (this.moteurbox.Text != "")
            {
                this.config.MotorCurrentLimit = (float)Convert.ToDouble(this.moteurbox.Text);
            }
            else
            {
                isAllConfigEntered = false;
            }
            if (this.solarbox.Text != "")
            {
                this.config.SolarCurrentLimit = (float)Convert.ToDouble(this.solarbox.Text);
            }
            else
            {
                isAllConfigEntered = false;
            }
            if (this.heatertempbox.Text != "")
            {
                this.config.HeaterTempLimit = Convert.ToInt32(this.heatertempbox.Text);
            }
            else
            {
                isAllConfigEntered = false;
            }
            if (isAllConfigEntered)
            {
                label4.Enabled = true;
                Dump_Config();
                label12.Visible = true;
                label12.Text = "Saved";
                timerHideLabel.Interval = 2000; // Five seconds.
                timerHideLabel.Tick += TimerHideLabel_Tick;
                timerHideLabel.Start();
                //groupBox3.Visible = false;
            }

        }

        private void Dump_Config()
        {
            string configStr = JsonConvert.SerializeObject(this.config);
            File.WriteAllText(address+"Config.json", configStr);
            //File.WriteAllText("D:\\shared\\C# Desktop Application\\Config.json", configStr);
        }

        private void Loginsaveclicked(LoginClass logged)
        {
            button1.Click += new EventHandler((sender, e) => Button1_Click(sender, e, logged));
        }
        private void Button1_Click(object sender, EventArgs e, LoginClass logged)
        {
            if (username.Text != "")
            {
                //logged.username = username.Text;
                if (password.Text != "")
                {
                    //logged.password = password.Text;
                    encrypt(username.Text, logged);
                    encryptSecond(password.Text, logged);
                    label12.Visible = true;
                    label12.Text = "Saved";
                    timerHideLabel.Interval = 2000; // Five seconds.
                    timerHideLabel.Tick += TimerHideLabel_Tick;
                    timerHideLabel.Start();

                }
                else
                {
                    MessageBox.Show("You didn't enter a password");
                }
            }
            else
            {
                MessageBox.Show("You didn't enter a username");
            }
        }



        private void Editdevices_Click(object sender, EventArgs e)
        {

        }

        private void Username_TextChanged(object sender, EventArgs e)
        {

        }

        private void usernameClick(object sender, EventArgs e)
        {
            Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void Runstartup_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {

        }

        private void Savelimit_Click(object sender, EventArgs e)
        {

        }

        private void Moteurbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void solarlimit(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void Solarsave_Click(object sender, EventArgs e)
        {

        }

        private void Label12_Click(object sender, EventArgs e)
        {

        }
        private void Label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool passoneclicked = false;
        private bool passtwoclicked = false;
        private void Passone_Click(object sender, EventArgs e)
        {
            passoneclicked = true;
        }

        private void Passtwo_Click(object sender, EventArgs e)
        {
            if (passoneclicked == true)
            {
                // Process.Start("C:\\Users\\automation\\Documents\\shared\\mosquitto\\update.exe");
                //this.Close();
            }
        }

        private void Checkforupdate_Click(object sender, EventArgs e)
        {
            mainform.update_app();
        }

        private void Addhour_Click(object sender, EventArgs e)
        {
            if (ShutdownBox.Text != "")
            {
                DateTime newdatetime = Convert.ToDateTime(ShutdownBox.Text);
                newdatetime = newdatetime.AddHours(1);
                ShutdownBox.Text = newdatetime.ToString("HH:mm");
            }
            else
            {
                ShutdownBox.Text = DateTime.Now.ToString("HH:mm");
            }
        }

        private void Removehour_Click(object sender, EventArgs e)
        {
            if (ShutdownBox.Text != "")
            {
                DateTime newdatetime = Convert.ToDateTime(ShutdownBox.Text);
                newdatetime = newdatetime.AddHours(-1);
                ShutdownBox.Text = newdatetime.ToString("HH:mm");
            }
            else
            {
                ShutdownBox.Text = DateTime.Now.ToString("HH:mm");
            }
        }

        private void Addmin_Click(object sender, EventArgs e)
        {
            if (ShutdownBox.Text != "")
            {
                DateTime newdatetime = Convert.ToDateTime(ShutdownBox.Text);
                newdatetime = newdatetime.AddMinutes(1);
                ShutdownBox.Text = newdatetime.ToString("HH:mm");
            }
            else
            {
                ShutdownBox.Text = DateTime.Now.ToString("HH:mm");
            }
        }

        private void Removemin_Click(object sender, EventArgs e)
        {
            if (ShutdownBox.Text != "")
            {
                DateTime newdatetime = Convert.ToDateTime(ShutdownBox.Text);
                newdatetime = newdatetime.AddMinutes(-1);
                ShutdownBox.Text = newdatetime.ToString("HH:mm");
            }
            else
            {
                ShutdownBox.Text = DateTime.Now.ToString("HH:mm");
            }
        }
    }
}
