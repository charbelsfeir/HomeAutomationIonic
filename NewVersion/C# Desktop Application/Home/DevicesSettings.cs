using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class DevicesSettings : Form
    {
        public DevicesSettings(List<Device>devices,Mainform mainform)
        {
            InitializeComponent();
            label2.Text = DateTime.Now.ToString();
            dawletab(devices);
            moteurtab(devices);
            solartab(devices);
            btnclicked(devices, mainform);
            solarbtnclicked(devices, mainform);
            moteurbtnclicked(devices, mainform);
            updatecheckbox(devices);
        }

        private void DevicesSettings_Load(object sender, EventArgs e)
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
            int ylocation = 30;
            int secondxlocation = 6;
            int secondylocation = 225;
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
                if (device.deviceid < 4)
                {

                    device.devicecheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                    secondxlocation += 122;
                    xlocation += 122;
                }
                if (device.deviceid >= 4 && device.deviceid < 8)
                {

                    int ylocations = ylocation + 39;
                    int secylocations = secondylocation + 39;
                    device.devicecheckbox.Location = new System.Drawing.Point(xlocationint, ylocations);
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocationint, secylocations);
                    secondxlocationint += 122;
                    xlocationint += 122;
                }
                else if (device.deviceid >= 8 && device.deviceid <= 11)
                {
                    int ylocations = ylocation + 74;
                    int secylocations = secondylocation + 74;
                    device.devicecheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintthird += 122;
                    device.devicestartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintthird += 122;
                }
                else if (device.deviceid >= 12 && device.deviceid <= 15)
                {
                    int ylocations = ylocation + 109;
                    int secylocations = secondylocation + 109;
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
            int ylocation = 30;
            int secondxlocation = 6;
            int secondylocation = 225;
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
                if (device.deviceid < 4)
                {

                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                    secondxlocation += 122;
                    xlocation += 122;
                }
                if (device.deviceid >= 4 && device.deviceid < 8)
                {

                    int ylocations = ylocation + 35;
                    int secylocations = secondylocation + 35;
                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocationint, ylocations);
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocationint, secylocations);
                    secondxlocationint += 122;
                    xlocationint += 122;
                }
                else if (device.deviceid >= 8 && device.deviceid <= 11)
                {
                    int ylocations = ylocation + 70;
                    int secylocations = secondylocation + 70;
                    device.deviceMcheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintthird += 122;
                    device.deviceMstartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintthird += 122;
                }
                else if (device.deviceid >= 12 && device.deviceid <= 15)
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
            int ylocation = 30;
            int secondylocation = 225;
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
                if (device.deviceid < 4)
                {

                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocation, ylocation);
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocation, secondylocation);
                    secondxlocation += 122;
                    xlocation += 122;
                }
                if (device.deviceid >= 4 && device.deviceid < 8)
                {

                    int ylocations = ylocation + 35;
                    int secylocations = secondylocation + 35;
                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocationint, ylocations);
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocationint, secylocations);
                    secondxlocationint += 122;
                    xlocationint += 122;
                }
                else if (device.deviceid >= 8 && device.deviceid <= 11)
                {
                    int ylocations = ylocation + 70;
                    int secylocations = secondylocation + 70;
                    device.deviceScheckbox.Location = new System.Drawing.Point(xlocationintthird, ylocations);
                    xlocationintthird += 122;
                    device.deviceSstartup.Location = new System.Drawing.Point(secondxlocationintthird, secylocations);
                    secondxlocationintthird += 122;
                }
                else if (device.deviceid >= 12 && device.deviceid <= 15)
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
                checkBox1.Visible = true;
                checkBox1.Checked = true;
                checkBox1.Text = DateTime.Now.ToString("G");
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
                checkBox1.Visible = true;

                checkBox1.Checked = true;
                checkBox1.Text = DateTime.Now.ToString("G");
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
                checkBox1.Visible = true;
                checkBox1.Checked = true;
                checkBox1.Text = DateTime.Now.ToString("G");
                timerHideLabel.Interval = 2000; // Five seconds.
                timerHideLabel.Tick += TimerHideLabel_Tick;
                timerHideLabel.Start();
            });
            Save_Devices(devices);
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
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

        private void Label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
