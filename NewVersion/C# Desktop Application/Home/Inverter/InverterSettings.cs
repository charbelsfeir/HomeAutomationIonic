using Home.Inverter;
using Home.Models;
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
using System.Speech.Synthesis;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class InverterSettings : Form
    {
        private Mainform mainform;
        private Text_to_Speech text_To_Speech;
        //private string message;
        private Process myprocess;
        private delegate void UpdateCountdownFuncSecond();
        private UpdateCountdownFuncSecond delgateDeviceAmper;
        public bool isClosing = false;
        public readonly BackgroundWorker backgroundWorkerAmper = new BackgroundWorker();
        private SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        //private InverterCommunication inverterCommunication;
        public InverterSettings(Mainform mainform, SaveInvInfo saveInvInfo,Text_to_Speech text_To_Speechs)

        {
            InitializeComponent();
            //label2.Text = message;
            this.mainform = mainform;
            if (text_To_Speechs != null)
            {
                text_To_Speech = text_To_Speechs;
                ratetext.Text = Convert.ToString(text_To_Speech.rate);
                volumetext.Text = Convert.ToString(text_To_Speech.volume);
            }
            //this.message = message;
            this.FormClosing += InverterSettings_FormClosing;
            ComboBoxChargeSource.Items.Add("Utility first");
            ComboBoxChargeSource.Items.Add("Solar first");
            ComboBoxChargeSource.Items.Add("Solar + Utility");
            ComboBoxChargeSource.Items.Add("Only solar");
            maxchargeCurrentCombo.Items.Add("20");
            maxchargeCurrentCombo.Items.Add("30");
            maxchargeCurrentCombo.Items.Add("40");
            maxchargeCurrentCombo.Items.Add("60");
            if (saveInvInfo.ChargeSourcePriority == 0)
            {
                ComboBoxChargeSource.Text = "Utility first";
            }
            if (saveInvInfo.ChargeSourcePriority == 1)
            {
                ComboBoxChargeSource.Text = "Solar first";
            }
            if (saveInvInfo.ChargeSourcePriority == 2)
            {
                ComboBoxChargeSource.Text = "Solar + Utility";
            }
            if (saveInvInfo.ChargeSourcePriority == 3)
            {
                ComboBoxChargeSource.Text = "Only solar";
            }
            if (saveInvInfo.MaxCurrent == 20)
            {
                maxchargeCurrentCombo.Text = "20";
            }
            if (saveInvInfo.MaxCurrent == 30)
            {
                maxchargeCurrentCombo.Text = "30";
            }
            if (saveInvInfo.MaxCurrent == 40)
            {
                maxchargeCurrentCombo.Text = "40";
            }
            if (saveInvInfo.MaxCurrent == 60)
            {
                maxchargeCurrentCombo.Text = "60";
            }
            delgateDeviceAmper = new UpdateCountdownFuncSecond(UpdateDeviceAmper);
            backgroundWorkerAmper.DoWork += new DoWorkEventHandler(mode4_BgWorker);
            object[] parametersAmper = new object[] { mainform.devices, isClosing };
            backgroundWorkerAmper.RunWorkerAsync(parametersAmper);
            //ReceivedInverterMessage receivedInverterMessage = ProcessInverterMessage;
            //inverterCommunication = new InverterCommunication(receivedInverterMessage);

        }

        private void InverterSettings_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.isClosing = true;
        }
        public void TickDeviceAmper()
        {
            this.Invoke(delgateDeviceAmper);
        }

        private void UpdateDeviceAmper()
        {
            if(mainform.Sendmessage.Contains("ACK"))
            {
                MessageBox.Show("Setup was Successful!");
                startCheck = true;
                mainform.Sendmessage = "";
            }
        }
        private bool startCheck = true;
        private void mode4_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1] && startCheck == false)
            {
                StartDeviceAmper((List<Device>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job Device Amper");
        }
        public void StartDeviceAmper(List<Device> devices)
        {
            if (IsHandleCreated)
            {
                TickDeviceAmper();
            }
            Thread.Sleep(500);
        }
        private void InverterSettings_Load(object sender, EventArgs e)
        {

        }

       
        private void Button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                mainform.inverterCommunication.GetString = "";
                mainform.inverterCommunication.gotresponse = false;
                mainform.DisableMainInvMessage = true;
                mainform.inverterCommunication.SendMessage(textBox1.Text);
                //this.Close();
            }
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            mainform.DisableMainInvMessage = false;
            ApplyChargeSource.Enabled = true;
            secondaply.Enabled = true;
            if (!mainform.inverterCommunication.isConnected())
            {
                mainform.inverterCommunication.openConnection();
                mainform.inverterCommunication.gotresponse = false;
            }
            mainform.MaxCurrent = 0;
            mainform.MessageNum = 1;
            mainform.ProcessInverterMessage("");
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            label2.Text = mainform.Sendmessage;
        }
        private void Exitlabel_Click(object sender, EventArgs e)
        {
            mainform.DisableMainInvMessage = false;
            mainform.MessageNum = 1;
            if (myprocess != null)
            {
                myprocess.Kill();
            }
            synthesizer.Dispose();
            this.Close();
        }

        private void ApplyChargeSource_Click(object sender, EventArgs e)
        {
            startCheck = false;
            mainform.ProcessInverterMessage("");
            mainform.DisableMainInvMessage = true;
            mainform.inverterCommunication.GetString = "";
            mainform.inverterCommunication.gotresponse = false;
            if (ComboBoxChargeSource.Text == "Utility first")
            {
                mainform.inverterCommunication.SendMessage("PCP00");
            }
            else if (ComboBoxChargeSource.Text == "Solar first")
            {
                mainform.inverterCommunication.SendMessage("PCP01");
            }
            else if (ComboBoxChargeSource.Text == "Solar + Utility")
            {
                mainform.inverterCommunication.SendMessage("PCP02");
            }
            else if (ComboBoxChargeSource.Text == "Only solar")
            {
                mainform.inverterCommunication.SendMessage("PCP03");
            }
            mainform.MaxCurrent = 0;
            mainform.MessageNum = 1;
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            myprocess = Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void Secondaply_Click(object sender, EventArgs e)
        {
            startCheck = false;
            mainform.ProcessInverterMessage("");
            mainform.DisableMainInvMessage = true;
            mainform.inverterCommunication.GetString = "";
            mainform.inverterCommunication.gotresponse = false;
            if (maxchargeCurrentCombo.Text == "20")
            {
                mainform.inverterCommunication.SendMessage("MUCHGC020");

            }
            if (maxchargeCurrentCombo.Text == "30")
            {
                mainform.inverterCommunication.SendMessage("MUCHGC030");

            }
            if (maxchargeCurrentCombo.Text == "40")
            {
                mainform.inverterCommunication.SendMessage("MUCHGC040");

            }
            if (maxchargeCurrentCombo.Text == "60")
            {
                mainform.inverterCommunication.SendMessage("MUCHGC060");

            }
            mainform.MaxCurrent = 0;
            mainform.MessageNum = 1;

        }

        private void DisbaleinvCon_Click(object sender, EventArgs e)
        {
            mainform.inverterCommunication.serialPort.Close();
            mainform.inverterCommunication.gotresponse = true;
            ApplyChargeSource.Enabled = false;
            secondaply.Enabled = false;

        }
        private void SaveText_ToSpeech()
        {

            string strResulatJson = JsonConvert.SerializeObject(text_To_Speech);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\text_To_Speech.json", strResulatJson);
        }
        private void Soundbtn_Click(object sender, EventArgs e)
        {

        synthesizer.Volume = Convert.ToInt32(volumetext.Text);  // 0...100
            synthesizer.Rate = Convert.ToInt32(ratetext.Text);     // -10...10
            synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Adult);
            if (soundtextbox.Text == "")
            {
                
                synthesizer.SpeakAsync("Arduino disconnected");
            }
            else
            {
                synthesizer.SpeakAsync(soundtextbox.Text);
            }
        }

        private void SaveSoundsettings_Click(object sender, EventArgs e)
        {
            text_To_Speech.rate = Convert.ToInt32(ratetext.Text);
            text_To_Speech.volume = Convert.ToInt32(volumetext.Text);
            SaveText_ToSpeech();
        }

        private void Sendnotificationbtn_Click(object sender, EventArgs e)
        {
            if(notificationmsg.Text != "" && notificationtitle.Text != "")
            {
                sendmessage(notificationmsg.Text, notificationtitle.Text);
            }
        }
        private void sendmessage(string content, string title)
        {
            NotificationModel notificationModel = new NotificationModel()
            {
                content = content,
                title = title,// + DateTime.Now.ToString(),
                dateTime = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                alertLevel = NotificaionLevel.INFO
            };
            mainform.mqttCommunication.publishNotification(JsonConvert.SerializeObject(notificationModel));
        }
    }
}
