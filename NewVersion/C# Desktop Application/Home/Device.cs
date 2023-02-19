using Home.Repositories;
using Home.Repositories.Implementations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Home.Models;

namespace Home
{
    public class Device
    {
        public int deviceid { get; set; }
        public string name { get; set; }
        public bool status { get; set; }
        [JsonIgnore]
        public float current { get; set; }

        public Timer timer { get; set; }
        public string topic { get; set; }

        public Alarm alarm { get; set; }
        public DailyAlarm dailyalarm { get; set; }
        [JsonIgnore]
        public RadioButton deviceRadiobtn { get; set; }
        //[JsonIgnore]
        //public CheckBox devicecheckbox { get; set; } // dawle checkbox
        //[JsonIgnore]
        //public CheckBox devicestartup { get; set; } // dawle startup checkbox 
        //[JsonIgnore]
        //public CheckBox deviceMcheckbox { get; set; } // moteur checkbox
        //[JsonIgnore]
        //public CheckBox deviceMstartup { get; set; } // moteur startup checkbox
        //[JsonIgnore]
        //public CheckBox deviceScheckbox { get; set; } // solar checkbox
        //[JsonIgnore]
        //public CheckBox deviceSstartup { get; set; } // solar startup checkbox
        [JsonIgnore]
        public Label Disabledlabel { get; set; }
        [JsonIgnore]
        public Label deviceLabel { get; set; }
        [JsonIgnore]
        public Button btnOnOff { get; set; }
        [JsonIgnore]
        public bool btnclicked { get; set; }
        [JsonIgnore]
        public Button btnDetails { get; set; }

        [JsonIgnore]
        public Form form { get; set; }
        [JsonIgnore]
        public bool ChangeDeviceStatus_DailyAlarm { get; set; }
        //public bool ChangeDeviceStatusSecond_DailyAlarm { get; set; }

        public Area area { get; set; }
        public bool dawleEnable { get; set; }
        public bool dawleStartup { get; set; }
        public bool moteurEnable { get; set; }
        public bool moteurStartup { get; set; }
        public bool solarEnable { get; set; }
        public bool solarStartup { get; set; }
        public List<Alarm> alarms { get; set; }
        // public List<Logsrow> rows { get; set; }
        public bool DisableStartup_DawleOnly { get; set; }
        public bool DisableStartup { get; set; }
        [JsonIgnore]
        public bool stopAlarm { get; set; }
        public string bitmap_image { get; set; }

        public void initDevice(List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            btnOnOff.Click += BtnOnOff_Click;
            //btnDetails.Click += BtnDetails_Click;
            btnDetails.Click += new EventHandler((sender, e) => BtnDetails_Click(sender, e, devices, rows, mainform));


        }
        public void initTest(Mainform mainform, List<Device> devices)
        {
            area.areaLabel.Click += new EventHandler((sender, e) => AreaLabel_Click(sender, e, mainform, devices)); ;
        }

        private void AreaLabel_Click(object sender, EventArgs e, Mainform mainform, List<Device> devices)
        {
            if (mainform.editdevices)
            {
                mainform.editdevices = false;
                mainform.editwireless.Visible = true;
                mainform.editwireless.Text = "Press Save button";
                Editdevice form = new Editdevice(this, devices, mainform);
                form.ShowDialog();
                if (mainform.editlabelPos)
                {
                    mainform.button2.Visible = true;
                    
                }
                else
                {
                    mainform.editwireless.Visible = false;
                    devices.ForEach(device =>
                    {
                        if (device.dawleEnable == false && mainform.currentElecState == ElecStates.Dawle)
                        {
                            device.area.areaLabel.Enabled = false;
                            device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                            device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                            device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                            device.area.areaLabel.Text = device.name + "\nDisabled";
                        }
                        if (device.moteurEnable == false && mainform.currentElecState == ElecStates.Motor)
                        {
                            device.area.areaLabel.Enabled = false;
                            device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                            device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                            device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                            device.area.areaLabel.Text = device.name + "\nDisabled";
                        }
                        if (device.solarEnable == false && mainform.currentElecState == ElecStates.Solar)
                        {
                            device.area.areaLabel.Enabled = false;
                            device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                            device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                            device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                            device.area.areaLabel.Text = device.name + "\nDisabled";
                        }

                    });
                }
            }
        }

        public int CalculatePinState()
        {
            //int firstResult = (int)Math.Pow(2, deviceid + 1) + (status ? 1 : 0);
            // Debug.WriteLine("Device "+deviceid+" status "+status+" Sending " + (deviceid * 2 + (status ? 0 : 1)));
            return deviceid * 2 + (status ? 0 : 1);
            //if(firstResult>=256)
            //{
            //    return new int[] { 255, firstResult - 255 };
            //}
            //return new int[] { firstResult, 64 };
        }

        private void BtnDetails_Click(object sender, EventArgs e, List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            this.form.Hide();
            if (this.alarms != null)
            {
                var alarmlist = alarms.Where(alram => alarm.status == true);
                if (alarmlist != null)
                {
                    _24Alarm form = new _24Alarm(devices, this, mainform);
                    form.ShowDialog();
                }
            }
            else
            {
                detailform f = new detailform(this, devices, rows, mainform);
                f.ShowDialog();
            }

        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void BtnOnOff_Click(object sender, EventArgs e)
        {
            btnclicked = true;
        }

        public void updateWiredDeviceMqtt(MqttCommunication mqttCommunication)
        {
            string _topic = "stat/wired/{0}/POWER";
            MobileApplianceModel mobileAppliance = new MobileApplianceModel()
            {
                id = deviceid,
                name = this.name,
                state = this.status,
                current = this.current,
                alarm = this.alarm,
                timer = this.timer
            };
            string serializedModel = JsonConvert.SerializeObject(mobileAppliance);
            mqttCommunication.publishWiredTopic(String.Format(_topic, deviceid), serializedModel);
        }

        public void toggleWirelessDevice(MqttCommunication mqttCmmunication)
        {
            //status = !status;
            string firstTopicArg = topic.Split('/')[1];
            string lastTopicArg = "POWER";
            string message = status ? "ON" : "OFF";
            /*MobileApplianceModel mobileAppliance = new MobileApplianceModel()
            {
                id = deviceid,
                name = this.name,
                state = this.status,
                current = this.current,
                alarm = this.alarm,
                timer = this.timer
            };*/
            // string serializedModel = JsonConvert.SerializeObject(mobileAppliance);
            mqttCmmunication.publishTopic(firstTopicArg, lastTopicArg, message);
        }

    }

}
