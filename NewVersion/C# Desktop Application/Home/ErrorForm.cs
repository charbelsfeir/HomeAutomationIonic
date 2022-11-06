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
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class ErrorForm : Form
    {
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        private delegate void UpdateCountdownFuncSecond(Mainform mainform);
        private UpdateCountdownFuncSecond delgateupdatedatetime;
        private HttpClient client = new HttpClient();
        private readonly BackgroundWorker updatetime = new BackgroundWorker();
        private bool isClosing = false;
        private List<Logsrow> rows;
        public ErrorForm(Mainform mainform, List<Logsrow> logsrows)
        {
            InitializeComponent();
            this.rows = logsrows;
            delgateupdatedatetime = new UpdateCountdownFuncSecond(Updatedatetime);
            updatetime.DoWork += new DoWorkEventHandler(updatetime_BgWorker);
            object[] datetimeparameters = new object[] { mainform, isClosing };
            updatetime.RunWorkerAsync(datetimeparameters);
            this.FormClosing += ErrorForm_FormClosing;
            mainform.LoadFrormRunning = true;
            if (mainform.arduinoCommunication.transfererrormessage != null)
            {
                ErrorLabelmsg.Text = mainform.arduinoCommunication.transfererrormessage;
            }
            if (mainform.TransferErrormsg != null)
            {
                ErrorLabelmsg.Text = mainform.TransferErrormsg;
            }
            datetimelabel.Text = DateTime.Now.ToString();
        }

        private void ErrorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
        }

        private void updatetime_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] datetimeparameters = e.Argument as object[];
            while (!(bool)datetimeparameters[1])
            {
                startupdate((Mainform)datetimeparameters[0]);
            }
            Debug.WriteLine("Thread has finished its job everything");
        }
        public void startupdate(Mainform mainform)
        {
            if (IsHandleCreated)
            {

                Tickupdate(mainform);

            }
            Thread.Sleep(2200);
        }
        private string Errormessage;
        private void Updatedatetime(Mainform mainform)
        {
            if (IsHandleCreated)
            {
                datetimelabel.Text = DateTime.Now.ToString();

                if (mainform.arduinoCommunication.transfererrormessage != null)
                {
                    ErrorLabelmsg.Text = mainform.arduinoCommunication.transfererrormessage;
                    Errormessage = mainform.arduinoCommunication.transfererrormessage;
                }
                if (mainform.TransferErrormsg != null)
                {
                    mainform.weather();
                }
                if (mainform.JsonError == false)
                {
                    if (mainform.arduinoCommunication.isConnected() && mainform.TransferErrormsg == null)
                    {
                        //weather(mainform);
                        mainform.LoadFrormRunning = false;
                        mainform.Visible = false;
                        mainform.Show();
                        saveLogs();
                        this.Close();
                        //appReloader();
                    }
                }
            }
        }
        private void saveLogs()
        {
            if (rows == null)
            {
                rows = new List<Logsrow>();
            }
            rows.Add(new Logsrow()
            {
                datetime = Convert.ToDateTime(DateTime.Now.ToString()),
                name = "Application",
                action = "Restarted",
                value = Errormessage,
                status = ""
            });
            string strResulatJson = JsonConvert.SerializeObject(rows);
            File.WriteAllText("D:\\shared\\C# Desktop Application\\LogsRows.json", strResulatJson);
        }
        public static void appReloader()
        {
            //Start a new instance of the current program
            Process.Start(Application.ExecutablePath);
            //close the current application process
            Process.GetCurrentProcess().Close();
            Process.GetCurrentProcess().Kill();
        }

        private async void weather(Mainform mainform)
        {
            HttpResponseMessage response = await client.GetAsync("https://api.weatherapi.com/v1/forecast.json?key=8510e874ebb4400db9a203331220102&q=Lebanon&days=6&aqi=no&alerts=no");
            Root root = JsonConvert.DeserializeObject<Root>(await response.Content.ReadAsStringAsync());
        }
        public void Tickupdate(Mainform mainform)
        {
            this.Invoke(delgateupdatedatetime, new Object[] { mainform });

        }

        private void TimerTurnoff_Tick(object sender, EventArgs e)
        {
            this.Close();
            timerHideLabel.Stop();
        }
        private void ErrorForm_Load(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {
            Environment.Exit(1);
        }
    }
}
