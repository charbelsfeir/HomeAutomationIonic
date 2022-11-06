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
    public partial class Displayform : Form
    {
        private List<Device> devices;
        public bool changeDetailPage = false;
        public Displayform(List<Device> devices, int elecState, List<Logsrow> rows, Mainform mainform, Config config)
        {
            this.devices = devices;
            InitializeComponent();
            int xLocation = 16;
            int xLocationInt = 16;
            label29.Text = DateTime.Now.ToString();
            button1.MouseEnter += Button1_MouseEnter;
            button1.MouseLeave += Button1_MouseLeave;
            if (config != null)
            {
                solarlimit.Text = Convert.ToString(config.SolarCurrentLimit);
                moteurlimitnum.Text = Convert.ToString(config.MotorCurrentLimit);
                dawlelimitnum.Text = Convert.ToString(config.EdlCurrentLimit);
                heaterlimitnum.Text = Convert.ToString(config.HeaterTempLimit);
            }
            if (mainform.receivedMessage != null)
            {
                heatertemp.Text = Convert.ToString(mainform.receivedMessage.HeaterTemp);
                housetemp.Text = Convert.ToString(mainform.receivedMessage.HouseTemp);
                ampere.Text = mainform.TotalAmper;
                //voltage.Text = Convert.ToString(mainform.NanoreceivedMessage.voltage);
                power.Text = mainform.power;
            }
            this.devices.ForEach(device =>
            {
                device.deviceLabel = new Label();
                device.deviceLabel.AutoSize = false;
                device.deviceLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                device.deviceLabel.Font = new System.Drawing.Font("Times New Roman", 14F);
                device.deviceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
                device.deviceLabel.Location = new System.Drawing.Point(xLocation, 210);
                device.deviceLabel.Name = device.name;
                device.deviceLabel.Dock = DockStyle.None;
                device.deviceLabel.TextAlign = ContentAlignment.MiddleCenter;
                device.deviceLabel.Size = new System.Drawing.Size(85, 30);
                device.deviceLabel.TabIndex = 67;
                device.deviceLabel.Text = device.name;

                // new btn
                device.btnOnOff = new Button();
                //device.btnOnOff.BackgroundImage = device.status ? global::Home.Properties.Resources.on50x28_2_ : global::Home.Properties.Resources.off50x23;
                device.btnOnOff.BackgroundImage = device.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
                device.btnOnOff.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
                device.btnOnOff.FlatAppearance.BorderSize = 0;
                device.btnOnOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                device.btnOnOff.Location = new System.Drawing.Point(xLocation, 242);
                device.btnOnOff.Name = device.status ? "On" : "Off";
                // device.btnOnOff.Size = new System.Drawing.Size(85, 30);
                device.btnOnOff.Size = new System.Drawing.Size(85, 90);
                device.btnOnOff.TabIndex = 80;
                device.btnOnOff.UseVisualStyleBackColor = true;
                // new btn
                device.btnDetails = new Button();
                device.btnDetails.AutoSize = false;
                device.btnDetails.Font = new System.Drawing.Font("Times New Roman", 14F);
                //device.btnDetails.Location = new System.Drawing.Point(xLocation, 274);
                device.btnDetails.Location = new System.Drawing.Point(xLocation, 335);
                device.btnDetails.Size = new System.Drawing.Size(85, 30);
                device.btnDetails.TabIndex = 97;
                device.btnDetails.TextAlign = ContentAlignment.MiddleCenter;
                device.btnDetails.Text = "Details";
                device.btnDetails.FlatAppearance.BorderSize = 0;
                device.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                device.btnDetails.UseVisualStyleBackColor = true;
                device.btnDetails.Visible = true;
                // disabled label
                device.Disabledlabel = new Label();
                device.Disabledlabel.AutoSize = false;
                //device.Disabledlabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                device.Disabledlabel.Font = new System.Drawing.Font("Times New Roman", 12F, FontStyle.Bold);
                device.Disabledlabel.ForeColor = System.Drawing.Color.Red;
                device.Disabledlabel.Location = new System.Drawing.Point(xLocation, 240);
                device.Disabledlabel.Name = device.name;
                device.Disabledlabel.Dock = DockStyle.None;
                device.Disabledlabel.TextAlign = ContentAlignment.MiddleCenter;
                device.Disabledlabel.Size = new System.Drawing.Size(85, 30);
                device.Disabledlabel.TabIndex = 68;
                device.Disabledlabel.Text = "Disabled";
                device.Disabledlabel.BringToFront();
                device.Disabledlabel.Visible = false;

                if (device.timer.status == true || device.alarm.status == true || device.dailyalarm.status == true)
                {
                    if (device.timer.status == true)
                    {
                        device.btnDetails.BackColor = System.Drawing.Color.Tomato;
                    }
                    else if (device.alarm.status == true)
                    {
                        device.btnDetails.BackColor = System.Drawing.Color.LightSeaGreen;
                    }
                    else if (device.dailyalarm.status == true)
                    {
                        device.btnDetails.BackColor = System.Drawing.Color.DarkOrange;
                    }

                }
                else
                {
                    device.btnDetails.BackColor = System.Drawing.SystemColors.ControlLight;
                }
                if (device.alarms != null)
                    if (device.alarms.Count() > 0)
                    {
                        var ListAlarms = device.alarms.Find(devalarm => devalarm.status == true);
                        if (ListAlarms != null)
                            device.btnDetails.BackColor = System.Drawing.Color.Lime;
                    }
                this.Controls.Add(device.Disabledlabel);
                this.Controls.Add(device.deviceLabel);
                this.Controls.Add(device.btnOnOff);
                this.Controls.Add(device.btnDetails);
                device.form = this;

                if (device.deviceid < 9)
                {
                    xLocation += 95;
                }
                else if (device.deviceid < 18)
                {
                    device.Disabledlabel.Location = new System.Drawing.Point(xLocationInt, 410);
                    device.btnDetails.Location = new System.Drawing.Point(xLocationInt, 505);
                    device.btnOnOff.Location = new System.Drawing.Point(xLocationInt, 412);
                    device.deviceLabel.Location = new System.Drawing.Point(xLocationInt, 380);
                    xLocationInt += 95;
                    this.Height = 560;
                }
                device.initDevice(devices, rows, mainform);
                btnClicked(device, elecState, rows, mainform);
            });
            checkmode(elecState);

        }

        private void Button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor = Color.Black;
        }

        private void Button1_MouseEnter(object sender, EventArgs e)
        {
            button1.ForeColor = Color.Red;
        }
        public Displayform()
        {
            InitializeComponent();

        }

        private void Displayform_Load(object sender, EventArgs e)
        {

        }
        private void checkmode(int elecState)
        {
            if (elecState == ElecStates.Dawle)
            {
                DawleStats(devices);
            }
            else if (elecState == ElecStates.Motor)
            {
                MoteurStats(devices);
            }
            else if (elecState == ElecStates.Solar)
            {
                SolarStats(devices);
            }
        }
        private void DawleStats(List<Device> devices)
        {
            devices.ForEach(dev =>
            {
                if (dev.btnOnOff != null)
                {
                    if (dev.dawleEnable == true)
                    {
                        dev.btnOnOff.Enabled = true;
                    }
                    if (dev.dawleEnable == false)
                    {
                        dev.Disabledlabel.Visible = true;
                        dev.btnOnOff.Enabled = false;
                    }
                }
            });
        }
        private void MoteurStats(List<Device> devices)
        {
            devices.ForEach(dev =>
            {
                if (dev.btnOnOff != null)
                {
                    if (dev.moteurEnable == true)
                    {
                        dev.btnOnOff.Enabled = true;
                    }
                    if (dev.moteurEnable == false)
                    {
                        dev.Disabledlabel.Visible = true;
                        dev.btnOnOff.Enabled = false;
                    }
                }
            });
        }
        private void SolarStats(List<Device> devices)
        {
            devices.ForEach(dev =>
            {
                if (dev.btnOnOff != null)
                {
                    if (dev.solarEnable == true)
                    {
                        dev.btnOnOff.Enabled = true;
                    }
                    if (dev.solarEnable == false)
                    {
                        dev.Disabledlabel.Visible = true;
                        dev.btnOnOff.Enabled = false;
                    }
                }
            });
        }
        private void btnClicked(Device device, int elecState, List<Logsrow> rows, Mainform mainform)
        {
            device.btnOnOff.Click += new EventHandler((sender, e) => BtnOnOff_Click(sender, e, elecState, rows, mainform));
        }

        private void BtnOnOff_Click(object sender, EventArgs e, int elecState, List<Logsrow> rows, Mainform mainform)
        {
            Device dev = devices.Where(device => device.btnOnOff == sender).FirstOrDefault();
            if (dev.topic == null)
            {
                mainform.arduinoCommunication.sendMessage(dev.CalculatePinState());
                dev.updateWiredDeviceMqtt(mainform.mqttCommunication);
                if (dev.deviceid == 9 && dev.status == true)
                {
                    devices.ElementAt(2).status = false;
                    devices.ElementAt(3).status = false;
                    devices.ElementAt(7).status = false;
                    mainform.arduinoCommunication.sendMessage(devices.ElementAt(2).CalculatePinState());
                    mainform.arduinoCommunication.sendMessage(devices.ElementAt(3).CalculatePinState());
                    mainform.arduinoCommunication.sendMessage(devices.ElementAt(7).CalculatePinState());
                    devices.ElementAt(7).updateWiredDeviceMqtt(mainform.mqttCommunication);
                    devices.ElementAt(2).updateWiredDeviceMqtt(mainform.mqttCommunication);
                    devices.ElementAt(3).updateWiredDeviceMqtt(mainform.mqttCommunication);

                    devices.ElementAt(7).btnOnOff.BackgroundImage = dev.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
                    devices.ElementAt(7).area.areaLabel.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    devices.ElementAt(7).area.labelCurrentValue.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    //
                    devices.ElementAt(2).btnOnOff.BackgroundImage = dev.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
                    devices.ElementAt(2).area.areaLabel.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    devices.ElementAt(2).area.labelCurrentValue.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    ///
                    devices.ElementAt(3).btnOnOff.BackgroundImage = dev.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
                    devices.ElementAt(3).area.areaLabel.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    devices.ElementAt(3).area.labelCurrentValue.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                }
                dev.status = !dev.status;
            }
            else
            {
                Debug.WriteLine("dev status " + dev.status);
                //dev.toggleWirelessDevice(mainform.wirelessCommunication);
                dev.toggleWirelessDevice(mainform.mqttCommunication);

            }
            dev.btnOnOff.BackgroundImage = dev.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
            dev.area.areaLabel.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
            dev.area.labelCurrentValue.BackColor = dev.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
            if (rows == null)
            {
                rows = new List<Logsrow>();
            }
            rows.Add(new Logsrow()
            {
                datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                name = dev.name,
                action = "Status Changed",
                value = "Device ampere",
                status = (dev.status ? "On" : "Off") + " " + (elecState == ElecStates.Dawle ? "Dawle" : elecState == ElecStates.Motor ? "Motor" : "Solar")
            });
            Save_Logs(rows);
            //Save_Devices();
        }
        private void Save_Logs(List<Logsrow> rows)
        {
            string strResulatJson = JsonConvert.SerializeObject(rows);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\LogsRows.json", strResulatJson);
        }



        private void Voltnum_TextChanged(object sender, EventArgs e)
        {

        }

        private void Ampnum_TextChanged(object sender, EventArgs e)
        {

        }

        private void Powernum_TextChanged(object sender, EventArgs e)
        {

        }

        private void Heaternum_TextChanged(object sender, EventArgs e)
        {

        }

        private void Housenum_TextChanged(object sender, EventArgs e)
        {

        }

        private void Humnum_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Label8_Click(object sender, EventArgs e)
        {

        }

        private void Label15_Click(object sender, EventArgs e)
        {

        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void GroupBox2_Enter(object sender, EventArgs e)
        {

        }


        private void Label24_Click(object sender, EventArgs e)
        {

        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void Label24_Click_1(object sender, EventArgs e)
        {

        }

        private void Button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
