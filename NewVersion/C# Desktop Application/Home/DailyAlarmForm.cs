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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class DailyAlarmForm : Form
    {
        private Mainform mainform;
        public DailyAlarmForm(List<Device> devices, List<Logsrow> rows,Mainform mainform)
        {
            InitializeComponent();
            this.mainform = mainform;
            groupBox3.Visible = true;
            exitdailyalarm.MouseEnter += Exitdailyalarm_MouseEnter;
            exitdailyalarm.MouseLeave += Exitdailyalarm_MouseLeave;
            //label3.Text = DateTime.Now.ToString();
            startalarm.Text = DateTime.Now.ToString("T");
            endalarm.Text = DateTime.Now.ToString("T");
            labelclick(devices, rows);
            deletedailyalarm(devices);
            System.Object[] ItemObject = new System.Object[devices.Count];
            for (int i = 0; i <= devices.Count - 1; i++)
            {
                Device dev = devices.Find(device => device.deviceid == i);
                ItemObject[i] = dev.name;
            }
            comboBox1.Items.AddRange(ItemObject);
        }

        private void Exitdailyalarm_MouseLeave(object sender, EventArgs e)
        {
            exitdailyalarm.ForeColor = Color.Black;
        }

        private void Exitdailyalarm_MouseEnter(object sender, EventArgs e)
        {
            exitdailyalarm.ForeColor = Color.Red;
        }

        private void labelclick(List<Device> devices, List<Logsrow> rows)
        {
            savedaily.Click += new EventHandler((sender, e) => Adddaily(sender, e, devices, rows));
        }
        private void deletedailyalarm(List<Device> devices)
        {
            deletedaily.Click += new EventHandler((sender, e) => Deletedaily_Click(sender, e, devices));
        }




        private void Adddaily(object sender, EventArgs e, List<Device> devices, List<Logsrow> rows)
        {
            var combobox = comboBox1.FindStringExact(comboBox1.Text);
            string Dayname = "";
            bool onoffchecked = false;
            int elecstate = -1;
            //deletedaily_click(sender,e,devices);
            Device dev = devices.Where(device => device.deviceid == combobox).FirstOrDefault();

            if (combobox > -1)
            {
                dev.dailyalarm.DayName = "";
                Save_Devices(devices);

                dev.dailyalarm.status = true;
                dev.dailyalarm.starttime = Convert.ToDateTime(startalarm.Text);
                dev.dailyalarm.endtime = Convert.ToDateTime(endalarm.Text);
                if (!Oncheckbox.Checked && !offcheckbox.Checked)
                {
                    MessageBox.Show("Please select On or Off");
                    onoffchecked = false;
                }
                if (Oncheckbox.Checked && offcheckbox.Checked)
                {
                    MessageBox.Show("Please select one On or Off");
                    onoffchecked = false;
                }
                if (Dayname == null)
                {
                    MessageBox.Show("Please select a day atleast");
                }
                if (MotorCheckbox.Checked && Dawlebox.Checked || Dawlebox.Checked && Solarbox.Checked || MotorCheckbox.Checked && Solarbox.Checked)
                {
                    MessageBox.Show("Please select one mode only");
                }
                if (Oncheckbox.Checked)
                {
                    dev.dailyalarm.startstatus = true;
                    dev.dailyalarm.endstatus = false;
                    onoffchecked = true;
                }
                if (offcheckbox.Checked)
                {
                    dev.dailyalarm.startstatus = false;
                    dev.dailyalarm.endstatus = true;
                    onoffchecked = true;
                }
                if (Mondaybox.Checked)
                {
                    Dayname += " Monday";
                }
                if (Tuesdaybox.Checked)
                {
                    Dayname += " Tuesday";
                }
                if (WednesdayBox.Checked)
                {
                    Dayname += " Wednesday";
                }
                if (Thursdaybox.Checked)
                {
                    Dayname += " Thursday";
                }
                if (Fridaybox.Checked)
                {
                    Dayname += " Friday";
                }
                if (Saturdaybox.Checked)
                {
                    Dayname += " Saturday";
                }
                if (SundayBox.Checked)
                {
                    Dayname += " Sunday";
                }
                if (onedaybox.Checked)
                {
                    Dayname += "Today";
                }
                if (MotorCheckbox.Checked)
                {
                    elecstate = ElecStates.Motor;
                    if (!dev.moteurEnable)
                    {
                        MessageBox.Show(dev.name + " is disabled on Motor");
                    }
                }
                if (Dawlebox.Checked)
                {
                    elecstate = ElecStates.Motor;
                    if (!dev.dawleEnable)
                    {
                        MessageBox.Show(dev.name + " is disabled on Dawle");
                    }
                }
                if (Solarbox.Checked)
                {
                    elecstate = ElecStates.Solar;
                    if (!dev.solarEnable)
                    {
                        MessageBox.Show(dev.name + " is disabled on Solar");
                    }
                }

                if (onoffchecked == true && Dayname != null)
                {
                    dev.dailyalarm.elecstate = elecstate;
                    dev.dailyalarm.DayName = Dayname;
                    dev.ChangeDeviceStatus_DailyAlarm = false;
                    //dev.ChangeDeviceStatusSecond_DailyAlarm = false;
                    Save_Devices(devices);
                    label6.Text = "Saved";
                    label6.Visible = true;
                    timerHideLabel.Interval = 2000; // Five seconds.
                    timerHideLabel.Tick += TimerHideLabel_Tick;
                    timerHideLabel.Start();
                    if (mainform.stopspecificBackgroundworker_DailyAlarm)
                    {
                        mainform.stopspecificBackgroundworker_DailyAlarm = false;
                        mainform.notactive = false;
                        object[] parametersDailyalarm = new object[] { devices, mainform.isClosing };
                        mainform.backgroundWorkerDailyalarm.RunWorkerAsync(parametersDailyalarm);
                    }
                    mainform.notactive = false;
                    if (rows == null)
                    {
                        rows = new List<Logsrow>();
                    }
                    rows.Add(new Logsrow()
                    {
                        datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                        name = dev.name,
                        action = "Daily Alarm",
                        value = dev.dailyalarm.starttime + " => " + dev.dailyalarm.endtime,
                        status = (dev.dailyalarm.startstatus ? "On" : "Off") + " => " + (dev.dailyalarm.endstatus ? "On" : "Off"),
                    });
                    Save_Logs(rows);
                }
            }
        }
        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            label6.Visible = false;
            timerHideLabel.Stop();
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();

        private void Save_Logs(List<Logsrow> rows)
        {
            string strResulatJson = JsonConvert.SerializeObject(rows);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\LogsRows.json", strResulatJson);
        }
        private void Save_Devices(List<Device> devices)
        {
            string strResulatJson = JsonConvert.SerializeObject(devices);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\AreaInfo.json", strResulatJson);
        }
        private void DailyAlarmForm_Load(object sender, EventArgs e)
        {

        }

        private void Savedaily_Click(object sender, EventArgs e)
        {

        }

        private void One_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{1}");
        }

        private void Three_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{3}");
        }

        private void Doubledot_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{:}");
        }

        private void Zero_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{0}");
        }

        private void Slash_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{/}");
        }

        private void Am_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{A}");
            SendKeys.Send("{M}");
        }

        private void Pm_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{P}");
            SendKeys.Send("{M}");
        }

        private void Nine_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{9}");
        }

        private void Six_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{6}");
        }

        private void Two_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{2}");
        }

        private void Eight_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{8}");
        }

        private void Seven_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{7}");
        }

        private void Four_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{4}");
        }

        private void Dot_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{BACKSPACE}");
        }

        private void Enter_Click(object sender, EventArgs e)
        {
        }

        private void Five_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{5}");
        }
        private void Label5_Click(object sender, EventArgs e)
        {
            SendKeys.Send(" ");
        }

        private void SelectAllbox_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void selectallbox_Click(object sender, EventArgs e)
        {
            if (SelectAllbox.Checked)
            {
                Mondaybox.Checked = true;
                Tuesdaybox.Checked = true;
                WednesdayBox.Checked = true;
                Thursdaybox.Checked = true;
                Fridaybox.Checked = true;
                Saturdaybox.Checked = true;
                SundayBox.Checked = true;
                onedaybox.Checked = false;
            }
            else
            {
                Mondaybox.Checked = false;
                Tuesdaybox.Checked = false;
                WednesdayBox.Checked = false;
                Thursdaybox.Checked = false;
                Fridaybox.Checked = false;
                Saturdaybox.Checked = false;
                SundayBox.Checked = false;
                onedaybox.Checked = false;
            }
        }

        private void Offcheckbox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Oncheckbox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Exitdailyalarm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Deletedaily_Click(object sender, EventArgs e, List<Device> devices)
        {
            var combobox = comboBox1.FindStringExact(comboBox1.Text);
            Device dev = devices.Where(device => device.deviceid == combobox).FirstOrDefault();
            if (combobox > -1)
            {
                dev.dailyalarm.status = false;
                dev.dailyalarm.starttime = new DateTime();
                dev.dailyalarm.startstatus = false;
                dev.dailyalarm.endtime = new DateTime();
                dev.dailyalarm.endstatus = false;
                dev.dailyalarm.DayName = "";
                dev.dailyalarm.elecstate = -1;
                Save_Devices(devices);
                label6.Text = "Deleted";
                label6.Visible = true;
                timerHideLabel.Interval = 2000; // Five seconds.
                timerHideLabel.Tick += TimerHideLabel_Tick;
                timerHideLabel.Start();
            }
        }

        private void Onedaybox_Click(object sender, EventArgs e)
        {
            if (onedaybox.Checked)
            {
                Mondaybox.Checked = false;
                Tuesdaybox.Checked = false;
                WednesdayBox.Checked = false;
                Thursdaybox.Checked = false;
                Fridaybox.Checked = false;
                Saturdaybox.Checked = false;
                SundayBox.Checked = false;
                SelectAllbox.Checked = false;
            }

        }
    }
}
