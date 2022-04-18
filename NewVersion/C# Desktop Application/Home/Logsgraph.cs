using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading;

namespace Home
{

    public partial class logsform : Form
    {
        // private bool isClosing = false;
        private bool clicked = false;
        public logsform(List<Device> devices, List<Logsrow> rows, Mainform mainform, List<DailyCheckups> checkups)
        {
            InitializeComponent();
            //this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler((sender, e) => this.backgroundWorker1_DoWork(sender, e, mainform));
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            startime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            endtime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            label3.Text = DateTime.Now.ToString();
            clickbtn1(checkups);
            groupBox3.Visible = false;
            this.FormClosing += Logsgraph_FormClosing;
            applyclicked(devices, rows, mainform);
            dataGridView2.Visible = true;
            backgroundWorker1.WorkerSupportsCancellation = true;
            dataGridView1.Visible = true;
            Reportrows(devices);
            System.Object[] ItemObject = new System.Object[devices.Count];
            for (int i = 0; i <= devices.Count - 1; i++)
            {
                Device dev = devices.Find(device => device.deviceid == i);
                ItemObject[i] = dev.name;
            }
            comboBox1.Items.AddRange(ItemObject);
            comboBox1.Items.Add("Mode");
            comboBox1.Items.Add("All");
            dataGridView2.Visible = false;
            emptygrid.Visible = false;
            progresspercen.Visible = false;
            progressBar1.Visible = false;
            dataGridView3.Visible = true;
        }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e, Mainform mainform)
        {
            if (clicked == true)
            {
                for (int i = 1; i <= 100; i++)
                {
                    Thread.Sleep(100);
                    backgroundWorker1.ReportProgress(i);
                    if (i == 15)
                    {
                        mainform.StopBackgroundworker = false;
                        object[] parametersDailyalarm = new object[] { mainform.devices, mainform.isClosing };
                        mainform.backgroundWorkerDailyalarm.RunWorkerAsync(parametersDailyalarm);
                        object[] parameters = new object[] { mainform.devices, mainform.isClosing };
                        mainform.backgroundWorker.RunWorkerAsync(parameters);
                        object[] alarmparameters = new object[] { mainform.devices, mainform.isClosing };
                        mainform.backgroundWorkers.RunWorkerAsync(alarmparameters);
                        object[] datetimeparameters = new object[] { mainform.devices, mainform.isClosing };
                        mainform.updatetime.RunWorkerAsync(datetimeparameters);
                    }
                }
            }
        }



        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();

        private void TimerTurnoff_Tick(object sender, EventArgs e)
        {
            emptygrid.Visible = false;
            progressBar1.Visible = false;
            progresspercen.Visible = false;
            timerHideLabel.Stop();
        }
        private void backgroundWorker1_ProgressChanged(object sender,
            ProgressChangedEventArgs e)
        {
            if (clicked == true)
            {
                progressBar1.Value = e.ProgressPercentage;
                progresspercen.Text = e.ProgressPercentage.ToString() + "%";
            }
            if (progressBar1.Value == 100)
            {
                clicked = false;
                timerHideLabel.Stop();
                emptygrid.Visible = false;
                if (this.dataGridView2.Rows.Count == 0)
                {
                    emptygrid.Text = "Nothing was Found";
                    this.Cursor = Cursors.Default;
                    emptygrid.Visible = true;
                    timerHideLabel.Interval = 3000; // 3 seconds.
                    timerHideLabel.Tick += TimerTurnoff_Tick;
                    timerHideLabel.Start();
                }
                if (this.dataGridView2.Rows.Count > 0)
                {
                    timerHideLabel.Interval = 2000; // 2 seconds.
                    timerHideLabel.Tick += TimerTurn_Tick;
                    timerHideLabel.Start();
                }

            }
            else if (e.ProgressPercentage < 100)
            {
                emptygrid.Text = "Adding the logs to the table...";
                progresspercen.Visible = true;
                progressBar1.Visible = true;
            }
        }

        private void TimerTurn_Tick(object sender, EventArgs e)
        {
            progressBar1.Visible = false;
            progresspercen.Visible = false;
            emptygrid.Visible = false;

            this.dataGridView3.Visible = false;
            this.dataGridView2.Visible = true;
            this.Cursor = Cursors.Default;
            progressBar1.Value = 0;
            timerHideLabel.Stop();
        }

        private void Logsgraph_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {


        }
        private void Reportrows(List<Device> devices)
        {
            devices.ForEach(device =>
            {
                this.dataGridView1.Rows.Add(device.name, device.dawleEnable ? "On" : "Off", device.dawleStartup ? "On" : "Off", device.moteurEnable ? "On" : "Off", device.moteurStartup ? "On" : "Off", device.solarEnable ? "On" : "Off", device.solarStartup ? "On" : "Off");
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value.ToString().Contains("On"))
                            cell.Style.ForeColor = Color.Green;

                        cell.Style.SelectionBackColor = Color.White;
                        cell.Style.SelectionForeColor = Color.Green;
                        if (cell.Value.ToString().Contains("Off"))
                        {
                            cell.Style.ForeColor = Color.Red;
                            cell.Style.SelectionBackColor = Color.White;
                            cell.Style.SelectionForeColor = Color.Red;
                        }
                    }
                }
            });

        }


        private void Cancellog_Click(object sender, EventArgs e)
        {
            clicked = false;
            this.Close();
        }
       
        private void CreateChart(List<DailyCheckups> checkups)
        {
            //var series = new Series("Finance");

            // Frist parameter is X-Axis and Second is Collection of Y- Axis
            //var series1 = new System.Windows.Forms.DataVisualization.Charting.Series
            //{
            //    Name = "Series1",

            //    IsVisibleInLegend = false,
            //    IsXValueIndexed = true,
            //    ChartType = SeriesChartType.Line
            //};
            //DateTime date_time = Convert.ToDateTime(DateTime.Now.ToString("d"));
            //DailyCheckups check = checkups.Find(amper => Convert.ToDateTime(amper.dateTime.ToString("d")) == date_time);
            var objChart = chart1.ChartAreas[0];
            objChart.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Hours;
            objChart.AxisX.Minimum = 1;
            objChart.AxisX.Maximum = 24;
            //objChart.AxisY.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Hours;
            //objChart.AxisY.Minimum = 1;
            //objChart.AxisY.Maximum = 24;
            chart1.Series.Clear();

            checkups.ForEach(checks =>
            {
                //if(checks.dateTime == date_time)
                //{
                //datetime += Convert.ToString(checks.dateTime) + " , ";
                //deviceamper += checks.deviceAmper;
                //}
                chart1.Series.Add(Convert.ToString(checks.dateTime));
                chart1.Series[Convert.ToString(checks.dateTime)].Color = Color.Green;
                chart1.Series[Convert.ToString(checks.dateTime)].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                for(int i = 1;i<= checkups.Count; i++)
                {
                    checks.deviceampers.ForEach(deviceamper => { 
                    chart1.Series[Convert.ToString(checks.dateTime)].Points.AddXY(deviceamper.deviceDateTime.ToString("yyyy/MM/dd hh:mm:ss"), deviceamper.deviceAmper);
                    });
                }
            });
                //series1.Points.DataBindXY(new[] { datetime }, new[] { deviceamper });
                //chart1.Series.Add(series1);
                //Debug.WriteLine(check.dateTime + " " + check.deviceAmper);
        }
        private void clickbtn1(List<DailyCheckups> checkups)
        {
            button1.Click += new EventHandler((sender, e) => Button1_Click(sender, e, checkups));
        }
        private void Button1_Click(object sender, EventArgs e, List<DailyCheckups> checkups)
        {
            //chart1.Visible = true;
            //CreateChart(checkups);
            Graph form = new Graph(checkups);
            form.ShowDialog();
        }
        /*private void Button1_Click(object sender, EventArgs e)
        {
            var comboone = comboBox4.FindStringExact(comboBox4.Text);
            if (comboone > -1)
            {

                tabControl1.SelectedTab = graphpage;
                Debug.WriteLine("switched");
                Error1.Hide();
            }
            else
            {
                Error1.Text = "Select a name";
                Error1.Show();
            }
            chart1.Series.Clear();
            var series1 = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Series1",
                Color = System.Drawing.Color.Green,
                IsVisibleInLegend = false,
                IsXValueIndexed = true,
                ChartType = SeriesChartType.Line
            };

            this.chart1.Series.Add(series1);
            for (int i = 0; i < 100; i++)
            {
                series1.Points.AddXY(i, f(i));
                //chart1.ChartAreas[0].AxisX.Maximum = i;
                //chart1.ChartAreas[0].AxisX.Minimum = i;
                //chart1.ChartAreas[0].AxisY.Maximum = f1;
                //chart1.ChartAreas[0].AxisY.Minimum = f1;
                //series1.Points.Add(i);
            }


            chart1.Invalidate();
        }
        private double f(int i)
        {

            var f1 = 100 * (i * i) + 50 * i + 15;
            return f1;
        }*/
        private void applyclicked(List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {

            button2.Click += new EventHandler((sender, e) => Button2_Click(sender, e, devices, rows, mainform));

        }
        private void Button2_Click(object sender, EventArgs e, List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            if (clicked == false)
            {
                var combotwo = comboBox1.FindStringExact(comboBox1.Text);
                var combothree = comboBox2.FindStringExact(comboBox2.Text);
                if (combotwo > -1)
                {
                    label9.Hide();
                    if (combothree > -1)
                    {
                        clicked = true;
                        mainform.StopBackgroundworker = true;
                        // progresspercen.Visible = true;
                        // progressBar1.Visible = true;
                        this.Cursor = Cursors.AppStarting;
                        emptygrid.Text = "Searching for the logs...";
                        emptygrid.Visible = true;
                        this.dataGridView3.Visible = true;
                        this.dataGridView2.Visible = false;
                        backgroundWorker1.WorkerReportsProgress = true;
                        backgroundWorker1.RunWorkerAsync();

                        tabControl1.SelectedTab = logspage;
                        //dataGridView2.Visible = true;
                        dataGridView2.Rows.Clear();
                        dataGridView2.Refresh();
                        // this.dataGridView2.Rows.Clear();
                        Device dev = devices.Find(device => device.deviceid == combotwo);
                        rows.ForEach(row =>
                        {
                            if (comboBox1.Text == "All")
                            {
                                if (comboBox2.Text == "All")
                                {
                                    if (timebox.Checked == true)
                                    {
                                        DateTime startdatetime = Convert.ToDateTime(startime.Text);
                                        DateTime enddatetime = Convert.ToDateTime(endtime.Text);
                                        if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);

                                        }
                                    }
                                    else if (todaylogs.Checked == true)
                                    {
                                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("yyyy-MM-dd"));
                                        if (rowstart >= startdate && rowstart <= enddatetime)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                    }
                                    else
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }
                                }
                                else if (comboBox2.Text == row.action)
                                {
                                    if (timebox.Checked == true)
                                    {
                                        DateTime startdatetime = Convert.ToDateTime(startime.Text);
                                        DateTime enddatetime = Convert.ToDateTime(endtime.Text);
                                        if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);

                                        }
                                    }
                                    else if (todaylogs.Checked == true)
                                    {
                                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("yyyy-MM-dd"));
                                        if (rowstart >= startdate && rowstart <= enddatetime)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.action, row.value);
                                        }
                                    }
                                    else
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }
                                }
                                if (nametextbox.Text != "")
                                {
                                    foreach (DataGridViewRow rowdata in dataGridView2.Rows)
                                    {
                                        foreach (DataGridViewCell cell in rowdata.Cells)
                                        {
                                            cell.Style.ForeColor = Color.Black;
                                            if (cell.Value.ToString().Contains(nametextbox.Text))
                                                if (colorcombobox.Text != "")
                                                {
                                                    Color color = Color.FromName(colorcombobox.Text);
                                                    cell.Style.ForeColor = color;
                                                }
                                        }
                                    }
                                }
                            }

                            else if (comboBox1.Text == row.name)
                            {
                                if (timebox.Checked == true)
                                {
                                    DateTime startdatetime = Convert.ToDateTime(startime.Text);
                                    DateTime enddatetime = Convert.ToDateTime(endtime.Text);
                                    if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                    {
                                        if (comboBox2.Text == row.action)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                        else if (comboBox2.Text == "All")
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                    }

                                }
                                else if (todaylogs.Checked == true)
                                {
                                    DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                    DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                    DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("yyyy-MM-dd"));
                                    if (rowstart >= startdate && rowstart <= enddatetime)
                                    {
                                        if (comboBox2.Text == row.action)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                        else if (comboBox2.Text == "All")
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                    }
                                }
                                else
                                {
                                    if (comboBox2.Text == row.action)
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }
                                    else if (comboBox2.Text == "All")
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }

                                }
                                if (nametextbox.Text != "")
                                {
                                    foreach (DataGridViewRow rowdata in dataGridView2.Rows)
                                    {
                                        foreach (DataGridViewCell cell in rowdata.Cells)
                                        {
                                            cell.Style.ForeColor = Color.Black;
                                            if (cell.Value.ToString().Contains(nametextbox.Text))
                                                if (colorcombobox.Text != "")
                                                {
                                                    Color color = Color.FromName(colorcombobox.Text);
                                                    cell.Style.ForeColor = color;
                                                }
                                        }
                                    }
                                }
                            }
                        });
                        label7.Hide();

                    }
                    else
                    {
                        label7.Text = "Select an action";
                        label7.Show();
                    }
                }
                else
                {
                    label9.Text = "Select a name";
                    label9.Show();
                }
            }
            else
            {
                MessageBox.Show("Searching !!! please wait until it finishes");
            }
        }


        private void ComboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void TabPage2_Click(object sender, EventArgs e)
        {


        }

        private void TabPage1_Click(object sender, EventArgs e)
        {

        }
        private void TabControl1_click(object sender, EventArgs e)
        {

        }
        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void Chart1_Click(object sender, EventArgs e)
        {

        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Error1_Click(object sender, EventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void Label9_Click(object sender, EventArgs e)
        {

        }

        private void DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Logsform_Load(object sender, EventArgs e)
        {

        }

        private void TabPage1_Click_1(object sender, EventArgs e)
        {

        }

        private void start(object sender, MouseEventArgs e)
        {
            tabControl1.SelectedTab = keyboard;
            groupBox3.Visible = true;
            startime.Select();
        }

        private void stopbox(object sender, MouseEventArgs e)
        {
            tabControl1.SelectedTab = keyboard;
            groupBox3.Visible = true;
            endtime.Select();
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
            tabControl1.SelectedTab = logspage;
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

        private void Startime_TextChanged(object sender, EventArgs e)
        {

        }

        private void Colorlogsapply_Click(object sender, EventArgs e)
        {

        }

        private void nameclicked(object sender, EventArgs e)
        {
            Process myprocess = Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}
