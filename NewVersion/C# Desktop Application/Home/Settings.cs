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
            label6.Text = "Settings | | " + DateTime.Now.ToString();
            if (config == null)
            {
                button2.Enabled = false;
                groupBox1.Visible = false;
                editdevices.Visible = false;
                tabControl1.Visible = false;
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
            dawletab(devices);
            moteurtab(devices);
            solartab(devices);
            btnclicked(devices, mainform);
            solarbtnclicked(devices, mainform);
            moteurbtnclicked(devices, mainform);
            updatecheckbox(devices);
            Loginsaveclicked(logged);
            editclicked(devices);
            saveclicked(logged);
        }


        private void Settings_Load(object sender, EventArgs e)
        {

        }
        private void updatecheckbox(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (device.dawleEnable == true)
                {
                    device.devicecheckbox.Checked = true;
                    if (device.dawleStartup == true)
                    {
                        device.devicestartup.Checked = true;
                    }
                }
                if (device.moteurEnable == true)
                {
                    device.deviceMcheckbox.Checked = true;
                    if (device.moteurStartup == true)
                    {
                        device.deviceMstartup.Checked = true;
                    }
                }
                if (device.solarEnable == true)
                {
                    device.deviceScheckbox.Checked = true;
                    if (device.solarStartup == true)
                    {
                        device.deviceSstartup.Checked = true;
                    }
                }
            });
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();

        private void Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }
        private void btnclicked(List<Device> devices, Mainform mainform)
        {
            savebtn.Click += new EventHandler((sender, e) => Savebtn_Click(sender, e, devices, mainform));
        }
        private void moteurbtnclicked(List<Device> devices, Mainform mainform)
        {
            moteursave.Click += new EventHandler((sender, e) => Moteursave_Click(sender, e, devices, mainform));
        }
        private void solarbtnclicked(List<Device> devices, Mainform mainform)
        {
            solarsave.Click += new EventHandler((sender, e) => Solarbtn_Click(sender, e, devices, mainform));
        }
        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            label12.Visible = false;
            timerHideLabel.Stop();
        }
        private void Solarbtn_Click(object sender, EventArgs e, List<Device> devices, Mainform mainform)
        {
            devices.ForEach(device =>
            {
                if (device.deviceScheckbox.Checked == true)
                {
                    if (mainform.currentElecState == ElecStates.Solar)
                    {
                        device.area.areaLabel.Enabled = true;
                        device.area.labelCurrentValue.Visible = true;
                        device.area.areaLabel.Text = device.name;
                        device.area.areaLabel.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                        device.area.labelCurrentValue.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);

                    }
                    device.solarEnable = true;
                    
                    if (device.deviceSstartup.Checked == true)
                    {
                        device.solarStartup = true;
                    }
                    else
                    {
                        device.solarStartup = false;
                    }
                }
                else if (device.deviceSstartup.Checked == true && device.deviceScheckbox.Checked == false)
                {
                    MessageBox.Show("You must enable " + device.name + " to make the device turn ON, on Solar");
                    device.deviceSstartup.Checked = false;
                }
                else
                {
                    
                    if (mainform.currentElecState == ElecStates.Solar)
                    {
                        device.status = false;
                        device.area.areaLabel.Enabled = false;
                        device.area.labelCurrentValue.Visible = false;
                        device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                        device.area.areaLabel.Text = device.name + "\nDisabled";
                    }
                    device.solarEnable = false;
                    device.solarStartup = false;
                }
                label12.Visible = true;
                label12.Text = "Saved";
                timerHideLabel.Interval = 2000; // Five seconds.
                timerHideLabel.Tick += TimerHideLabel_Tick;
                timerHideLabel.Start();
            });
            Save_Devices(devices);
        }

        private void Moteursave_Click(object sender, EventArgs e, List<Device> devices, Mainform mainform)
        {
            devices.ForEach(device =>
            {
                if (device.deviceMcheckbox.Checked == true)
                {
                    if (mainform.currentElecState == ElecStates.Motor)
                    {
                        device.area.areaLabel.Enabled = true;
                        device.area.labelCurrentValue.Visible = true;
                        device.area.areaLabel.Text = device.name;
                        device.area.areaLabel.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                        device.area.labelCurrentValue.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);

                    }
                    device.moteurEnable = true;
                    if (device.deviceMstartup.Checked == true)
                    {
                        device.moteurStartup = true;
                    }
                    else
                    {
                        device.moteurStartup = false;
                    }
                }
                else if (device.deviceMstartup.Checked == true && device.deviceMcheckbox.Checked == false)
                {
                    MessageBox.Show("You must enable " + device.name + " to make the device turn ON, on Moteur");
                    device.deviceMstartup.Checked = false;
                }
                else
                {
                    device.moteurEnable = false;
                    device.moteurStartup = false;
                    
                    if (mainform.currentElecState == ElecStates.Motor)
                    {
                        device.status = false;
                        device.area.areaLabel.Enabled = false;
                        device.area.labelCurrentValue.Visible = false;
                        device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                        device.area.areaLabel.Text = device.name + "\nDisabled";
                    }
                }
                label12.Visible = true;
                label12.Text = "Saved";
                timerHideLabel.Interval = 2000; // Five seconds.
                timerHideLabel.Tick += TimerHideLabel_Tick;
                timerHideLabel.Start();
            });
            Save_Devices(devices);

        }


        private void Savebtn_Click(object sender, EventArgs e, List<Device> devices, Mainform mainform)
        {
            devices.ForEach(device =>
            {
                if (device.devicecheckbox.Checked == true)
                {
                    if (mainform.currentElecState == ElecStates.Dawle)
                    {
                        device.area.areaLabel.Enabled = true;
                        device.area.labelCurrentValue.Visible = true;
                        device.area.areaLabel.Text = device.name;
                        device.area.areaLabel.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                        device.area.labelCurrentValue.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);

                    }
                    device.dawleEnable = true;
                    if (device.devicestartup.Checked == true)
                    {
                        device.dawleStartup = true;
                    }
                    else
                    {
                        device.dawleStartup = false;
                    }
                }
                else if (device.devicestartup.Checked == true && device.devicecheckbox.Checked == false)
                {
                    MessageBox.Show("You must enable " + device.name + " to make the device turn ON, on Dawle");
                    device.devicestartup.Checked = false;
                }
                else
                {
                    device.dawleEnable = false;
                    device.dawleStartup = false;
                    
                    if (mainform.currentElecState == ElecStates.Dawle)
                    {
                        device.status = false;
                        device.area.areaLabel.Enabled = false;
                        device.area.labelCurrentValue.Visible = false;
                        device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                        device.area.areaLabel.Text = device.name + "\nDisabled";
                    }
                }
                label12.Visible = true;
                label12.Text = "Saved";
                timerHideLabel.Interval = 2000; // Five seconds.
                timerHideLabel.Tick += TimerHideLabel_Tick;
                timerHideLabel.Start();
            });
            Save_Devices(devices);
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
            groupBox3.Visible = false;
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

        private void dawletab(List<Device> devices)
        {

            int xlocation = 6;
            int ylocation = 28;
            int secondxlocation = 6;
            int secondylocation = 158;
            int xlocationint = 6;
            int secondxlocationint = 6;
            int xlocationintthird = 6;
            int secondxlocationintthird = 6;
            int xlocationintfourth = 6;
            int secondxlocationintfourth = 6;
            devices.ForEach(device =>
            {

                device.devicecheckbox = new CheckBox();
                device.devicecheckbox.AutoSize = false;
                device.devicecheckbox.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                device.devicecheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                device.devicecheckbox.Size = new System.Drawing.Size(114, 24);
                device.devicecheckbox.TabIndex = 84;
                device.devicecheckbox.TabStop = true;
                device.devicecheckbox.Text = device.name;
                device.devicecheckbox.UseVisualStyleBackColor = true;
                device.devicecheckbox.Visible = true;
                //////
                device.devicestartup = new CheckBox();
                device.devicestartup.AutoSize = false;
                device.devicestartup.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                device.devicestartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                device.devicestartup.Size = new System.Drawing.Size(114, 24);
                device.devicestartup.TabIndex = 85;
                device.devicestartup.TabStop = true;
                device.devicestartup.Text = device.name;
                device.devicestartup.UseVisualStyleBackColor = true;
                device.devicestartup.Visible = true;
                if (device.deviceid < 7)
                {

                    device.devicecheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                    secondxlocation += 122;
                    xlocation += 122;
                }
                if (device.deviceid >= 7 && device.deviceid < 14)
                {

                    int ylocations = ylocation + 35;
                    int secylocations = secondylocation + 35;
                    device.devicecheckbox.Location = new System.Drawing.Point(xlocationint, ylocations);
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocationint, secylocations);
                    secondxlocationint += 122;
                    xlocationint += 122;
                }
                else if (device.deviceid >= 14 && device.deviceid <= 20)
                {
                    int ylocations = ylocation + 70;
                    int secylocations = secondylocation + 70;
                    device.devicecheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintthird += 122;
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintthird += 122;
                }
                else if (device.deviceid >= 21 && device.deviceid <= 28)
                {
                    int ylocations = ylocation + 105;
                    int secylocations = secondylocation + 105;
                    device.devicecheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintfourth += 122;
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintfourth += 122;
                }

                tabControl1.TabPages[0].Controls.Add(device.devicecheckbox);
                tabControl1.TabPages[0].Controls.Add(device.devicestartup);
            });

        }
        private void moteurtab(List<Device> devices)
        {
            int xlocation = 6;
            int ylocation = 28;
            int secondxlocation = 6;
            int secondylocation = 158;
            int xlocationint = 6;
            int secondxlocationint = 6;
            int xlocationintthird = 6;
            int secondxlocationintthird = 6;
            int xlocationintfourth = 6;
            int secondxlocationintfourth = 6;
            devices.ForEach(device =>
            {

                device.deviceMcheckbox = new CheckBox();
                device.deviceMcheckbox.AutoSize = false;
                device.deviceMcheckbox.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                device.deviceMcheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                device.deviceMcheckbox.Size = new System.Drawing.Size(114, 24);
                device.deviceMcheckbox.TabIndex = 84;
                device.deviceMcheckbox.TabStop = true;
                device.deviceMcheckbox.Text = device.name;
                device.deviceMcheckbox.UseVisualStyleBackColor = true;
                device.deviceMcheckbox.Visible = true;
                //////
                device.deviceMstartup = new CheckBox();
                device.deviceMstartup.AutoSize = false;
                device.deviceMstartup.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                device.deviceMstartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                device.deviceMstartup.Size = new System.Drawing.Size(114, 24);
                device.deviceMstartup.TabIndex = 85;
                device.deviceMstartup.TabStop = true;
                device.deviceMstartup.Text = device.name;
                device.deviceMstartup.UseVisualStyleBackColor = true;
                device.deviceMstartup.Visible = true;
                if (device.deviceid < 7)
                {

                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                    secondxlocation += 122;
                    xlocation += 122;
                }
                if (device.deviceid >= 7 && device.deviceid < 14)
                {

                    int ylocations = ylocation + 35;
                    int secylocations = secondylocation + 35;
                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocationint, ylocations);
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocationint, secylocations);
                    secondxlocationint += 122;
                    xlocationint += 122;
                }
                else if (device.deviceid >= 14 && device.deviceid <= 20)
                {
                    int ylocations = ylocation + 70;
                    int secylocations = secondylocation + 70;
                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintthird += 122;
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintthird += 122;
                }
                else if (device.deviceid >= 21 && device.deviceid <= 28)
                {
                    int ylocations = ylocation + 105;
                    int secylocations = secondylocation + 105;
                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintfourth += 122;
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintfourth += 122;
                }
                tabControl1.TabPages[1].Controls.Add(device.deviceMcheckbox);
                tabControl1.TabPages[1].Controls.Add(device.deviceMstartup);
            });
        }
        private void solartab(List<Device> devices)
        {
            int ylocation = 28;
            int secondylocation = 158;
            int secondxlocation = 6;
            int xlocation = 6;
            int xlocationint = 6;
            int secondxlocationint = 6;
            int xlocationintthird = 6;
            int secondxlocationintthird = 6;
            int xlocationintfourth = 6;
            int secondxlocationintfourth = 6;

            ////

            devices.ForEach(device =>
            {
                
                device.deviceScheckbox = new CheckBox();
                device.deviceScheckbox.AutoSize = false;
                device.deviceScheckbox.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                device.deviceScheckbox.Size = new System.Drawing.Size(114, 24);
                device.deviceScheckbox.TabIndex = 84;
                device.deviceScheckbox.TabStop = true;
                device.deviceScheckbox.Text = device.name;
                device.deviceScheckbox.UseVisualStyleBackColor = true;
                device.deviceScheckbox.Visible = true;
                //////
                device.deviceSstartup = new CheckBox();
                device.deviceSstartup.AutoSize = false;
                device.deviceSstartup.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                device.deviceSstartup.Size = new System.Drawing.Size(114, 24);
                device.deviceSstartup.TabIndex = 85;
                device.deviceSstartup.TabStop = true;
                device.deviceSstartup.Text = device.name;
                device.deviceSstartup.UseVisualStyleBackColor = true;
                device.deviceSstartup.Visible = true;
                if (device.deviceid < 7)
                {

                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                    secondxlocation += 122;
                    xlocation += 122;
                }
                if (device.deviceid >= 7 && device.deviceid < 14)
                {

                    int ylocations = ylocation + 35;
                    int secylocations = secondylocation + 35;
                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocationint, ylocations);
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocationint, secylocations);
                    secondxlocationint += 122;
                    xlocationint += 122;
                }
                else if (device.deviceid >= 14 && device.deviceid <= 20)
                {
                    int ylocations = ylocation + 70;
                    int secylocations = secondylocation + 70;
                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintthird += 122;
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintthird += 122;
                }
                else if (device.deviceid >= 21 && device.deviceid <= 28)
                {
                    int ylocations = ylocation + 105;
                    int secylocations = secondylocation + 105;
                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintfourth += 122;
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintfourth += 122;
                }
                tabControl1.TabPages[2].Controls.Add(device.deviceScheckbox);
                tabControl1.TabPages[2].Controls.Add(device.deviceSstartup);
            });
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
                groupBox3.Visible = false;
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
        private void Button1_Click(object sender, EventArgs e, LoginClass logged)
        {
            if (username.Text != "")
            {
                logged.username = username.Text;
                if (password.Text != "")
                {
                    logged.password = password.Text;
                    label12.Visible = true;
                    label12.Text = "Saved";
                    timerHideLabel.Interval = 2000; // Five seconds.
                    timerHideLabel.Tick += TimerHideLabel_Tick;
                    timerHideLabel.Start();
                    string strResulatJson = JsonConvert.SerializeObject(logged);
                    File.WriteAllText("D:\\shared\\C# Desktop Application\\Login.json", strResulatJson);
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
    }
}
