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
    public partial class Editdevice : Form
    {
        private Device device;
        public Editdevice(Device device, List<Device> devices, Mainform mainform)
        {
            InitializeComponent();
            this.device = device;
            mainform.editdeviceID = device.deviceid;
            label1.Text = this.device.name + " " + DateTime.Now.ToString();
            devname.Text = this.device.name;
            Denablelabel.Image = this.device.dawleEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            DstartupLabel.Image = this.device.dawleStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Menablelabel.Image = this.device.moteurEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            MstartupLabel.Image = this.device.moteurStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Senablelabel.Image = this.device.solarEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            SstartupLabel.Image = this.device.solarStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            if (this.device.alarm.status == true)
            {
                label53.Text = this.device.alarm.status ? "On" : "Off";
                label55.Text = this.device.alarm.starttime.ToString("MM/dd || hh:mm");
                label56.Text = this.device.alarm.endtime.ToString("MM/dd || hh:mm");
                label54.Text = this.device.alarm.startstatus ? "On" : "Off";
                label51.Text = this.device.alarm.endstatus ? "On" : "Off";
            }
            if (this.device.timer.status == true)
            {
                label62.Text = this.device.timer.status ? "On" : "Off";
                label63.Text = this.device.timer.time.ToString() + " " + this.device.timer.timeMode.ToString();
                label60.Text = this.device.timer.onoff ? "On" : "Off";
                label59.Text = this.device.timer.starttime.ToString("( hh:mm )");
            }
            if (this.device.dailyalarm.status == true)
            {
                label35.Text = this.device.dailyalarm.status ? "On" : "Off";
                label36.Text = this.device.dailyalarm.startstatus ? "On" : "Off";
                label37.Text = this.device.dailyalarm.starttime.ToString("hh:mm:ss");
                label33.Text = this.device.dailyalarm.endstatus ? "On" : "Off";
                label38.Text = this.device.dailyalarm.endtime.ToString("hh:mm:ss");
                label41.Text = this.device.dailyalarm.DayName;
                if (this.device.dailyalarm.elecstate == ElecStates.Dawle)
                {
                    label44.Text = "Dawle";
                }
                if (this.device.dailyalarm.elecstate == ElecStates.Motor)
                {
                    label44.Text = "Motor";
                }
                if (this.device.dailyalarm.elecstate == ElecStates.Solar)
                {
                    label44.Text = "Solar";
                }
            }
            if (this.device.alarm.status == false)
            {
                label53.Text = "";
                label55.Text = "";
                label56.Text = "";
                label54.Text = "";
                label51.Text = "";
            }
            if (this.device.timer.status == false)
            {
                label62.Text = "";
                label63.Text = "";
                label60.Text = "";
                label59.Text = "";
            }
            if (this.device.dailyalarm.status == false)
            {
                label35.Text = "";
                label36.Text = "";
                label37.Text = "";
                label33.Text = "";
                label38.Text = "";
                label41.Text = "";
                label44.Text = "";
            }
            clicksall(devices);
            devxMax.Text = Convert.ToString(this.device.area.xMax);
            devxMin.Text = Convert.ToString(this.device.area.xMin);
            devyMax.Text = Convert.ToString(this.device.area.yMax);
            devyMin.Text = Convert.ToString(this.device.area.yMin);
            savedetails(devices, this.device,mainform);
            clickeditlabel(mainform);
            Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void Editdevice_Load(object sender, EventArgs e)
        {

        }
        private void savedetails(List<Device> devices, Device device,Mainform mainform)
        {
            saveall.Click += new EventHandler((sender, e) => Savedevice_Click(sender, e, devices, device,mainform));
        }
        private void Savedevice_Click(object sender, EventArgs e, List<Device> devices, Device device,Mainform mainform)
        {
            //if (comboBox1.SelectedIndex > -1)
            //{
            //Device dev = devices.Find(device => device.deviceid == comboBox1.SelectedIndex);
            this.device = device;
            device.name = devname.Text;
            device.area.xMax = Convert.ToInt32(devxMax.Text);
            device.area.xMin = Convert.ToInt32(devxMin.Text);
            device.area.yMax = Convert.ToInt32(devyMax.Text);
            device.area.yMin = Convert.ToInt32(devyMin.Text);
            Save_devices(devices);
            label64.Visible = true;
            timerHideLabel.Interval = 2000; // Five seconds.
            timerHideLabel.Tick += TimerHideLabel_Tick;
            timerHideLabel.Start();
            if (mainform.currentElecState == ElecStates.Dawle)
            {
                if (device.dawleEnable == true)
                {
                    device.area.areaLabel.Enabled = true;
                }
            }
            else if (mainform.currentElecState == ElecStates.Motor)
            {
                if (device.moteurEnable == true)
                {
                    device.area.areaLabel.Enabled = true;
                }
            }
            else if (mainform.currentElecState == ElecStates.Solar)
            {
                if (device.solarEnable == true)
                {
                    device.area.areaLabel.Enabled = true;
                }
            }
            updateAreas(device);
        }
        private void Save_devices(List<Device>devices)
        {
            string strResulatJson = JsonConvert.SerializeObject(devices);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\AreaInfo.json", strResulatJson);
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            label64.Visible = false;

            timerHideLabel.Stop();
        }
        private void clickeditlabel(Mainform mainform)
        {
            editlabelPos.Click += new EventHandler((sender, e) => editlabel_Click(sender, e, mainform));
        }

        private void editlabel_Click(object sender, EventArgs e, Mainform mainform)
        {
            mainform.editlabelPos = true;
            this.Close();
        }

        private void updateAreas(Device device)
        {
            device.area.areaLabel.Location = new System.Drawing.Point(device.area.xMin, device.area.yMin);
            device.area.areaLabel.Size = new System.Drawing.Size(device.area.xMax - device.area.xMin, device.area.yMax - device.area.yMin);
            device.area.labelCurrentValue.Location = new System.Drawing.Point((device.area.xMax + device.area.xMin) / 2 - 35, (device.area.yMax + device.area.yMin) / 2 + 25);
            device.area.areaLabel.Text = device.name;
        }

        private void clicksall(List<Device> devices)
        {
            Denablelabel.Click += new EventHandler((sender, e) => Denablelabel_Click(sender, e, devices));
            DstartupLabel.Click += new EventHandler((sender, e) => DstartupLabel_Click(sender, e, devices));
            Menablelabel.Click += new EventHandler((sender, e) => Menablelabel_Click(sender, e, devices));
            MstartupLabel.Click += new EventHandler((sender, e) => MstartupLabel_Click(sender, e, devices));
            Senablelabel.Click += new EventHandler((sender, e) => Senablelabel_Click(sender, e, devices));
            SstartupLabel.Click += new EventHandler((sender, e) => SstartupLabel_Click(sender, e, devices));
        }
        private void Denablelabel_Click(object sender, EventArgs e,List<Device>devices)
        {
            device.dawleEnable = !device.dawleEnable;
            Denablelabel.Image = this.device.dawleEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Save_devices(devices);

        }

        private void DstartupLabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            device.dawleStartup = !device.dawleStartup;
            DstartupLabel.Image = this.device.dawleStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Save_devices(devices);
        }

        private void Menablelabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            device.moteurEnable = !device.moteurEnable;
            Menablelabel.Image = this.device.moteurEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Save_devices(devices);
        }

        private void MstartupLabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            device.moteurStartup = !device.moteurStartup;
            MstartupLabel.Image = this.device.moteurStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Save_devices(devices);
        }

        private void Senablelabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            device.solarEnable = !device.solarEnable;
            Senablelabel.Image = this.device.solarEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Save_devices(devices);

        }

        private void SstartupLabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            device.solarStartup = !device.solarStartup;
            SstartupLabel.Image = this.device.solarStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Save_devices(devices);
        }

        private void Label10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
