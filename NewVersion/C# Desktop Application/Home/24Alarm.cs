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
    public partial class _24Alarm : Form
    {
        private List<Device> devices;
        private bool ChangeItem = false;

        private bool ChangeAlarmStatus = false;
        private bool ChangeStartStatusbool = false;
        private bool ChangeEndStatusbool = false;

        private bool ChangedSolarBox = false;
        private bool ChangedMotorBox = false;
        private bool ChangedDawleBox = false;

        private int SolarChanged;
        private int MotorChanged;
        private int DawleChanged;
        private Device device;
        private Mainform mainform;
        public _24Alarm(List<Device> devices, Device device, Mainform mainform)
        {
            this.devices = devices;
            InitializeComponent();
            groupBox1.Visible = false;
            savebtn.Enabled = false;
            this.mainform = mainform;
            this.MouseMove += _24Alarm_MouseMove;
            if (device == null)
            {
                System.Object[] ItemObject = new System.Object[devices.Count];
                for (int i = 0; i <= devices.Count - 1; i++)
                {
                    Device dev = devices.Find(deviceSearch => deviceSearch.deviceid == i);
                    ItemObject[i] = dev.name;
                }
                deviceNameCombo.Items.AddRange(ItemObject);
            }
            else
            {
                this.device = device;
                deviceNameCombo.Items.Add(device.name);
                deviceNameCombo.Text = device.name;
                Load_By_Name();
            }
        }

        private void _24Alarm_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.other_Form_MouseMove();
        }

        private void Load_By_Name()
        {
            if (device.alarms != null)
            {
                System.Object[] ItemObject = new System.Object[device.alarms.Count()];
                for (int i = 0; i <= device.alarms.Count() - 1; i++)
                {
                    var ListAlarms = device.alarms.Find(devalarm => devalarm.AlarmID == i);
                    ItemObject[i] = ListAlarms.AlarmID;
                }
                AlarmIDCombo.Items.AddRange(ItemObject);
                string AlarmMode = "";
                device.alarms.ForEach(Listalarm =>
                {
                    if (Listalarm.elecstate_first != -1)
                    {
                        AlarmMode = "Solar ";
                    }
                    if (Listalarm.elecstate_second != -1)
                    {
                        AlarmMode += "Motor ";
                    }
                    if (Listalarm.elecstate_third != -1)
                    {
                        AlarmMode += "Dawle";
                    }
                    dataGridView1.Rows.Add(Listalarm.AlarmID, Listalarm.starttime.ToString("HH:mm"), Listalarm.endtime.ToString("HH:mm"), Listalarm.status ? "ON" : "OFF", Listalarm.startstatus ? "ON" : "OFF", Listalarm.endstatus ? "ON" : "OFF", AlarmMode);
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Value.ToString().Contains("ON"))
                            {
                                cell.Style.ForeColor = Color.Green;
                                cell.Style.SelectionBackColor = Color.White;
                                cell.Style.SelectionForeColor = Color.Green;
                            }
                            if (cell.Value.ToString().Contains("OFF"))
                            {
                                cell.Style.ForeColor = Color.Red;
                                cell.Style.SelectionBackColor = Color.White;
                                cell.Style.SelectionForeColor = Color.Red;
                            }
                        }
                    }
                });
            }
        }
        private void _24Alarm_Load(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms.Cast<Form>().Where(x => x.Name == "Displayform").FirstOrDefault();
            if (form != null)
            {
                form.Activate();
                form.Visible = true;
            }
            this.Close();
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string AlarmMode = "";
            if (device == null)
            {
                //var combotwo = deviceNameCombo.FindStringExact(deviceNameCombo.Text);
                devices.ForEach(device =>
                {
                    if (device.name == deviceNameCombo.Text)
                    {
                        if (device.alarms != null)
                        {
                            System.Object[] ItemObject = new System.Object[device.alarms.Count()];
                            for (int i = 0; i <= device.alarms.Count() - 1; i++)
                            {
                                var ListAlarms = device.alarms.Find(devalarm => devalarm.AlarmID == i);
                                ItemObject[i] = ListAlarms.AlarmID;
                            }
                            AlarmIDCombo.Items.AddRange(ItemObject);
                            device.alarms.ForEach(Listalarm =>
                            {
                                AlarmMode = "";
                                if (Listalarm.elecstate_first != -1)
                                {
                                    AlarmMode = "Solar ";
                                }
                                if (Listalarm.elecstate_second != -1)
                                {
                                    AlarmMode += "Motor ";
                                }
                                if (Listalarm.elecstate_third != -1)
                                {
                                    AlarmMode += "Dawle";
                                }
                                dataGridView1.Rows.Add(Listalarm.AlarmID, Listalarm.starttime.ToString("HH:mm"), Listalarm.endtime.ToString("HH:mm"), Listalarm.status ? "ON" : "OFF", Listalarm.startstatus ? "ON" : "OFF", Listalarm.endstatus ? "ON" : "OFF", AlarmMode);
                                foreach (DataGridViewRow row in dataGridView1.Rows)
                                {
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        if (cell.Value.ToString().Contains("ON"))
                                        {
                                            cell.Style.ForeColor = Color.Green;
                                            cell.Style.SelectionBackColor = Color.White;
                                            cell.Style.SelectionForeColor = Color.Green;
                                        }
                                        if (cell.Value.ToString().Contains("OFF"))
                                        {
                                            cell.Style.ForeColor = Color.Red;
                                            cell.Style.SelectionBackColor = Color.White;
                                            cell.Style.SelectionForeColor = Color.Red;
                                        }
                                    }
                                }
                            });
                        }
                    }
                });
            }
            //else
            //{
            //    if (device.name == deviceNameCombo.Text)
            //    {

            //    }
            //}
        }

        private void AlarmIDCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //var combotwo = deviceNameCombo.FindStringExact(deviceNameCombo.Text);
            var comboone = AlarmIDCombo.FindStringExact(AlarmIDCombo.Text);
            groupBox1.Visible = true;
            if (device == null)
            {
                devices.ForEach(device =>
                {
                    if (device.name == deviceNameCombo.Text)
                    {
                        if (device.alarms != null)
                        {
                            var listAlarm = device.alarms.Where(alarm => alarm.AlarmID == comboone).FirstOrDefault();
                            if (listAlarm != null)
                            {
                                HourStarttime.Text = listAlarm.starttime.ToString("HH");
                                MinuteStarttime.Text = listAlarm.starttime.ToString("mm");
                                HourEndTime.Text = listAlarm.endtime.ToString("HH");
                                MinuteEndTime.Text = listAlarm.endtime.ToString("mm");
                                label10.Image = listAlarm.status ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
                                label11.Image = listAlarm.startstatus ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
                                label12.Image = listAlarm.endstatus ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
                                savebtn.Enabled = false;
                                label10.Text = listAlarm.status ? "ON" : "OFF";
                                label11.Text = listAlarm.startstatus ? "ON" : "OFF";
                                label12.Text = listAlarm.endstatus ? "ON" : "OFF";
                                ChangeAlarmStatus = listAlarm.status;
                                ChangeStartStatusbool = listAlarm.startstatus;
                                ChangeEndStatusbool = listAlarm.endstatus;
                                MotorChanged = listAlarm.elecstate_second;
                                SolarChanged = listAlarm.elecstate_first;
                                DawleChanged = listAlarm.elecstate_third;
                                HourStarttime.Click += HourStarttime_TextChanged;
                                MinuteStarttime.Click += MinuteStarttime_TextChanged;
                                HourEndTime.Click += HourEndTime_TextChanged;
                                MinuteEndTime.Click += MinuteEndTime_TextChanged;
                                ChangeItem = false;
                                TimeChange = 0;
                                if (listAlarm.elecstate_first != -1)
                                {
                                    solarCheckbox.Checked = true;
                                }
                                if (listAlarm.elecstate_second != -1)
                                {
                                    MotorCheckbox.Checked = true;
                                }
                                if (listAlarm.elecstate_third != -1)
                                {
                                    Dawlecheckbox.Checked = true;
                                }
                                else if (listAlarm.elecstate_first == -1)
                                {
                                    solarCheckbox.Checked = false;
                                }
                                else if (listAlarm.elecstate_second == -1)
                                {
                                    MotorCheckbox.Checked = false;
                                }
                                else if (listAlarm.elecstate_third == -1)
                                {
                                    Dawlecheckbox.Checked = false;
                                }
                            }

                        }
                    }
                });
            }
            else
            {
                //if (device.name == deviceNameCombo.Text)
                //{
                if (device.alarms != null)
                {
                    var listAlarm = device.alarms.Where(alarm => alarm.AlarmID == comboone).FirstOrDefault();
                    if (listAlarm != null)
                    {
                        HourStarttime.Text = listAlarm.starttime.ToString("HH");
                        MinuteStarttime.Text = listAlarm.starttime.ToString("mm");
                        HourEndTime.Text = listAlarm.endtime.ToString("HH");
                        MinuteEndTime.Text = listAlarm.endtime.ToString("mm");
                        label10.Image = listAlarm.status ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
                        label11.Image = listAlarm.startstatus ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
                        label12.Image = listAlarm.endstatus ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
                        savebtn.Enabled = false;
                        label10.Text = listAlarm.status ? "ON" : "OFF";
                        label11.Text = listAlarm.startstatus ? "ON" : "OFF";
                        label12.Text = listAlarm.endstatus ? "ON" : "OFF";
                        ChangeAlarmStatus = listAlarm.status;
                        ChangeStartStatusbool = listAlarm.startstatus;
                        ChangeEndStatusbool = listAlarm.endstatus;
                        MotorChanged = listAlarm.elecstate_second;
                        SolarChanged = listAlarm.elecstate_first;
                        DawleChanged = listAlarm.elecstate_third;
                        HourStarttime.Click += HourStarttime_TextChanged;
                        MinuteStarttime.Click += MinuteStarttime_TextChanged;
                        HourEndTime.Click += HourEndTime_TextChanged;
                        MinuteEndTime.Click += MinuteEndTime_TextChanged;
                        ChangeItem = false;
                        TimeChange = 0;
                        if (listAlarm.elecstate_first != -1)
                        {
                            solarCheckbox.Checked = true;
                        }
                        if (listAlarm.elecstate_second != -1)
                        {
                            MotorCheckbox.Checked = true;
                        }
                        if (listAlarm.elecstate_third != -1)
                        {
                            Dawlecheckbox.Checked = true;
                        }
                        else if (listAlarm.elecstate_first == -1)
                        {
                            solarCheckbox.Checked = false;
                        }
                        else if (listAlarm.elecstate_second == -1)
                        {
                            MotorCheckbox.Checked = false;
                        }
                        else if (listAlarm.elecstate_third == -1)
                        {
                            Dawlecheckbox.Checked = false;
                        }
                    }
                    //}
                }
            }
        }
        private int TimeChange = 0;
        private void MinuteEndTime_TextChanged(object sender, EventArgs e)
        {
            ChangeItem = true;
            TimeChange = 4;
            savebtn.Enabled = true;
        }

        private void HourEndTime_TextChanged(object sender, EventArgs e)
        {
            ChangeItem = true;
            TimeChange = 3;
            savebtn.Enabled = true;
        }

        private void MinuteStarttime_TextChanged(object sender, EventArgs e)
        {
            ChangeItem = true;
            TimeChange = 2;
            savebtn.Enabled = true;
        }

        private void HourStarttime_TextChanged(object sender, EventArgs e)
        {
            ChangeItem = true;
            TimeChange = 1;
            savebtn.Enabled = true;
        }

        private void Label10_Click(object sender, EventArgs e)
        {
            ChangeItem = true;
            ChangeAlarmStatus = !ChangeAlarmStatus;
            savebtn.Enabled = true;
            label10.Image = ChangeAlarmStatus ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            label10.Text = ChangeAlarmStatus ? "ON" : "OFF";

        }

        private void Label11_Click(object sender, EventArgs e)
        {
            ChangeItem = true;
            ChangeStartStatusbool = !ChangeStartStatusbool;
            savebtn.Enabled = true;
            label11.Image = ChangeStartStatusbool ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            label11.Text = ChangeStartStatusbool ? "ON" : "OFF";
        }

        private void Label12_Click(object sender, EventArgs e)
        {
            ChangeItem = true;
            ChangeEndStatusbool = !ChangeEndStatusbool;
            savebtn.Enabled = true;
            label12.Image = ChangeEndStatusbool ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            label12.Text = ChangeEndStatusbool ? "ON" : "OFF";
        }

        private void Dawlecheckbox_Click(object sender, EventArgs e)
        {
            ChangeItem = true;
            savebtn.Enabled = true;
            if (Dawlecheckbox.Checked)
            {
                DawleChanged = 2;
            }
            else
            {
                DawleChanged = -1;
            }
        }

        private void MotorCheckbox_Click(object sender, EventArgs e)
        {
            ChangeItem = true;
            savebtn.Enabled = true;
            if (MotorCheckbox.Checked)
            {
                MotorChanged = 1;
            }
            else
            {
                MotorChanged = -1;
            }
        }

        private void SolarCheckbox_Click(object sender, EventArgs e)
        {
            ChangeItem = true;
            savebtn.Enabled = true;
            if (solarCheckbox.Checked)
            {
                SolarChanged = 0;
            }
            else
            {
                SolarChanged = -1;
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            savebtn.Enabled = true;
            if (TimeChange == 1)
            {
                int x = Convert.ToInt32(HourStarttime.Text);
                x += 1;
                if (x < 25)
                    if (x < 10)
                        HourStarttime.Text = "0" + x.ToString();
                    else
                        HourStarttime.Text = x.ToString();

            }
            if (TimeChange == 2)
            {
                int x = Convert.ToInt32(MinuteStarttime.Text);
                x += 1;
                if (x < 60)
                    if (x < 10)
                        MinuteStarttime.Text = "0" + x.ToString();
                    else
                        MinuteStarttime.Text = x.ToString();
            }
            if (TimeChange == 3)
            {
                int x = Convert.ToInt32(HourEndTime.Text);
                x += 1;
                if (x < 25)
                    if (x < 10)
                        HourEndTime.Text = "0" + x.ToString();
                    else
                        HourEndTime.Text = x.ToString();
            }
            if (TimeChange == 4)
            {
                int x = Convert.ToInt32(MinuteEndTime.Text);
                x += 1;
                if (x < 60)
                    if (x < 10)
                        MinuteEndTime.Text = "0" + x.ToString();
                    else
                        MinuteEndTime.Text = x.ToString();
            }
        }
        private void Button4_Click(object sender, EventArgs e)
        {
            savebtn.Enabled = true;
            if (TimeChange == 1)
            {
                int x = Convert.ToInt32(HourStarttime.Text);
                x -= 1;
                if (x > -1)
                    if (x < 10)
                        HourStarttime.Text = "0" + x.ToString();
                    else
                        HourStarttime.Text = x.ToString();

            }
            if (TimeChange == 2)
            {
                int x = Convert.ToInt32(MinuteStarttime.Text);
                x -= 1;
                if (x > -1)
                    if (x < 10)
                        MinuteStarttime.Text = "0" + x.ToString();
                    else
                        MinuteStarttime.Text = x.ToString();
            }
            if (TimeChange == 3)
            {
                int x = Convert.ToInt32(HourEndTime.Text);
                x -= 1;
                if (x > -1)
                    if (x < 10)
                        HourEndTime.Text = "0" + x.ToString();
                    else
                        HourEndTime.Text = x.ToString();
            }
            if (TimeChange == 4)
            {
                int x = Convert.ToInt32(MinuteEndTime.Text);
                x -= 1;
                if (x > -1)
                    if (x < 10)
                        MinuteEndTime.Text = "0" + x.ToString();
                    else
                        MinuteEndTime.Text = x.ToString();
            }
        }
        private void Savebtn_Click(object sender, EventArgs e)
        {
            //var combotwo = deviceNameCombo.FindStringExact(deviceNameCombo.Text);
            var comboone = AlarmIDCombo.FindStringExact(AlarmIDCombo.Text);
            savebtn.Enabled = false;
            string AlarmMode = "";

            if (device == null)
            {
                devices.ForEach(device =>
                {
                    if (device.name == deviceNameCombo.Text)
                    {
                        if (device.alarms != null)
                        {
                            var listAlarm = device.alarms.Where(alarm => alarm.AlarmID == comboone).FirstOrDefault();
                            if (listAlarm != null)
                            {
                                listAlarm.status = ChangeAlarmStatus;
                                listAlarm.startstatus = ChangeStartStatusbool;
                                listAlarm.endstatus = ChangeEndStatusbool;
                                string startDatetime = HourStarttime.Text + ":" + MinuteStarttime.Text;
                                string endDateTime = HourEndTime.Text + ":" + MinuteEndTime.Text;
                                DateTime newStartDate = Convert.ToDateTime(startDatetime);
                                DateTime newEndDate = Convert.ToDateTime(endDateTime);
                                listAlarm.starttime = newStartDate;
                                listAlarm.endtime = newEndDate;
                                listAlarm.elecstate_first = SolarChanged;
                                listAlarm.elecstate_second = MotorChanged;
                                listAlarm.elecstate_third = DawleChanged;
                                string strResulatJson = JsonConvert.SerializeObject(devices);
                                //File.WriteAllText("D:\\shared\\C# Desktop Application\\AreaInfo.json", strResulatJson);
                                File.WriteAllText("C:\\automat\\C# Desktop Application\\AreaInfo.json", strResulatJson);
                                //File.WriteAllText(@"AreaInfo.json", strResulatJson);
                                dataGridView1.Rows.Clear();
                                device.alarms.ForEach(Listalarm =>
                                {
                                if (Listalarm.elecstate_first != -1)
                                {
                                    AlarmMode = "Solar ";
                                }
                                if (Listalarm.elecstate_second != -1)
                                {
                                    AlarmMode += "Motor ";
                                }
                                if (Listalarm.elecstate_third != -1)
                                {
                                    AlarmMode += "Dawle";
                                }
                                dataGridView1.Rows.Add(Listalarm.AlarmID, Listalarm.starttime.ToString("HH:mm"), Listalarm.endtime.ToString("HH:mm"), Listalarm.status ? "ON" : "OFF", Listalarm.startstatus ? "ON" : "OFF", Listalarm.endstatus ? "ON" : "OFF", AlarmMode);
                                foreach (DataGridViewRow row in dataGridView1.Rows)
                                {
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                            if (cell.Value.ToString().Contains("ON"))
                                            {
                                                cell.Style.ForeColor = Color.Green;
                                                cell.Style.SelectionBackColor = Color.White;
                                                cell.Style.SelectionForeColor = Color.Green;
                                            }
                                            if (cell.Value.ToString().Contains("OFF"))
                                            {
                                                cell.Style.ForeColor = Color.Red;
                                                cell.Style.SelectionBackColor = Color.White;
                                                cell.Style.SelectionForeColor = Color.Red;
                                            }
                                        }
                                    }
                                });
                            }

                        }
                    }
                });
            }
            else
            {
                if (device.name == deviceNameCombo.Text)
                {
                    if (device.alarms != null)
                    {
                        var listAlarm = device.alarms.Where(alarm => alarm.AlarmID == comboone).FirstOrDefault();
                        if (listAlarm != null)
                        {
                            listAlarm.status = ChangeAlarmStatus;
                            listAlarm.startstatus = ChangeStartStatusbool;
                            listAlarm.endstatus = ChangeEndStatusbool;
                            string startDatetime = HourStarttime.Text + ":" + MinuteStarttime.Text;
                            string endDateTime = HourEndTime.Text + ":" + MinuteEndTime.Text;
                            //MessageBox.Show("start : " + startDatetime + " end : " + endDateTime);
                            DateTime newStartDate = Convert.ToDateTime(startDatetime);
                            DateTime newEndDate = Convert.ToDateTime(endDateTime);
                            listAlarm.starttime = newStartDate;
                            listAlarm.endtime = newEndDate;
                            listAlarm.elecstate_first = SolarChanged;
                            listAlarm.elecstate_second = MotorChanged;
                            listAlarm.elecstate_third = DawleChanged;
                            string strResulatJson = JsonConvert.SerializeObject(devices);
                            File.WriteAllText("C:\\automat\\C# Desktop Application\\AreaInfo.json", strResulatJson);
                            dataGridView1.Rows.Clear();
                            device.alarms.ForEach(Listalarm =>
                            {
                                if (Listalarm.elecstate_first != -1)
                                {
                                    AlarmMode = "Solar ";
                                }
                                if (Listalarm.elecstate_second != -1)
                                {
                                    AlarmMode += "Motor ";
                                }
                                if (Listalarm.elecstate_third != -1)
                                {
                                    AlarmMode += "Dawle";
                                }
                                dataGridView1.Rows.Add(Listalarm.AlarmID, Listalarm.starttime.ToString("HH:mm"), Listalarm.endtime.ToString("HH:mm"), Listalarm.status ? "ON" : "OFF", Listalarm.startstatus ? "ON" : "OFF", Listalarm.endstatus ? "ON" : "OFF", AlarmMode);
                                foreach (DataGridViewRow row in dataGridView1.Rows)
                                {
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        if (cell.Value.ToString().Contains("ON"))
                                        {
                                            cell.Style.ForeColor = Color.Green;
                                            cell.Style.SelectionBackColor = Color.White;
                                            cell.Style.SelectionForeColor = Color.Green;
                                        }
                                        if (cell.Value.ToString().Contains("OFF"))
                                        {
                                            cell.Style.ForeColor = Color.Red;
                                            cell.Style.SelectionBackColor = Color.White;
                                            cell.Style.SelectionForeColor = Color.Red;
                                        }
                                    }
                                }
                            });
                        }
                    }
                }
            }
        }


    }
}
