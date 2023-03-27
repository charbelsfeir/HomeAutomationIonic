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
    public partial class ControlP : Form
    {
        private List<Device> devices;
        private List<Logsrow> rows;
        public Action<Device> deviceToSave;
        public List<Point> points;
        public Action<Device> timerToShow;
        private DateTime EventDate { get; set; }
        private DateTime AlarmDate { get; set; }
        private Mainform mainform;
        private Device device;

        public ControlP(List<Device> devices, List<Logsrow> rows, Mainform mainform, Device device)
        {
            this.devices = devices;
            this.rows = rows;
            this.mainform = mainform;
            if (device != null)
            {
                this.device = device;
            }
            InitializeComponent();
            label8.Text = DateTime.Now.ToString("hh:mm:ss tt");
            label9.Text = DateTime.Now.ToLongDateString();
            startalarm.Text = DateTime.Now.ToString();
            endalarm.Text = DateTime.Now.ToString();
            groupBox3.Visible = false;
            int xlocation = 65;
            //this.Height = 403;
            Delete_TimerAlarm(rows);
            int ylocation = 195;
            savealarms(rows);
            savetimers(rows);
            savedaily(rows);
            deviceannounce.BackColor = Color.Black;
            deviceannounce.Visible = false;
            this.devices.ForEach(deviceSel =>
            {

                deviceSel.deviceRadiobtn = new RadioButton();
                deviceSel.deviceRadiobtn.AutoSize = false;
                deviceSel.deviceRadiobtn.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                deviceSel.deviceRadiobtn.Location = new System.Drawing.Point(xlocation, ylocation);
                deviceSel.deviceRadiobtn.Size = new System.Drawing.Size(114, 24);
                deviceSel.deviceRadiobtn.TabIndex = 58;
                deviceSel.deviceRadiobtn.TabStop = true;
                deviceSel.deviceRadiobtn.Text = deviceSel.name;
                deviceSel.deviceRadiobtn.UseVisualStyleBackColor = true;
                deviceSel.deviceRadiobtn.Visible = true;
                deviceSel.deviceRadiobtn.Checked = false;
                if (deviceSel.deviceid < 4)
                {
                    deviceSel.deviceRadiobtn.Location = new System.Drawing.Point(xlocation, ylocation);
                    xlocation += 139;

                }
                else if (deviceSel.deviceid >= 4 && deviceSel.deviceid <= 7)
                {
                    xlocation -= 139;
                    int ylocations = ylocation + 26;
                    deviceSel.deviceRadiobtn.Location = new System.Drawing.Point(xlocation, ylocations);
                }
                else if (deviceSel.deviceid >= 8 && deviceSel.deviceid <= 12)
                {
                    int eighty = ylocation + 52;
                    deviceSel.deviceRadiobtn.Location = new System.Drawing.Point(xlocation, eighty);
                    xlocation += 139;
                }
                this.Controls.Add(deviceSel.deviceRadiobtn);
            });
        }

        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer timerHideLabel2 = new System.Windows.Forms.Timer();

        private void ControlP_Load(object sender, EventArgs e)
        {

        }


        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void CheckBox11_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void RichTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void Hourbox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void RichTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void RichTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label8_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Label9_Click(object sender, EventArgs e)
        {

        }


        private void Refalarm_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void Save_TimerAlarm()
        {
            //var weatherpath = new FileInfo(@"Weather.json").Directory.FullName;
            string strResulatJson = JsonConvert.SerializeObject(devices);
            //File.WriteAllText("D:\\shared\\C# Desktop Application\\AreaInfo.json", strResulatJson);
            File.WriteAllText("C:\\automat\\C# Desktop Application\\AreaInfo.json", strResulatJson);
            //File.WriteAllText(@"AreaInfo.json", strResulatJson);
        }
        private void Save_Logs(List<Logsrow> rows)
        {
            string strResulatJson = JsonConvert.SerializeObject(rows);
            //File.WriteAllText("D:\\shared\\C# Desktop Application\\LogsRows.json", strResulatJson);
            File.WriteAllText("C:\\automat\\C# Desktop Application\\LogsRows.json", strResulatJson);
        }
        public void Alarm(List<Device> devices, List<Logsrow> rows)
        {
            this.devices = devices;
            try
            {
                this.devices.ForEach(device =>
                {
                    if (device.deviceRadiobtn.Checked == true)
                    {
                        if (device.area.areaLabel.Enabled == true)
                        {
                            if (on.Checked == true)
                            {
                                device.alarm.status = true;
                                device.alarm.startstatus = true;
                                device.alarm.endstatus = false;
                                if (Convert.ToDateTime(startalarm.Text) < Convert.ToDateTime(endalarm.Text))
                                {
                                    if (Convert.ToDateTime(startalarm.Text) > new DateTime())
                                    {
                                        device.alarm.starttime = Convert.ToDateTime(startalarm.Text);
                                        device.alarm.endtime = Convert.ToDateTime(endalarm.Text);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Start Date-Time must be higher than the current Date-Time");
                                    }
                                }
                            }
                            else if (off.Checked == true)
                            {

                                device.alarm.status = true;
                                device.alarm.startstatus = false;
                                device.alarm.endstatus = true;
                                if (Convert.ToDateTime(startalarm.Text) < Convert.ToDateTime(endalarm.Text))
                                {
                                    if (Convert.ToDateTime(startalarm.Text) > new DateTime())
                                    {
                                        device.alarm.starttime = Convert.ToDateTime(startalarm.Text);
                                        device.alarm.endtime = Convert.ToDateTime(endalarm.Text);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Start Date-Time must be higher than the current Date-Time");
                                    }
                                }
                            }
                            else if (on.Checked == false && off.Checked == false)
                            {
                                MessageBox.Show("Select Status ( ON or OFF)");
                            }
                            else if (on.Checked == true && off.Checked == true)
                            {
                                MessageBox.Show("Select ONLY one Status ( ON or OFF)");
                            }
                            if (device.alarm.status == true)
                            {
                                label6.Text = "Saved";
                                if (mainform.stopspecificBackgroundworker_Alarm)
                                {
                                    mainform.stopspecificBackgroundworker_Alarm = false;
                                    object[] alarmparameters = new object[] { devices, mainform.isClosing };
                                    mainform.backgroundWorkers.RunWorkerAsync(alarmparameters);

                                }
                                mainform.notactive = false;
                                label6.Visible = true;
                                timerHideLabel.Interval = 2000; // Five seconds.
                                timerHideLabel.Tick += TimerHideLabel_Tick;
                                timerHideLabel.Start();
                                deviceannounce.Visible = true;
                                EventDate = Convert.ToDateTime(startalarm.Text);
                                TimeSpan remaining = EventDate - DateTime.Now;

                                AlarmDate = Convert.ToDateTime(endalarm.Text);
                                TimeSpan endremaining = AlarmDate - DateTime.Now;
                                //this.Height = 437;
                                if (remaining.Hours > 0)
                                {
                                    // device.area.areaLabel.Text = device.name + "\nStart Alarm: " + remaining.Hours + ":" + remaining.Minutes + " Hours";
                                    deviceannounce.Text = device.name + " will turn " + (device.alarm.startstatus ? "ON" : "OFF") + " after " + remaining.Hours + ":" + remaining.Minutes + " Hours" + " and will turn " + (device.alarm.endstatus ? "ON" : "OFF") + " after " + endremaining.Hours + ":" + endremaining.Minutes + " Hours";
                                }
                                else if (remaining.Minutes > 0)
                                {
                                    //  device.area.areaLabel.Text = device.name + "\nStart Alarm: " + remaining.Minutes + ":" + remaining.Seconds + " Minutes";
                                    if (endremaining.Hours > 0)
                                    {
                                        deviceannounce.Text = device.name + " will turn " + (device.alarm.startstatus ? "ON" : "OFF") + " after " + remaining.Minutes + ":" + remaining.Seconds + " Minutes" + " and will turn " + (device.alarm.endstatus ? "ON" : "OFF") + " after " + endremaining.Hours + ":" + endremaining.Minutes + " Hours";
                                    }
                                    else if (endremaining.Minutes > 0)
                                    {
                                        deviceannounce.Text = device.name + " will turn " + (device.alarm.startstatus ? "ON" : "OFF") + " after " + remaining.Minutes + ":" + remaining.Seconds + " Minutes" + " and will turn " + (device.alarm.endstatus ? "ON" : "OFF") + " after " + endremaining.Minutes + ":" + endremaining.Seconds + " Minutes";

                                    }
                                }
                                else if (remaining.Minutes <= 0)
                                {
                                    //device.area.areaLabel.Text = device.name + "\nStart Alarm: " + remaining.Seconds + " Seconds";
                                    if (endremaining.Hours > 0)
                                    {
                                        deviceannounce.Text = device.name + " will turn " + (device.alarm.startstatus ? "ON" : "OFF") + " after " + remaining.Seconds + " Seconds" + " and will turn " + (device.alarm.endstatus ? "ON" : "OFF") + " after " + endremaining.Hours + ":" + endremaining.Minutes + " Hours";

                                    }
                                    else if (endremaining.Minutes > 0)
                                    {
                                        deviceannounce.Text = device.name + " will turn " + (device.alarm.startstatus ? "ON" : "OFF") + " after " + remaining.Seconds + " Seconds" + " and will turn " + (device.alarm.endstatus ? "ON" : "OFF") + " after " + endremaining.Minutes + ":" + endremaining.Seconds + " Minutes";

                                    }
                                    else if (endremaining.Minutes <= 0)
                                    {
                                        deviceannounce.Text = device.name + " will turn " + (device.alarm.startstatus ? "ON" : "OFF") + " after " + remaining.Seconds + " Seconds" + " and will turn " + (device.alarm.endstatus ? "ON" : "OFF") + " after " + endremaining.Seconds + " Seconds";

                                    }
                                }
                                timerHideLabel2.Interval = 8000; // Five seconds.
                                timerHideLabel2.Tick += TimerHideLabel_Tick2;
                                timerHideLabel2.Start();
                                // device.area.areaLabel.Text = device.name + "\nAlarm : " + (device.alarm.status ? "On" : "Off");
                                if (rows == null)
                                {
                                    rows = new List<Logsrow>();
                                }
                                rows.Add(new Logsrow()
                                {
                                    datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                                    name = device.name,
                                    action = "Alarm",
                                    value = device.alarm.starttime + " => " + device.alarm.endtime,
                                    status = (device.alarm.startstatus ? "On" : "Off") + " => " + (device.alarm.endstatus ? "On" : "Off")
                                });
                                Save_Logs(rows);
                            }

                        }
                        else
                        {
                            MessageBox.Show(device.name + " is disabled");
                        }
                    }
                });
                Save_TimerAlarm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check date-time : " + ex.Message);
            }
        }
        public void Timer(List<Device> devices, List<Logsrow> rows)
        {
            DateTime theDate = DateTime.Now;
            string result;
            int i = Convert.ToInt32(Timerbox.Text);
            this.devices = devices;
            this.devices.ForEach(device =>
            {

                if (device.deviceRadiobtn.Checked == true)
                {
                    if (device.area.areaLabel.Enabled == true)
                    {
                        if (on.Checked == true)
                        {
                            if (device.status == false)
                            {
                                device.timer.status = true;
                                device.timer.onoff = true;
                                if (hourbox.Checked == true)
                                {
                                    theDate = theDate + new TimeSpan(i - 1, 60, 0);
                                    result = theDate.ToString("G");
                                    device.timer.time = i;
                                    device.timer.timeMode = "hours";
                                    device.timer.starttime = Convert.ToDateTime(DateTime.Now.ToString("hh: mm:ss"));
                                    device.timer.endtime = Convert.ToDateTime(result);

                                }
                                else if (Minutebox.Checked == true)
                                {
                                    theDate = theDate + new TimeSpan(0, i - 1, 60);
                                    result = theDate.ToString("G");
                                    device.timer.time = i;
                                    device.timer.timeMode = "min";
                                    device.timer.starttime = Convert.ToDateTime(DateTime.Now.ToString("hh: mm:ss"));
                                    device.timer.endtime = Convert.ToDateTime(result);

                                }
                                else if (hourbox.Checked == false && Minutebox.Checked == false)
                                {
                                    MessageBox.Show("Select Time Mode");
                                }
                                else if (hourbox.Checked == true && Minutebox.Checked == true)
                                {
                                    MessageBox.Show("Select ONLY one Time Mode");
                                }

                            }
                            else
                            {
                                MessageBox.Show(device.name + " is ON");
                            }
                        }

                        if (off.Checked == true)
                        {
                            if (device.status == true)
                            {
                                device.timer.status = true;
                                device.timer.onoff = false;
                                if (hourbox.Checked == true)
                                {

                                    theDate = theDate + new TimeSpan(i - 1, 60, 0);
                                    result = theDate.ToString("G");
                                    device.timer.time = i;
                                    device.timer.timeMode = "hour";
                                    device.timer.starttime = Convert.ToDateTime(DateTime.Now.ToString("hh: mm:ss"));
                                    device.timer.endtime = Convert.ToDateTime(result);
                                }
                                else if (Minutebox.Checked == true)
                                {
                                    theDate = theDate + new TimeSpan(0, i - 1, 60);
                                    result = theDate.ToString("G");
                                    device.timer.time = i;
                                    device.timer.timeMode = "min";
                                    device.timer.starttime = Convert.ToDateTime(DateTime.Now.ToString("hh: mm:ss"));
                                    device.timer.endtime = Convert.ToDateTime(result);
                                }
                                else if (hourbox.Checked == false && Minutebox.Checked == false)
                                {
                                    MessageBox.Show("Select Time Mode");
                                }
                                else if (hourbox.Checked == true && Minutebox.Checked == true)
                                {
                                    MessageBox.Show("Select ONLY one Time Mode");
                                }


                            }
                            else if (on.Checked == false && off.Checked == false)
                            {
                                MessageBox.Show("Select Status ( ON or OFF)");
                            }
                            else if (on.Checked == true && off.Checked == true)
                            {
                                MessageBox.Show("Select ONLY one Status ( ON or OFF)");
                            }
                            else
                            {
                                MessageBox.Show(device.name + " is OFF");
                            }
                        }



                        if (device.timer.status == true)
                        {
                            // device.area.areaLabel.Text = device.name + "\nTimer : " + (device.timer.status ? "On" : "Off");
                            label6.Visible = true;
                            label6.Text = "Saved";
                            if (mainform.stopspecificBackgroundworker_Timer)
                            {
                                mainform.stopspecificBackgroundworker_Timer = false;
                                object[] parameters = new object[] { devices, mainform.isClosing };
                                mainform.backgroundWorker.RunWorkerAsync(parameters);
                            }
                            mainform.notactive = false;
                            timerHideLabel.Interval = 2000; // Five seconds.
                            timerHideLabel.Tick += TimerHideLabel_Tick;
                            timerHideLabel.Start();
                            deviceannounce.Visible = true;
                            //this.Height = 437;
                            deviceannounce.Text = device.name + " will turn " + (device.timer.onoff ? "ON" : "OFF") + " after " + device.timer.time + " " + device.timer.timeMode;
                            timerHideLabel2.Interval = 8000; // Five seconds.
                            timerHideLabel2.Tick += TimerHideLabel_Tick2;
                            timerHideLabel2.Start();
                            if (rows == null)
                            {
                                rows = new List<Logsrow>();
                            }
                            rows.Add(new Logsrow()
                            {
                                datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                                name = device.name,
                                action = "Timer",
                                value = device.timer.time + " " + device.timer.timeMode,
                                status = (device.status ? "On" : "Off") + " => " + (device.timer.onoff ? "On" : "Off")
                            });
                            Save_Logs(rows);
                        }
                    }
                    else
                    {
                        MessageBox.Show(device.name + " is disabled");
                    }
                }

            });
            Save_TimerAlarm();

        }

        private void TimerHideLabel_Tick2(object sender, EventArgs e)
        {
            deviceannounce.Visible = false;
            //this.Height = 403;
            timerHideLabel2.Stop();
        }

        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            label6.Visible = false;
            timerHideLabel.Stop();
        }
        private void savealarms(List<Logsrow> rows)
        {
            savealarm.Click += new EventHandler((sender, e) => Savealarm_Click(sender, e, rows));
        }
        private void savetimers(List<Logsrow> rows)
        {
            timerSave.Click += new EventHandler((sender, e) => TimerSave_Click(sender, e, rows));
        }
        private void savedaily(List<Logsrow> rows)
        {
            dailyalarm.Click += new EventHandler((sender, e) => Dailyalarm_Click(sender, e, rows));
        }
        private void Delete_TimerAlarm(List<Logsrow> rows)
        {
            deletetimeralarm.Click += new EventHandler((sender, e) => Deletetimeralarm_Click(sender, e, rows));
        }
        private void Savealarm_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            this.Alarm(devices, rows);
            groupBox3.Visible = false;
        }


        private void On_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Bedalarm_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Startalarm_TextChanged(object sender, EventArgs e)
        {

        }

        private void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void TimerSave_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            groupBox3.Visible = false;
            if (Timerbox.Text == "")
            {
                MessageBox.Show("Add Time");
            }
            else
            {
                this.Timer(devices, rows);
            }
        }

        private void Timerbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Minutebox_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void deleteAlarmsTimers(List<Logsrow> rows)
        {
            //this.devices = devices;
            Device device = devices.Where(dev => dev.deviceRadiobtn.Checked == true).FirstOrDefault();
            //this.devices.ForEach(device =>
            //{
            Debug.WriteLine("Timer " + device.timer.status);
            if (device.deviceRadiobtn.Checked == true)
            {
                //Timer
                if (device.timer.status == true)
                {

                    label6.Visible = true;
                    label6.Text = "Deleted";
                    timerHideLabel.Interval = 2000; // Five seconds.
                    timerHideLabel.Tick += TimerHideLabel_Tick;
                    timerHideLabel.Start();
                    if (rows == null)
                    {
                        rows = new List<Logsrow>();
                    }
                    rows.Add(new Logsrow()
                    {
                        datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                        name = device.name,
                        action = "Timer",
                        value = device.timer.time + " " + device.timer.timeMode,
                        status = "Deleted"
                    });
                    device.timer.status = false;
                    device.timer.starttime = new DateTime();
                    device.timer.onoff = false;
                    device.timer.time = 0;
                    device.timer.timeMode = "None";
                    device.timer.endtime = new DateTime();
                }
                //alarm
                if (device.alarm.status == true)
                {
                    label6.Visible = true;
                    label6.Text = "Deleted";
                    timerHideLabel.Interval = 2000; // Five seconds.
                    timerHideLabel.Tick += TimerHideLabel_Tick;
                    timerHideLabel.Start();
                    if (rows == null)
                    {
                        rows = new List<Logsrow>();
                    }
                    rows.Add(new Logsrow()
                    {
                        datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                        name = device.name,
                        action = "Alarm",
                        value = "Deleted",
                        status = "Deleted"
                    });
                    device.alarm.status = false;
                    device.alarm.startstatus = false;
                    device.alarm.starttime = new DateTime();
                    device.alarm.endstatus = false;
                    device.alarm.endtime = new DateTime();
                }
                device.area.areaLabel.Text = device.name;
            }
            //});
            Save_TimerAlarm();
        }
        private void Deletetimeralarm_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            this.deleteAlarmsTimers(rows);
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
            groupBox3.Visible = false;
        }

        private void Five_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{5}");
        }

        private void Endalarm_TextChanged(object sender, EventArgs e)
        {
            //groupBox3.Visible = true;
        }
        private bool startboxClicked = false;
        private bool EndboxClicked = false;
        private void textboxclicked(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;
            EndboxClicked = false;
            startboxClicked = true;
            //Size = new Size(676, 531);
            //CenterToScreen();
        }

        private void stoptextbox(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;
            EndboxClicked = true;
            startboxClicked = false;
            // Size = new Size(676, 531);
            // CenterToScreen();
        }

        private void timerbox(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = true;
            // Size = new Size(676, 531);
            // CenterToScreen();
        }

        private void minute_Click(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void hour_Click(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void off_Click(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void On_Click(object sender, MouseEventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void Label5_Click(object sender, EventArgs e)
        {
            SendKeys.Send(" ");
        }

        private void Dailyalarm_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            DailyAlarmForm form = new DailyAlarmForm(devices, rows, mainform);
            form.ShowDialog();
        }
        private DateTime alarmdatetime_Start;
        private DateTime alarmdatetime_End;
        private bool approvedAlarm = false;

        private void ListAlarm(List<Device> devices)
        {
            int first = -1;
            int second = -1;
            int third = -1;
            bool tempStartstatus = false;
            bool tempEndStatus = false;
            bool deny_alarm = false;
            //this.devices = devices;

            if (motorcheckbox.Checked)
            {
                second = 1;
            }

            if (solarCheckbox.Checked)
            {
                first = 0;
            }

            if (dawlecheckbox.Checked)
            {
                third = 2;
            }

            try
            {
                devices.ForEach(device =>
                {
                    if (device.deviceRadiobtn.Checked == true)
                    {
                        if (device.area.areaLabel.Enabled == true)
                        {

                            if (on.Checked == true)
                            {

                                if (Convert.ToDateTime(startalarm.Text) < Convert.ToDateTime(endalarm.Text))
                                {
                                    alarmdatetime_Start = Convert.ToDateTime(startalarm.Text);
                                    alarmdatetime_End = Convert.ToDateTime(endalarm.Text);
                                    device.alarms.ForEach(devalarm => {
                                        if(devalarm.starttime.ToString("HH:mm") == alarmdatetime_Start.ToString("HH:mm")|| devalarm.endtime.ToString("HH:mm") == alarmdatetime_End.ToString("HH:mm"))
                                        {
                                            deny_alarm = true;
                                        }
                                    });
                                    if (deny_alarm == false)
                                    {
                                        
                                        if (device.alarms == null)
                                        {
                                            device.alarms = new List<Alarm>();
                                        }
                                        device.alarms.Add(new Alarm()
                                        {
                                            AlarmID = device.alarms.Count(),
                                            status = true,
                                            startstatus = true,
                                            endstatus = false,
                                            starttime = alarmdatetime_Start,
                                            endtime = alarmdatetime_End,
                                            elecstate_first = first,
                                            elecstate_second = second,
                                            elecstate_third = third,
                                        });
                                        MessageBox.Show(device.alarms.Count().ToString());
                                        tempStartstatus = true;
                                        tempEndStatus = false;
                                        approvedAlarm = true;
                                    }
                                    else
                                    {
                                        approvedAlarm = false;
                                        MessageBox.Show("There is already an alarm on the same time, please add or remove 1 minute atleast.");
                                    }
                                }
                                else
                                {
                                    approvedAlarm = false;
                                    MessageBox.Show("Start Date-Time must be lower than the End Date-Time");
                                }
                                //if (approvedAlarm == true)
                                //{

                                //}
                            }
                            else if (off.Checked == true)
                            {
                                if (Convert.ToDateTime(startalarm.Text) < Convert.ToDateTime(endalarm.Text))
                                {
                                    alarmdatetime_Start = Convert.ToDateTime(startalarm.Text);
                                    alarmdatetime_End = Convert.ToDateTime(endalarm.Text);
                                    device.alarms.ForEach(devalarm =>
                                    {
                                        if (devalarm.starttime.ToString("HH:mm") == alarmdatetime_Start.ToString("HH:mm") || devalarm.endtime.ToString("HH:mm") == alarmdatetime_End.ToString("HH:mm"))
                                        {
                                            deny_alarm = true;
                                        }
                                    });
                                    if (deny_alarm == false)
                                    {
                                        if (device.alarms == null)
                                        {
                                            device.alarms = new List<Alarm>();
                                        }
                                        device.alarms.Add(new Alarm()
                                        {
                                            AlarmID = device.alarms.Count(),
                                            status = true,
                                            startstatus = false,
                                            endstatus = true,
                                            starttime = alarmdatetime_Start,
                                            endtime = alarmdatetime_End,
                                            elecstate_first = first,
                                            elecstate_second = second,
                                            elecstate_third = third,
                                        });
                                        MessageBox.Show(device.alarms.Count().ToString());
                                        tempStartstatus = false;
                                        tempEndStatus = true;
                                        approvedAlarm = true;
                                    }
                                    else
                                    {
                                        approvedAlarm = false;
                                        MessageBox.Show("There is already an alarm on the same time, please add or remove 1 minute atleast.");
                                    }
                                }
                                else
                                {
                                    approvedAlarm = false;
                                    MessageBox.Show("Start Date-Time must be lower than the End Date-Time");
                                }
                                //if (approvedAlarm == true)
                                //{

                                //}
                            }
                        }
                    }
                    else if (on.Checked == false && off.Checked == false)
                    {
                        MessageBox.Show("Select Status ( ON or OFF)");
                    }
                    if (approvedAlarm == true)
                    {
                        label6.Text = "Saved";
                        label6.Visible = true;
                        timerHideLabel.Interval = 2000; // Five seconds.
                        timerHideLabel.Tick += TimerHideLabel_Tick;
                        timerHideLabel.Start();

                        // device.area.areaLabel.Text = device.name + "\nAlarm : " + (device.alarm.status ? "On" : "Off");
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = device.name,
                            action = "Alarm",
                            value = alarmdatetime_Start.ToString("HH:mm") + " => " + alarmdatetime_End.ToString("HH:mm"),
                            status = (tempStartstatus ? "On" : "Off") + " => " + (tempEndStatus ? "On" : "Off")
                        });
                        Save_Logs(rows);
                    }

                    //else
                    //{
                    //    MessageBox.Show(device.name + " is disabled");
                    //}
                });
            }
            catch (Exception ex)
            {

            }
            Save_TimerAlarm();


        }
        private void AddAlarmbtn_Click(object sender, EventArgs e)
        {
            ListAlarm(devices);
        }

        private void Off_Click(object sender, EventArgs e)
        {
            on.Checked = false;
        }

        private void On_Click(object sender, EventArgs e)
        {
            off.Checked = false;
        }

        private void Minutebox_Click(object sender, EventArgs e)
        {
            hourbox.Checked = false;
        }

        private void Hourbox_Click(object sender, EventArgs e)
        {
            Minutebox.Checked = false;
        }

        private void Addnum_Click(object sender, EventArgs e)
        {
            DateTime olddate = new DateTime();
            DateTime newdate = new DateTime();

            if (startboxClicked)
            {
                if (selectType.Text == "Hour")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddHours(1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Day")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddDays(1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Minute")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddMinutes(1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Month")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddMonths(1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Year")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddYears(1);
                    startalarm.Text = newdate.ToString();
                }
            }
            else if (EndboxClicked)
            {
                if (selectType.Text == "Hour")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddHours(1);
                    endalarm.Text = newdate.ToString();

                }
                if (selectType.Text == "Minute")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddMinutes(1);
                    endalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Day")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddDays(1);
                    endalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Month")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddMonths(1);
                    endalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Year")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddYears(1);
                    endalarm.Text = newdate.ToString();
                }
            }
        }

        private void Removenum_Click(object sender, EventArgs e)
        {
            DateTime olddate = new DateTime();
            DateTime newdate = new DateTime();
            if (startboxClicked)
            {
                if (selectType.Text == "Hour")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddHours(-1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Minute")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddMinutes(-1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Day")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddDays(-1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Month")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddMonths(-1);
                    startalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Year")
                {
                    olddate = Convert.ToDateTime(startalarm.Text);
                    newdate = olddate.AddYears(-1);
                    startalarm.Text = newdate.ToString();
                }
            }
            else if (EndboxClicked)
            {
                if (selectType.Text == "Hour")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddHours(-1);
                    endalarm.Text = newdate.ToString();

                }
                if (selectType.Text == "Minute")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddMinutes(-1);
                    endalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Day")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddDays(-1);
                    endalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Month")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddMonths(-1);
                    endalarm.Text = newdate.ToString();
                }
                if (selectType.Text == "Year")
                {
                    olddate = Convert.ToDateTime(endalarm.Text);
                    newdate = olddate.AddYears(-1);
                    endalarm.Text = newdate.ToString();
                }
            }
        }

        private void EditAlarm_Click(object sender, EventArgs e)
        {
            _24Alarm form = new _24Alarm(devices, device, mainform);
            form.ShowDialog();

        }
    }
}
