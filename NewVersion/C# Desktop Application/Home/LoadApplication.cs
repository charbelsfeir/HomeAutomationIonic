using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class LoadApplication : Form
    {
        private delegate void UpdateCountdownFuncSecond(Mainform mainform);
        private UpdateCountdownFuncSecond delgateupdatedatetime;
        private HttpClient client = new HttpClient();
        private readonly BackgroundWorker updatetime = new BackgroundWorker();
        private bool isClosing = false;
        private Mainform mainform;
        public LoadApplication(Mainform mainform)
        {
            InitializeComponent();
            this.mainform = mainform;
            delgateupdatedatetime = new UpdateCountdownFuncSecond(Updatedatetime);
            updatetime.DoWork += new DoWorkEventHandler(updatetime_BgWorker);
            object[] datetimeparameters = new object[] { mainform, isClosing };
            updatetime.RunWorkerAsync(datetimeparameters);
            this.FormClosing += LoadApplication_FormClosing;
            datetimelabel.Text = DateTime.Now.ToString();
            this.Cursor = Cursors.AppStarting;
            label1.Text = "Loading Everything please wait...";
        }

        private void LoadApplication_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
        }

        private void LoadApplication_Load(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

            Environment.Exit(1);
            this.Close();
        }
        private bool stopbackgroundworker = false;
        private void updatetime_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] datetimeparameters = e.Argument as object[];
            while (!(bool)datetimeparameters[1] && stopbackgroundworker == false)
            {
                startupdate((Mainform)datetimeparameters[0]);
            }
            Debug.WriteLine("Thread has finished its job everything");
        }
        public void Tickupdate(Mainform mainform)
        {
            this.Invoke(delgateupdatedatetime, new Object[] { mainform });

        }
        public void startupdate(Mainform mainform)
        {
            if (IsHandleCreated)
            {

                Tickupdate(mainform);

            }
            Thread.Sleep(1500);
        }
        public async void Weather()
        {
            stopbackgroundworker = true;
            try
            {
                HttpResponseMessage response = await client.GetAsync("https://api.weatherapi.com/v1/forecast.json?key=8510e874ebb4400db9a203331220102&q=Lebanon&days=6&aqi=no&alerts=no");
                Root root = JsonConvert.DeserializeObject<Root>(await response.Content.ReadAsStringAsync());
                label1.Text = "Computer is Connected to the internet";
                timerHideLabel.Interval = 2000; // 3 seconds.
                timerHideLabel.Tick += TimerTurnoff_Tick;
                timerHideLabel.Start();

            }
            catch (Exception ex)
            {
                label1.Text = "Computer is not connected to the internet\nWill try later";
                timerHideLabel.Interval = 2000; // 3 seconds.
                timerHideLabel.Tick += TimerTurnoff_Tick;
                timerHideLabel.Start();
            }
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        private int nextCheck = 0;
        private void TimerTurnoff_Tick(object sender, EventArgs e)
        {
            //    otherTimerisUp = true;
            //    isOtherTimerOn = false;
            stopbackgroundworker = false;
            object[] datetimeparameters = new object[] { mainform, isClosing };
            updatetime.RunWorkerAsync(datetimeparameters);
            nextCheck += 1;
            timerHideLabel.Stop();
        }
        private int addDot = 0;
        private void Updatedatetime(Mainform mainform)
        {
            if (IsHandleCreated)
            {
                datetimelabel.Text = DateTime.Now.ToString();
                if (!mainform.arduinoCommunication.isConnected() && nextCheck == 0)
                {
                    if (addDot == 0)
                    {
                        label1.Text = "Trying to Connect to the Arduino";
                        addDot++;
                    }
                    else if (addDot == 1)
                    {
                        label1.Text += ".";
                        addDot++;
                    }
                    else if (addDot == 2)
                    {
                        label1.Text += ".";
                        addDot++;
                    }
                    else if (addDot == 3)
                    {
                        label1.Text += ".";
                        addDot = 0;
                    }


                }
                if (mainform.arduinoCommunication.isConnected() && nextCheck == 0)
                {
                    nextCheck += 1;
                    addDot = 0;
                    label1.Text = "Arduino is Connected";
                }
                if (nextCheck == 1)
                {
                    Weather();
                }
                if (mainform.mqttCommunication.MqqtIsConnected == false && nextCheck == 2)
                {
                    if (addDot == 0)
                    {
                        label1.Text = "Server is not Running";
                        addDot++;
                    }
                    if (addDot == 1)
                    {
                        label1.Text += ".";
                        addDot++;
                    }
                    if (addDot == 2)
                    {
                        label1.Text += ".";
                        addDot++;
                    }
                    if (addDot == 3)
                    {
                        label1.Text += ".";
                        addDot++;
                    }
                    if(addDot == 4)
                    {
                        addDot = 0;
                        nextCheck = 3;
                        label1.Text = "Server is not Running";
                    }
                    //nextCheck = 3;
                }
                if (mainform.mqttCommunication.MqqtIsConnected && nextCheck == 2)
                {
                    label1.Text = "Server is Running";
                    nextCheck = 3;
                }
                if(mainform.nanoArduinoCommunication.isNanoConnected() && nextCheck == 3)
                {
                    nextCheck = 4;
                    label1.Text = "Nano arduino is connected";
                }
                if(!mainform.nanoArduinoCommunication.isNanoConnected() && nextCheck == 3)
                {
                    nextCheck = 4;
                    label1.Text = "Nano is not connected";
                }
                if (mainform.arduinoCommunication.isConnected() && nextCheck == 4)
                {
                    mainform.LoadFrormRunning = false;
                    mainform.Visible = false;
                    mainform.Show();
                    this.Close();
                }
            }
        }
    }
}
