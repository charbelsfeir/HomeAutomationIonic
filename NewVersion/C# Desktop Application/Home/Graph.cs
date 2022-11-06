using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiveCharts;
using System.Diagnostics;
using System.Threading;
using Newtonsoft.Json;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;

namespace Home
{
    public partial class Graph : Form
    {
        private int z;
        private float calculatehourly = 0.0f;
        private int CalculateEachStep;
        private DateTime newdatetime;
        private int x;
        private string xString;
        private delegate void UpdateCountdownFunc(List<deviceamper> checkups);
        private delegate void UpdateCountdownFuncSecond(List<HourlyGraph> hourlyGraphs);
        private UpdateCountdownFunc delgateCountdown;
        private UpdateCountdownFunc delgateCountdownHourly;
        private UpdateCountdownFuncSecond delgateCountdownSecond;
        public readonly BackgroundWorker backgroundWorkering = new BackgroundWorker();
        public readonly BackgroundWorker backgroundWorkeringHourly = new BackgroundWorker();
        public readonly BackgroundWorker backgroundWorkeringSecond = new BackgroundWorker();
        private bool isClosing = false;

        private int x1 = -1;
        private bool StopBackgroundworkers = true;
        private bool testx2 = false;
        private string xString1 = "";
        private string select_INFO;
        private bool testbool = false;

        private Mainform mainform;
        public Graph(List<deviceamper> deviceampers, List<Device> devices, List<HourlyGraph> hourlyGraphs, Mainform mainform)
        {
            InitializeComponent();
            this.mainform = mainform;
            this.FormClosing += Graph_FormClosing;
            this.MouseMove += new MouseEventHandler ((sender,e) => Graph_MouseMove(sender,e,mainform));
            cleanscreenLabel.Click += new EventHandler((sender, e) => CleanscreenLabel_Click(sender, e, mainform));
            label3.MouseEnter += Label3_MouseEnter;
            label3.MouseLeave += Label3_MouseLeave;
            groupBox1.MouseMove += GroupBox1_MouseMove;
            groupBox2.MouseMove += GroupBox2_MouseMove;
            groupBox4.MouseMove += GroupBox4_MouseMove;
            groupBox3.MouseMove += GroupBox3_MouseMove;
            chart1.MouseMove += Chart1_MouseMove;
            cleanscreenLabel.Size = new System.Drawing.Size(this.Width, this.Height);
            cleanscreenLabel.Visible = false;
            Firsttext.Text = DateTime.Now.ToString("yyyy/MM/dd");
            Secondtext.Text = DateTime.Now.ToString("yyyy/MM/dd");
            Daytextbox.Text = DateTime.Now.ToString("yyyy/MM/dd");
            DayhourBox1.Text = DateTime.Now.ToString("yyyy/MM/dd");
            hourbox.Text = DateTime.Now.ToString("HH");
            delgateCountdown = new UpdateCountdownFunc(UpdateCountdown);
            backgroundWorkering.DoWork += new DoWorkEventHandler(mode1_BgWorker);
            ////
            delgateCountdownSecond = new UpdateCountdownFuncSecond(UpdateCountdownSecond);
            backgroundWorkeringSecond.DoWork += new DoWorkEventHandler(mode2_BgWorker);

            delgateCountdownHourly = new UpdateCountdownFunc(UpdateCountdownHourly);
            backgroundWorkeringHourly.DoWork += new DoWorkEventHandler(mode3_BgWorker);
            System.Object[] ItemObject = new System.Object[devices.Count];
            for (int i = 0; i <= devices.Count - 1; i++)
            {
                Device dev = devices.Find(device => device.deviceid == i);
                ItemObject[i] = dev.name;
            }
            comboBox1.Items.AddRange(ItemObject);
            comboBox1.Items.Add("Total Amper");
            var objChart = chart1.ChartAreas[0];
            objChart.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            objChart.AxisY.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            objChart.AxisX.LabelStyle.Interval = 1;
            objChart.AxisY.LabelStyle.Interval = 1;
            objChart.AxisX.MajorGrid.Enabled = false;
            objChart.AxisX.MinorGrid.Enabled = false;
            chart1.Legends[0].Enabled = false;
            objChart.AxisX.ScrollBar.Enabled = true;
            objChart.CursorX.IsUserSelectionEnabled = true;
            objChart.AxisY.Minimum = 0;
            objChart.AxisY.Maximum = 15;
            objChart.AxisX.Minimum = 0;
            newdatetime = DateTime.Now;
            objChart.AxisX.Maximum = 23.2;
            chart1.Series.Add(Convert.ToString(newdatetime));
            chart1.Series[Convert.ToString(newdatetime)].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
            chart1.Series[Convert.ToString(newdatetime)].Color = Color.Red;
            chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, 0);
            hourboxclicked(deviceampers);
            clickbtn(deviceampers, devices, hourlyGraphs, mainform);
        }

        private void GroupBox3_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        private void Chart1_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        private void GroupBox4_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        private void GroupBox2_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        private void GroupBox1_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        System.Windows.Forms.Timer Showlabel = new System.Windows.Forms.Timer();
        private void Graph_MouseMove(object sender, MouseEventArgs e,Mainform mainform)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            Showlabel.Interval = 60010; // 3 seconds.
            Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        private void Showlabel_Ticks(object sender, EventArgs e)
        {
            cleanscreenLabel.Visible = true;
            Showlabel.Stop();

        }

        private void Label3_MouseLeave(object sender, EventArgs e)
        {
            label3.ForeColor = Color.Black;
        }

        private void Label3_MouseEnter(object sender, EventArgs e)
        {
            label3.ForeColor = Color.Red;
        }

        private void Graph_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;

        }
        private bool secondtest = false;
        private void UpdateCountdown(List<deviceamper> deviceampers)
        {
            //float calculatehourly = 0.0f;
            deviceamper deviceamper = deviceampers.Where(devA => devA.deviceDateTime.ToString("yyyy/MM/dd") == Daytextbox.Text && Convert.ToInt32(devA.deviceDateTime.ToString("HH")) == x && devA.DINFO_Name == select_INFO).FirstOrDefault();
            if (x < 25 && x != x1)
            {
                x1 = x;
                testbool = false;
                testx2 = false;
                CalculateEachStep = 0;
                calculatehourly = 0.0f;
                if (deviceamper != null)
                {
                    deviceampers.ForEach(deviceamp =>
                    {
                        if (deviceamp.DINFO_Name == select_INFO)
                        {
                            if (deviceamp.deviceDateTime.ToString("yyyy/MM/dd") == Daytextbox.Text)
                            {
                                if (Convert.ToInt32(deviceamp.deviceDateTime.ToString("HH")) == x)
                                {
                                    CalculateEachStep++;
                                    calculatehourly += deviceamp.deviceAmper;
                                    //Debug.WriteLine(deviceamp.DINFO_Name);
                                    for (z = 0; z <= CalculateEachStep; z++)
                                    {

                                    }
                                }
                            }
                        }
                    });
                }
                else if (deviceamper == null)
                {
                    //deviceampers.ForEach(devAm =>
                    //{
                    //Debug.WriteLine(x);
                    if (testx2 == false)
                    {
                        testx2 = true;
                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, 0);
                    }
                    //});
                }
            }
            else if (x == x1 && x < 25)
            {
                if (deviceamper != null)
                {
                    float calculatehourlySecond = 0.0f;
                    //deviceampers.ForEach(devAm =>
                    //{
                    if (z == CalculateEachStep + 1 && testbool == false)
                    {
                        //Debug.WriteLine("end x = " + x);
                        testbool = true;
                        calculatehourlySecond = calculatehourly / CalculateEachStep;
                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, calculatehourlySecond);
                    }
                    //});
                }
                x += 1;
            }
            if (x == 24)
            {
                StopBackgroundworkers = true;
                xString1 = "";
                this.Cursor = Cursors.Default;
                secondtest = false;
                //backgroundWorker1.WorkerReportsProgress = true;
                //backgroundWorker1.RunWorkerAsync();
            }
        }
        private void UpdateCountdownHourly(List<deviceamper> deviceampers)
        {
            //float calculatehourly = 0.0f;
            deviceamper deviceamper = deviceampers.Where(devA => devA.deviceDateTime.ToString("yyyy/MM/dd") == DayhourBox1.Text && devA.deviceDateTime.ToString("HH") == hourbox.Text && Convert.ToInt32(devA.deviceDateTime.ToString("mm")) == x && devA.DINFO_Name == select_INFO).FirstOrDefault();
            if (x < 61 && x != x1)
            {
                x1 = x;
                testbool = false;
                testx2 = false;
                CalculateEachStep = 0;
                calculatehourly = 0.0f;
                if (deviceamper != null)
                {
                    deviceampers.ForEach(deviceamp =>
                    {
                        if (deviceamp.DINFO_Name == select_INFO)
                        {
                            if (deviceamp.deviceDateTime.ToString("yyyy/MM/dd") == DayhourBox1.Text)
                            {
                                if (deviceamp.deviceDateTime.ToString("HH") == hourbox.Text)
                                    if (Convert.ToInt32(deviceamp.deviceDateTime.ToString("mm")) == x)
                                    {
                                        CalculateEachStep++;
                                        calculatehourly += deviceamp.deviceAmper;
                                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, calculatehourly);
                                        //Debug.WriteLine(deviceamp.DINFO_Name);
                                        //for (z = 0; z <= CalculateEachStep; z++)
                                        //{

                                        //}
                                    }
                            }
                        }
                    });
                }
                else if (deviceamper == null)
                {
                    //deviceampers.ForEach(devAm =>
                    //{
                    //Debug.WriteLine(x);
                    if (testx2 == false)
                    {
                        testx2 = true;
                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, 0);
                    }
                    //});
                }
            }
            else if (x == x1 && x < 61)
            {
                /*if (deviceamper != null)
                {
                    float calculatehourlySecond = 0.0f;
                    //deviceampers.ForEach(devAm =>
                    //{
                    if (z == CalculateEachStep + 1 && testbool == false)
                    {
                        //Debug.WriteLine("end x = " + x);
                        testbool = true;
                        calculatehourlySecond = calculatehourly / CalculateEachStep;
                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, calculatehourlySecond);
                    }
                    //});
                }*/
                x += 1;
            }
            if (x == 60)
            {
                StopBackgroundworkers = true;
                xString1 = "";
                this.Cursor = Cursors.Default;
                secondtest = false;
                //backgroundWorker1.WorkerReportsProgress = true;
                //backgroundWorker1.RunWorkerAsync();
            }
        }
        private void UpdateCountdownSecond(List<HourlyGraph> hourlyGraphs)
        {
            DateTime startdatetime = Convert.ToDateTime(Firsttext.Text);
            DateTime enddatetime = Convert.ToDateTime(Secondtext.Text);

            HourlyGraph hourly = hourlyGraphs.Find(hgraph => hgraph.HdeviceDateTime.ToString("yyyy/MM/dd") == xString && x == Convert.ToInt32(hgraph.HdeviceDateTime.ToString("%d")) && hgraph.HINFO_Name == select_INFO);
            if (x < 33 && x != x1)
            {
                x1 = x;
                //Debug.WriteLine("okay");
                CalculateEachStep = 0;
                testbool = false;
                testx2 = false;
                calculatehourly = 0;
                if (hourly != null)
                {
                    hourlyGraphs.ForEach(hours =>
                    {
                        if (hours.HINFO_Name == select_INFO)
                        {
                            if (hours.HdeviceDateTime.ToString("yyyy/MM/dd") == xString)

                            {
                                if (Convert.ToInt32(hours.HdeviceDateTime.ToString("%d")) == x)
                                {
                                    CalculateEachStep++;
                                    calculatehourly += hours.HdeviceAmper;
                                    Debug.WriteLine("x = " + x + " hourly = " + calculatehourly);
                                    for (z = 0; z <= CalculateEachStep; z++)
                                    {

                                    }
                                }
                            }

                        }
                    });

                    //});

                }
                else if (hourly == null)
                {
                    //hourlyGraphs.ForEach(hourgraph =>
                    //{
                    if (testx2 == false)
                    {
                        testx2 = true;
                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, 0);
                        //if (hours.dailyGraphs == null)
                        //{
                        //    hours.dailyGraphs = new List<DailyGraph>();
                        //}
                        //hours.dailyGraphs.Add(new DailyGraph()
                        //{
                        //    DdeviceDateTime = DateTime.Now,
                        //    DdeviceAmper = 0,
                        //});
                    }
                }

            }

            else if (x == x1 && x < 33)
            {
                if (hourly != null)
                {
                    //hourlyGraphs.ForEach(hourgraph =>
                    //{
                    if (z == CalculateEachStep + 1 && testbool == false)
                    {
                        testbool = true;
                        float calculatehourlySecond = 0.0f;
                        calculatehourlySecond = calculatehourly / CalculateEachStep;
                        chart1.Series[Convert.ToString(newdatetime)].Points.AddXY(x, calculatehourlySecond);
                        //if (hourgraph.dailyGraphs == null)
                        //{
                        //    hourgraph.dailyGraphs = new List<DailyGraph>();
                        //}
                        //hourgraph.dailyGraphs.Add(new DailyGraph()
                        //{
                        //    DdeviceAmper = calculatehourlySecond
                        //});
                        //Debug.WriteLine(calculatehourlySecond);
                    }
                    //});
                }
                x += 1;
                DateTime newtime = Convert.ToDateTime(xString);
                newtime = newtime.AddDays(1);
                xString = newtime.ToString("yyyy/MM/dd");
            }
            if (x == 32 )
            {
                StopBackgroundworkers = true;
                this.Cursor = Cursors.Default;
                secondtest = false;

                //if (hourlyGraphs != null)
                //{
                xString1 = "";
                //hourlyGraphs.ForEach(hourlogs =>
                //{
                //    if (hourlogs.dailyGraphs != null)
                //    {
                //        hourlogs.dailyGraphs.ForEach(dailygraph =>
                //        {
                //            chart1.Series[Convert.ToString(hourlogs.HdeviceDateTime)].Points.AddY(dailygraph.DdeviceAmper);
                //        });
                //    }
                //});
                //backgroundWorker1.WorkerReportsProgress = true;
                //backgroundWorker1.RunWorkerAsync();
                //}
            }
        }
        private void mode1_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1] && StopBackgroundworkers == false)
            {
                Startcheckups((List<deviceamper>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job TIMER");
        }
        private void mode3_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1] && StopBackgroundworkers == false)
            {
                StartHourly((List<deviceamper>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job TIMER");
        }
        private void mode2_BgWorker(object sender, DoWorkEventArgs e)
        {
            object[] parameters = e.Argument as object[];
            while (!(bool)parameters[1] && StopBackgroundworkers == false)
            {
                Startcheckup((List<HourlyGraph>)parameters[0]);
            }
            Debug.WriteLine("Thread has finished its job TIMER");
        }
        private void Tick(List<deviceamper> checkups)
        {
            this.Invoke(delgateCountdown, new Object[] { checkups });
        }
        private void ticktwo(List<deviceamper> checkups)
        {
            this.Invoke(delgateCountdownHourly, new Object[] { checkups });
        }
        private void TickSec(List<HourlyGraph> hourlyGraphs)
        {
            this.Invoke(delgateCountdownSecond, new Object[] { hourlyGraphs });
        }
        public void Startcheckups(List<deviceamper> checkups)
        {
            if (IsHandleCreated)
            {
                Tick(checkups);
            }
            Thread.Sleep(40);
        }
        public void StartHourly(List<deviceamper> checkups)
        {
            if (IsHandleCreated)
            {
                ticktwo(checkups);
            }
            Thread.Sleep(40);
        }
        public void Startcheckup(List<HourlyGraph> hourlyGraphs)
        {
            if (IsHandleCreated)
            {
                TickSec(hourlyGraphs);
            }
            Thread.Sleep(40);
        }
        private void clickbtn(List<deviceamper> checkups, List<Device> devices, List<HourlyGraph> hourlyGraphs, Mainform mainform)
        {
            button1.Click += new EventHandler((sender, e) => button1_Click(sender, e, checkups, devices, hourlyGraphs, mainform));
        }

        private void button1_Click(object sender, EventArgs e, List<deviceamper> deviceampers, List<Device> devices, List<HourlyGraph> hourlyGraphs, Mainform mainform)
        {

            chart1.Series.Clear();
            groupBox3.Visible = false;
            StopBackgroundworkers = true;
            //mainform.StopBackgroundworker = true;
            xString1 = "";
            if (deviceampers != null)
                deviceampers.ForEach(deviceamp =>
                {
                    if (deviceamp.hourlyGraphs != null)
                        deviceamp.hourlyGraphs.Clear();
                });
            var comboone = comboBox1.FindStringExact(comboBox1.Text);
            var objChart = chart1.ChartAreas[0];
            //mainform.StopBackgroundworker = true;
            Device device = devices.Find(dev => dev.deviceid == comboone);
            if (device != null)
            {
                select_INFO = Convert.ToString(device.deviceid);
                Debug.WriteLine(select_INFO);
                objChart.AxisY.Title = device.name;

            }
            if (device == null)
            {
                select_INFO = comboBox1.Text;
                //objChart.AxisY.Title = comboBox1.Text;
            }
            z = 0;
            objChart.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            objChart.AxisY.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            objChart.AxisY.Minimum = 0;
            objChart.AxisX.LabelStyle.Interval = 1;
            objChart.AxisY.LabelStyle.Interval = 1;
            this.Cursor = Cursors.AppStarting;
            objChart.AxisX.MajorGrid.Enabled = false;
            objChart.AxisX.MinorGrid.Enabled = false;
            chart1.Legends[0].Enabled = false;
            objChart.AxisX.ScrollBar.Enabled = true;
            objChart.CursorX.IsUserSelectionEnabled = true;
            //chart1.ChartAreas[0].AxisX.Enabled = AxisEnabled.False;
            objChart.AxisY.MajorGrid.Enabled = false;
            objChart.AxisY.MinorGrid.Enabled = true;
            if (editmaxY.Text == "")
            {
                objChart.AxisY.Maximum = 30;
                editmaxY.Text = Convert.ToString(30);
            }
            else
            {
                objChart.AxisY.Maximum = Convert.ToInt32(editmaxY.Text);
            }
            //objChart.AxisY.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            StopBackgroundworkers = false;
            if (hourBox1.Checked)
            {
                x = 0;
                object[] parameters = new object[] { deviceampers, isClosing };
                backgroundWorkeringHourly.RunWorkerAsync(parameters);
                objChart.AxisX.Title = "Per Hour";
                objChart.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
                objChart.AxisX.Minimum = 0;
                objChart.AxisX.Maximum = 59.2;
                //deviceampers.ForEach(deviceamp =>
                //{
                if (secondtest == false)
                {
                    secondtest = true;
                    newdatetime = DateTime.Now;
                }
                if (!xString1.Contains(Convert.ToString(newdatetime)))
                {
                    xString1 += Convert.ToString(newdatetime) + "  ";
                    chart1.Series.Add(Convert.ToString(newdatetime));
                    chart1.Series[Convert.ToString(newdatetime)].SmartLabelStyle.Enabled = false;
                    //chart1.Series[Convert.ToString(newdatetime)].SmartLabelStyle.CalloutLineAnchorCapStyle = LineAnchorCapStyle.None;
                    //chart1.Series[Convert.ToString(newdatetime)].SmartLabelStyle.CalloutLineWidth = 0;
                    //chart1.Series[Convert.ToString(newdatetime)].SmartLabelStyle.CalloutLineColor = Color.White;
                    //chart1.Series[Convert.ToString(newdatetime)].SmartLabelStyle.CalloutLineDashStyle = ChartDashStyle.DashDot;
                    chart1.Series[Convert.ToString(newdatetime)].Color = Color.Red;
                    chart1.Series[Convert.ToString(newdatetime)].BorderWidth = 3;
                    chart1.Series[Convert.ToString(newdatetime)].IsValueShownAsLabel = true;
                    chart1.Series[Convert.ToString(newdatetime)].LabelFormat = "{0.00}";
                    chart1.Series[Convert.ToString(newdatetime)].LabelAngle = -90;
                    chart1.Series[Convert.ToString(newdatetime)].LabelBackColor = Color.PaleGreen;
                    chart1.Series[Convert.ToString(newdatetime)].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
                }
            }
            if (DailyBox.Checked)
            {
                x = 0;

                object[] parameters = new object[] { deviceampers, isClosing };
                backgroundWorkering.RunWorkerAsync(parameters);
                objChart.AxisX.Title = "Per Hour";
                objChart.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
                objChart.AxisX.Minimum = 0;
                objChart.AxisX.Maximum = 23.2;
                //deviceampers.ForEach(deviceamp =>
                //{
                if (secondtest == false)
                {
                    secondtest = true;
                    newdatetime = DateTime.Now;
                }
                if (!xString1.Contains(Convert.ToString(newdatetime)))
                {
                    xString1 += Convert.ToString(newdatetime) + "  ";
                    chart1.Series.Add(Convert.ToString(newdatetime));
                    chart1.Series[Convert.ToString(newdatetime)].Color = Color.Red;
                    chart1.Series[Convert.ToString(newdatetime)].BorderWidth = 3;
                    chart1.Series[Convert.ToString(newdatetime)].IsValueShownAsLabel = true;
                    chart1.Series[Convert.ToString(newdatetime)].LabelFormat = "{0.00}";
                    chart1.Series[Convert.ToString(newdatetime)].LabelBackColor = Color.PaleGreen;
                    chart1.Series[Convert.ToString(newdatetime)].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
                }

                //});

            }
            if (monthbox.Checked)
            {
                objChart.AxisX.Title = "Per Days";
                objChart.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
                DateTime startdatetime = Convert.ToDateTime(Firsttext.Text);
                xString = startdatetime.ToString("yyyy/MM");
                x = 1;
                objChart.AxisX.Minimum = 1;
                objChart.AxisX.Maximum = 31;
                object[] parametersSecond = new object[] { hourlyGraphs, isClosing };
                backgroundWorkeringSecond.RunWorkerAsync(parametersSecond);
                //hourlyGraphs.ForEach(hourlogs =>
                //{
                if (secondtest == false)
                {
                    secondtest = true;
                    newdatetime = DateTime.Now;
                }
                if (!xString1.Contains(Convert.ToString(newdatetime)))
                {
                    xString1 += Convert.ToString(newdatetime) + "  ";
                    chart1.Series.Add(Convert.ToString(newdatetime));
                    chart1.Series[Convert.ToString(newdatetime)].Color = Color.Red;
                    chart1.Series[Convert.ToString(newdatetime)].IsValueShownAsLabel = true;
                    chart1.Series[Convert.ToString(newdatetime)].LabelBackColor = Color.PaleGreen;
                    chart1.Series[Convert.ToString(newdatetime)].BorderWidth = 3;
                    chart1.Series[Convert.ToString(newdatetime)].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
                    chart1.Series[Convert.ToString(newdatetime)].LabelFormat = "{0.00}";
                }
                //});
            }
            //starttimer(mainform);
        }




        private void Graph_Load(object sender, EventArgs e)
        {

        }

        private void HourBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DailyBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void GroupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void Seven_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{7}");
        }

        private void Two_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{2}");
        }

        private void Three_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{3}");
        }

        private void Enter_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void Pm_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{P}");
            SendKeys.Send("{M}");
        }

        private void Six_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{6}");
        }

        private void Five_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{5}");
        }

        private void Four_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{4}");
        }

        private void One_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{1}");
        }

        private void Eight_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{8}");
        }

        private void Nine_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{9}");
        }

        private void Am_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{A}");
            SendKeys.Send("{M}");
        }

        private void Slash_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{/}");
        }

        private void Doubledot_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{:}");
        }

        private void Dot_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{BACKSPACE}");
        }

        private void Zero_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{0}");
        }

        private void Label10_Click(object sender, EventArgs e)
        {
            SendKeys.Send(" ");
        }

        private void Hourlytextbox(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void Startbox(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void endbox(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void DailyBox_Click(object sender, EventArgs e)
        {

            groupBox4.Visible = false;
            hourBox1.Checked = false;
            monthbox.Checked = false;
            //DailyBox.Checked = false;
            groupBox2.Visible = true;
            groupBox1.Visible = false;
        }
        private void hourboxclicked(List<deviceamper> deviceampers)
        {
            hourBox1.Click += new EventHandler((sender, e) => HourBox1_Click(sender, e, deviceampers));
        }
        private void HourBox1_Click(object sender, EventArgs e, List<deviceamper> deviceampers)
        {
            groupBox1.Visible = false;
            groupBox2.Visible = false;
            groupBox4.Visible = true;
            monthbox.Checked = false;
            DailyBox.Checked = false;
            //chart1.Series.Clear();

            //hourBox1.Checked = false;
        }

        private void Label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditmaxY_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void Chart1_Click(object sender, EventArgs e)
        {

        }

        private void Monthbox_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
            groupBox2.Visible = false;
            groupBox4.Visible = false;
            hourBox1.Checked = false;
            DailyBox.Checked = false;
        }

        private void DayhourBox1_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void Hourbox_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = true;
        }

        private void CleanscreenLabel_Click(object sender, EventArgs e,Mainform mainform)
        {
            cleanscreenLabel.Visible = false;
            mainform.cleanscreenLabel.Visible = false;
        }
    }
}
