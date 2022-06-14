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
    public partial class detailform : Form
    {
        public Action<Device> deviceToSave;
        public List<Point> points;
        private Device device;
        private Mainform mainform;
        //private Displayform Frm2 = new Displayform();
        public detailform(Device device, List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            InitializeComponent();
            deletedailyalarm(devices, rows, mainform);
            this.device = device;
            this.mainform = mainform;
            backGroundrun.Text = "";
            label1.Text = this.device.name;
            label2.Text = this.device.status ? "On" : "Off";
            label4.Text = this.device.alarm.status ? "On" : "Off";
            label3.Text = this.device.timer.status ? "On" : "Off";
            label5.Text = this.device.alarm.starttime.ToString("MM/dd || hh:mm");
            label6.Text = this.device.alarm.endtime.ToString("MM/dd || hh:mm");
            label7.Text = this.device.alarm.startstatus ? "On" : "Off";
            label8.Text = this.device.alarm.endstatus ? "On" : "Off";
            label9.Text = this.device.timer.time.ToString() + " " + this.device.timer.timeMode.ToString();
            label10.Text = this.device.timer.onoff ? "On" : "Off";
            label22.Text = DateTime.Now.ToString();
            label14.Text = this.device.timer.starttime.ToString("( hh:mm )");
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
            string addBack = "";
            if (mainform.stopspecificBackgroundworker_Alarm)
            {
                addBack += "Alarm";

            }
            if (mainform.stopspecificBackgroundworker_DailyAlarm)
            {
                if (addBack == "")
                {
                    addBack += "DailyAlarm";
                }
                else
                {
                    addBack += ", DailyAlarm";
                }
            }
            if (mainform.stopspecificBackgroundworker_Timer)
            {
                if (addBack == "")
                {
                    addBack += "Timer";
                }
                else
                {
                    addBack += ", Timer";
                }
            }
            if (addBack != "")
                backGroundrun.Text = addBack + " running";
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            //Displayform showdisplay = new Displayform();
            //showdisplay.ShowDialog();
            Form form = Application.OpenForms.Cast<Form>().Where(x => x.Name == "Displayform").FirstOrDefault();
            form.Activate();
            form.Visible = true;
            this.Close();
        }

        private void Label22_Click(object sender, EventArgs e)
        {

        }

        private void Label25_Click(object sender, EventArgs e)
        {

        }

        private void Detailform_Load(object sender, EventArgs e)
        {

        }
        private void deletedailyalarm(List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            button2.Click += new EventHandler((sender, e) => Button2_Click(sender, e, devices, rows, mainform));
        }
        private void Button2_Click(object sender, EventArgs e, List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            this.Close();
            ControlP form = new ControlP(devices, rows, mainform);
            form.ShowDialog();
            Device dev = devices.Where(device => device.dailyalarm.status == true).FirstOrDefault();
            if (dev != null)
            {
                mainform.label23.Visible = true;
            }
            else
            {
                mainform.label23.Visible = false;
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {

        }

        private void BackGroundrun_Click(object sender, EventArgs e)
        {
            string addBack = "";
            if (mainform.stopspecificBackgroundworker_Alarm)
            {
                addBack += "Alarm";

            }
            if (mainform.stopspecificBackgroundworker_DailyAlarm)
            {
                if (addBack == "")
                {
                    addBack += "DailyAlarm";
                }
                else
                {
                    addBack += ", DailyAlarm";
                }
            }
            if (mainform.stopspecificBackgroundworker_Timer)
            {
                if (addBack == "")
                {
                    addBack += "Timer";
                }
                else
                {
                    addBack += ", Timer";
                }
            }
            backGroundrun.Text = addBack + " running";
        }
    }
}
