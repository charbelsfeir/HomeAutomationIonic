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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Home
{
    public partial class Weatherform : Form
    {
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        private HttpClient client = new HttpClient();

        public Weatherform(List<warnings> warnings)
        {
            InitializeComponent();
            updateweather(warnings);
            label35.Text = DateTime.Now.ToString();
        }

        private async void updateweather(List<warnings> warnings)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("https://api.weatherapi.com/v1/forecast.json?key=8510e874ebb4400db9a203331220102&q=Lebanon&days=6&aqi=no&alerts=no");
                Root root = JsonConvert.DeserializeObject<Root>(await response.Content.ReadAsStringAsync());
                string resultone;
                string resulttwo;
                string resultthree;
                DateTime theDate = DateTime.Now;
                DateTime theDatesec = DateTime.Now;
                DateTime theDatethird = DateTime.Now;
                theDate = theDate + new TimeSpan(1, 0, 0, 0);
                theDatesec = theDatesec + new TimeSpan(2, 0, 0, 0);
                theDatethird = theDatethird + new TimeSpan(3, 0, 0, 0);
                resultone = theDate.ToString("yyyy-MM-dd");
                resulttwo = theDatesec.ToString("yyyy-MM-dd");
                resultthree = theDatethird.ToString("yyyy-MM-dd");

                weatherupdate.Text = "Last updated: " + root.current.last_updated;
                root.forecast.forecastday.ForEach(forecast =>
                {
                    if (forecast.date == DateTime.Now.ToString("yyyy-MM-dd"))
                    {
                        forecast.date = DateTime.Now.ToString("dddd");
                        label1.Text = forecast.date;
                        string weatherimage = "https:" + forecast.day.condition.icon;
                        pictureBox2.ImageLocation = weatherimage;
                        label12.Text = Convert.ToString(forecast.day.mintemp_c);
                        label16.Text = Convert.ToString(forecast.day.maxtemp_c);
                        label20.Text = Convert.ToString(forecast.day.maxwind_kph);
                        label24.Text = Convert.ToString(forecast.day.avghumidity);
                        label28.Text = Convert.ToString(forecast.day.daily_chance_of_rain);
                        label34.Text = Convert.ToString(forecast.day.daily_chance_of_snow);
                    }
                    else if (forecast.date == resultone)
                    {
                        string weatherimage = "https:" + forecast.day.condition.icon;
                        pictureBox3.ImageLocation = weatherimage;
                        forecast.date = resultone = theDate.ToString("dddd");
                        label2.Text = forecast.date;
                        label11.Text = Convert.ToString(forecast.day.mintemp_c);
                        label15.Text = Convert.ToString(forecast.day.maxtemp_c);
                        label19.Text = Convert.ToString(forecast.day.maxwind_kph);
                        label23.Text = Convert.ToString(forecast.day.avghumidity);
                        label27.Text = Convert.ToString(forecast.day.daily_chance_of_rain);
                        label33.Text = Convert.ToString(forecast.day.daily_chance_of_snow);
                    }
                    else if (forecast.date == resulttwo)
                    {
                        string weatherimage = "https:" + forecast.day.condition.icon;
                        pictureBox4.ImageLocation = weatherimage;
                        forecast.date = resulttwo = theDatesec.ToString("dddd");
                        label3.Text = forecast.date;
                        label10.Text = Convert.ToString(forecast.day.mintemp_c);
                        label14.Text = Convert.ToString(forecast.day.maxtemp_c);
                        label18.Text = Convert.ToString(forecast.day.maxwind_kph);
                        label22.Text = Convert.ToString(forecast.day.avghumidity);
                        label26.Text = Convert.ToString(forecast.day.daily_chance_of_rain);
                        label32.Text = Convert.ToString(forecast.day.daily_chance_of_snow);

                    }

                    else if (forecast.date == resultthree)
                    {
                        string weatherimages = "https:" + forecast.day.condition.icon;
                        pictureBox5.ImageLocation = weatherimages;
                        forecast.date = resultthree = theDatethird.ToString("dddd");
                        label4.Text = forecast.date;
                        label9.Text = Convert.ToString(forecast.day.mintemp_c);
                        label13.Text = Convert.ToString(forecast.day.maxtemp_c);
                        label17.Text = Convert.ToString(forecast.day.maxwind_kph);
                        label21.Text = Convert.ToString(forecast.day.avghumidity);
                        label25.Text = Convert.ToString(forecast.day.daily_chance_of_rain);
                        label31.Text = Convert.ToString(forecast.day.daily_chance_of_snow);
                        Size = new Size(691, 454);
                        exitbtn.Location = new System.Drawing.Point(601, 425);
                        label35.Size = new System.Drawing.Size(681, 27);
                        CenterToScreen();
                        firstrow.Size = new System.Drawing.Size(673, 5);
                        secrow.Size = new System.Drawing.Size(673, 5);
                        thirdrow.Size = new System.Drawing.Size(673, 5);
                        fourthrow.Size = new System.Drawing.Size(673, 5);
                        fifthrow.Size = new System.Drawing.Size(673, 5);
                        sixrow.Size = new System.Drawing.Size(673, 5);
                        sevenrow.Size = new System.Drawing.Size(673, 5);
                    }

                });
            }
            catch (Exception ex)
            {
                if (warnings == null)
                {
                    warnings = new List<warnings>();
                }
                if (ex.Message.Contains("An error occurred while sending the request"))
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = "Error #003, please check connection",
                    });
                else
                {
                    warnings.Add(new warnings()
                    {
                        datetime = DateTime.Now,
                        Warningnumb = warnings.Count,
                        WarningMessage = ex.Message,
                    });
                }
            }
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Weatherform_Load(object sender, EventArgs e)
        {

        }
        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            weatherupdate.BackColor = SystemColors.ButtonHighlight;
            timerHideLabel.Stop();
        }
        private void refreshs(List<warnings> warnings)
        {
            refresh.Click += new EventHandler((sender, e) => Refresh_Click(sender, e, warnings));
        }
        private void Refresh_Click(object sender, EventArgs e, List<warnings> warnings)
        {
            /*using (WebClient webClient = new System.Net.WebClient())
            {
                WebClient n = new WebClient();
                //var weatherpath = new FileInfo(@"Weather.json").Directory.FullName;
                var json = n.DownloadString("https://api.weatherapi.com/v1/forecast.json?key=8510e874ebb4400db9a203331220102&q=Lebanon&days=6&aqi=no&alerts=no");
                string valueOriginal = Convert.ToString(json);
                File.WriteAllText(@"Weather.json", json);
                Debug.WriteLine("updated");
            }*/
            updateweather(warnings);
            weatherupdate.BackColor = Color.LimeGreen;
            timerHideLabel.Interval = 2000; // Five seconds.
            timerHideLabel.Tick += TimerHideLabel_Tick;
            timerHideLabel.Start();
        }
    }

}
