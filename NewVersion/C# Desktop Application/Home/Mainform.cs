using Home.Models;
using Home.Repositories;
using Home.Repositories.Implementations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Home
{
    public delegate void ReceivedWirelessMessage(string topic, string message);
    public delegate void ReceivedArduinoMessage(string message);
    public partial class Mainform : Form
    {
        private List<Device> devices = new List<Device>();
        private List<Area> areas = new List<Area>();
        private Config config;
        private Area tempArea = new Area();
        private int lastElecState = -1;
        private int currentElecState = ElecStates.Solar;
        private LoginClass logged = new LoginClass();
        private Device tempDevice;
        public List<Point> points = new List<Point>();
        public ArduinoReceivedMessage receivedMessage;
        private float totalCurrentConsumed = 0.0f;
        private delegate void UpdateCountdownFunc(Device device);
        private delegate void UpdateSecondaryValuesDelegate(int heaterTemp, int houseTemp, int waterLevel, int voltage);
        private Point mousePosition;
        private bool isEditing = false;
        private bool isClosing = false;
        private List<Logsrow> rows = new List<Logsrow>();
        private UpdateCountdownFunc delgateCountdown;
        private UpdateCountdownFunc delgateCountdownalarm;
        private UpdateCountdownFunc delgateupdatedatetime;
        private UpdateCountdownFunc delegateupdateweather;
        private bool processCheck { get; set; }
        public DateTime EventDate { get; private set; }
        public DateTime AlarmDate { get; private set; }
        private readonly BackgroundWorker backgroundWorker = new BackgroundWorker();
        private readonly BackgroundWorker backgroundWorkers = new BackgroundWorker();
        private readonly BackgroundWorker updatetime = new BackgroundWorker();
        private readonly BackgroundWorker updateweathercheck = new BackgroundWorker();
        private Process process = new Process();
        private HttpClient client = new HttpClient();
        private bool refrigeratorTimerIsUp = false, isRefrigeratorTimerOn = false;
        private bool isHeaterTempReachedLimit = false;
        public ArduinoCommunication arduinoCommunication;
        private WirelessCommunication wirelessCommunication;

        public string TotalAmper { get; set; }
        public Mainform()
        {
            InitializeComponent();
            //RunCMD();
            ReceivedWirelessMessage receivedWirelessMessage = ProcessWirelessMessage;
            ReceivedArduinoMessage receivedArduinoMessage = ProcessArduinoMessage;
            wirelessCommunication = new WirelessCommunication(receivedWirelessMessage);
            arduinoCommunication = new ArduinoCommunication(receivedArduinoMessage);
            this.KeyPreview = true;
            this.Height = 1024;
            this.Width = 1280;
            this.KeyUp += Label1_KeyUp;
            this.label1.MouseMove += Mainform_MouseMove;
            this.FormClosing += Mainform_FormClosing;
            Load_Devices();
            label12.Text = DateTime.Now.ToString();
            ////
            delgateCountdown = new UpdateCountdownFunc(UpdateCountdown);
            backgroundWorker.DoWork += new DoWorkEventHandler(mode1_BgWorker);
            object[] parameters = new object[] { devices, isClosing };
            backgroundWorker.RunWorkerAsync(parameters);
            ////
            delgateCountdownalarm = new UpdateCountdownFunc(UpdateCountdownalarm);
            backgroundWorkers.DoWork += new DoWorkEventHandler(mode2_BgWorker);
            object[] alarmparameters = new object[] { devices, isClosing };
            backgroundWorkers.RunWorkerAsync(alarmparameters);
            delgateupdatedatetime = new UpdateCountdownFunc(Updatedatetime);
            updatetime.DoWork += new DoWorkEventHandler(updatetime_BgWorker);
            object[] datetimeparameters = new object[] { devices, isClosing };
            updatetime.RunWorkerAsync(datetimeparameters);
            delegateupdateweather = new UpdateCountdownFunc(UpdateWeather);
            updateweathercheck.DoWork += new DoWorkEventHandler(UpdateWeater_BgWorker);
            object[] weatherparameters = new object[] { devices, isClosing };
            updateweathercheck.RunWorkerAsync(weatherparameters);
            login(logged);
            labelclick(devices);
            cameraclick(process);
            processCheck = false;
            Load_Configuration();
            Load_Logs();
            weather();

        }

        private void Label1_KeyUp(object sender, KeyEventArgs e)
        {
            if (isEditing)
                if (e.KeyCode == Keys.Return)
                {
                    Debug.WriteLine("Enter pressed");
                    tempArea.calculateBoundries(this.Width, this.Height);
                    this.drawLabel(tempArea, tempDevice);
                    this.areas.Add(tempArea);
                    Editlabel editform = new Editlabel(tempArea, devices.Count);
                    editform.deviceToSave += dev => tempDevice = dev;
                    editform.ShowDialog();
                    tempDevice.area = tempArea;
                    Debug.WriteLine(tempDevice.name);
                    this.devices.Add(tempDevice);
                    Save_Devices();
                    tempArea = new Area();

                }
                else if (e.KeyCode == Keys.Y)
                {
                    Debug.WriteLine("Length areas is " + areas.Count);
                }
        }

        private void ProcessWirelessMessage(string topic, string message)
        {
            Debug.WriteLine("Topic " + topic);
            Debug.WriteLine("Message " + message);
            if (topic.StartsWith("tele"))
            {
                Device device = devices.FirstOrDefault(dev => dev.topic == topic);
                if (device == null)
                {
                    Editlabel editform = new Editlabel(tempArea, devices.Count);
                    editform.setTopic(topic);
                    editform.deviceToSave += dev => tempDevice = dev;
                    editform.ShowDialog();
                    //isEditing = true;

                    //tempArea.calculateBoundries(this.Width, this.Height);
                    tempDevice.area = tempArea;
                    if (IsHandleCreated)
                        BeginInvoke(new Action(() =>
                        {
                            this.drawLabel(tempArea, tempDevice);

                        }));
                    this.areas.Add(tempArea);
                    Debug.WriteLine(tempDevice.name);
                    this.devices.Add(tempDevice);
                    Save_Devices();
                    tempArea = new Area();
                }
            }
            else if (topic.StartsWith("stat"))
            {
                string secondTopicArg = topic.Split('/')[1];
                Device device = devices.FirstOrDefault(dev => dev.topic != null && dev.topic.Contains(secondTopicArg));
                if (device != null)
                {
                    device.status = message.ToLower() == "on" ? true : false;
                }
            }

        }

        private void Load_Configuration()
        {
            if (File.Exists(@"Config.json"))
            {
                // Debug.WriteLine("Config exists");
                string configStr = File.ReadAllText(@"Config.json");
                config = JsonConvert.DeserializeObject<Config>(configStr);

            }
            else
            {
                //Debug.WriteLine("Config does not exist");
                Settings settingsForm = new Settings(devices, logged, config);
                settingsForm.ShowDialog();
            }
        }

        private void UpdateSecondaryValues(int heaterTemp, int houseTemp, int waterLevel, int voltage)
        {
            heatertemp.Text = Convert.ToString(heaterTemp);
            housetemp.Text = Convert.ToString(houseTemp);
            txtVoltage.Text = Convert.ToString(voltage);
            txtPower.Text = Convert.ToString(voltage * totalCurrentConsumed);
            int yWaterloc = 530;
            int yWaterSize = waterLevel;
            waterlabel.Location = new System.Drawing.Point(11, yWaterloc - yWaterSize - 20);
            waterlabel.Size = new System.Drawing.Size(240, yWaterSize + 20);
            waterlevel.Text = "Water: " + Convert.ToString(waterLevel) + " %";
            waterlevel.Visible = true;
            waterlabel.Visible = true;
            if (yWaterSize <= 25)
            {
                waterlabel.BackColor = Color.Red;
            }
            else if (yWaterSize > 25)
            {
                waterlabel.BackColor = Color.Blue;
            }
        }

        public void ProcessArduinoMessage(string message)
        {
            //Debug.WriteLine(message);

            if (message.StartsWith("!"))
            {
                string filtered_message = message.TrimStart('!');
                //Debug.WriteLine(filtered_message);
                try
                {
                    receivedMessage = JsonConvert.DeserializeObject<ArduinoReceivedMessage>(filtered_message);
                    currentElecState = receivedMessage.ElecState;
                }
                catch (Exception e)
                {
                    Debug.WriteLine("Json error " + e.Message);
                }
                if (receivedMessage != null && receivedMessage.Current != null && IsHandleCreated)
                    if (receivedMessage.Current.Count == 9 && devices.Count >= 9)
                    {
                        float totalConsumedPowerWithoutInverter = 0.0f;
                        totalCurrentConsumed = 0.0f;
                        devices.ForEach(device =>
                        {
                            if (device.deviceid >= 9)
                                return;
                            device.current = receivedMessage.Current[device.deviceid];

                            if (device.deviceid > 3)
                            {
                                totalConsumedPowerWithoutInverter += receivedMessage.Current[device.deviceid];
                            }
                            else if (device.deviceid > 0)
                            {
                                totalCurrentConsumed += receivedMessage.Current[device.deviceid];
                            }
                            BeginInvoke(new Action(() =>
                            {
                                device.area.labelCurrentValue.Text = receivedMessage.Current[device.deviceid] + " A";
                            }));
                            //Debug.WriteLine("Updating pin status");
                            arduinoCommunication.sendMessage(device.CalculatePinState());
                            //arduinoCommunication.sendMessage(Convert.ToString(device.deviceid) + "." + (device.status ? "1" : "0"));
                            Thread.Sleep(60);
                        });
                        if (devices.ElementAt(0).status)
                        {
                            float inverterConsumption = Math.Abs(devices.ElementAt(0).current - totalConsumedPowerWithoutInverter);
                            totalCurrentConsumed += inverterConsumption + totalConsumedPowerWithoutInverter;
                            devices.ElementAt(0).current = inverterConsumption;
                            BeginInvoke(new Action(() =>
                            {
                                devices.ElementAt(0).area.labelCurrentValue.Text = Convert.ToString(inverterConsumption) + " A";
                                labelTotalAmper.Text = Convert.ToString(totalCurrentConsumed);
                            }));
                        }
                        else
                        {
                            totalCurrentConsumed += totalConsumedPowerWithoutInverter;
                            BeginInvoke(new Action(() =>
                            {
                                devices.ElementAt(0).area.labelCurrentValue.Text = "0.0 A";
                                labelTotalAmper.Text = Convert.ToString(totalCurrentConsumed);
                            }));
                        }
                    }
                TotalAmper = labelTotalAmper.Text;
            }

        }

        private void Mainform_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
        }

        private void mode1_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1])
            {
                Starttimer((List<Device>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job TIMER");
        }
        private void mode2_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] alarmparameters = e.Argument as object[];
            while (!(bool)alarmparameters[1])
            {
                Startalarm((List<Device>)alarmparameters[0]);
            }
            Debug.WriteLine("Thread has finished its job ALARM");
        }
        private void updatetime_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] datetimeparameters = e.Argument as object[];
            while (!(bool)datetimeparameters[1])
            {
                startupdate((List<Device>)datetimeparameters[0]);
            }
            Debug.WriteLine("Thread has finished its job everything");
        }
        private void UpdateWeater_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] weatherparameters = e.Argument as object[];
            while (!(bool)weatherparameters[1])
            {
                startWeather((List<Device>)weatherparameters[0]);
            }
            Debug.WriteLine("Thread has finished its job Weather update");
        }



        public bool IsInPolygon(Area area, Point p)
        {
            if (p.X <= area.xMax && p.X >= area.xMin && p.Y <= area.yMax && p.Y >= area.yMin)
            {

                return true;
            }
            return false;

        }

        private void Mainform_MouseMove(object sender, MouseEventArgs e)
        {
            mousePosition = e.Location;

            /* if (!isEditing)
             {
                 if (areas.Count > 0)
                 {
                     int idx = 0;

                     foreach (Area area in areas)
                     {
                         if (IsInPolygon(area, e.Location))
                         {
                             Debug.WriteLine("Area " + idx);
                             break;
                         }
                         ++idx;
                     }
                 }
             }*/
        }



        private void Load_Devices()
        {
            // var weatherpath = new FileInfo(@"test.txt").Directory.FullName;
            // Debug.WriteLine(weatherpath + "Here");
            if (File.Exists(@"AreaInfo.json"))
            {
                string jsonStr = File.ReadAllText(@"AreaInfo.json");
                this.devices = JsonConvert.DeserializeObject<List<Device>>(jsonStr);
                foreach (Device dev in devices)
                {
                    drawLabel(dev.area, dev);
                }
                // ApplianceRepo.GetAppliances(devices, mode);

            }
            if (File.Exists(@"Login.json"))
            {
                string jsonStr = File.ReadAllText(@"Login.json");
                this.logged = JsonConvert.DeserializeObject<LoginClass>(jsonStr);
            }

        }
        private void Load_Logs()
        {
            if (File.Exists(@"LogsRows.json"))
            {
                string jsonStr = File.ReadAllText(@"LogsRows.json");
                this.rows = JsonConvert.DeserializeObject<List<Logsrow>>(jsonStr);
            }
        }
        private void drawLabel(Area area, Device device)
        {
            area.Overloadlabel = new Label();
            area.Overloadlabel.AutoSize = true;
            area.Overloadlabel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            area.Overloadlabel.Font = new System.Drawing.Font("Times New Roman", 17F, FontStyle.Bold);
            area.Overloadlabel.ForeColor = Color.Black;
            area.Overloadlabel.Location = new System.Drawing.Point(area.xMin, (area.yMax + area.yMin) / 2 - 10);
            //area.labelCurrentValue.Location = new System.Drawing.Point((area.xMax-area.xMin)/2, (area.yMax - area.yMin) / 2+25);
            //area.Overloadlabel.Text = "0.0 A";
            area.Overloadlabel.Text = device.name + " OVERLOAD";
            area.Overloadlabel.BackColor = Color.Orange;
            area.Overloadlabel.BringToFront();
            area.Overloadlabel.Visible = false;

            this.label1.Controls.Add(area.Overloadlabel);
            ////
            area.areaLabel = new Label();
            area.areaLabel.AutoSize = false;
            area.areaLabel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
            area.areaLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            area.areaLabel.Location = new System.Drawing.Point(area.xMin, area.yMin);
            area.areaLabel.Size = new System.Drawing.Size(area.xMax - area.xMin, area.yMax - area.yMin);
            device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
            area.areaCount = areas.Count;
            area.areaLabel.BackColor = System.Drawing.Color.Gray;

            // area.areaLabel.Text = device.name;
            area.labelCurrentValue = new Label();
            area.labelCurrentValue.AutoSize = true;
            area.labelCurrentValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            area.labelCurrentValue.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
            area.labelCurrentValue.ForeColor = Color.Black;
            area.labelCurrentValue.Location = new System.Drawing.Point((area.xMax + area.xMin) / 2 - 35, (area.yMax + area.yMin) / 2 + 25);
            //area.labelCurrentValue.Location = new System.Drawing.Point((area.xMax-area.xMin)/2, (area.yMax - area.yMin) / 2+25);
            area.labelCurrentValue.Text = "0.0 A";
            area.labelCurrentValue.BackColor = Color.Transparent;
            area.labelCurrentValue.BringToFront();
            ////////

            this.label1.Controls.Add(area.labelCurrentValue);
            this.label1.Controls.Add(area.areaLabel);
            labelColor(device);
            //area.areaLabel.Size = new System.Drawing.Size(area.xMax - area.xMin, area.yMax - area.yMin);
            area.initArea();
            OnoFFlabel(area);

        }
        private void Save_Devices()
        {
            //var weatherpath = new FileInfo(@"Weather.json").Directory.FullName;
            string strResulatJson = JsonConvert.SerializeObject(devices);
            File.WriteAllText(@"AreaInfo.json", strResulatJson);
        }
        private void Save_Rows()
        {
            string strResulatJson = JsonConvert.SerializeObject(rows);
            File.WriteAllText(@"LogsRows.json", strResulatJson);
        }

        private void updatesettings()
        {
            devices.ForEach(device =>
            {
                if (currentElecState == ElecStates.Dawle)
                {
                    if (device.dawleEnable == true)
                    {
                        device.area.areaLabel.Enabled = true;
                    }
                    else if (device.dawleEnable == false)
                    {
                        device.area.areaLabel.Enabled = false;
                        device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                        device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                        device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                        device.area.areaLabel.Text = device.name + "\nDisabled";
                    }
                }
                else if (currentElecState == ElecStates.Motor)
                {
                    if (device.moteurEnable == true)
                    {
                        device.area.areaLabel.Enabled = true;
                    }
                    else if (device.moteurEnable == false)
                    {
                        device.area.areaLabel.Enabled = false;
                        device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                        device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                        device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                        device.area.areaLabel.Text = device.name + "\nDisabled";
                    }
                }
                else if (currentElecState == ElecStates.Solar)
                {
                    if (device.solarEnable == true)
                    {
                        device.area.areaLabel.Enabled = true;
                    }
                    else if (device.solarEnable == false)
                    {
                        device.area.areaLabel.Enabled = false;
                        device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                        device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                        device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                        device.area.areaLabel.Text = device.name + "\nDisabled";
                    }
                }
            });
        }
        private void OnoFFlabel(Area area)
        {
            area.areaLabel.Click += btn_click;
        }

        private void ProcessEdlState()
        {
            if (totalCurrentConsumed > config.EdlCurrentLimit)
            {
                //Debug.WriteLine("Limit Reached");
                Device deviceToBeTurnedOff = new Device();
                float maxCurrent = 0.0f;
                for (int i = 1; i < 9; i++)
                {
                    if (devices[i].current > maxCurrent)
                    {
                        maxCurrent = devices[i].current;
                        deviceToBeTurnedOff = devices[i];
                    }
                }
                if (deviceToBeTurnedOff.deviceid == 8 || deviceToBeTurnedOff.deviceid == 1)
                {
                    if (isRefrigeratorTimerOn && refrigeratorTimerIsUp)
                    {
                        deviceToBeTurnedOff.status = false;
                        deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        labelColor(deviceToBeTurnedOff);
                        HideOverloadlabel(deviceToBeTurnedOff.area);
                        deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        //arduinoCommunication.sendMessage(Convert.ToString(deviceToBeTurnedOff.deviceid) + ".0");
                        refrigeratorTimerIsUp = false;
                        deviceToBeTurnedOff.current = 0;
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = Convert.ToString(deviceToBeTurnedOff.current) + " A",
                            status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                        });
                        Save_Rows();
                    }
                    else if (!isRefrigeratorTimerOn)
                    {
                        isRefrigeratorTimerOn = true;
                        timerHideLabel.Interval = 3000; // 3 seconds.
                        timerHideLabel.Tick += TimerTurnoff_Tick;
                        timerHideLabel.Start();
                    }
                }
                else
                {
                    deviceToBeTurnedOff.status = false;
                    deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                    deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                    HideOverloadlabel(deviceToBeTurnedOff.area);
                    labelColor(deviceToBeTurnedOff);
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                    //arduinoCommunication.sendMessage(Convert.ToString(deviceToBeTurnedOff.deviceid) + ".0");
                    deviceToBeTurnedOff.current = 0;
                    if (rows == null)
                    {
                        rows = new List<Logsrow>();
                    }
                    rows.Add(new Logsrow()
                    {
                        datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                        name = deviceToBeTurnedOff.name,
                        action = "Overload",
                        value = Convert.ToString(deviceToBeTurnedOff.current) + " A",
                        status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                    });
                    Save_Rows();
                    //refrigeratorTimerIsUp = false;
                }
            }
        }
        private void TimerTurnoff_Tick(object sender, EventArgs e)
        {
            //devicename.Visible = false;
            refrigeratorTimerIsUp = true;
            isRefrigeratorTimerOn = false;
            timerHideLabel.Stop();
        }
        private void ProcessMotorState()
        {
            if (totalCurrentConsumed > config.MotorCurrentLimit)
            {
                //Debug.WriteLine("Limit Reached");
                Device deviceToBeTurnedOff = new Device();
                float maxCurrent = 0.0f;
                for (int i = 1; i < 9; i++)
                {
                    if (devices[i].current > maxCurrent)
                    {
                        maxCurrent = devices[i].current;
                        deviceToBeTurnedOff = devices[i];
                    }
                }
                if (deviceToBeTurnedOff.deviceid == 8 || deviceToBeTurnedOff.deviceid == 1)
                {
                    if (isRefrigeratorTimerOn && refrigeratorTimerIsUp)
                    {
                        deviceToBeTurnedOff.status = false;
                        deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        labelColor(deviceToBeTurnedOff);
                        HideOverloadlabel(deviceToBeTurnedOff.area);
                        deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        //arduinoCommunication.sendMessage(Convert.ToString(deviceToBeTurnedOff.deviceid) + ".0");
                        refrigeratorTimerIsUp = false;
                        deviceToBeTurnedOff.current = 0;
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = Convert.ToString(deviceToBeTurnedOff.current) + " A",
                            status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                        });
                        Save_Rows();
                    }
                    else if (!isRefrigeratorTimerOn)
                    {
                        isRefrigeratorTimerOn = true;
                        timerHideLabel.Interval = 3000; // 3 seconds.
                        timerHideLabel.Tick += TimerTurnoff_Tick;
                        timerHideLabel.Start();
                    }
                }
                else
                {
                    deviceToBeTurnedOff.status = false;
                    deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                    labelColor(deviceToBeTurnedOff);
                    HideOverloadlabel(deviceToBeTurnedOff.area);
                    deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                    //arduinoCommunication.sendMessage(Convert.ToString(deviceToBeTurnedOff.deviceid) + ".0");
                    deviceToBeTurnedOff.current = 0;

                    //refrigeratorTimerIsUp = false;
                    if (rows == null)
                    {
                        rows = new List<Logsrow>();
                    }
                    rows.Add(new Logsrow()
                    {
                        datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                        name = deviceToBeTurnedOff.name,
                        action = "Overload",
                        value = Convert.ToString(deviceToBeTurnedOff.current) + " A",
                        status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                    });
                    Save_Rows();
                }


            }
        }

        private void ProcessSolarState()
        {
            if (totalCurrentConsumed > config.SolarCurrentLimit)
            {
                bool deviceturenoff = false;
                //Debug.WriteLine("Limit Reached");
                Device deviceToBeTurnedOff = new Device();
                float maxCurrent = 0.0f;
                for (int i = 1; i < 9; i++)
                {
                    if (devices[i].current > maxCurrent)
                    {
                        maxCurrent = devices[i].current;
                        deviceToBeTurnedOff = devices[i];
                    }
                }

                //deviceturenoff = true;
                if (deviceToBeTurnedOff.deviceid == 8 || deviceToBeTurnedOff.deviceid == 1)
                {
                    if (isRefrigeratorTimerOn && refrigeratorTimerIsUp)
                    {
                        deviceToBeTurnedOff.status = false;
                        deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        labelColor(deviceToBeTurnedOff);
                        HideOverloadlabel(deviceToBeTurnedOff.area);
                        deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        //arduinoCommunication.sendMessage(Convert.ToString(deviceToBeTurnedOff.deviceid) + ".0");
                        refrigeratorTimerIsUp = false;
                        deviceToBeTurnedOff.current = 0;
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = Convert.ToString(deviceToBeTurnedOff.current) + " A",
                            status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                        });
                        Save_Rows();
                        //  deviceToBeTurnedOff = devices[-1];
                    }
                    else if (!isRefrigeratorTimerOn)
                    {
                        isRefrigeratorTimerOn = true;
                        timerHideLabel.Interval = 3000; // 3 seconds.
                        timerHideLabel.Tick += TimerTurnoff_Tick;
                        timerHideLabel.Start();
                    }
                }
                else
                {
                    if (deviceToBeTurnedOff.area != null)
                    {
                        deviceToBeTurnedOff.status = false;
                        labelColor(deviceToBeTurnedOff);
                        deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        HideOverloadlabel(deviceToBeTurnedOff.area);
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        //arduinoCommunication.sendMessage(Convert.ToString(deviceToBeTurnedOff.deviceid) + ".0");
                        refrigeratorTimerIsUp = false;
                        deviceToBeTurnedOff.current = 0;
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = Convert.ToString(deviceToBeTurnedOff.current) + " A",
                            status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                        });
                        Save_Rows();

                        Debug.WriteLine(deviceToBeTurnedOff.name + " first ");

                        //deviceToBeTurnedOff = null;
                        // Debug.WriteLine(deviceToBeTurnedOff.name + "here");
                    }

                }

            }
        }
        private void HideOverloadlabel(Area area)
        {
            area.Overloadlabel.Click += new EventHandler((sender, e) => Overloadlabel_Click(sender, e, area));
        }

        private void Overloadlabel_Click(object sender, EventArgs e, Area area)
        {
            area.Overloadlabel.Visible = false;
            area.areaLabel.Enabled = true;
        }

        private void CheckElecState()
        {
            Image solar = global::Home.Properties.Resources.solar3;
            Image nosolar = global::Home.Properties.Resources.no_solar;
            if (currentElecState == ElecStates.Dawle)
            {
                if (currentElecState != lastElecState)
                {
                    changeimage(currentElecState);
                }
                if (!devices.ElementAt(0).status)
                {
                    label3.Image = nosolar;
                }
                else
                {
                    label3.Image = solar;
                }
                ProcessEdlState();
            }
            else if (currentElecState == ElecStates.Motor)
            {
                if (currentElecState != lastElecState)
                {
                    changeimage(currentElecState);

                }
                if (!devices.ElementAt(0).status)
                {
                    label3.Image = nosolar;
                }
                else
                {
                    label3.Image = solar;
                }
                ProcessMotorState();
            }
            else
            {
                if (currentElecState != lastElecState)
                {
                    changeimage(currentElecState);
                }
                ProcessSolarState();
            }

            lastElecState = currentElecState;
        }

        private void DawleStats()
        {

            devices.ForEach(device =>
            {
                if (device.dawleEnable == true)
                {
                    device.area.areaLabel.Text = device.name;
                    device.area.areaLabel.Enabled = true;
                    device.area.labelCurrentValue.Visible = true;
                    device.status = device.dawleStartup;
                    labelColor(device);
                }
                else
                {
                    device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                    device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                    device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                    device.area.areaLabel.Text = device.name + "\nDisabled";
                    device.status = false;
                    device.area.areaLabel.Enabled = false;
                    device.area.labelCurrentValue.Visible = false;

                }

            });

        }
        private void MoteurStats()
        {
            devices.ForEach(device =>
            {
                if (device.moteurEnable == true)
                {
                    device.area.areaLabel.Text = device.name;
                    device.area.areaLabel.Enabled = true;
                    device.area.labelCurrentValue.Visible = true;
                    device.status = device.moteurStartup;
                    labelColor(device);
                }
                else
                {
                    device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                    device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                    device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                    device.status = false;
                    device.area.areaLabel.Text = device.name + "\nDisabled";
                    device.area.areaLabel.Enabled = false;
                    device.area.labelCurrentValue.Visible = false;
                }
            });

        }
        private void SolarStats()
        {

            devices.ForEach(device =>
            {


                if (device.solarEnable == true)
                {
                    device.area.areaLabel.Text = device.name;
                    device.area.areaLabel.Enabled = true;
                    device.area.labelCurrentValue.Visible = true;
                    device.status = device.solarStartup;
                    labelColor(device);

                }
                else
                {
                    device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                    device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                    device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                    device.status = false;
                    device.area.areaLabel.Text = device.name + "\nDisabled";
                    device.area.areaLabel.Enabled = false;
                    device.area.labelCurrentValue.Visible = false;

                }
                //arduinoCommunication.sendMessage(Convert.ToString(device.deviceid) + "." + Convert.ToString(device.status ? 1 : 0));
            });
        }
        private void changeimage(int state)
        {
            Image edl = global::Home.Properties.Resources.edl;
            Image motor = global::Home.Properties.Resources.motor;
            Image solar = global::Home.Properties.Resources.solar3;
            Image nosolar = global::Home.Properties.Resources.no_solar;
            Image noelec = global::Home.Properties.Resources.noelec;

            checkModestatus();
            if (state == ElecStates.Dawle) // dawle
            {
                label2.Image = edl;
                DawleStats();
                if (rows == null)
                {
                    rows = new List<Logsrow>();
                }
                rows.Add(new Logsrow()
                {
                    datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                    name = "Mode",
                    action = "Mode Changed",
                    value = "Dawle",
                    status = ""
                });
                Save_Rows();

            }
            else if (state == ElecStates.Motor)
            {
                label2.Image = motor;
                MoteurStats();
                if (rows == null)
                {
                    rows = new List<Logsrow>();
                }
                rows.Add(new Logsrow()
                {
                    datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                    name = "Mode",
                    action = "Mode Changed",
                    value = "Motor",
                    status = ""
                });
                Save_Rows();

            }
            else
            {
                label2.Image = noelec;
                label3.Image = solar;
                SolarStats();
                if (rows == null)
                {
                    rows = new List<Logsrow>();
                }
                rows.Add(new Logsrow()
                {
                    datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                    name = "Mode",
                    action = "Mode Changed",
                    value = "Solar",
                    status = ""
                });
                Save_Rows();
            }

        }
        private void checkModestatus()
        {
            Device dev = this.devices.Find(device => device.timer.status == true || device.alarm.status == true);

            if (dev != null)
            {
                //Timer
                dev.timer.status = false;
                dev.timer.starttime = new DateTime();
                dev.timer.onoff = false;
                dev.timer.time = 0;
                dev.timer.timeMode = "None";
                dev.timer.endtime = new DateTime();
                //alarm
                dev.alarm.status = false;
                dev.alarm.startstatus = false;
                dev.alarm.starttime = new DateTime();
                dev.alarm.endstatus = false;
                dev.alarm.endtime = new DateTime();
                dev.area.areaLabel.Text = dev.name;
            }
        }
        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            devicename.Visible = false;
            timerHideLabel.Stop();
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        // private ProcessStartInfo processInfo;

        private void btn_click(object sender, EventArgs e)
        {
            Device dev = this.devices.Where(device => device.area.areaLabel == sender).FirstOrDefault();
            if (dev.topic == null)
            {
                Debug.WriteLine("Sending msg to arduino");
                arduinoCommunication.sendMessage(dev.CalculatePinState());
                //arduinoCommunication.sendMessage(Convert.ToString(dev.deviceid) + "." + Convert.ToString(dev.status ? 1 : 0));
                dev.status = !dev.status;
            }
            else
            {
                dev.toggleWirelessDevice(wirelessCommunication);
            }
            labelColor(dev);
            int xlocation = MousePosition.X - 65;
            int ylocation = MousePosition.Y - 40;
            devicename.Text = dev.name;
            devicename.Location = new System.Drawing.Point(xlocation, ylocation);
            devicename.Visible = true;
            timerHideLabel.Interval = 2000; // 3 seconds.
            timerHideLabel.Tick += TimerHideLabel_Tick;
            timerHideLabel.Start();

            if (rows == null)
            {
                rows = new List<Logsrow>();
            }
            rows.Add(new Logsrow()
            {
                datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                name = dev.name,
                action = "Status Changed",
                value = Convert.ToString(dev.current) + " A",
                status = (dev.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
            });
            Save_Rows();

        }
        private void labelColor(Device device)
        {
            if (currentElecState == ElecStates.Dawle)
            {
                if (device.dawleEnable == true)
                {
                    device.area.areaLabel.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    device.area.labelCurrentValue.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                }
            }
            else if (currentElecState == ElecStates.Motor)
            {
                if (device.moteurEnable == true)
                {
                    device.area.areaLabel.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    device.area.labelCurrentValue.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                }
            }
            else if (currentElecState == ElecStates.Solar)
            {
                if (device.solarEnable == true)
                {
                    device.area.areaLabel.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                    device.area.labelCurrentValue.BackColor = device.status ? Color.FromArgb(80, 124, 252, 92) : Color.FromArgb(100, 250, 0, 0);
                }
            }
        }
        private void FileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void Mainform_Load(object sender, EventArgs e)
        {

        }







        private void Label1_Click(object sender, EventArgs e)
        {
            tempArea.points.Add(mousePosition);
        }


        public void Tick(Device device)
        {
            this.Invoke(delgateCountdown, new Object[] { device });
        }
        private void UpdateCountdown(Device device)
        {
            if (device.timer.status)
            {
                EventDate = device.timer.endtime;
                TimeSpan remaining = EventDate - DateTime.Now;
                if (remaining.TotalSeconds < 1)
                {
                    device.status = device.timer.onoff;
                    Debug.WriteLine("ended");
                    device.timer.status = false;
                    device.timer.starttime = new DateTime();
                    device.timer.onoff = false;
                    device.timer.time = 0;
                    device.timer.timeMode = "None";
                    device.timer.endtime = new DateTime();
                    Save_Devices();
                    labelColor(device);
                    device.area.areaLabel.Text = device.name;
                }
                else
                {
                    if (remaining.Hours > 0)
                    {
                        device.area.areaLabel.Text = device.name + "\nTimer: " + remaining.Hours + ":" + remaining.Minutes + " Hours";
                    }
                    else if (remaining.Minutes > 0)
                    {
                        device.area.areaLabel.Text = device.name + "\nTimer: " + remaining.Minutes + ":" + remaining.Seconds + " Minutes";
                    }
                    else if (remaining.Minutes <= 0)
                    {
                        device.area.areaLabel.Text = device.name + "\nTimer: " + remaining.Seconds + " Seconds";
                    }
                }
            }
        }
        public void Tickalarm(Device device)
        {
            this.Invoke(delgateCountdownalarm, new Object[] { device });

        }
        private void UpdateCountdownalarm(Device device)
        {
            if (device.alarm.status)
            {
                EventDate = device.alarm.starttime;
                TimeSpan remaining = EventDate - DateTime.Now;
                if (remaining.TotalSeconds < 1)
                {
                    device.status = device.alarm.startstatus;
                    Save_Devices();
                    labelColor(device);
                    // Debug.WriteLine("first DONE");
                    AlarmDate = device.alarm.endtime;
                    TimeSpan endremaining = AlarmDate - DateTime.Now;
                    if (endremaining.TotalSeconds < 1)
                    {
                        device.status = device.alarm.endstatus;
                        device.alarm.status = false;
                        device.alarm.startstatus = false;
                        device.alarm.starttime = new DateTime();
                        device.alarm.endstatus = false;
                        device.alarm.endtime = new DateTime();
                        Debug.WriteLine("Alarm ended");
                        Save_Devices();
                        labelColor(device);
                        device.area.areaLabel.Text = device.name;
                    }
                    else
                    {
                        if (endremaining.Hours > 0)
                        {
                            device.area.areaLabel.Text = device.name + "\nEnd Alarm: " + endremaining.Hours + ":" + endremaining.Minutes + " Hours";
                        }
                        else if (endremaining.Minutes > 0)
                        {
                            device.area.areaLabel.Text = device.name + "\nEnd Alarm: " + endremaining.Minutes + ":" + endremaining.Seconds + " Minutes";
                        }
                        else if (endremaining.Minutes <= 0)
                        {
                            device.area.areaLabel.Text = device.name + "\nEnd Alarm: " + endremaining.Seconds + " Seconds";
                        }
                    }
                }
                else
                {
                    if (remaining.Hours > 0)
                    {
                        device.area.areaLabel.Text = device.name + "\nStart Alarm: " + remaining.Hours + ":" + remaining.Minutes + " Hours";
                    }
                    else if (remaining.Minutes > 0)
                    {
                        device.area.areaLabel.Text = device.name + "\nStart Alarm: " + remaining.Minutes + ":" + remaining.Seconds + " Minutes";
                    }
                    else if (remaining.Minutes <= 0)
                    {
                        device.area.areaLabel.Text = device.name + "\nStart Alarm: " + remaining.Seconds + " Seconds";
                    }
                }
            }
        }
        public void Tickupdate(Device device)
        {
            this.Invoke(delgateupdatedatetime, new Object[] { device });

        }
        public void Tickweather(Device device)
        {
            this.Invoke(delegateupdateweather, new Object[] { device });

        }
        private void Updatedatetime(Device device)
        {
            label12.Text = DateTime.Now.ToString();
            CheckElecState();
            // labelColor(device);


            //modeImage(mode);
            //ApplianceRepo.changeState(device);
            //labelColor(device);
        }
        private void UpdateWeather(Device device)
        {
            weather();
            /*  string jsonStr = File.ReadAllText(@"Test.json");
              Root root = JsonConvert.DeserializeObject<Root>(jsonStr);
              label1.Text = root.location.name;
              label2.Text = root.location.country;
              label4.Text = root.current.last_updated;
              root.forecast.forecastday.ForEach(forecast => {
                  if (forecast.date != DateTime.Now.ToString())
                  {
                      label3.Text = forecast.date;
                  }
              });*/
        }
        public void Starttimer(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (device.timer.status == true && IsHandleCreated)
                {
                    Tick(device);
                }
            });
            Thread.Sleep(1000);

        }
        public void Startalarm(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (device.alarm.status == true && IsHandleCreated)
                {
                    Tickalarm(device);
                }
            });
            Thread.Sleep(1000);
        }
        public void startupdate(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                devices.ForEach(device =>
                {

                    Tickupdate(device);
                    // messageToSend += Convert.ToString(device.status ? 1 : 0);
                    //Thread.Sleep(30);
                });
                if (!arduinoCommunication.isConnected())
                {
                    arduinoCommunication.openConnection();
                }
                if (receivedMessage != null)
                {
                    if (InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() => UpdateSecondaryValues(receivedMessage.HeaterTemp, receivedMessage.HouseTemp, receivedMessage.WaterLevel, receivedMessage.Voltage)));
                    }
                    if (receivedMessage.HeaterTemp >= config.HeaterTempLimit && !isHeaterTempReachedLimit)
                    {
                        isHeaterTempReachedLimit = true;
                        devices[2].status = false;
                        devices[3].status = false;
                        arduinoCommunication.sendMessage(devices[2].CalculatePinState());
                        arduinoCommunication.sendMessage(devices[3].CalculatePinState());
                        //arduinoCommunication.sendMessage("2.0");
                        //arduinoCommunication.sendMessage("3.0");
                    }
                    else if (receivedMessage.HeaterTemp < config.HeaterTempLimit)
                        isHeaterTempReachedLimit = false;
                }


                Thread.Sleep(500);
            }
        }
        public void startWeather(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (IsHandleCreated)
                {
                    Tickweather(device);
                }
            });
            Thread.Sleep(3600000);
        }
        private void login(LoginClass logged)
        {
            if (logged.islogged == true)
            {
                label10.Text = "Logged In";
                label10.ForeColor = Color.Green;
                controlp.Visible = true;
                editbtn.Visible = true;
                logsbtn.Visible = true;
                settingsbtn.Visible = true;
                loginbtn.Image = global::Home.Properties.Resources.logout;
            }
            else
            {
                label10.Text = "Not logged In";
                label10.ForeColor = Color.DarkRed;
                loginbtn.Image = global::Home.Properties.Resources.logimage;
                controlp.Visible = false;
                editbtn.Visible = false;
                logsbtn.Visible = false;
                settingsbtn.Visible = false;
                startbtn.Visible = false;
                stopbtn.Visible = false;
            }
        }


        private void heater_Click(object sender, EventArgs e)
        {

        }

        private void Label10_Click(object sender, EventArgs e)
        {

        }


        private void Controlp_Click(object sender, MouseEventArgs e)
        {

            isEditing = false;
            ControlP ControlForm = new ControlP(devices, rows);

            ControlForm.ShowDialog();
        }

        private void Logsbtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            logsform logsform = new logsform(devices, rows);
            logsform.ShowDialog();
        }

        private void Loginbtn_Click(object sender, MouseEventArgs e)
        {

            isEditing = false;
            if (logged.islogged == false)
            {
                Process myprocess = Process.Start("C:\\windows\\system32\\osk.exe");

                Login otherForm = new Login(logged);
                otherForm.ShowDialog();
                myprocess.Kill();
            }
            else if (logged.islogged == true)
            {
                logged.islogged = false;
            }
            login(logged);

        }

        private void Editbtn_Click(object sender, MouseEventArgs e)
        {
            startbtn.Visible = true;
            stopbtn.Visible = true;
        }

        private void Displaybtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            Displayform displayform = new Displayform(devices, currentElecState, rows, this, config);
            displayform.ShowDialog();
            //updatelabel(devices);
            //modeImage(mode);
            //changeimage(mode);
        }

        private void Settingsbtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            Settings settingsForm = new Settings(devices, logged, config);
            settingsForm.ShowDialog();
            updatesettings();
            //changeimage(mode);
            //myprocess.Kill();
        }

        private void Refreshbtn_Click(object sender, MouseEventArgs e)
        {
            //ApplianceRepo.GetAppliances(devices, mode);
            // modeImage(mode);

            label12.Text = DateTime.Now.ToString();
        }

        private void Exitbtn_Click(object sender, MouseEventArgs e)
        {
            Exitlogin displayform = new Exitlogin(logged);
            displayform.ShowDialog();
        }

        private void Startbtn_Click(object sender, MouseEventArgs e)
        {
            if (!isEditing)
            {
                stopbtn.Enabled = true;
                startbtn.Enabled = false;
                isEditing = true;
            }

        }

        private void Stopbtn_Click(object sender, MouseEventArgs e)
        {
            if (isEditing)
            {
                stopbtn.Enabled = false;
                startbtn.Enabled = true;
                isEditing = false;
            }
        }

        private void Label12_Click(object sender, EventArgs e)
        {
            Settings displayform = new Settings(devices, logged, config);
            displayform.ShowDialog();
        }
        private void labelclick(List<Device> devices)
        {
            label13.Click += new EventHandler((sender, e) => Label13_Click(sender, e, devices));
        }
        private void cameraclick(Process process)
        {
            button1.Click += new EventHandler((sender, e) => Button1_Click(sender, e, process));
        }
        private void RunCMD()
        {
            var process = new System.Diagnostics.Process();

            var startInfo = new System.Diagnostics.ProcessStartInfo
            {
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal,
                WorkingDirectory = "C:\\Program Files\\mosquitto",
                FileName = "cmd.exe",
                RedirectStandardInput = true,
                UseShellExecute = false
            };
            process.StartInfo = startInfo;
            process.Start();
            process.StandardInput.WriteLine("mosquitto -c mosquitto.conf");
        }
        private void Label13_Click(object sender, EventArgs e, List<Device> devices)
        {

            //Displayform displayform = new Displayform(devices, currentElecState, rows, this, config);
            //displayform.ShowDialog();
            logsform displayform = new logsform(devices, rows);
            displayform.ShowDialog();
            // MessageBox.Show("Developped by Jad, Charbel, Elio and Roy Sfeir\n\nlatest version 1.8");
        }
        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr hWnd);
        public static void BringProcessToFront(Process process)
        {
            IntPtr handle = process.MainWindowHandle;
            SetForegroundWindow(handle);
        }

        private async void weather()
        {
            HttpResponseMessage response = await client.GetAsync("https://api.weatherapi.com/v1/forecast.json?key=8510e874ebb4400db9a203331220102&q=Lebanon&days=6&aqi=no&alerts=no");
            Root root = JsonConvert.DeserializeObject<Root>(await response.Content.ReadAsStringAsync());
            string weatherimage = "https:" + root.current.condition.icon;
            weatherupdate.Text = root.current.last_updated;
            humiditynum.Text = Convert.ToString(root.current.humidity);
            outsidetemp.Text = Convert.ToString(root.current.temp_c);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.ImageLocation = weatherimage;
        }

        private void Button1_Click(object sender, EventArgs e, Process process)
        {
            process.StartInfo.FileName = ("C:\\Program Files (x86)\\Eye4\\SuperIPCam.exe");
            if (processCheck == false)
            {
                processCheck = true;
                process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                process.Start();
            }
            else if (processCheck == true)
            {
                if (process.HasExited)
                {
                    processCheck = false;
                    process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                    process.Start();
                }
                else
                {
                    BringProcessToFront(process);
                }
            }
        }
        private void Label17_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            weather();
            Weatherform formcon = new Weatherform();
            formcon.ShowDialog();

        }

        private void Label21_Click(object sender, EventArgs e)
        {
            /*mode.Dawle = true;
            mode.Moteur = false;
            //  mode.Solar = false;
            changeimage(mode);*/

        }

        private void Label23_Click(object sender, EventArgs e)
        {
            /*mode.Moteur = true;
            mode.Dawle = false;
            // mode.Solar = true;
            changeimage(mode);*/
        }

        private void Label24_Click(object sender, EventArgs e)
        {
            // mode.Solar = true;
            /* mode.Moteur = false;
             mode.Dawle = false;
             changeimage(mode);*/


        }

        private void Weatherupdate_Click(object sender, EventArgs e)
        {

        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }
    }
}
