using Home.Inverter;
using Home.Models;
using Home.Repositories;
using Home.Repositories.Implementations;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.IO.Compression;
using System.Speech.Synthesis;
using Home.Update;

namespace Home
{
    public delegate void ReceivedMqttMessage(string topic, string message);
    public delegate void ReceivedArduinoMessage(string message);
    public delegate void NanoReceivedArduinoMessage(string message);
    public delegate void ReceivedInverterMessage(string message);
    public partial class Mainform : Form
    {
        public List<Device> devices = new List<Device>();
        private List<Area> areas = new List<Area>();
        private List<OverLoad_logs> overloadlogs = new List<OverLoad_logs>();
        private List<Logsrow> rows = new List<Logsrow>();
        //private DownloadFile downloadfile = new DownloadFile();
        private List<deviceamper> deviceampers = new List<deviceamper>();
        private List<HourlyGraph> hourlyGraphs = new List<HourlyGraph>();
        private List<SaveEnergy> saveEnergies = new List<SaveEnergy>();
        private List<SaveDailyEnergy> saveDailyEnergies = new List<SaveDailyEnergy>();
        private Config config;
        private Text_to_Speech text_To_Speech = new Text_to_Speech();
        private SaveInvInfo saveInvInfo = new SaveInvInfo();
        private Area tempArea = new Area();
        private int lastElecState = -1;
        public int currentElecState = ElecStates.Solar;
        private LoginClass logged = new LoginClass();
        private AppVersion AppVersion = new AppVersion();
        private Device tempDevice;
        public List<Point> points = new List<Point>();
        public ArduinoReceivedMessage receivedMessage;
        public InverterReceivedMessage inverterReceivedMessage;
        public ReceivedNanoArduinoMessage NanoreceivedMessage; // Nano messages
        public string TransferErrormsg;
        private List<warnings> warnings = new List<warnings>();
        private float totalCurrentConsumed = 0.0f;
        private float InverterTotalCurrent = 0.0f;
        private delegate void UpdateCountdownFunc(Device device);
        private delegate void UpdateCountdownFuncSecond();
        private delegate void UpdateSecondaryValuesDelegate(int heaterTemp, int houseTemp, int waterLevel);
        private delegate void UpdateThirdValuesDelegate(float voltage, float current, float power, float energy);
        private Point mousePosition;
        private bool isEditing = false;
        public bool isClosing = false;

        private UpdateCountdownFunc delgateCountdown;
        private UpdateCountdownFunc delgateCountdownalarm;
        private UpdateCountdownFuncSecond delgateDeviceAmper;
        private UpdateCountdownFunc delgateCountdownDailyAlarm;
        private UpdateCountdownFunc delgateCountdownListAlarm;
        private UpdateCountdownFuncSecond delgateupdatedatetime;
        private UpdateCountdownFuncSecond delgateupdateHourly;
        private UpdateCountdownFuncSecond delegateupdateweather;
        public readonly BackgroundWorker backgroundWorker = new BackgroundWorker();
        public readonly BackgroundWorker backgroundWorkers = new BackgroundWorker();
        public readonly BackgroundWorker backgroundWorkerAmper = new BackgroundWorker();
        public readonly BackgroundWorker backgroundWorkerDailyalarm = new BackgroundWorker();
        public readonly BackgroundWorker backgroundWorkerListAlarms = new BackgroundWorker();
        public readonly BackgroundWorker updatetime = new BackgroundWorker();
        public readonly BackgroundWorker updateHourly = new BackgroundWorker();
        private readonly BackgroundWorker updateweathercheck = new BackgroundWorker();
        private Process process = new Process();
        private HttpClient client = new HttpClient();
        //private bool refrigeratorTimerIsUp = false, isRefrigeratorTimerOn = false, otherTimerisUp = false, isOtherTimerOn = false;
        private bool otherTimerisUp = false, isOtherTimerOn = false;
        private bool isHeaterTempReachedLimit = false;
        public ArduinoCommunication arduinoCommunication;
        public MqttCommunication mqttCommunication;
        public NanoArduinoCommunication nanoArduinoCommunication;
        public InverterCommunication inverterCommunication;
        public bool DisableMainInvMessage = false;
        private bool wirlessediting = false;
        private bool checkform = false;
        public string TotalAmper { get; set; }
        public string getvoltage { get; set; }
        public string power { get; set; }
        private bool processCheck { get; set; }
        private DateTime EventDate { get; set; }
        private DateTime AlarmDate { get; set; }

        private bool stopbackgroundSecond = true;
        public bool customBackgroundWorker = false;
        private Form form;
        public System.Windows.Forms.Timer Showlabel = new System.Windows.Forms.Timer();
        public bool LoadFrormRunning = false;
        // ------------------------------------------- GRAPH --------------------------------------------------- //
        private int z;
        private float calculatehourly;
        private int CalculateEachStep;
        private int x = 0;
        private DateTime newdatetime = new DateTime();
        private int x1 = 0;
        private string tempID = "";
        private bool NextStep = false;
        private bool info = false;
        // ------------------------------------------- GRAPH --------------------------------------------------- //
        //private string Load_Save_Path = "D:\\shared\\C# Desktop Application\\"; // main
        // private string Load_Save_Path = @""; // my pc
        private string Load_Save_Path = "C:\\automat\\C# Desktop Application\\"; // my pc
        public bool stopspecificBackgroundworker_Timer = true;
        public bool stopspecificBackgroundworker_Alarm = true;
        public bool stopspecificBackgroundworker_DailyAlarm = true;

        public Mainform()
        {
            InitializeComponent();
            this.Width = 1280;
            this.Height = 1024;
            //cleanscreenLabel.Size = new System.Drawing.Size(this.Width, this.Height);
            //cleanscreenLabel.Visible = false;
            ReceivedMqttMessage receivedMqttMessage = ProcessMqttMessage;
            ReceivedArduinoMessage receivedArduinoMessage = ProcessArduinoMessage;
            ReceivedInverterMessage receivedInverterMessage = ProcessInverterMessage;
            NanoReceivedArduinoMessage receivedNanoMessage = ProcessNanoArduinoMessage;
            arduinoCommunication = new ArduinoCommunication(receivedArduinoMessage);
            mqttCommunication = new MqttCommunication(receivedMqttMessage);
            nanoArduinoCommunication = new NanoArduinoCommunication(receivedNanoMessage);
            inverterCommunication = new InverterCommunication(receivedInverterMessage);
            //wirelessCommunication = new WirelessCommunication(this, receivedWirelessMessage);
            this.KeyPreview = true;
            backgroundINV.BackColor = Color.FromArgb(5, 0, 0, 0);
            this.KeyUp += Label1_KeyUp;
            this.label1.Click += Label1_Click1;
            this.label1.MouseMove += Mainform_MouseMove;
            this.FormClosing += Mainform_FormClosing;
            minimize.MouseEnter += Minimize_MouseEnter;
            minimize.MouseLeave += Minimize_MouseLeave;
            //cleanscreenLabel.MouseMove += CleanscreenLabel_MouseMove;
            Load_Devices();
            label12.Text = DateTime.Now.ToString();
            //backgroundINV.BackColor = Color.FromArgb(20, 255, 255, 255);

            Load_Logs();
            delgateCountdownDailyAlarm = new UpdateCountdownFunc(UpdateCountdownDaily);
            backgroundWorkerDailyalarm.DoWork += new DoWorkEventHandler(mode3_BgWorker);
            object[] parametersDailyalarm = new object[] { devices, isClosing };
            backgroundWorkerDailyalarm.RunWorkerAsync(parametersDailyalarm);
            ///
            delgateCountdownListAlarm = new UpdateCountdownFunc(updateCountdownListAlarm);
            backgroundWorkerListAlarms.DoWork += new DoWorkEventHandler(mode9_BgWorker);
            object[] parameterListAlarm = new object[] { devices, isClosing };
            backgroundWorkerListAlarms.RunWorkerAsync(parameterListAlarm);
            ////
            delgateCountdown = new UpdateCountdownFunc(UpdateCountdown);
            backgroundWorker.DoWork += new DoWorkEventHandler(mode1_BgWorker);
            object[] parameters = new object[] { devices, isClosing };
            backgroundWorker.RunWorkerAsync(parameters);
            ////
            txtenergy.Text = "0";
            delgateDeviceAmper = new UpdateCountdownFuncSecond(UpdateDeviceAmper);
            backgroundWorkerAmper.DoWork += new DoWorkEventHandler(mode4_BgWorker);
            object[] parametersAmper = new object[] { devices, isClosing };
            backgroundWorkerAmper.RunWorkerAsync(parametersAmper);
            ////
            delgateCountdownalarm = new UpdateCountdownFunc(UpdateCountdownalarm);
            backgroundWorkers.DoWork += new DoWorkEventHandler(mode2_BgWorker);
            object[] alarmparameters = new object[] { devices, isClosing };
            backgroundWorkers.RunWorkerAsync(alarmparameters);
            ////
            delgateupdatedatetime = new UpdateCountdownFuncSecond(Updatedatetime);
            updatetime.DoWork += new DoWorkEventHandler(updatetime_BgWorker);
            object[] datetimeparameters = new object[] { devices, isClosing };
            updatetime.RunWorkerAsync(datetimeparameters);
            ////
            delgateupdateHourly = new UpdateCountdownFuncSecond(UpdatedateHourly);
            updateHourly.DoWork += new DoWorkEventHandler(updateHourly_BgWorker);
            //object[] hourlyparameters = new object[] { devices, isClosing };
            //updateHourly.RunWorkerAsync(hourlyparameters);
            ////
            delegateupdateweather = new UpdateCountdownFuncSecond(UpdateWeather);
            updateweathercheck.DoWork += new DoWorkEventHandler(UpdateWeater_BgWorker);
            object[] weatherparameters = new object[] { devices, isClosing };
            updateweathercheck.RunWorkerAsync(weatherparameters);
            ////


            login(logged);
            labelclick(devices);
            cameraclick(process);
            load_version();
            //processCheck = false;
            button2.Visible = false;

            Load_Configuration();
            weather();
            sendDateTime();
            //Device dev = devices.Find(device => device.timer.status == true);
            //Device dev2 = devices.Find(device => device.alarm.status == true);
            //checkdailyalarm();
        }

        private void CleanscreenLabel_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void Form_MouseMove(object sender, MouseEventArgs e)
        {

        }
        public void other_Form_MouseMove()
        {
            Showlabel.Stop();
            //cleanscreenLabel.Visible = false;
        }
        private void Minimize_MouseLeave(object sender, EventArgs e)
        {
            minimize.ForeColor = Color.Black;
        }

        private void Minimize_MouseEnter(object sender, EventArgs e)
        {
            minimize.ForeColor = Color.Red;
        }

        private void Label1_Click1(object sender, EventArgs e)
        {
            int xmin;
            int ymin;
            int newXmax;
            int newYmax;
            Showlabel.Stop();
            if (editlabelPos)
            {
                devices[editdeviceID].area.areaLabel.Location = new System.Drawing.Point(mousePosition.X, mousePosition.Y);
                xmin = devices[editdeviceID].area.xMin;
                ymin = devices[editdeviceID].area.yMin;
                newXmax = devices[editdeviceID].area.xMax + (mousePosition.X - xmin);
                newYmax = devices[editdeviceID].area.yMax + (mousePosition.Y - ymin);

                //area.areaLabel.Size = new System.Drawing.Size(area.xMax - area.xMin, area.yMax - area.yMin);
                devices[editdeviceID].area.labelCurrentValue.Location = new System.Drawing.Point((newXmax + mousePosition.X) / 2 - 35, (newYmax + mousePosition.Y) / 2 + 25);
                devices[editdeviceID].area.Overloadlabel.Location = new System.Drawing.Point(mousePosition.X, (newYmax + mousePosition.Y) / 2 - 10);
                devices[editdeviceID].area.xMax = newXmax;
                devices[editdeviceID].area.yMax = newYmax;
                devices[editdeviceID].area.xMin = mousePosition.X;
                devices[editdeviceID].area.yMin = mousePosition.Y;
            }
        }
        private void Label1_KeyUp(object sender, KeyEventArgs e)
        {
            if (isEditing)
            {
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
            if (wirlessediting == true)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    tempDevice.area = tempArea;
                    tempArea.calculateBoundries(this.Width, this.Height);
                    wirlessediting = false;
                    this.drawLabel(tempArea, tempDevice);
                    editwireless.Visible = false;
                    this.areas.Add(tempArea);
                    Debug.WriteLine(tempDevice.name);
                    this.devices.Add(tempDevice);
                    Save_Devices();
                    tempArea = new Area();
                    labelColor(tempDevice);
                    button2.Visible = false;
                }
            }
        }


        private void ProcessMqttMessage(string topic, string message)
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
                    wirlessediting = true;
                    BeginInvoke(new Action(() =>
                        {
                            editwireless.Visible = true;
                            editwireless.Text = "Press Enter or Save button";
                            button2.Visible = true;
                        }));
                }
            }
            else if (topic.StartsWith("cmnd/wired") && topic.EndsWith("POWER"))
            {
                int devIdxFromTopic = Convert.ToInt32(topic.Split('/')[2]);
                if (devIdxFromTopic < devices.Count)
                {
                    Device device = devices.FirstOrDefault(dev => dev.deviceid == devIdxFromTopic);
                    Debug.WriteLine("Device " + device.name + " State " + device.status);
                    device.status = message.ToLower() == "on" ? true : false;
                    labelColor(device);
                    if (device.btnOnOff != null)
                    {
                        device.btnOnOff.BackgroundImage = device.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
                    }
                }
            }
            else if (topic.StartsWith("stat"))
            {
                string secondTopicArg = topic.Split('/')[1];
                Device device = devices.FirstOrDefault(dev => dev.topic != null && dev.topic.Contains(secondTopicArg));
                if (device != null)
                {
                    device.status = message.ToLower() == "on" ? true : false;

                    labelColor(device);
                    if (device.btnOnOff != null)
                    {
                        device.btnOnOff.BackgroundImage = device.status ? global::Home.Properties.Resources.Updated_Disj_On : global::Home.Properties.Resources.Updated_Disj_Off;
                    }
                }
            }
        }

        private void Load_Configuration()
        {
            //if (File.Exists("D:\\shared\\C# Desktop Application\\Config.json"))
            if (File.Exists(Load_Save_Path + "Config.json"))
            {
                string configStr = File.ReadAllText(Load_Save_Path + "Config.json");
                config = JsonConvert.DeserializeObject<Config>(configStr);
            }
            else
            {
                form = new Settings(devices, logged, config, this);
                form.MouseMove += Form_MouseMove;
                form.ShowDialog();
            }
        }
        public void updateThirdValues(float voltage, float current, float powerPZM, float energy)
        {
            //txtVoltage.Text = Convert.ToString(voltage);
            MDtotalamp.Text = Convert.ToString(current);
            txtPower.Text = Convert.ToString(powerPZM);
            txtenergy.Text = Convert.ToString(energy);
            power = txtPower.Text;
        }
        //public void UpdateSecondaryValues(int heaterTemp, int houseTemp, int waterLevel, int voltage,int powerInv,float totalamp,int energy)
        public void UpdateSecondaryValues(int heaterTemp, int houseTemp, int waterLevel)
        {
            heatertemp.Text = Convert.ToString(heaterTemp);

            getvoltage = txtVoltage.Text;
            int yWaterloc = 535;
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
        public void ProcessNanoArduinoMessage(string message)
        {
            if (message.StartsWith("$"))
            {
                string filtered_message = message.TrimStart('$');
                try
                {
                    NanoreceivedMessage = JsonConvert.DeserializeObject<ReceivedNanoArduinoMessage>(filtered_message);


                }
                catch (Exception ex)
                {
                    Debug.WriteLine("error here 3" + ex.Message);

                }
            }
        }
        public int MessageNum = 0;
        private string Inverter_Power = "";
        public void ProcessInverterMessage(string message)
        {
            if (message.StartsWith("(") && MessageNum == 0 && DisableMainInvMessage == false && !message.Contains("ACK"))
            {
                string filtered_message = message.TrimStart('(');
                try
                {

                    string[] SplitMessage = filtered_message.Split(' ');
                    txtVoltage.Text = SplitMessage[2];
                    txtbattVolt.Text = SplitMessage[8];
                    if (SplitMessage[5].TrimStart('0') == "")
                    {
                        txtLoadPower.Text = "0";
                    }
                    else
                    {
                        txtLoadPower.Text = SplitMessage[5].TrimStart('0');
                    }
                    if (SplitMessage[6].TrimStart('0') == "")
                    {
                        txtLoadPercent.Text = "0";
                    }
                    else
                    {
                        txtLoadPercent.Text = SplitMessage[6].TrimStart('0');
                    }
                    if (SplitMessage[9].TrimStart('0') == "")
                    {
                        txtbattCharg.Text = "0";
                    }
                    else
                    {
                        txtbattCharg.Text = SplitMessage[9].TrimStart('0');

                    }
                    if (SplitMessage[10].TrimStart('0') == "")
                    {
                        txtBattCapacity.Text = "0";
                    }
                    else
                    {
                        txtBattCapacity.Text = SplitMessage[10].TrimStart('0');
                    }
                    if (SplitMessage[12].TrimStart('0') == "")
                    {
                        txtPVinputCurrent.Text = "0";
                    }
                    else
                    {
                        txtPVinputCurrent.Text = SplitMessage[12].TrimStart('0');
                    }
                    if (SplitMessage[13].TrimStart('0') == "")
                    {
                        txtPVinputVoltage.Text = "0";

                    }
                    else
                    {
                        txtPVinputVoltage.Text = SplitMessage[13].TrimStart('0');
                    }
                    if (SplitMessage[15].TrimStart('0') == "")
                    {
                        txtBattDischarge.Text = "0";

                    }
                    else
                    {
                        txtBattDischarge.Text = SplitMessage[15].TrimStart('0');

                    }
                    if (SplitMessage[19].TrimStart('0') == "")
                    {
                        txtPVpower.Text = "0";
                    }
                    else
                    {
                        txtPVpower.Text = SplitMessage[19].TrimStart('0');
                        Inverter_Power = txtPVpower.Text;
                        max_reached_power(Inverter_Power);
                    }
                    double loadpower = Convert.ToDouble(txtLoadPower.Text);
                    double ACvoltage = Convert.ToDouble(txtVoltage.Text);
                    try
                    {
                        double InvAmps = loadpower / ACvoltage;
                        InverterTotalCurrent = (float)InvAmps;
                        labelTotalAmper.Text = InvAmps.ToString("0.00");
                    }
                    catch (Exception ex)
                    {
                        if (warnings == null)
                        {
                            warnings = new List<warnings>();

                        }
                        warnings.Add(new warnings()
                        {
                            datetime = DateTime.Now,
                            Warningnumb = warnings.Count,
                            WarningMessage = " here 10 " + ex.Message,
                        });
                    }
                    if (Convert.ToDouble(txtbattVolt.Text) < 27)
                    {
                        if (Convert.ToInt32(txtLoadPower.Text) > 0)
                        {
                            label37.Visible = true;
                            label9.Visible = true;
                            batteryTimeDischarge.Visible = true;
                            //int batteryTimeDischargeCal = 240 / Convert.ToInt16(txtBattDischarge.Text);
                            double batteryTimeDischargeCal = 130 * Convert.ToDouble(txtbattVolt.Text) * 0.9 / Convert.ToInt32(txtLoadPower.Text);
                            batteryTimeDischarge.Text = batteryTimeDischargeCal.ToString("0.0");
                        }
                    }
                    else
                    {
                        label37.Visible = false;
                        label9.Visible = false;
                        batteryTimeDischarge.Visible = false;
                    }
                    //InvOverLoad("Request");
                    if (MaxCurrent == 0)
                    {
                        MessageNum = 3;
                    }
                    else
                    {
                        MessageNum = 2;
                    }
                    message = "";
                }
                catch (Exception ex)
                {
                    /* if (warnings == null)
                     {
                         warnings = new List<warnings>();

                     }
                     warnings.Add(new warnings()
                     {
                         datetime = DateTime.Now,
                         Warningnumb = warnings.Count,
                         WarningMessage = "Top " + MessageNum + " " + message,
                     });*/

                }
            }
            else if (message.Contains("ACK") && message.StartsWith("(") && MessageNum == 3 && DisableMainInvMessage == false)
            {
                //DisableMainInvMessage = true;
                //switchCommand = true;
                inverterCommunication.GetString = "";
                inverterCommunication.gotresponse = false;
                // inverterCommunication.GetString = "";
                //inverterCommunication.gotresponse = false;
                //message = "";
                //MessageNum = 0;

                //inverterCommunication.SendMessage("QPIRI");
            }
            else if (message.StartsWith("(") && MessageNum == 1 && DisableMainInvMessage == false)
            {
                inverterCommunication.GetString = "";
                inverterCommunication.gotresponse = false;

                //DisableMainInvMessage = false;
                //switchCommand = false;
                message.TrimStart('(');
                string[] NewMessage = message.Split(' ');
                ACmaxCurrent.Text = NewMessage[13];
                MaxCurrent = Convert.ToInt16(NewMessage[13]);
                saveInvInfo.MaxCurrent = MaxCurrent;
                saveInvInfo.ChargeSourcePriority = Convert.ToInt16(NewMessage[17]);
                SaveInverterInfo();
                //message = "";
                inverterCommunication.GetString = "";
                inverterCommunication.gotresponse = false;
                MessageNum = 0;
            }
            else if (message.StartsWith("(") && MessageNum == 2 && DisableMainInvMessage == false)
            {
                //DisableMainInvMessage = false;
                Sendmessage = message;
                InvOverLoad(message);
                //message = " ";
                //ProcessInverterMessage("");
            }
            else
            {
                Sendmessage = message;
            }
        }
        int current_max_power = 0;
        // DateTime datetime_today = new DateTime();
        private void max_reached_power(string power)
        {
            int new_max_power = Convert.ToInt32(power);
            if (new_max_power > current_max_power)
            {
                current_max_power = new_max_power;
                max_powerlabel.Text = power;
                using (StreamWriter sw = File.AppendText(Load_Save_Path + "MaxPowerReached.txt"))
                {
                    sw.WriteLine(DateTime.Now.ToString() + " " + max_powerlabel.Text);
                }
                //if()
                if (saveInvInfo.PowerPeakLogs == null)
                {
                    saveInvInfo.PowerPeakLogs = new List<PowerPeakLogs>();
                    saveInvInfo.PowerPeakLogs.Add(new PowerPeakLogs()
                    {
                        power_DateTime = Convert.ToDateTime(DateTime.Now.ToString()),
                        max_power = power,
                    });
                }
                else
                {
                    var peaklogs = saveInvInfo.PowerPeakLogs.Find(logs => logs.power_DateTime.ToString("dd") == DateTime.Now.ToString("dd"));
                    if (peaklogs != null)
                    {
                        peaklogs.power_DateTime = Convert.ToDateTime(DateTime.Now.ToString());
                        peaklogs.max_power = power;
                    }
                    else
                    {
                        saveInvInfo.PowerPeakLogs.Add(new PowerPeakLogs()
                        {
                            power_DateTime = Convert.ToDateTime(DateTime.Now.ToString()),
                            max_power = power,
                        });
                    }
                }
                SaveInverterInfo();
            }
            DateTime datenow = DateTime.Parse("23:59:00");
            if (DateTime.Now.ToString("HH:mm:ss") == datenow.ToString("HH:mm:ss"))
            {
                current_max_power = 0;
                max_powerlabel.Text = "----";
            }
        }
        public string Sendmessage;
        //private string ReceivedOverLoadMessage;
        public int MaxCurrent = 0;
        private void InvOverLoad(string message)
        {
            string fillter_message = message.TrimStart('(');
            char[] messageToChar = fillter_message.ToCharArray();
            string resultMessage = string.Join(" ", messageToChar);
            //MessageBox.Show(resultMessage);
            string[] newResultMessage = resultMessage.Split(' ');
            Device deviceToBeTurnedOff = new Device();
            if (DateTime.Now >= DateTime.Parse("00:00:00") && DateTime.Now <= DateTime.Parse("06:30:00"))
            {
                if (newResultMessage[12] == "1")
                {
                    deviceToBeTurnedOff = devices[8];
                    if (deviceToBeTurnedOff.status == true)
                    {

                        if (warnings == null)
                        {
                            warnings = new List<warnings>();

                        }
                        warnings.Add(new warnings()
                        {
                            datetime = DateTime.Now,
                            Warningnumb = warnings.Count,
                            WarningMessage = deviceToBeTurnedOff.name + " has been turned off " + txtbattVolt.Text + " V",
                        });

                        NotificationModel notificationModel = new NotificationModel()
                        {
                            content = devices[8].name + " has been turned Off ",
                            title = "Inverter Overload ",// + DateTime.Now.ToString(),
                            alertLevel = NotificaionLevel.WARNING,
                            dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                        };
                        mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                        SoundPlayer sndplayr = new
                        SoundPlayer(Home.Properties.Resources.Ta2LRef);
                        sndplayr.Play();
                        mouveMouse();
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = labelTotalAmper.Text + " A " + txtPVpower.Text + " W " + txtbattVolt.Text + " V",
                            status = "Off " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                        });
                        Save_Rows();
                        deviceToBeTurnedOff.status = false;
                        //deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        //deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        //HideOverloadlabel(deviceToBeTurnedOff.area);
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                        labelColor(deviceToBeTurnedOff);
                    }
                }
            }
            else
            {
                if (newResultMessage[12] == "1")
                {
                    mouveMouse();
                    deviceToBeTurnedOff = devices[3];
                    if (deviceToBeTurnedOff.status == true)
                    {


                        NotificationModel notificationModel = new NotificationModel()
                        {
                            content = deviceToBeTurnedOff.name + " has been turned Off ",
                            title = "Inverter Overload ",// + DateTime.Now.ToString(),
                            alertLevel = NotificaionLevel.WARNING,
                            dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                        };
                        mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                        SoundPlayer sndplayr = new
                   SoundPlayer(Home.Properties.Resources.Ta2HM);
                        sndplayr.Play();
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = labelTotalAmper.Text + " A " + txtPVpower.Text + " W " + txtbattVolt.Text + " V",
                            status = "Off " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                        });
                        Save_Rows();
                        deviceToBeTurnedOff.status = false;
                        //deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        //deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        //HideOverloadlabel(deviceToBeTurnedOff.area);
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                        labelColor(deviceToBeTurnedOff);
                    }
                    else
                    {
                        deviceToBeTurnedOff = devices[7];
                        if (deviceToBeTurnedOff.status == true)
                        {


                            NotificationModel notificationModel = new NotificationModel()
                            {
                                content = deviceToBeTurnedOff.name + " has been turned Off ",
                                title = "Inverter Overload ",// + DateTime.Now.ToString(),
                                alertLevel = NotificaionLevel.WARNING,
                                dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                            };
                            mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                            SoundPlayer sndplayr = new
                                SoundPlayer(Home.Properties.Resources.Ta2WM);
                            sndplayr.Play();
                            if (rows == null)
                            {
                                rows = new List<Logsrow>();
                            }
                            rows.Add(new Logsrow()
                            {
                                datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                                name = deviceToBeTurnedOff.name,
                                action = "Overload",
                                value = labelTotalAmper.Text + " A " + txtPVpower.Text + " W " + txtbattVolt.Text + " V",
                                status = "Off " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                            });
                            Save_Rows();
                            deviceToBeTurnedOff.status = false;
                            //Overload_Audio(deviceToBeTurnedOff);
                            //deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                            //deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                            labelColor(deviceToBeTurnedOff);
                            HideOverloadlabel(deviceToBeTurnedOff.area);
                            arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                            deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                        }
                        else
                        {
                            deviceToBeTurnedOff = devices[8];
                            if (deviceToBeTurnedOff.status == true)
                            {
                                if (warnings == null)
                                {
                                    warnings = new List<warnings>();

                                }
                                warnings.Add(new warnings()
                                {
                                    datetime = DateTime.Now,
                                    Warningnumb = warnings.Count,
                                    WarningMessage = deviceToBeTurnedOff.name + " has been turned off " + txtbattVolt.Text + " V",
                                });
                                if (rows == null)
                                {
                                    rows = new List<Logsrow>();
                                }
                                rows.Add(new Logsrow()
                                {
                                    datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                                    name = deviceToBeTurnedOff.name,
                                    action = "Overload",
                                    value = labelTotalAmper.Text + " A " + txtPVpower.Text + " W " + txtbattVolt.Text + " V",
                                    status = "Off " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                                });
                                Save_Rows();
                                deviceToBeTurnedOff.status = false;
                                //deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                                //deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                                //HideOverloadlabel(deviceToBeTurnedOff.area);
                                arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                                deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                                labelColor(deviceToBeTurnedOff);
                                NotificationModel notificationModel = new NotificationModel()
                                {
                                    content = deviceToBeTurnedOff.name + " has been turned Off ",
                                    title = "Inverter Overload ",// + DateTime.Now.ToString(),
                                    alertLevel = NotificaionLevel.WARNING,
                                    dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                                };
                                mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                                SoundPlayer sndplayr = new
                                    SoundPlayer(Home.Properties.Resources.Ta2LRef);
                                sndplayr.Play();
                            }
                        }
                    }
                }
            }
            inverterCommunication.GetString = "";
            inverterCommunication.gotresponse = false;
            MessageNum = 0;
        }
        //private List<string> ard_message = new List<string>();
        private void save_TXT(string message)
        {
            using (StreamWriter sw = File.AppendText(Load_Save_Path + "SeperateLogs.txt"))
            {
                sw.WriteLine(message + " " + DateTime.Now.ToString());
            }
        }

        public void ProcessArduinoMessage(string message)
        {

            if (message.StartsWith("!"))
            {
                string filtered_message = message.TrimStart('!');
                try
                {
                    receivedMessage = JsonConvert.DeserializeObject<ArduinoReceivedMessage>(filtered_message);
                    currentElecState = receivedMessage.ElecState;
                    //string strResulatJson = JsonConvert.SerializeObject(ard_message);

                }
                catch (Exception e)
                {
                    Debug.WriteLine("Json error " + e.Message);
                    if (warnings == null)
                    {
                        warnings = new List<warnings>();
                    }
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Warning #008 " + e.Message,
                    });
                }
                if (receivedMessage != null && receivedMessage.Current != null && IsHandleCreated)
                    if (receivedMessage.Current.Count == 10 && devices.Count >= 10)
                    {
                        float totalConsumedPowerWithoutInverter = 0.0f;
                        totalCurrentConsumed = 0.0f;
                        devices.ForEach(device =>
                        {
                            if (device.deviceid > 9)
                                return; ///// changed this
                            device.current = receivedMessage.Current[device.deviceid];
                            if (device.deviceid > 3 && device.deviceid != 7)
                            {
                                //Debug.WriteLine("without washer " + device.deviceid);
                                totalConsumedPowerWithoutInverter += receivedMessage.Current[device.deviceid];
                            }
                            else if (device.deviceid > 0 || device.deviceid == 7)
                            {
                                //Debug.WriteLine("with washer " + device.deviceid);
                                totalCurrentConsumed += receivedMessage.Current[device.deviceid];
                            }
                            //else if(device.deviceid == 0)
                            //{
                            //    Debug.WriteLine("Device current : "+device.current + " status : " + device.status);
                            //}
                            if (IsHandleCreated)
                                BeginInvoke(new Action(() =>
                                {
                                    device.area.labelCurrentValue.Text = receivedMessage.Current[device.deviceid] + " A";
                                }));
                            //if (device.deviceid == 9)
                            //{
                            //    device.status = !device.status;
                            //    arduinoCommunication.sendMessage(device.CalculatePinState());
                            //    device.updateWiredDeviceMqtt(mqttCommunication);
                            //    device.status = !device.status; //change here and above and changed in drawlabel
                            //}
                            //else
                            //{
                            arduinoCommunication.sendMessage(device.CalculatePinState());
                            device.updateWiredDeviceMqtt(mqttCommunication);
                            //}


                        });
                        if (devices.ElementAt(0).status)
                        {
                            float inverterConsumption = Math.Abs(devices.ElementAt(0).current - totalConsumedPowerWithoutInverter);
                            totalCurrentConsumed += inverterConsumption + totalConsumedPowerWithoutInverter;
                            devices.ElementAt(0).current = inverterConsumption;
                            if (IsHandleCreated)
                                BeginInvoke(new Action(() =>
                                {
                                    devices.ElementAt(0).area.labelCurrentValue.Text = devices.ElementAt(0).current.ToString("0.00") + " A";
                                    //labelTotalAmper.Text = totalCurrentConsumed.ToString("0.00");
                                    //txtPower.Text = Convert.ToString(Convert.ToInt32(receivedMessage.Voltage * totalCurrentConsumed));
                                }));
                        }
                        else
                        {
                            totalCurrentConsumed += totalConsumedPowerWithoutInverter;
                            BeginInvoke(new Action(() =>
                            {
                                devices.ElementAt(0).area.labelCurrentValue.Text = "0 A";
                                //labelTotalAmper.Text = totalCurrentConsumed.ToString("0.00");
                                //txtPower.Text = Convert.ToString(Convert.ToInt32(receivedMessage.Voltage * totalCurrentConsumed));

                            }));
                        }
                        Thread.Sleep(255);
                    }
                //TotalAmper = labelTotalAmper.Text;
            }
        }
        private void Mainform_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
        }
        private void mode3_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parametersDailyalarm = e.Argument as object[];
            while (!(bool)parametersDailyalarm[1] && stopspecificBackgroundworker_DailyAlarm == false)
            {
                Startdailyalarm((List<Device>)parametersDailyalarm[0]);
            }
            Debug.WriteLine("Thread has finished its job Daily Alarm");
        }
        private void mode9_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parametersDailyalarm = e.Argument as object[];
            while (!(bool)parametersDailyalarm[1])
            {
                StartListAlarm((List<Device>)parametersDailyalarm[0]);
            }
            Debug.WriteLine("Thread has finished its job List Alarm");
        }

        private void mode4_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1] && customBackgroundWorker == false)
            {
                StartDeviceAmper((List<Device>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job Device Amper");
        }

        private void mode1_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1] && stopspecificBackgroundworker_Timer == false)
            {
                Starttimer((List<Device>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job TIMER");
        }
        private void mode2_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] alarmparameters = e.Argument as object[];
            while (!(bool)alarmparameters[1] && stopspecificBackgroundworker_Alarm == false)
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
        private void updateHourly_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] hourlyparameters = e.Argument as object[];
            while (!(bool)hourlyparameters[1] && stopbackgroundSecond == false)
            {
                startupdateHourly((List<Device>)hourlyparameters[0]);
            }
            Debug.WriteLine("Thread has finished its job everything");
        }
        private bool stop_weather = true;
        private void UpdateWeater_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] weatherparameters = e.Argument as object[];
            while (!(bool)weatherparameters[1] && stop_weather == false)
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
            Showlabel.Stop();
            mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }


        private void load_version()
        {
            if (File.Exists(Load_Save_Path + "version.json"))
            {
                try
                {
                    string jsonStr = File.ReadAllText(Load_Save_Path + "version.json");
                    this.AppVersion = JsonConvert.DeserializeObject<AppVersion>(jsonStr);

                }
                catch (Exception ex)
                {

                }
            }
            //AppVersion.version = AppVersion.version;
        }
        private void Load_Devices()
        {
            if (File.Exists(Load_Save_Path + "AreaInfo.json"))
            {
                try
                {
                    JsonError = false;
                    string jsonStr = File.ReadAllText(Load_Save_Path + "AreaInfo.json");
                    this.devices = JsonConvert.DeserializeObject<List<Device>>(jsonStr);
                    foreach (Device dev in devices)
                    {
                        drawLabel(dev.area, dev);
                        dev.DisableStartup = false;
                    }
                }
                catch (Exception ex)
                {
                    arduinoCommunication.transfererrormessage = "Error #012 AreaInfo file couldn't be loaded";
                    save_TXT("Error #012 AreaInfo file couldn't be loaded");
                    JsonError = true;
                    //FileInfo fi = new FileInfo("D:\\shared\\C# Desktop Application\\AreaInfo.json");
                    //FileInfo fi = new FileInfo("D:\\shared\\mosquitto\\AreaInfo.json");
                    FileInfo fi = new FileInfo("C:\\automat\\mosquitto\\AreaInfo.json");
                    fi.CopyTo(Load_Save_Path+"AreaInfo.json", true);
                    appReloader();
                }
            }
            if (File.Exists(Load_Save_Path + "Login.json"))
            {
                string jsonStr = File.ReadAllText(Load_Save_Path + "Login.json");
                this.logged = JsonConvert.DeserializeObject<LoginClass>(jsonStr);
            }
        }
        public static void appReloader()
        {
            Process.Start(Application.ExecutablePath);
            Process.GetCurrentProcess().Close();
            Process.GetCurrentProcess().Kill();
        }


        public bool JsonError = false;
        private void Load_Logs()
        {
            if (!JsonError)
                if (File.Exists(Load_Save_Path + "LogsRows.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "LogsRows.json");
                        this.rows = JsonConvert.DeserializeObject<List<Logsrow>>(jsonStr);
                        JsonError = false;
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #007 Logs file couldn't be loaded";
                        save_TXT("Error #007 Logs file couldn't be loaded");
                        JsonError = true;
                        FileInfo fi = new FileInfo("C:\\automat\\mosquitto\\LogsRows.json");
                        //FileInfo fi = new FileInfo("C:\\automat\\mosquitto\\LogsRows.json");
                        fi.CopyTo(Load_Save_Path+"LogsRows.json", true);
                        appReloader();
                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "DeviceAmper.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "DeviceAmper.json");
                        this.deviceampers = JsonConvert.DeserializeObject<List<deviceamper>>(jsonStr);
                        JsonError = false;
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #008  Device Amp file couldn't be loaded";
                        JsonError = true;
                        //FileInfo fi = new FileInfo("D:\\shared\\mosquitto\\DeviceAmper.json");
                        FileInfo fi = new FileInfo("C:\\automat\\mosquitto\\DeviceAmper.json");
                        fi.CopyTo(Load_Save_Path+"DeviceAmper.json", true);
                        appReloader();
                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "Energy.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "Energy.json");
                        this.saveEnergies = JsonConvert.DeserializeObject<List<SaveEnergy>>(jsonStr);
                        JsonError = false;
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #011  Energy file couldn't be loaded";
                        JsonError = true;
                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "DailyEnergy.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "DailyEnergy.json");
                        this.saveDailyEnergies = JsonConvert.DeserializeObject<List<SaveDailyEnergy>>(jsonStr);
                        JsonError = false;
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #012  Energy file couldn't be loaded";
                        JsonError = true;
                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "OverLoadlogs.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "OverLoadlogs.json");
                        this.overloadlogs = JsonConvert.DeserializeObject<List<OverLoad_logs>>(jsonStr);
                        JsonError = false;
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #009 Over-Load logs file couldn't be loaded";
                        JsonError = true;

                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "Hourly.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "Hourly.json");
                        this.hourlyGraphs = JsonConvert.DeserializeObject<List<HourlyGraph>>(jsonStr);
                        JsonError = false;
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #010  Hourly file couldn't be loaded";
                        JsonError = true;
                        //FileInfo fi = new FileInfo("D:\\shared\\mosquitto\\Hourly.json");
                        FileInfo fi = new FileInfo("C:\\automat\\mosquitto\\Hourly.json");
                        //fi.CopyTo("D:\\shared\\mosquitto\\Hourly.json", true);

                        fi.CopyTo(Load_Save_Path+"Hourly.json", true);
                        appReloader();
                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "InverterInfo.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "InverterInfo.json");
                        this.saveInvInfo = JsonConvert.DeserializeObject<SaveInvInfo>(jsonStr);
                        JsonError = false;
                        //current_max_power = this.saveInvInfo.PowerPeakLogs;
                        var peaklogs = saveInvInfo.PowerPeakLogs.Find(logs => logs.power_DateTime.ToString("dd") == DateTime.Now.ToString("dd"));
                        if (peaklogs != null)
                        {
                            current_max_power = Convert.ToInt32(peaklogs.max_power);
                            max_powerlabel.Text = peaklogs.max_power;
                        }
                        else
                        {
                            current_max_power = 0;
                            max_powerlabel.Text = "----";
                        }
                        //MaxCurrent = saveInvInfo.MaxCurrent;
                        ACmaxCurrent.Text = Convert.ToString(saveInvInfo.MaxCurrent);
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #010  InverterInfo file couldn't be loaded";
                        JsonError = true;
                    }
                }
            if (JsonError == false)
                if (File.Exists(Load_Save_Path + "text_To_Speech.json"))
                {
                    try
                    {
                        string jsonStr = File.ReadAllText(Load_Save_Path + "text_To_Speech.json");
                        this.text_To_Speech = JsonConvert.DeserializeObject<Text_to_Speech>(jsonStr);
                        JsonError = false;
                        SpeechSynthesizer synthesizer = new SpeechSynthesizer();
                        synthesizer.Volume = text_To_Speech.volume;  // 0...100
                        synthesizer.Rate = text_To_Speech.rate;
                        //MaxCurrent = saveInvInfo.MaxCurrent;
                        //ACmaxCurrent.Text = Convert.ToString(saveInvInfo.MaxCurrent);
                    }
                    catch (Exception ex)
                    {
                        arduinoCommunication.transfererrormessage = "Error #010  text_To_Speech file couldn't be loaded";
                        JsonError = true;
                    }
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
            area.areaLabel.Text = device.name + "\nDisabled";
            area.areaCount = areas.Count;
            area.areaLabel.BackColor = System.Drawing.Color.Gray;
            if (device.bitmap_image != null)
            {
                Bitmap myBitmap = new Bitmap(device.bitmap_image);
                Image.GetThumbnailImageAbort myCallback =
                            new Image.GetThumbnailImageAbort(ThumbnailCallback);
                Image myThumbnail = myBitmap.GetThumbnailImage((device.area.xMax - device.area.xMin) - 10, (device.area.yMax - device.area.yMin) - 10,
                        myCallback, IntPtr.Zero);
                area.areaLabel.Image = myThumbnail;
                area.areaLabel.Text = "";

            }
            ////
            area.labelCurrentValue = new Label();
            area.labelCurrentValue.AutoSize = true;
            area.labelCurrentValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            area.labelCurrentValue.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
            area.labelCurrentValue.ForeColor = Color.Black;
            area.labelCurrentValue.Location = new System.Drawing.Point((area.xMax + area.xMin) / 2 - 35, (area.yMax + area.yMin) / 2 + 25);
            area.labelCurrentValue.Text = "0.0 A";
            area.labelCurrentValue.BackColor = Color.Transparent;
            area.labelCurrentValue.BringToFront();
            ////////
            this.label1.Controls.Add(area.labelCurrentValue);
            this.label1.Controls.Add(area.areaLabel);
            labelColor(device);
            area.initArea();
            OnoFFlabel(area);
            device.initTest(this, devices);

        }
        public bool editdevices = false;
        public bool editlabelPos = false;
        public int editdeviceID = -1;
        public bool ThumbnailCallback()
        {
            return false;
        }
        private void SaveInverterInfo()
        {
            string strResulatJson = JsonConvert.SerializeObject(saveInvInfo);
            File.WriteAllText(Load_Save_Path + "InverterInfo.json", strResulatJson);
        }
        private void Save_Devices()
        {
            string strResulatJson = JsonConvert.SerializeObject(devices);
            File.WriteAllText(Load_Save_Path + "AreaInfo.json", strResulatJson);
        }
        private void Save_HourlyGraph()
        {
            string strResulatJson = JsonConvert.SerializeObject(hourlyGraphs);
            File.WriteAllText(Load_Save_Path + "Hourly.json", strResulatJson);
        }
        private void Save_Checkups()
        {
            string strResulatJson = JsonConvert.SerializeObject(deviceampers);
            File.WriteAllText(Load_Save_Path + "DeviceAmper.json", strResulatJson);
        }
        private void Save_OverLoad_logs()
        {
            string strResulatJson = JsonConvert.SerializeObject(overloadlogs);
            File.WriteAllText(Load_Save_Path + "OverLoadlogs.json", strResulatJson);
        }
        private void Save_Rows()
        {
            string strResulatJson = JsonConvert.SerializeObject(rows);
            File.WriteAllText(Load_Save_Path + "LogsRows.json", strResulatJson);
        }
        private void Save_Energy()
        {
            string strResulatJson = JsonConvert.SerializeObject(saveEnergies);
            File.WriteAllText(Load_Save_Path + "Energy.json", strResulatJson);
        }
        private void Save_DailyEnergy()
        {
            string strResulatJson = JsonConvert.SerializeObject(saveDailyEnergies);
            File.WriteAllText(Load_Save_Path + "DailyEnergy.json", strResulatJson);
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

        /* private void ProcessEdlState()
         {
             if (totalCurrentConsumed > config.EdlCurrentLimit)
             {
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
                 if (deviceToBeTurnedOff.deviceid < 8 && refrigeratorTimerIsUp && deviceToBeTurnedOff.deviceid > 1)
                 {
                     refrigeratorTimerIsUp = false;
                 }
                 if (deviceToBeTurnedOff.deviceid == 8 || deviceToBeTurnedOff.deviceid == 1)
                 {
                     if (refrigeratorTimerIsUp)
                     {
                         if (rows == null)
                         {
                             rows = new List<Logsrow>();
                         }
                         rows.Add(new Logsrow()
                         {
                             datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                             name = deviceToBeTurnedOff.name,
                             action = "Overload " + DateTime.Now.ToString(),
                             value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                             status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                         });
                         Save_Rows();
                         deviceToBeTurnedOff.status = false;
                         deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                         deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                         labelColor(deviceToBeTurnedOff);
                         HideOverloadlabel(deviceToBeTurnedOff.area);
                         arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         mouveMouse();
                         refrigeratorTimerIsUp = false;
                         NotificationModel notificationModel = new NotificationModel()
                         {
                             content = deviceToBeTurnedOff.name + " has been turned OFF" + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                             title = "Overload ",// + DateTime.Now.ToString(),
                             alertLevel = NotificaionLevel.WARNING,
                             dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                         };
                         mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                         Overload_Audio(deviceToBeTurnedOff);
                         if (overloadlogs == null)
                         {
                             overloadlogs = new List<OverLoad_logs>();
                         }
                         devices.ForEach(dev =>
                         {
                             if (dev.status == true)
                             {
                                 overloadlogs.Add(new OverLoad_logs()
                                 {
                                     overloaddatetime = DateTime.Now,
                                     devicename = dev.name,
                                     deviceAmper = dev.current
                                 });
                             }
                         });
                         Save_OverLoad_logs();
                         //deviceToBeTurnedOff.current = 0;
                     }
                     else if (!isRefrigeratorTimerOn)
                     {
                         isRefrigeratorTimerOn = true;
                         timerHideLabel.Interval = 3000; // 3 seconds.
                         timerHideLabel.Tick += TimerTurnoff_Ticks;
                         timerHideLabel.Start();
                     }
                 }
                 else
                 {
                     if (otherTimerisUp && devicetoberturnedoff_ID == deviceToBeTurnedOff.deviceid)
                     {

                         if (rows == null)
                         {
                             rows = new List<Logsrow>();
                         }
                         rows.Add(new Logsrow()
                         {
                             datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                             name = deviceToBeTurnedOff.name,
                             action = "Overload",
                             value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                             status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                         });
                         Save_Rows();
                         deviceToBeTurnedOff.status = false;
                         deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                         deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                         mouveMouse();
                         labelColor(deviceToBeTurnedOff);
                         HideOverloadlabel(deviceToBeTurnedOff.area);
                         arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         otherTimerisUp = false;
                         devicetoberturnedoff_ID = -1;
                         NotificationModel notificationModel = new NotificationModel()
                         {
                             content = deviceToBeTurnedOff.name + " has been turned OFF" + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                             title = "Overload ",// + DateTime.Now.ToString(),
                             alertLevel = NotificaionLevel.WARNING,
                             dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                         };
                         mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));

                         Overload_Audio(deviceToBeTurnedOff);
                         if (overloadlogs == null)
                         {
                             overloadlogs = new List<OverLoad_logs>();
                         }
                         devices.ForEach(dev =>
                         {
                             if (dev.status == true)
                             {
                                 overloadlogs.Add(new OverLoad_logs()
                                 {
                                     overloaddatetime = DateTime.Now,
                                     devicename = dev.name,
                                     deviceAmper = dev.current
                                 });
                             }
                         });
                         Save_OverLoad_logs();

                         //deviceToBeTurnedOff.current = 0;

                     }
                     else if (!isOtherTimerOn && !otherTimerisUp)
                     {
                         isOtherTimerOn = true;
                         devicetoberturnedoff_ID = deviceToBeTurnedOff.deviceid;
                         timerHideLabels.Interval = 3000; // 3 seconds.
                         timerHideLabels.Tick += TimerTurnoff_Tick;
                         timerHideLabels.Start();
                     }
                     else if (otherTimerisUp && devicetoberturnedoff_ID != deviceToBeTurnedOff.deviceid)
                     {
                         otherTimerisUp = false;
                     }
                 }
             }
         }*/

        private void TimerTurnoff_Tick(object sender, EventArgs e)
        {
            otherTimerisUp = true;
            isOtherTimerOn = false;
            //  overloadEDLReached = false;
            timerHideLabels.Stop();
        }

        private void TimerTurnoff_Ticks(object sender, EventArgs e)
        {
            //refrigeratorTimerIsUp = true;
            //isRefrigeratorTimerOn = false;
            timerHideLabel.Stop();
        }
        /* private void ProcessMotorState()
         {
             if (totalCurrentConsumed > config.MotorCurrentLimit)
             {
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
                 if (deviceToBeTurnedOff.deviceid < 8 && refrigeratorTimerIsUp && deviceToBeTurnedOff.deviceid > 1)
                 {
                     refrigeratorTimerIsUp = false;

                 }
                 if (deviceToBeTurnedOff.deviceid == 8 || deviceToBeTurnedOff.deviceid == 1)
                 {
                     if (refrigeratorTimerIsUp)
                     {
                         if (rows == null)
                         {
                             rows = new List<Logsrow>();
                         }
                         rows.Add(new Logsrow()
                         {
                             datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                             name = deviceToBeTurnedOff.name,
                             action = "Overload",
                             value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                             status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                         });
                         Save_Rows();
                         deviceToBeTurnedOff.status = false;
                         deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                         deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                         labelColor(deviceToBeTurnedOff);
                         HideOverloadlabel(deviceToBeTurnedOff.area);
                         arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         refrigeratorTimerIsUp = false;
                         mouveMouse();
                         NotificationModel notificationModel = new NotificationModel()
                         {
                             content = deviceToBeTurnedOff.name + " has been turned OFF" + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                             title = "Overload ",// + DateTime.Now.ToString(),
                             alertLevel = NotificaionLevel.WARNING,
                             dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                         };
                         mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));

                         Overload_Audio(deviceToBeTurnedOff);
                         if (overloadlogs == null)
                         {
                             overloadlogs = new List<OverLoad_logs>();
                         }
                         devices.ForEach(dev =>
                         {
                             if (dev.status == true)
                             {
                                 overloadlogs.Add(new OverLoad_logs()
                                 {
                                     overloaddatetime = DateTime.Now,
                                     devicename = dev.name,
                                     deviceAmper = dev.current
                                 });
                             }
                         });
                         Save_OverLoad_logs();
                         deviceToBeTurnedOff.current = 0;
                     }
                     else if (!isRefrigeratorTimerOn)
                     {
                         isRefrigeratorTimerOn = true;
                         timerHideLabel.Interval = 3000; // 3 seconds.
                         timerHideLabel.Tick += TimerTurnoff_Ticks;
                         timerHideLabel.Start();
                     }
                 }

                 else
                 {
                     if (otherTimerisUp && devicetoberturnedoff_ID == deviceToBeTurnedOff.deviceid)
                     {
                         if (rows == null)
                         {
                             rows = new List<Logsrow>();
                         }
                         rows.Add(new Logsrow()
                         {
                             datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                             name = deviceToBeTurnedOff.name,
                             action = "Overload",
                             value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                             status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                         });
                         Save_Rows();
                         deviceToBeTurnedOff.status = false;
                         deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                         deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                         labelColor(deviceToBeTurnedOff);
                         HideOverloadlabel(deviceToBeTurnedOff.area);
                         arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         otherTimerisUp = false;
                         devicetoberturnedoff_ID = -1;
                         mouveMouse();
                         NotificationModel notificationModel = new NotificationModel()
                         {
                             content = deviceToBeTurnedOff.name + " has been turned OFF" + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                             title = "Overload ",// + DateTime.Now.ToString(),
                             alertLevel = NotificaionLevel.WARNING,
                             dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                         };
                         mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));

                         Overload_Audio(deviceToBeTurnedOff);
                         if (overloadlogs == null)
                         {
                             overloadlogs = new List<OverLoad_logs>();
                         }
                         devices.ForEach(dev =>
                         {
                             if (dev.status == true)
                             {
                                 overloadlogs.Add(new OverLoad_logs()
                                 {
                                     overloaddatetime = DateTime.Now,
                                     devicename = dev.name,
                                     deviceAmper = dev.current
                                 });
                             }
                         });
                         Save_OverLoad_logs();
                         deviceToBeTurnedOff.current = 0;

                     }
                     else if (!isOtherTimerOn && !otherTimerisUp)
                     {
                         isOtherTimerOn = true;
                         devicetoberturnedoff_ID = deviceToBeTurnedOff.deviceid;
                         timerHideLabels.Interval = 3000; // 3 seconds.
                         timerHideLabels.Tick += TimerTurnoff_Tick;
                         timerHideLabels.Start();
                     }
                     else if (otherTimerisUp && devicetoberturnedoff_ID != deviceToBeTurnedOff.deviceid)
                     {
                         otherTimerisUp = false;
                     }
                 }
             }
         }
         private int devicetoberturnedoff_ID;

         private void ProcessSolarState()
         {
             if (totalCurrentConsumed > config.SolarCurrentLimit)
             {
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
                 if (deviceToBeTurnedOff.deviceid < 8 && deviceToBeTurnedOff.deviceid > 1 && refrigeratorTimerIsUp)
                 {
                     refrigeratorTimerIsUp = false;
                 }
                 if (deviceToBeTurnedOff.deviceid == 8 || deviceToBeTurnedOff.deviceid == 1)
                 {
                     if (refrigeratorTimerIsUp)
                     {
                         if (rows == null)
                         {
                             rows = new List<Logsrow>();
                         }
                         rows.Add(new Logsrow()
                         {
                             datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                             name = deviceToBeTurnedOff.name,
                             action = "Overload",
                             value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                             status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                         });
                         Save_Rows();
                         deviceToBeTurnedOff.status = false;
                         deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                         deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                         labelColor(deviceToBeTurnedOff);
                         HideOverloadlabel(deviceToBeTurnedOff.area);
                         arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         refrigeratorTimerIsUp = false;
                         mouveMouse();
                         NotificationModel notificationModel = new NotificationModel()
                         {
                             content = deviceToBeTurnedOff.name + " has been turned OFF" + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                             title = "Overload ",// + DateTime.Now.ToString(),
                             alertLevel = NotificaionLevel.WARNING,
                             dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                         };
                         mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));

                         Overload_Audio(deviceToBeTurnedOff);
                         if (overloadlogs == null)
                         {
                             overloadlogs = new List<OverLoad_logs>();
                         }
                         devices.ForEach(dev =>
                         {
                             if (dev.status == true)
                             {
                                 overloadlogs.Add(new OverLoad_logs()
                                 {
                                     overloaddatetime = DateTime.Now,
                                     devicename = dev.name,
                                     deviceAmper = dev.current
                                 });
                             }
                         });
                         Save_OverLoad_logs();
                         deviceToBeTurnedOff.current = 0;
                     }
                     else if (!isRefrigeratorTimerOn)
                     {
                         isRefrigeratorTimerOn = true;
                         timerHideLabel.Interval = 3000; // 3 seconds.
                         timerHideLabel.Tick += TimerTurnoff_Ticks;
                         timerHideLabel.Start();
                     }
                 }
                 else
                 {
                     if (otherTimerisUp && devicetoberturnedoff_ID == deviceToBeTurnedOff.deviceid)
                     {
                         if (rows == null)
                         {
                             rows = new List<Logsrow>();
                         }
                         rows.Add(new Logsrow()
                         {
                             datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                             name = deviceToBeTurnedOff.name,
                             action = "Overload",
                             value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                             status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                         });
                         Save_Rows();
                         deviceToBeTurnedOff.status = false;
                         deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                         deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                         labelColor(deviceToBeTurnedOff);
                         HideOverloadlabel(deviceToBeTurnedOff.area);
                         arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                         deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                         otherTimerisUp = false;
                         mouveMouse();
                         devicetoberturnedoff_ID = -1;
                         NotificationModel notificationModel = new NotificationModel()
                         {
                             content = deviceToBeTurnedOff.name + " has been turned OFF" + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                             title = "Overload ",// + DateTime.Now.ToString(),
                             alertLevel = NotificaionLevel.WARNING,
                             dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                         };
                         mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));

                         Overload_Audio(deviceToBeTurnedOff);
                         if (overloadlogs == null)
                         {
                             overloadlogs = new List<OverLoad_logs>();
                         }
                         devices.ForEach(dev =>
                         {
                             if (dev.status == true)
                             {
                                 overloadlogs.Add(new OverLoad_logs()
                                 {
                                     overloaddatetime = DateTime.Now,
                                     devicename = dev.name,
                                     deviceAmper = dev.current
                                 });
                             }
                         });
                         Save_OverLoad_logs();
                         deviceToBeTurnedOff.current = 0;
                     }
                     else if (!isOtherTimerOn && !otherTimerisUp)
                     {
                         isOtherTimerOn = true;
                         devicetoberturnedoff_ID = deviceToBeTurnedOff.deviceid;
                         timerHideLabels.Interval = 3000; // 3 seconds.
                         timerHideLabels.Tick += TimerTurnoff_Tick;
                         timerHideLabels.Start();
                     }
                     else if (otherTimerisUp && devicetoberturnedoff_ID != deviceToBeTurnedOff.deviceid)
                     {
                         otherTimerisUp = false;
                     }
                 }
             }
         }*/
        private bool overloadEDLReached = false;
        private bool timer_edl_ended = false;
        private void ProcessEdlState()
        {
            if (NanoreceivedMessage.current > config.EdlCurrentLimit)
            {
                Device deviceToBeTurnedOff = new Device();
                //deviceToBeTurnedOff = devices[DeviceTobeTurnoff_ID];

                if (overloadEDLReached == false)
                {

                    if (devices[2].status == true)
                    {
                        deviceToBeTurnedOff = devices[2];
                        overloadEDLReached = true;
                    }
                    else
                    {
                        if (devices[3].status == true)
                        {
                            deviceToBeTurnedOff = devices[3];
                            overloadEDLReached = true;
                        }
                        else
                        {
                            if (devices[7].status == true)
                            {
                                deviceToBeTurnedOff = devices[7];
                                overloadEDLReached = true;
                            }
                        }
                    }
                }
                if (overloadEDLReached == true && timer_edl_ended == false)
                {
                    timer_edl_ended = true;
                    timerHideLabels.Interval = 2000; // 3 seconds.
                    timerHideLabels.Tick += timer_ended;
                    timerHideLabels.Start();
                    if (rows == null)
                    {
                        rows = new List<Logsrow>();
                    }
                    rows.Add(new Logsrow()
                    {
                        datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                        name = deviceToBeTurnedOff.name,
                        action = "Overload",
                        value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                        status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                    });
                    Save_Rows();
                    NotificationModel notificationModel = new NotificationModel()
                    {
                        content = deviceToBeTurnedOff.name + " has been turned OFF " + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                        title = "Overload ",// + DateTime.Now.ToString(),
                        alertLevel = NotificaionLevel.WARNING,
                        dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                    };
                    mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                    deviceToBeTurnedOff.status = false;
                    Overload_Audio(deviceToBeTurnedOff);
                    deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                    deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                    labelColor(deviceToBeTurnedOff);
                    HideOverloadlabel(deviceToBeTurnedOff.area);
                    arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                    deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                    mouveMouse();
                }

            }
        }
        private void timer_ended(object sender, EventArgs e)
        {
            overloadEDLReached = false;
            timer_edl_ended = false;
            timerHideLabels.Stop();
        }
        private void ProcessMotorState()
        {
            /* if (devices.ElementAt(0).status == false)
             {
                 if (NanoreceivedMessage.current > config.MotorCurrentLimit)
                 {
                     Device deviceToBeTurnedOff = new Device();
                     deviceToBeTurnedOff = devices[DeviceTobeTurnoff_ID];

                     if (deviceToBeTurnedOff.status == true)
                     {

                         if (otherTimerisUp && !isOtherTimerOn)
                         {
                             otherTimerisUp = false;
                             if (rows == null)
                             {
                                 rows = new List<Logsrow>();
                             }
                             rows.Add(new Logsrow()
                             {
                                 datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                                 name = deviceToBeTurnedOff.name,
                                 action = "Overload",
                                 value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + TotalAmper + " A",
                                 status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                             });
                             Save_Rows();
                             NotificationModel notificationModel = new NotificationModel()
                             {
                                 content = deviceToBeTurnedOff.name + " has been turned OFF " + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                                 title = "Overload ",// + DateTime.Now.ToString(),
                                 alertLevel = NotificaionLevel.WARNING,
                                 dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                             };
                             mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                             deviceToBeTurnedOff.status = false;
                             Overload_Audio(deviceToBeTurnedOff);
                             deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                             deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                             labelColor(deviceToBeTurnedOff);
                             HideOverloadlabel(deviceToBeTurnedOff.area);
                             arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                             deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                             mouveMouse();
                             /*if (overloadlogs == null)
                              {
                                  overloadlogs = new List<OverLoad_logs>();
                              }
                              devices.ForEach(dev =>
                              {
                                  if (dev.status == true)
                                  {
                                      overloadlogs.Add(new OverLoad_logs()
                                      {
                                          overloaddatetime = DateTime.Now,
                                          devicename = dev.name,
                                          deviceAmper = dev.current
                                      });
                                  }
                              });
                              Save_OverLoad_logs();*/
            /*     DeviceTobeTurnoff_ID = 1;
             }
             if (!isOtherTimerOn && !otherTimerisUp)
             {
                 isOtherTimerOn = true;
                 timerHideLabels.Interval = 2000; // 3 seconds.
                 timerHideLabels.Tick += TimerTurnoff_Tick;
                 timerHideLabels.Start();

             }

         }
         else if (deviceToBeTurnedOff.status == false && otherTimerisUp == false)
         {
             if (DeviceTobeTurnoff_ID < 9)
             {
                 DeviceTobeTurnoff_ID++;
             }
         }
     }
 }*/
            if (devices.ElementAt(0).status == true)
            {
                Device tobeturnedoff = new Device();
                tobeturnedoff = devices.ElementAt(0);
                if (NanoreceivedMessage.current >= 4.8)
                {
                    if (!timeractiveIsOn && !TurnInvOff)
                    {
                        timeractiveIsOn = true;
                        timerActivated.Interval = 1000; // 3 seconds.
                        timerActivated.Tick += timerActivated_Tick;
                        timerActivated.Start();
                    }
                    if (TurnInvOff && !timeractiveIsOn)
                    {
                        TurnInvOff = false;
                        //devices.ElementAt(0).status = false;
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = tobeturnedoff.name,
                            action = "Overload",
                            value = Convert.ToString(tobeturnedoff.current) + " A" + "\n Total : " + MDtotalamp + " A",
                            status = (tobeturnedoff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                        });
                        Save_Rows();
                        NotificationModel notificationModel = new NotificationModel()
                        {
                            content = tobeturnedoff.name + " has been turned OFF " + tobeturnedoff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                            title = "Overload ",// + DateTime.Now.ToString(),
                            alertLevel = NotificaionLevel.WARNING,
                            dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                        };
                        mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                        tobeturnedoff.status = false;
                        //Overload_Audio(deviceToBeTurnedOff);
                        tobeturnedoff.area.areaLabel.Enabled = false;
                        tobeturnedoff.area.Overloadlabel.Visible = true;
                        labelColor(tobeturnedoff);
                        HideOverloadlabel(tobeturnedoff.area);
                        arduinoCommunication.sendMessage(tobeturnedoff.CalculatePinState());
                        tobeturnedoff.updateWiredDeviceMqtt(mqttCommunication);
                        mouveMouse();
                    }
                    else if (TurnInvOff && timeractiveIsOn)
                    {
                        TurnInvOff = false;
                    }
                }
            }
        }
        private int DeviceTobeTurnoff_ID = 1;
        private bool timeractiveIsOn = false;
        private bool TurnInvOff = false;
        private void timerActivated_Tick(object sender, EventArgs e)
        {
            //devicename.Visible = false;
            timeractiveIsOn = false;
            TurnInvOff = true;
            timerActivated.Stop();
        }
        private void ProcessSolarState()
        {
            if (InverterTotalCurrent > config.SolarCurrentLimit)
            {
                Device deviceToBeTurnedOff = new Device();
                deviceToBeTurnedOff = devices[DeviceTobeTurnoff_ID];

                if (deviceToBeTurnedOff.status == true)
                {

                    if (otherTimerisUp && !isOtherTimerOn)
                    {
                        otherTimerisUp = false;
                        if (rows == null)
                        {
                            rows = new List<Logsrow>();
                        }
                        rows.Add(new Logsrow()
                        {
                            datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                            name = deviceToBeTurnedOff.name,
                            action = "Overload",
                            value = Convert.ToString(deviceToBeTurnedOff.current) + " A" + "\n Total : " + labelTotalAmper.Text + " A",
                            status = (deviceToBeTurnedOff.status ? "On" : "Off") + " " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar")
                        });
                        Save_Rows();
                        NotificationModel notificationModel = new NotificationModel()
                        {
                            content = deviceToBeTurnedOff.name + " has been turned OFF " + deviceToBeTurnedOff.current + " (A) while it's " + (currentElecState == ElecStates.Dawle ? "Dawle" : currentElecState == ElecStates.Motor ? "Motor" : "Solar"),
                            title = "Overload ",// + DateTime.Now.ToString(),
                            alertLevel = NotificaionLevel.WARNING,
                            dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                        };
                        mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                        deviceToBeTurnedOff.status = false;
                        Overload_Audio(deviceToBeTurnedOff);
                        deviceToBeTurnedOff.area.areaLabel.Enabled = false;
                        deviceToBeTurnedOff.area.Overloadlabel.Visible = true;
                        labelColor(deviceToBeTurnedOff);
                        HideOverloadlabel(deviceToBeTurnedOff.area);
                        arduinoCommunication.sendMessage(deviceToBeTurnedOff.CalculatePinState());
                        deviceToBeTurnedOff.updateWiredDeviceMqtt(mqttCommunication);
                        mouveMouse();
                        DeviceTobeTurnoff_ID = 1;
                    }
                    if (!isOtherTimerOn && !otherTimerisUp)
                    {
                        isOtherTimerOn = true;
                        timerHideLabels.Interval = 2000; // 3 seconds.
                        timerHideLabels.Tick += TimerTurnoff_Tick;
                        timerHideLabels.Start();
                    }

                }
                else if (deviceToBeTurnedOff.status == false && otherTimerisUp == false)
                {
                    if (DeviceTobeTurnoff_ID < 9)
                    {
                        DeviceTobeTurnoff_ID++;
                    }
                }
            }
        }
        private void Overload_Audio(Device device)
        {
            SoundPlayer sndplayr = new
                    SoundPlayer(Home.Properties.Resources.Ta2AC12);
            switch (device.deviceid)
            {
                case 1:
                    sndplayr = new
                    SoundPlayer(Home.Properties.Resources.Ta2AC12);
                    sndplayr.Play();
                    break;
                case 2:
                    sndplayr = new
                    SoundPlayer(Home.Properties.Resources.Ta2HD);
                    sndplayr.Play();
                    break;
                case 3:
                    sndplayr = new
                    SoundPlayer(Home.Properties.Resources.Ta2HM);
                    sndplayr.Play();
                    break;
                case 4:
                    sndplayr = new
                    SoundPlayer(Home.Properties.Resources.Ta2LR);
                    sndplayr.Play(); break;
                case 5:
                    sndplayr = new
                SoundPlayer(Home.Properties.Resources.Ta2Beds);
                    sndplayr.Play(); break;
                case 6:
                    sndplayr = new
                SoundPlayer(Home.Properties.Resources.Ta2Kit);
                    sndplayr.Play(); break;
                case 7:
                    sndplayr = new
                 SoundPlayer(Home.Properties.Resources.Ta2WM);
                    sndplayr.Play(); break;
                case 8:
                    sndplayr = new
                SoundPlayer(Home.Properties.Resources.Ta2LRef);
                    sndplayr.Play(); break;
                default: break;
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

        private bool EnergySaved = false;
        private void CheckElecState()
        {
            Image solar = global::Home.Properties.Resources.solar3;
            Image nosolar = global::Home.Properties.Resources.no_solar;
            if (currentElecState == ElecStates.Dawle)
            {
                if (currentElecState != lastElecState)
                {
                    EnergySaved = true;
                    save_current_energy();
                    txtPower.Text = "0";
                    MDtotalamp.Text = "0";
                    SoundPlayer sndplayr = new
                    SoundPlayer(Home.Properties.Resources.EjitLD);
                    sndplayr.Play();
                    //DisableMainInvMessage = true;
                    MaxCurrent = 0;
                    inverterCommunication.GetString = "";
                    inverterCommunication.gotresponse = false;
                    MessageNum = 0;

                    changeimage(currentElecState);
                }
                if (!devices.ElementAt(0).status)
                {
                    label3.Image = solar;
                    label2.BackColor = Color.Red;

                }
                else
                {
                    label3.Image = nosolar;
                    label2.BackColor = Color.White;

                }
                ProcessEdlState();

            }
            else if (currentElecState == ElecStates.Motor)
            {
                if (currentElecState != lastElecState)
                {
                    EnergySaved = true;
                    save_current_energy();
                    SoundPlayer sndplayr = new
                    SoundPlayer(Home.Properties.Resources.EjaLM);
                    sndplayr.Play();
                    changeimage(currentElecState);
                    //EnergySaved = true;
                    MaxCurrent = 0;
                    inverterCommunication.GetString = "";
                    inverterCommunication.gotresponse = false;
                    //DisableMainInvMessage = true;
                    MessageNum = 0;
                    txtPower.Text = "0";
                    MDtotalamp.Text = "0";
                    //arduinoCommunication.sendElec("Motor");
                }
                if (!devices.ElementAt(0).status)
                {

                    label3.Image = solar;
                    label2.BackColor = Color.Red;
                }

                else
                {
                    label3.Image = nosolar;
                    label2.BackColor = Color.White;
                }
                ProcessMotorState();
            }
            else
            {
                if (currentElecState != lastElecState)
                {
                    txtPower.Text = "0";
                    MDtotalamp.Text = "0";
                    currentElecState = ElecStates.Solar;
                    label2.BackColor = Color.White;
                    save_current_energy();
                    if (lastElecState == ElecStates.Dawle)
                    {
                        SoundPlayer sndplayr = new
                        SoundPlayer(Home.Properties.Resources.Ra7itLD);
                        sndplayr.Play();
                        nanoArduinoCommunication.sendMessage("reset energy");

                        //arduinoCommunication.sendLastElec("Dawle");
                        NotificationModel notificationModel = new NotificationModel()
                        {
                            content = "E D L electricity was cut",
                            title = "Mode Changed ",// + DateTime.Now.ToString(),
                            dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                            alertLevel = NotificaionLevel.INFO
                        };
                        mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                    }
                    else if (lastElecState == ElecStates.Motor)
                    {
                        SoundPlayer sndplayr = new
                        SoundPlayer(Home.Properties.Resources.Ra7LM);
                        sndplayr.Play();
                        //arduinoCommunication.sendLastElec("Motor");
                        NotificationModel notificationModel = new NotificationModel()
                        {
                            content = "Motor electricity was cut",
                            title = "Mode Changed ",// + DateTime.Now.ToString(),
                            dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                            alertLevel = NotificaionLevel.INFO
                        };
                        mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                    }
                    changeimage(currentElecState);
                }
                ProcessSolarState();
            }

            lastElecState = currentElecState;
        }

        private void save_current_energy()
        {
            if (EnergySaved == true)
            {
                EnergySaved = false;
                if (saveEnergies == null)
                {
                    saveEnergies = new List<SaveEnergy>();
                    saveEnergies.Add(new SaveEnergy()
                    {
                        monthdate = Convert.ToDateTime(DateTime.Now.ToString()),
                        EnergyCount = NanoreceivedMessage.energy,
                        Elec_Mode = lastElecState,
                    });
                }
                else
                {
                    SaveEnergy energylogs = saveEnergies.Find(findenergy => findenergy.monthdate.ToString("MM") == DateTime.Now.ToString("MM") && findenergy.Elec_Mode == lastElecState);
                    if (energylogs != null)
                    {
                        energylogs.EnergyCount += NanoreceivedMessage.energy;
                    }
                    else
                    {
                        saveEnergies.Add(new SaveEnergy()
                        {
                            monthdate = Convert.ToDateTime(DateTime.Now.ToString()),
                            EnergyCount = NanoreceivedMessage.energy,
                            Elec_Mode = lastElecState,
                        });
                    }
                }
                Save_Energy();
                if (saveDailyEnergies == null)
                {
                    saveDailyEnergies = new List<SaveDailyEnergy>();
                    saveDailyEnergies.Add(new SaveDailyEnergy()
                    {
                        dayDate = Convert.ToDateTime(DateTime.Now.ToString()),
                        DailyEnergy = NanoreceivedMessage.energy,
                        Elec_Mode = lastElecState,
                    });
                }
                else
                {
                    SaveDailyEnergy energylogs = saveDailyEnergies.Find(findenergy => findenergy.dayDate.ToString("dd") == DateTime.Now.ToString("dd") && findenergy.Elec_Mode == lastElecState);
                    if (energylogs != null)
                    {
                        energylogs.DailyEnergy += NanoreceivedMessage.energy;
                    }
                    else
                    {
                        saveDailyEnergies.Add(new SaveDailyEnergy()
                        {
                            dayDate = Convert.ToDateTime(DateTime.Now.ToString()),
                            DailyEnergy = NanoreceivedMessage.energy,
                            Elec_Mode = lastElecState,
                        });
                    }
                }
                Save_DailyEnergy();
                nanoArduinoCommunication.sendMessage("reset energy");
            }
        }
        private bool timer_ref_ended = false;
        private void TimerTurnoff_Tick_two(object sender, EventArgs e)
        {
            devices[8].area.areaLabel.Text = devices[8].name;
            devices[8].area.areaLabel.Enabled = true;
            devices[8].area.labelCurrentValue.Visible = true;
            if (AppVersion.skip_startup == false)
            {
                devices[8].status = devices[8].dawleStartup;
            }
            labelColor(devices[8]);
            timer_ref_ended = false;
            timerHideLabels.Stop();
        }
        private void DawleStats()
        {

            devices.ForEach(device =>
            {
                if (device.dawleEnable == true)
                {
                    if (!timer_ref_ended && device.deviceid == 8)
                    {
                        timer_ref_ended = true;
                        timerHideLabels.Interval = 30000; // 3 seconds.
                        timerHideLabels.Tick += TimerTurnoff_Tick_two;
                        timerHideLabels.Start();
                    }
                    else
                    {
                        device.area.areaLabel.Text = device.name;
                        device.area.areaLabel.Enabled = true;
                        device.area.labelCurrentValue.Visible = true;
                        if (AppVersion.skip_startup == false)
                        {
                            if (device.deviceid == 0 || device.deviceid == 9)
                            {
                                if (!device.DisableStartup_DawleOnly)
                                {
                                    device.status = device.dawleStartup;
                                }
                            }
                            else
                            {
                                device.status = device.dawleStartup;
                            }
                        }
                        labelColor(device);
                        if (device.topic != null)
                            device.toggleWirelessDevice(mqttCommunication);
                        if (device.bitmap_image != null)
                        {
                            device.area.areaLabel.Text = "";
                        }
                    }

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
                    if (device.topic != null)
                        device.toggleWirelessDevice(mqttCommunication);
                    if (device.bitmap_image != null)
                    {
                        device.area.areaLabel.Text = "Disabled";
                    }
                }

                //arduinoCommunication.sendMessage(device.CalculatePinState());
                //device.updateWiredDeviceMqtt(mqttCommunication);
            });
            if (AppVersion.skip_startup == true)
            {
                AppVersion.skip_startup = false;
                save_appversion();
            }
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
                    if (AppVersion.skip_startup == false)
                    {
                        device.status = false;
                        if (!device.DisableStartup)
                        {
                            device.status = device.moteurStartup;
                        }
                    }
                    labelColor(device);
                    if (device.topic != null)
                        device.toggleWirelessDevice(mqttCommunication);
                    if (device.bitmap_image != null)
                    {
                        device.area.areaLabel.Text = "";
                    }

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
                    if (device.topic != null)
                        device.toggleWirelessDevice(mqttCommunication);
                    if (device.bitmap_image != null)
                    {
                        device.area.areaLabel.Text = "Disabled";
                    }
                }

                //arduinoCommunication.sendMessage(device.CalculatePinState());
                //device.updateWiredDeviceMqtt(mqttCommunication);
            });
            if (AppVersion.skip_startup == true)
            {
                AppVersion.skip_startup = false;
                save_appversion();
            }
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
                    if (AppVersion.skip_startup == false)
                    {
                        device.status = false;

                        if (!device.DisableStartup)
                        {
                            device.status = device.solarStartup;
                        }
                    }
                    labelColor(device);
                    if (device.topic != null)
                        device.toggleWirelessDevice(mqttCommunication);
                    if (device.bitmap_image != null)
                    {
                        device.area.areaLabel.Text = "";
                    }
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
                    if (device.topic != null)
                        device.toggleWirelessDevice(mqttCommunication);
                    if (device.bitmap_image != null)
                    {
                        device.area.areaLabel.Text = "Disabled";
                    }
                }
                //arduinoCommunication.sendMessage(device.CalculatePinState());
                //device.updateWiredDeviceMqtt(mqttCommunication);
            });
            if (AppVersion.skip_startup == true)
            {
                AppVersion.skip_startup = false;
                save_appversion();
            }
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
                label5.Visible = true;
                MDtotalamp.Visible = true;
                label15.Visible = true;
                label8.Visible = true;
                txtPower.Visible = true;
                label16.Visible = true;
                NotificationModel notificationModel = new NotificationModel()
                {
                    content = "It's E D L electricity now",
                    title = "Mode Changed ",// + DateTime.Now.ToString(),
                    dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    alertLevel = NotificaionLevel.INFO
                };
                mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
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
                label5.Visible = true;
                MDtotalamp.Visible = true;
                label15.Visible = true;
                label8.Visible = true;
                txtPower.Visible = true;
                label16.Visible = true;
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
                NotificationModel notificationModel = new NotificationModel()
                {
                    content = "It's Motor electrecity now",
                    title = "Mode Changed ",// + DateTime.Now.ToString(),
                    dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    alertLevel = NotificaionLevel.INFO
                };
                mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
            }
            else
            {
                label5.Visible = false;
                MDtotalamp.Visible = false;
                label15.Visible = false;
                label8.Visible = false;
                txtPower.Visible = false;
                label16.Visible = false;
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

        public void Showlabel_Ticks(object sender, EventArgs e)
        {
            //cleanscreenLabel.Visible = true;
            ////Debug.WriteLine("SHOW LABEL");
            Showlabel.Stop();
        }

        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer timerHideLabels = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer timerActivated = new System.Windows.Forms.Timer();

        System.Windows.Forms.Timer LabelHalfhide = new System.Windows.Forms.Timer();

        private void btn_click(object sender, EventArgs e)
        {
            if (!editdevices)
            {
                Device dev = this.devices.Where(device => device.area.areaLabel == sender).FirstOrDefault();
                if (dev.topic == null)
                {
                    Debug.WriteLine("Sending msg to arduino");
                    if (dev.deviceid == 9 && dev.status == true)
                    {
                        devices[2].status = false;
                        devices[3].status = false;
                        devices[7].status = false;
                        labelColor(devices[7]);
                        labelColor(devices[2]);
                        labelColor(devices[3]);
                        arduinoCommunication.sendMessage(devices[7].CalculatePinState());
                        arduinoCommunication.sendMessage(devices[3].CalculatePinState());
                        arduinoCommunication.sendMessage(devices[2].CalculatePinState());
                        devices[3].updateWiredDeviceMqtt(mqttCommunication);
                        devices[7].updateWiredDeviceMqtt(mqttCommunication);
                        devices[2].updateWiredDeviceMqtt(mqttCommunication);
                        arduinoCommunication.sendMessage(dev.CalculatePinState());
                        dev.updateWiredDeviceMqtt(mqttCommunication);
                        dev.status = !dev.status;
                        //Debug.WriteLine("device status before : " + dev.status + " arduino msg : " + dev.CalculatePinState());


                    }
                    else
                    {
                        arduinoCommunication.sendMessage(dev.CalculatePinState());
                        dev.updateWiredDeviceMqtt(mqttCommunication);
                        //Debug.WriteLine("device status before : " + dev.status + " arduino msg : " + dev.CalculatePinState());

                        dev.status = !dev.status;
                    }

                    //Debug.WriteLine("device status after : " + dev.status + " arduino msg : " + dev.CalculatePinState());
                }
                else
                {
                    dev.status = !dev.status;
                    dev.toggleWirelessDevice(mqttCommunication);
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
        public void tickListAlarm(Device device)
        {
            if (IsHandleCreated)
                this.Invoke(delgateCountdownListAlarm, new Object[] { device });
        }
        public void TickDeviceAmper()
        {
            this.Invoke(delgateDeviceAmper);
        }
        public void DailyalarmTick(Device device)
        {
            this.Invoke(delgateCountdownDailyAlarm, new Object[] { device });
        }
        //private bool ChangeDeviceStatus_DailyAlarm = false;
        private void UpdateCountdownDaily(Device device)
        {
            DateTime theDate = DateTime.Parse(device.dailyalarm.starttime.ToString("T"));
            DateTime todaydate = DateTime.Parse(DateTime.Now.ToString("T"));
            TimeSpan remaining = theDate - todaydate;
            string datetime = DateTime.Now.ToString("dddd");
            if (device.dailyalarm.status)
            {

                label23.Visible = true;
                if (device.dailyalarm.DayName.Contains("Today"))
                {
                    if (remaining.TotalSeconds < 1 && device.ChangeDeviceStatus_DailyAlarm == false)
                    {
                        if (currentElecState == device.dailyalarm.elecstate)
                        {
                            device.ChangeDeviceStatus_DailyAlarm = true;
                            device.status = device.dailyalarm.startstatus;
                            Save_Devices();
                            labelColor(device);
                            if (device.topic != null)
                                device.toggleWirelessDevice(mqttCommunication);
                        }
                    }
                    if (remaining.TotalSeconds < 1)
                    {
                        DateTime endDate = DateTime.Parse(device.dailyalarm.endtime.ToString("T"));
                        DateTime enddaate = DateTime.Parse(DateTime.Now.ToString("T"));
                        TimeSpan endremaining = endDate - enddaate;
                        if (endremaining.TotalSeconds < 1)
                        {
                            if (currentElecState == device.dailyalarm.elecstate)
                            {
                                device.status = device.dailyalarm.endstatus;

                                Save_Devices();
                                labelColor(device);
                                if (device.topic != null)
                                    device.toggleWirelessDevice(mqttCommunication);
                                if (warnings == null)
                                {
                                    warnings = new List<warnings>();
                                }
                                warnings.Add(new warnings()
                                {
                                    datetime = DateTime.Now,
                                    Warningnumb = warnings.Count,
                                    WarningMessage = "Daily Alarm for : " + device.name + " has ended for today",
                                });
                            }
                            device.ChangeDeviceStatus_DailyAlarm = false;
                            device.dailyalarm.status = false;
                            device.dailyalarm.starttime = new DateTime();
                            device.dailyalarm.startstatus = false;
                            device.dailyalarm.endtime = new DateTime();
                            device.dailyalarm.endstatus = false;
                            device.dailyalarm.DayName = "";
                            device.dailyalarm.elecstate = -1;
                            if (device.topic != null)
                                device.toggleWirelessDevice(mqttCommunication);
                            Device dev = devices.Find(devf => devf.dailyalarm.status == true);
                            if (dev == null)
                            {
                                stopspecificBackgroundworker_DailyAlarm = true;

                                notactive = true;
                            }
                            if (warnings == null)
                            {
                                warnings = new List<warnings>();

                            }
                            label23.Visible = false;
                            Save_Devices();
                        }
                    }
                }
                else if (device.dailyalarm.DayName.Contains(datetime))
                {

                    if (remaining.TotalSeconds < 1 && device.ChangeDeviceStatus_DailyAlarm == false)
                    {
                        if (currentElecState == device.dailyalarm.elecstate)
                        {
                            device.ChangeDeviceStatus_DailyAlarm = true;
                            device.status = device.dailyalarm.startstatus;
                            Save_Devices();
                            labelColor(device);
                            if (device.topic != null)
                                device.toggleWirelessDevice(mqttCommunication);
                        }
                    }
                    if (remaining.TotalSeconds < 1)
                    {
                        DateTime endDate = DateTime.Parse(device.dailyalarm.endtime.ToString("T"));
                        DateTime enddaate = DateTime.Parse(DateTime.Now.ToString("T"));
                        TimeSpan endremaining = endDate - enddaate;
                        if (endremaining.TotalSeconds == 0)
                        {
                            device.ChangeDeviceStatus_DailyAlarm = false;
                            if (currentElecState == device.dailyalarm.elecstate)
                            {
                                device.status = device.dailyalarm.endstatus;
                                Save_Devices();
                                labelColor(device);
                                if (device.topic != null)
                                    device.toggleWirelessDevice(mqttCommunication);
                                if (warnings == null)
                                {
                                    warnings = new List<warnings>();

                                }
                                warnings.Add(new warnings()
                                {
                                    datetime = DateTime.Now,
                                    Warningnumb = warnings.Count,
                                    WarningMessage = "Daily Alarm for : " + device.name + " has ended for today",
                                });
                            }
                        }
                    }
                }
            }
        }
        private void UpdateDeviceAmper()
        {
            if (deviceampers == null)
            {
                deviceampers = new List<deviceamper>();
                deviceampers.Add(new deviceamper()
                {
                    deviceDateTime = DateTime.Now,
                    DINFO_Name = "Total Amper",
                    deviceAmper = InverterTotalCurrent,
                });

            }
            devices.ForEach(dev =>
            {
                if (dev.status == true)
                {

                    deviceampers.Add(new deviceamper()
                    {
                        deviceDateTime = DateTime.Now,
                        DINFO_Name = Convert.ToString(dev.deviceid),
                        deviceAmper = dev.current,
                    });
                    Save_Checkups();
                }
            });
            deviceampers.Add(new deviceamper()
            {
                deviceDateTime = DateTime.Now,
                DINFO_Name = "Total Amper",
                deviceAmper = InverterTotalCurrent,
            });
            try
            {
                deviceampers.Add(new deviceamper()
                {
                    deviceDateTime = DateTime.Now,
                    DINFO_Name = "Inverter Power",
                    deviceAmper = (float)(Convert.ToDouble(Inverter_Power)),
                });
            }
            catch (Exception ex)
            {
                save_TXT(ex.ToString() + " " + Inverter_Power);
            }
            Save_Checkups();
        }
        private void updateCountdownListAlarm(Device device)
        {
            var devAlarm = device.alarms.Where(devalarms => (devalarms.starttime.ToString("HH:mm") == DateTime.Now.ToString("HH:mm") && devalarms.status == true) || (devalarms.endtime.ToString("HH:mm") == DateTime.Now.ToString("HH:mm") && devalarms.status == true)).FirstOrDefault();

            if (devAlarm != null)
            {
                //device.alarms.ForEach(devAlarm =>
                //{
                if (devAlarm.status == true)
                {
                    if (devAlarm.starttime.ToString("HH:mm") == DateTime.Now.ToString("HH:mm"))
                    {
                        if (devAlarm.starttime.ToString("HH:mm:ss") == DateTime.Now.ToString("HH:mm:ss") && devAlarm.NextStepAlarmList == true)
                        {
                            devAlarm.NextStepAlarmList = false;
                        }

                        if (devAlarm.NextStepAlarmList == false)
                        {

                            if (devAlarm.elecstate_first == currentElecState)
                            {
                                device.status = devAlarm.startstatus;
                                devAlarm.NextStepAlarmList = true;
                                Save_Devices();
                                labelColor(device);

                            }
                            if (devAlarm.elecstate_second == currentElecState)
                            {
                                device.status = devAlarm.startstatus;
                                devAlarm.NextStepAlarmList = true;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (devAlarm.elecstate_third == currentElecState)
                            {
                                device.status = devAlarm.startstatus;
                                devAlarm.NextStepAlarmList = true;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (devAlarm.elecstate_third == -1 && devAlarm.elecstate_second == -1 && devAlarm.elecstate_first == -1)
                            {
                                device.status = devAlarm.startstatus;
                                devAlarm.NextStepAlarmList = true;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (device.topic != null)
                            {
                                devAlarm.NextStepAlarmList = true;
                                device.toggleWirelessDevice(mqttCommunication);
                            }
                            if (device.deviceid == 0 || device.deviceid == 9)
                            {
                                device.DisableStartup_DawleOnly = true;
                            }
                            else
                            {
                                device.DisableStartup = true;
                            }

                        }

                        //Debug.WriteLine("device " + device.name + " status : " + device.status);
                    }
                    if (devAlarm.endtime.ToString("HH:mm") == DateTime.Now.ToString("HH:mm"))
                    {
                        if (devAlarm.endtime.ToString("HH:mm:ss") == DateTime.Now.ToString("HH:mm:ss") && devAlarm.NextStepAlarmList == false)
                        {
                            devAlarm.NextStepAlarmList = true;
                        }
                        if (devAlarm.NextStepAlarmList == true)
                        {
                            if (devAlarm.elecstate_first == currentElecState)
                            {
                                device.status = devAlarm.endstatus;
                                devAlarm.NextStepAlarmList = false;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (devAlarm.elecstate_second == currentElecState)
                            {
                                device.status = devAlarm.endstatus;
                                devAlarm.NextStepAlarmList = false;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (devAlarm.elecstate_third == currentElecState)
                            {
                                device.status = devAlarm.endstatus;
                                devAlarm.NextStepAlarmList = false;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (devAlarm.elecstate_third == -1 && devAlarm.elecstate_second == -1 && devAlarm.elecstate_first == -1)
                            {
                                device.status = devAlarm.endstatus;
                                devAlarm.NextStepAlarmList = false;
                                Save_Devices();
                                labelColor(device);
                            }
                            if (device.topic != null)
                            {
                                devAlarm.NextStepAlarmList = false;
                                device.toggleWirelessDevice(mqttCommunication);
                            }
                            if (device.deviceid == 0 || device.deviceid == 9)
                            {
                                device.DisableStartup_DawleOnly = false;

                            }
                            else
                            {
                                device.DisableStartup = false;
                            }
                        }

                        //Debug.WriteLine("device " + device.name + " status : " + device.status);
                    }
                }
                //});
            }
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
                    if (device.topic != null)
                        device.toggleWirelessDevice(mqttCommunication);
                    Device dev = devices.Find(devf => devf.timer.status == true);
                    if (dev == null)
                    {
                        stopspecificBackgroundworker_Timer = true;
                        notactive = true;
                    }
                    if (warnings == null)
                    {
                        warnings = new List<warnings>();

                    }
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Timer for : " + device.name + " has ended",
                    });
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
                    if (device.stopAlarm == false)
                    {
                        device.status = device.alarm.startstatus;
                        Save_Devices();
                        labelColor(device);
                        device.stopAlarm = true;
                        if (device.topic != null)
                            device.toggleWirelessDevice(mqttCommunication);
                    }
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
                        Save_Devices();
                        labelColor(device);
                        if (device.topic != null)
                            device.toggleWirelessDevice(mqttCommunication);
                        device.stopAlarm = false;
                        Device dev = devices.Find(devf => devf.alarm.status == true);
                        if (dev == null)
                        {
                            stopspecificBackgroundworker_Alarm = true;
                            notactive = true;
                        }
                        if (warnings == null)
                        {
                            warnings = new List<warnings>();

                        }
                        device.area.areaLabel.Text = device.name;
                        if (warnings == null)
                        {
                            warnings = new List<warnings>();

                        }
                        warnings.Add(new warnings()
                        {
                            datetime = DateTime.Now,
                            Warningnumb = warnings.Count,
                            WarningMessage = "Alarm for : " + device.name + " has ended",
                        });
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
        public void Tickupdate()
        {
            this.Invoke(delgateupdatedatetime);
        }
        public void TickHourly()
        {
            this.Invoke(delgateupdateHourly);
        }
        public void Tickweather()
        {
            this.Invoke(delegateupdateweather);

        }
        private int device_ID = 0;
        private void Updatedatetime()
        {
            label12.Text = DateTime.Now.ToString();

            CheckElecState();
            if (warnings != null)
                if (warnings.Count > 0)
                {
                    warningNumber.Text = Convert.ToString(warnings.Count);
                    warningNumber.Visible = true;
                    warninglabel.Visible = true;
                }
            if (arduinoCommunication.transfererrormessage != null && checkform == true && LoadFrormRunning == false && arduinoCommunication.transfererrormessage != "")
            {
                //txtVoltage.Text = "-1";
                checkform = false;
                NotificationModel notificationModel = new NotificationModel()
                {
                    content = arduinoCommunication.transfererrormessage,
                    title = "Arduino Error ",// + DateTime.Now.ToString(),
                    dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    alertLevel = NotificaionLevel.ERROR
                };
                mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
                form = new ErrorForm(this, rows);
                form.MouseMove += Form_MouseMove;
                form.ShowDialog();
                if (warnings == null)
                {
                    warnings = new List<warnings>();

                }
                warnings.Add(new warnings()
                {
                    datetime = DateTime.Now,
                    Warningnumb = warnings.Count,
                    WarningMessage = "Arduino Error " + arduinoCommunication.transfererrormessage,
                });
            }
            string x = DateTime.Now.ToString("HH");
            DateTime datenow = DateTime.Parse(x + ":00:00");
            if (DateTime.Now.ToString("HH:mm:ss") == datenow.ToString("HH:mm:ss"))
            {
                try
                {
                    sendDateTime();
                }
                catch (Exception ex)
                {
                    if (warnings == null)
                    {
                        warnings = new List<warnings>();

                    }
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Warning #009 " + ex.Message,
                    });
                }
                backupfiles();
                Tickweather();
            }
            /* else if (inverterCommunication.ReceivedWarning == true && inverterCommunication.transferMessage != "")
             {
                 inverterCommunication.ReceivedWarning = false;
                 if (warnings == null)
                 {
                     warnings = new List<warnings>();

                 }
                 warnings.Add(new warnings()
                 {
                     datetime = DateTime.Now,
                     Warningnumb = warnings.Count,
                     WarningMessage = "Inv error " + inverterCommunication.transferMessage,
                 });
             }*/
            if (DateTime.Now.ToString("HH:mm") == logged.shutdown_datetime.ToString("HH:mm") && logged.disable_shutdown == false)
            {
                var psi = new ProcessStartInfo("shutdown", "/s /f /t 5");
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                Process.Start(psi);
                if (processCheck && process != null)
                    process.Kill();
                backgroundWorkerAmper.Dispose();
                backgroundWorkerDailyalarm.Dispose();
                backgroundWorkerListAlarms.Dispose();
                backgroundWorkers.Dispose();
                updatetime.Dispose();
                updateHourly.Dispose();
                backgroundWorker.Dispose();
                updateweathercheck.Dispose();
                devices.ForEach(dev =>
                {
                    if (dev.DisableStartup == true)
                    {
                        dev.DisableStartup = false;
                    }
                });
                Environment.Exit(1);
            }
            //if (nanoArduinoCommunication.transfererrormessage != null && checkform == true && LoadFrormRunning == false)
            //{
            //txtVoltage.Text = "-1";
            //  checkform = false;
            /*if (warnings == null)
            {
                warnings = new List<warnings>();

            }
            warnings.Add(new warnings()
            {
                datetime = DateTime.Now,
                Warningnumb = warnings.Count,
                WarningMessage = "Nano Error :  " + nanoArduinoCommunication.transfererrormessage,
            });*/
            //arduinoCommunication.transfererrormessage = "Nano : " + nanoArduinoCommunication.transfererrormessage;
            //NotificationModel notificationModel = new NotificationModel()
            //{
            //    content = arduinoCommunication.transfererrormessage,
            //    title = "Arduino Error ",// + DateTime.Now.ToString(),
            //    dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
            //    alertLevel = NotificaionLevel.ERROR
            //};
            //mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
            //form = new ErrorForm(this, rows);
            //form.MouseMove += Form_MouseMove;
            //form.ShowDialog();
            // }
            else
            {
                checkform = true;
            }
        }
        private void UpdateWeather()
        {
            weather();
        }
        private void StartListAlarm(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                devices.ForEach(device =>
                {
                    if (device.alarms != null)
                        tickListAlarm(device);
                });
                if (inverterCommunication.isConnected() && !DisableMainInvMessage)
                {
                    inverterCommunication.GetString = "";
                    inverterCommunication.gotresponse = false;
                    if (MessageNum == 0)
                    {
                        inverterCommunication.sendMessage();
                    }
                    else if (MessageNum == 1)
                    {
                        inverterCommunication.SendMessage("QPIRI");
                    }
                    else if (MessageNum == 2)
                    {
                        inverterCommunication.SendMessage("QPIWS");
                    }
                    else if (MessageNum == 3)
                    {
                        if (currentElecState == ElecStates.Motor && MaxCurrent != 20)
                        {
                            inverterCommunication.GetString = "";
                            inverterCommunication.gotresponse = false;
                            inverterCommunication.SendMessage("MUCHGC020");
                        }
                        else if (currentElecState == ElecStates.Dawle && MaxCurrent != 30)
                        {
                            inverterCommunication.GetString = "";
                            inverterCommunication.gotresponse = false;
                            inverterCommunication.SendMessage("MUCHGC030");
                        }
                        MessageNum = 1;
                        //MessageNum++;
                    }
                    //MessageNum++;
                    //inverterCommunication.SaveBytes.Clear();
                    //label13.Text = "sent";

                }
                //else if (inverterCommunication.isConnected() && DisableMainInvMessage)
                //{
                //    if (currentElecState == ElecStates.Motor)
                //    {
                //        inverterCommunication.GetString = "";
                //        inverterCommunication.gotresponse = false;
                //        inverterCommunication.SendMessage("MUCHGC020");
                //    }
                //    else if (currentElecState == ElecStates.Dawle)
                //    {
                //        inverterCommunication.GetString = "";
                //        inverterCommunication.gotresponse = false;
                //        inverterCommunication.SendMessage("MUCHGC030");
                //    }
                //}
                // update_app();
            }
            Thread.Sleep(2000);
        }
        public void Startdailyalarm(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (device.dailyalarm.status == true && IsHandleCreated)
                {
                    DailyalarmTick(device);
                    //stopspecificBackgroundworker_DailyAlarm = false;
                }
                if (notactive == true)
                {
                    stopspecificBackgroundworker_DailyAlarm = true;
                }
            });
            DateTime datenow = DateTime.Parse("23:59:00");
            if (DateTime.Now.ToString("HH:mm:ss") == datenow.ToString("HH:mm:ss"))
            {
                stopbackgroundSecond = false;
                object[] hourlyparameters = new object[] { devices, isClosing };
                updateHourly.RunWorkerAsync(hourlyparameters);
                Debug.WriteLine("started");
            }
            Thread.Sleep(1000);

        }


        public bool notactive = false;
        public void Starttimer(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (device.timer.status == true && IsHandleCreated)
                {
                    Tick(device);
                    notactive = false;
                }
                if (notactive == true)
                {
                    stopspecificBackgroundworker_Timer = true;
                }
            });

            Thread.Sleep(1000);
        }
        public void StartDeviceAmper(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                TickDeviceAmper();

            }
            Thread.Sleep(60000);
        }
        public void Startalarm(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                if (device.alarm.status == true && IsHandleCreated)
                {
                    Tickalarm(device);
                }
                //else
                //{
                //    stopspecificBackgroundworker_Alarm = true;
                //}
            });
            //  update_app();

            Thread.Sleep(1000);
        }
        private bool processDeviceAmper = false;
        private void UpdatedateHourly()
        {
            devices.ForEach(device =>
            {
                if (device_ID == device.deviceid || info == true)
                {
                    Debug.WriteLine(" top device_ID = " + device_ID);

                    if (x < 24 && x1 != x)
                    {
                        x1 = x;
                        NextStep = false;
                        CalculateEachStep = 0;
                        calculatehourly = 0;
                        //Inverter Power
                        deviceampers.ForEach(deviceamper =>
                 {
                     if (deviceamper.deviceDateTime.ToString("yyyy/MM/dd") == DateTime.Now.ToString("yyyy/MM/dd"))
                     {
                         if (deviceamper.DINFO_Name == "Total Amper")
                         {
                             if (Convert.ToInt32(deviceamper.deviceDateTime.ToString("HH")) == x && deviceamper.DINFO_Name == "Total Amper" && info == true)
                             {
                                 CalculateEachStep++;
                                 processDeviceAmper = true;
                                 calculatehourly += deviceamper.deviceAmper;
                                 tempID = deviceamper.DINFO_Name;
                                 newdatetime = deviceamper.deviceDateTime;
                                 for (z = 0; z <= CalculateEachStep; z++)
                                 {
                                 }
                             }
                         }
                         if (deviceamper.DINFO_Name != "Total Amper")
                         {
                             if (Convert.ToInt32(deviceamper.deviceDateTime.ToString("HH")) == x && device.deviceid == Convert.ToInt32(deviceamper.DINFO_Name) && info == false)
                             {
                                 CalculateEachStep++;
                                 processDeviceAmper = true;
                                 calculatehourly += deviceamper.deviceAmper;
                                 tempID = deviceamper.DINFO_Name;
                                 newdatetime = deviceamper.deviceDateTime;
                                 for (z = 0; z <= CalculateEachStep; z++)
                                 {
                                 }
                             }
                             else if (deviceamper.DINFO_Name == "Inverter Power")
                                 if (Convert.ToInt32(deviceamper.deviceDateTime.ToString("HH")) == x && deviceamper.DINFO_Name == "Inverter Power" && info == false)
                                 {
                                     CalculateEachStep++;
                                     processDeviceAmper = true;
                                     calculatehourly += deviceamper.deviceAmper;
                                     tempID = deviceamper.DINFO_Name;
                                     newdatetime = deviceamper.deviceDateTime;
                                     for (z = 0; z <= CalculateEachStep; z++)
                                     {
                                     }
                                 }
                         }
                     }
                 });

                    }
                    else if (x == x1 && x < 25)
                    {
                        //displaygraph();
                        //if (deviceamper.deviceDateTime.ToString("yyyy/MM/dd") == DateTime.Now.ToString("yyyy/MM/dd"))
                        //{
                        //    if (Convert.ToInt32(deviceamper.deviceDateTime.ToString("HH")) == x)
                        //    {
                        if (processDeviceAmper == true)
                        {
                            processDeviceAmper = false;
                            if (z == CalculateEachStep + 1 && NextStep == false)
                            {
                                NextStep = true;
                                float calculatehourlySecond = 0;
                                calculatehourlySecond = calculatehourly / CalculateEachStep;
                                if (hourlyGraphs == null)
                                {
                                    hourlyGraphs = new List<HourlyGraph>();
                                }
                                hourlyGraphs.Add(new HourlyGraph()
                                {
                                    HINFO_Name = tempID,
                                    HdeviceDateTime = newdatetime,
                                    HdeviceAmper = calculatehourlySecond,
                                });
                                Save_HourlyGraph();
                            }
                        }
                        //}
                        //}
                        x += 1;
                        Debug.WriteLine("x = " + x);
                    }
                    if (x == 24)
                    {
                        if (device_ID < devices.Count() && info == false)
                        {
                            x1 = 0;
                            x = 0;
                            device_ID++;
                            Debug.WriteLine("device id = " + device_ID);
                            Debug.WriteLine(devices.Count());
                            if (device_ID == devices.Count())
                            {
                                info = true;
                                Debug.WriteLine("here two");
                            }
                        }
                        else if (device_ID == devices.Count() && info == true)
                        {
                            info = false;
                            device_ID = -1;
                            stopbackgroundSecond = true;
                        }
                    }
                }
            });
        }
        private void startupdateHourly(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                TickHourly();
            }
            Thread.Sleep(59);
        }
        public void startupdate(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                Tickupdate();
                if (!arduinoCommunication.isConnected())
                {
                    arduinoCommunication.openConnection();
                }
                //if(!inverterCommunication.isConnected())
                //{
                //    inverterCommunication.openConnection();
                //}
                if (!nanoArduinoCommunication.isNanoConnected())
                {
                    nanoArduinoCommunication.openNanoConnection();
                }
                if (NanoreceivedMessage != null)
                {
                    if (InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() => updateThirdValues(NanoreceivedMessage.voltage, NanoreceivedMessage.current, NanoreceivedMessage.power, NanoreceivedMessage.energy)));
                    }
                }
                if (receivedMessage != null)
                {
                    if (InvokeRequired)
                    {
                        //this.BeginInvoke(new Action(() => UpdateSecondaryValues(receivedMessage.HeaterTemp, receivedMessage.HouseTemp, receivedMessage.WaterLevel, receivedMessage.Voltage,receivedMessage.Power,receivedMessage.TotalAmp,receivedMessage.Energy)));
                        this.BeginInvoke(new Action(() => UpdateSecondaryValues(receivedMessage.HeaterTemp, receivedMessage.HouseTemp, receivedMessage.WaterLevel)));
                    }
                    if (receivedMessage.HeaterTemp >= config.HeaterTempLimit && !isHeaterTempReachedLimit)
                    {
                        isHeaterTempReachedLimit = true;
                        devices[2].status = false;
                        devices[3].status = false;
                        labelColor(devices[2]);
                        labelColor(devices[3]);
                        devices[2].updateWiredDeviceMqtt(mqttCommunication);
                        devices[3].updateWiredDeviceMqtt(mqttCommunication);
                        arduinoCommunication.sendMessage(devices[2].CalculatePinState());
                        arduinoCommunication.sendMessage(devices[3].CalculatePinState());
                        if (warnings == null)
                        {
                            warnings = new List<warnings>();

                        }
                        warnings.Add(new warnings()
                        {
                            datetime = DateTime.Now,
                            Warningnumb = warnings.Count,
                            WarningMessage = "Heater turned Off " + receivedMessage.HeaterTemp,
                        });
                    }
                    else if (receivedMessage.HeaterTemp < config.HeaterTempLimit)
                        isHeaterTempReachedLimit = false;
                }

                Thread.Sleep(450);
            }
        }

        private void sendDateTime()
        {
            string time = DateTime.Now.ToString("HH:mm");
            string date = DateTime.Now.ToString("dd/MM/yyyy");
            Debug.WriteLine(time);
            arduinoCommunication.sendDate(date);
            arduinoCommunication.sendTime(time);
        }

        public void startWeather(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                try
                {
                    sendDateTime();
                }
                catch (Exception ex)
                {
                    if (warnings == null)
                    {
                        warnings = new List<warnings>();

                    }
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Warning #009 " + ex.Message,
                    });
                }
                backupfiles();
                Tickweather();
            }
            Thread.Sleep(3600000);

        }
        private void backupfiles()
        {
            if (JsonError == false)
            {
                if (File.Exists("D:\\shared\\C# Desktop Application\\LogsRows.json"))
                {
                    FileInfo fi = new FileInfo("D:\\shared\\C# Desktop Application\\LogsRows.json");
                    fi.CopyTo("D:\\shared\\mosquitto\\LogsRows.json", true);
                }
                if (File.Exists("D:\\shared\\C# Desktop Application\\AreaInfo.json"))
                {
                    FileInfo fi = new FileInfo("D:\\shared\\C# Desktop Application\\AreaInfo.json");
                    fi.CopyTo("D:\\shared\\mosquitto\\AreaInfo.json", true);
                }
                if (File.Exists("D:\\shared\\C# Desktop Application\\Hourly.json"))
                {
                    FileInfo fi = new FileInfo("D:\\shared\\C# Desktop Application\\Hourly.json");
                    fi.CopyTo("D:\\shared\\mosquitto\\Hourly.json", true);
                }
                if (File.Exists("D:\\shared\\C# Desktop Application\\DeviceAmper.json"))
                {
                    FileInfo fi = new FileInfo("D:\\shared\\C# Desktop Application\\DeviceAmper.json");
                    fi.CopyTo("D:\\shared\\mosquitto\\DeviceAmper.json", true);
                }
            }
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
                //button2.Visible = true;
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
                button2.Visible = false;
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
            form = new ControlP(devices, rows, this, tempDevice);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            Device dev = devices.Where(device => device.dailyalarm.status == true).FirstOrDefault();
            if (dev != null)
            {
                label23.Visible = true;
            }
            else
            {
                label23.Visible = false;
            }
        }

        private void Logsbtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            form = new logsform(devices, rows, this, deviceampers, hourlyGraphs, saveEnergies, saveDailyEnergies, saveInvInfo);
            //form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            this.Cursor = Cursors.Default;
        }

        private void Loginbtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            if (logged.islogged == false)
            {
                Process myprocess = Process.Start("C:\\windows\\system32\\osk.exe");
                form = new Login(logged);
                form.MouseMove += Form_MouseMove;

                form.ShowDialog();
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
            editdevices = true;
            devices.ForEach(device => { device.area.areaLabel.Enabled = true; });
        }

        private void Displaybtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            form = new Displayform(devices, currentElecState, rows, this, config);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
        }

        private void Settingsbtn_Click(object sender, MouseEventArgs e)
        {
            isEditing = false;
            form = new Settings(devices, logged, config, this);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            updatesettings();
        }

        private void Refreshbtn_Click(object sender, MouseEventArgs e)
        {
            label12.Text = DateTime.Now.ToString();
            weather();
            sendDateTime();
            NotificationModel notificationModel = new NotificationModel()
            {
                content = "Test notification",
                title = "Notification",// + DateTime.Now.ToString(),
                dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                alertLevel = NotificaionLevel.WARNING
            };
            mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
        }
        private void Exitbtn_Click(object sender, MouseEventArgs e)
        {
            form = new Exitlogin(logged);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            if (logged.isExited == true)
            {
                if (processCheck)
                    process.Kill();
                //this.Dispose();
                //Environment.Exit(1);
                //this.Close();
                backgroundWorkerAmper.Dispose();
                backgroundWorkerDailyalarm.Dispose();
                backgroundWorkerListAlarms.Dispose();
                backgroundWorkers.Dispose();
                updatetime.Dispose();
                updateHourly.Dispose();
                backgroundWorker.Dispose();
                updateweathercheck.Dispose();
                devices.ForEach(dev =>
                {
                    if (dev.DisableStartup == true)
                    {
                        dev.DisableStartup = false;
                    }
                });
                Environment.Exit(1);
                //updated
                //System.Windows.Forms.Application.Exit();
            }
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
        private void mouveMouse()
        {
            this.Cursor = new Cursor(Cursor.Current.Handle);
            Cursor.Position = new Point(Cursor.Position.X - 50, Cursor.Position.Y - 50);
            this.Cursor = Cursors.Default;
        }
        private void Label12_Click(object sender, EventArgs e)
        {
            //editdevices = true;
            //devices.ForEach(device => { device.area.areaLabel.Enabled = true; });
            //ControlP form = new ControlP(devices, rows, this, tempDevice);
            //form.ShowDialog();
            //Form1 f = new Form1(devices);
            //f.ShowDialog();
            // inverterCommunication.serialPort.Close();
            //inverterCommunication.gotresponse = true;
            // OpenFile_form f = new OpenFile_form();
            //f.ShowDialog();
            update_app();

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
            //logsform form = new logsform(devices, rows, this, deviceampers, hourlyGraphs);
            //form.ShowDialog();
            //editdevices = false;
            //editlabelPos = false;
            //Graph form = new Graph(deviceampers, devices, hourlyGraphs, this);
            //form.ShowDialog();
            Showlabel.Stop();
            //if (!inverterCommunication.isConnected())
            //{


            //    inverterCommunication.openConnection();
            //    inverterCommunication.gotresponse = false;
            //    //label13.Text = "Connection opened"/*;*/

            //}
            //DriveDownloadFile("https://drive.google.com/drive/folders/1g84tTI5293Q8VqdkDgVbKxKurEG5mq49?usp=sharing");
            //InverterSettings newform = new InverterSettings(this, saveInvInfo);
            //newform.ShowDialog();
            form = new Productinfo(AppVersion.version);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            //Login log = new Login(logged);
            //log.ShowDialog();
            /* _24Alarm form = new _24Alarm(devices, tempDevice, this);
             form.ShowDialog();*/
            //nanoArduinoCommunication.sendMessage("reset energy");
        }
        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr hWnd);
        public static void BringProcessToFront(Process process)
        {
            IntPtr handle = process.MainWindowHandle;
            SetForegroundWindow(handle);
        }
        //public static void BringProcessToFrontTwo(Process processtwo)
        //{
        //    IntPtr hWndtwo = processtwo.MainWindowHandle;
        //    SetForegroundWindow(hWndtwo);
        //}
        private string new_version;
        struct Version
        {
            internal static Version zero = new Version(0, 0, 0);

            private short major;
            private short minor;
            private short subMinor;

            internal Version(short _major, short _minor, short _subMinor)
            {
                major = _major;
                minor = _minor;
                subMinor = _subMinor;
            }

            internal Version(string _version)
            {
                string[] _versionStrings = _version.Split('.');
                if (_versionStrings.Length != 3)
                {
                    major = 0;
                    minor = 0;
                    subMinor = 0;
                    return;
                }

                major = short.Parse(_versionStrings[0]);
                minor = short.Parse(_versionStrings[1]);
                subMinor = short.Parse(_versionStrings[2]);
            }

            internal bool IsDifferentThan(Version _otherVirstion)
            {
                if (major != _otherVirstion.major)
                {
                    return true;
                }
                else
                {
                    if (minor != _otherVirstion.minor)
                    {
                        return true;
                    }
                    else
                    {
                        if (subMinor != _otherVirstion.subMinor)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }

            public override string ToString()
            {
                return $"{major}.{minor}.{subMinor}";
            }
        }
        public async void update_app()
        {
            //Debug.WriteLine("her e "+AppVersion.version);
            try
            {
                ////  https://drive.google.com/u/0/uc?id=1cv_mRf5erWLdRyrLNEfGYi4Ie5ptn5tj&export=download

                HttpResponseMessage response = await client.GetAsync("https://drive.google.com/u/0/uc?id=1cv_mRf5erWLdRyrLNEfGYi4Ie5ptn5tj&export=download");
                AppVersion getversion = JsonConvert.DeserializeObject<AppVersion>(await response.Content.ReadAsStringAsync());
                new_version = getversion.version;

                if (AppVersion.version != getversion.version)
                {
                    updateicon.Visible = true;
                }

                /* WebClient webClient = new WebClient();
                 string download_newversion = webClient.DownloadString("https://drive.google.com/u/0/uc?id=1cv_mRf5erWLdRyrLNEfGYi4Ie5ptn5tj&export=download");
                 AppVersion getversion = JsonConvert.DeserializeObject<AppVersion>(download_newversion);

                 Version onlineVersion = new Version(getversion.version);
                 Version localVersion = new Version(AppVersion.version);
                 if (onlineVersion.IsDifferentThan(localVersion))
                 {
                     updateicon.Visible = true;
                 }*/
            }
            catch (Exception e)
            {
                if (warnings == null)
                {
                    warnings = new List<warnings>();

                }
                warnings.Add(new warnings()
                {
                    datetime = DateTime.Now,
                    Warningnumb = warnings.Count,
                    WarningMessage = e.ToString(),
                });
            }
        }
        public async void weather()
        {
            try
            {

                HttpResponseMessage response = await client.GetAsync("https://api.weatherapi.com/v1/forecast.json?key=8510e874ebb4400db9a203331220102&q=Lebanon&days=6&aqi=no&alerts=no");
                Root root = JsonConvert.DeserializeObject<Root>(await response.Content.ReadAsStringAsync());
                string weatherimage = "https:" + root.current.condition.icon;
                weatherupdate.Text = root.current.last_updated;
                //humiditynum.Text = Convert.ToInt32(root.current.humidity).ToString();
                //outsidetemp.Text = Convert.ToInt32(root.current.temp_c).ToString();
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                pictureBox1.ImageLocation = weatherimage;
            }
            catch (Exception ex)
            {
                if (warnings == null)
                {
                    warnings = new List<warnings>();

                }
                string errormsg = ex.Message;
                if (errormsg.Contains("An error occurred while sending the request"))
                {
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Warning #003, please check connection",
                    });
                }
                else
                {
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Warning #007 " + errormsg,
                    });
                }
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            editlabelPos = false;
            Showlabel.Stop();
            devices.ForEach(device =>
            {
                if (device.dawleEnable == false && currentElecState == ElecStates.Dawle)
                {
                    device.area.areaLabel.Enabled = false;
                    device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                    device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                    device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                    device.area.areaLabel.Text = device.name + "\nDisabled";
                }
                if (device.moteurEnable == false && currentElecState == ElecStates.Motor)
                {
                    device.area.areaLabel.Enabled = false;
                    device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                    device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                    device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                    device.area.areaLabel.Text = device.name + "\nDisabled";
                }
                if (device.solarEnable == false && currentElecState == ElecStates.Solar)
                {
                    device.area.areaLabel.Enabled = false;
                    device.area.areaLabel.Font = new System.Drawing.Font("Times New Roman", 14F, FontStyle.Bold);
                    device.area.areaLabel.BackColor = Color.FromArgb(5, 0, 0, 0);
                    device.area.areaLabel.TextAlign = ContentAlignment.MiddleCenter;
                    device.area.areaLabel.Text = device.name + "\nDisabled";
                }

            });
            if (wirlessediting == true)
            {
                tempDevice.area = tempArea;
                tempArea.calculateBoundries(this.Width, this.Height);
                wirlessediting = false;
                this.drawLabel(tempArea, tempDevice);
                editwireless.Visible = false;
                this.areas.Add(tempArea);
                Debug.WriteLine(tempDevice.name);
                this.devices.Add(tempDevice);
                Save_Devices();
                tempArea = new Area();
                labelColor(tempDevice);
            }
            button2.Visible = false;
            editwireless.Visible = false;
            editdevices = false;
            Save_Devices();
        }
        private void Button1_Click(object sender, EventArgs e, Process process)
        {
            process.StartInfo.FileName = ("C:\\Program Files (x86)\\Eye4\\SuperIPCam.exe");
            Showlabel.Stop();
            if (processCheck == false)
            {
                process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                try
                {
                    processCheck = true;
                    process.Start();
                }
                catch (Exception ex)
                {
                    if (warnings == null)
                    {
                        warnings = new List<warnings>();

                    }
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = ex.Message,
                    });
                    processCheck = false;
                }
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

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            weather();
            Showlabel.Stop();
            form = new Weatherform(warnings);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            weather();
        }

        private void Warninglabel_Click(object sender, EventArgs e)
        {
            Showlabel.Stop();
            form = new Warningform(warnings);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
            warnings.Clear();
            warninglabel.Visible = false;
            warningNumber.Visible = false;
        }
        private void Label23_Click(object sender, EventArgs e)
        {
            Showlabel.Stop();
            form = new Displayform(devices, currentElecState, rows, this, config);
            form.MouseMove += Form_MouseMove;

            form.ShowDialog();
        }

        private void Minimize_Click(object sender, EventArgs e)
        {
            Showlabel.Stop();
            this.WindowState = FormWindowState.Minimized;
        }
        private void CleanscreenLabel_Click(object sender, EventArgs e)
        {
            //cleanscreenLabel.Visible = false;
        }

        private void Label2_Click(object sender, EventArgs e)
        {
            Showlabel.Stop();
            form = new DailyElecLogs(this, rows);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
        }
        private void Label3_Click(object sender, EventArgs e)
        {
            Showlabel.Stop();
            form = new DailyElecLogs(this, rows);
            form.MouseMove += Form_MouseMove;
            form.ShowDialog();
        }

        private void Label9_Click(object sender, EventArgs e)
        {
            backgroundINV.BackColor = Color.FromArgb(100, 255, 200, 255);
            LabelHalfhide.Interval = 10000; // 3 seconds.
            LabelHalfhide.Tick += LabelHalfhide_Tick; ;
            LabelHalfhide.Start();
        }

        private void LabelHalfhide_Tick(object sender, EventArgs e)
        {
            backgroundINV.BackColor = Color.FromArgb(5, 255, 255, 255);
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            form = new InverterSettings(this, saveInvInfo, text_To_Speech);
            form.ShowDialog();
        }
        public int confirm_update = 0;
        private void save_appversion()
        {
            string strResulatJson = JsonConvert.SerializeObject(AppVersion);
            File.WriteAllText(Load_Save_Path + "version.json", strResulatJson);
        }
        private void Updateicon_Click(object sender, EventArgs e)
        {
            Request_Update newform = new Request_Update(this, AppVersion);
            newform.ShowDialog();
            if (confirm_update == 1)
            {
                form = new Exitlogin(logged);
                form.MouseMove += Form_MouseMove;
                form.ShowDialog();
                if (logged.isExited == true)
                {
                    AppVersion.version = new_version;
                    save_appversion();
                    if (processCheck)
                        process.Kill();
                    if (AppVersion.skip_startup == true)
                    {
                        Save_Devices();
                    }
                    backgroundWorkerAmper.Dispose();
                    backgroundWorkerDailyalarm.Dispose();
                    backgroundWorkerListAlarms.Dispose();
                    backgroundWorkers.Dispose();
                    updatetime.Dispose();
                    updateHourly.Dispose();
                    backgroundWorker.Dispose();
                    updateweathercheck.Dispose();
                    devices.ForEach(dev =>
                    {
                        if (dev.DisableStartup == true)
                        {
                            dev.DisableStartup = false;
                        }
                    });
                    Process.Start("C:\\automat\\update_automation\\update.exe");
                    Environment.Exit(1);
                }
            }
        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }
    }
}
