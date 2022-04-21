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

        public Settings(List<Device> devices, LoginClass logged, Config config, Mainform mainform)
        {
            InitializeComponent();
            this.config = config;
            label6.Text = DateTime.Now.ToString();
            if (config == null)
            {
                button2.Enabled = false;
                groupBox1.Visible = false;
                editdevices.Visible = false;
                //tabControl1.Visible = false;
            }
            else
            {
                solarbox.Text = Convert.ToString(config.SolarCurrentLimit);
                moteurbox.Text = Convert.ToString(config.MotorCurrentLimit);
                dawlebox.Text = Convert.ToString(config.EdlCurrentLimit);
                heatertempbox.Text = Convert.ToString(config.HeaterTempLimit);
            }
            // groupBox3.Visible = true;
            CenterToScreen();
            Loginsaveclicked(logged);
            editclicked(devices);
            saveclicked(logged);
            editdeviceStatus(devices, mainform);
            Cleanscreenbtn(mainform);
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
            //File.WriteAllText(@"Login.json", strResulatJson);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\Login.json", strResulatJson);
            //return encryptString;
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
            //File.WriteAllText(@"Login.json", strResulatJson);

            File.WriteAllText("D:\\shared\\C# Desktop Application\\Login.json", strResulatJson);
            //return encryptString;
        }

        //public string Decrypt(string cipherText)
        //{
        //    string EncryptionKey = "012312d56789ABM1OOAHIJKLMNOPQRSTUVWXYZ";
        //    //string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        //    cipherText = cipherText.Replace(" ", "+");
        //    byte[] cipherBytes = Convert.FromBase64String(cipherText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
        //    0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        //});
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(cipherBytes, 0, cipherBytes.Length);
        //                cs.Close();
        //            }
        //            cipherText = Encoding.Unicode.GetString(ms.ToArray());
        //        }
        //    }
        //    //Debug.WriteLine(cipherText);
        //    return cipherText;

        //}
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
        private void Save_Devices(List<Device> devices)
        {
            //  var weatherpath = new FileInfo(@"Weather.json").Directory.FullName;
            string strResulatJson = JsonConvert.SerializeObject(devices);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\AreaInfo.json", strResulatJson);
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
                button2.Enabled = true;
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
            File.WriteAllText("D:\\shared\\C# Desktop Application\\Config.json", configStr);
        }

        private void Loginsaveclicked(LoginClass logged)
        {
            button1.Click += new EventHandler((sender, e) => Button1_Click(sender, e, logged));
        }
        private void editdeviceStatus(List<Device>devices,Mainform mainform)
        {
           button3.Click += new EventHandler((sender, e) => Button3_Click(sender, e, mainform, devices));
        } private void Cleanscreenbtn(Mainform mainform)
        {
           button4.Click += new EventHandler((sender, e) => Button4_Click(sender, e, mainform));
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
        private void editclicked(List<Device> devices)
        {
            editdevices.Click += new EventHandler((sender, e) => Editdevices_Click(sender, e, devices));
        }
        private void Editdevices_Click(object sender, EventArgs e, List<Device> devices)
        {
            Process myprocess = Process.Start("C:\\windows\\system32\\osk.exe");
            Editdevices otherForm = new Editdevices(devices);

            otherForm.ShowDialog();
            myprocess.Kill();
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
        private void Button4_Click(object sender, EventArgs e,Mainform mainform)
        {
            mainform.cleanscreen();
        }
        private void Button3_Click(object sender, EventArgs e,Mainform mainform,List<Device>devices)
        {
            DevicesSettings form = new DevicesSettings(devices, mainform);
            form.ShowDialog();
        }

        

        
    }
}
