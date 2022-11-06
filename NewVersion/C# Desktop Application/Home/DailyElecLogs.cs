using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{

    public partial class DailyElecLogs : Form
    {
        public DailyElecLogs(Mainform mainform, List<Logsrow> rows)
        {
            InitializeComponent();
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler((sender, e) => this.backgroundWorker1_DoWork(sender, e, mainform));
            // this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            //mainform.StopBackgroundworker = true;
            mainform.stopspecificBackgroundworker_DailyAlarm = true;
            mainform.stopspecificBackgroundworker_Alarm = true;
            mainform.stopspecificBackgroundworker_Timer = true;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.RunWorkerAsync();
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();
            SolarClick(rows);
            dawlebtnClick(rows);
            MotorClick(rows);
            rows.ForEach(row =>
            {
                if ("Mode Changed" == row.action)
                {
                    DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                    DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                    DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
                    if (rowstart >= startdate && rowstart <= enddatetime)
                    {
                        if (rowstart.ToString("dd") != DateTime.Now.ToString("dd"))
                        {
                            this.dataGridView1.Rows.Add("Yesterday " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                        }
                        if (rowstart.ToString("dd") == DateTime.Now.ToString("dd"))
                        {
                            this.dataGridView1.Rows.Add("Today " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                        }
                    }
                }
            });
            ColorCell();

        }
        private void ColorCell()
        {
            foreach (DataGridViewRow rowdata in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in rowdata.Cells)
                {
                    cell.Style.ForeColor = Color.Black;
                    if (cell.Value.ToString().Contains("Dawle"))
                    {
                        cell.Style.BackColor = Color.Red;
                    }
                    if (cell.Value.ToString().Contains("Motor"))
                    {
                        cell.Style.BackColor = Color.Green;
                    }
                    if (cell.Value.ToString().Contains("Solar"))
                    {
                        cell.Style.BackColor = Color.Yellow;
                    }
                }
            }
        }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e, Mainform mainform)
        {
            for (int i = 1; i <= 15; i++)
            {
                Thread.Sleep(66);
                backgroundWorker1.ReportProgress(i);
                if (i == 15)
                {
                    //mainform.StopBackgroundworker = false;
                    mainform.stopspecificBackgroundworker_DailyAlarm = false;
                    mainform.stopspecificBackgroundworker_Alarm = false;
                    mainform.stopspecificBackgroundworker_Timer = false;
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
        private void backgroundWorker1_ProgressChanged(object sender,
           ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }
        private void Label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dawlebtnClick(List<Logsrow> rows)
        {
            dawlebtn.Click += new EventHandler((sender, e) => Dawlebtn_Click(sender, e, rows));
        }
        private void MotorClick(List<Logsrow> rows)
        {
            Motorbtn.Click += new EventHandler((sender, e) => Motorbtn_Click(sender, e, rows));
        }
        private void SolarClick(List<Logsrow> rows)
        {
            Solarbtn.Click += new EventHandler((sender, e) => Solar_Click(sender, e, rows));
            label2.Click += new EventHandler((sender, e) => label2_Click(sender, e, rows));
        }

        private void label2_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();
            rows.ForEach(row =>
            {
                if ("Mode Changed" == row.action)
                {
                    DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                    DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                    DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
                    if (rowstart >= startdate && rowstart <= enddatetime)
                    {
                        if (rowstart.ToString("dd") != DateTime.Now.ToString("dd"))
                        {
                            this.dataGridView1.Rows.Add("Yesterday " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                        }
                        if (rowstart.ToString("dd") == DateTime.Now.ToString("dd"))
                        {
                            this.dataGridView1.Rows.Add("Today " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                        }
                    }
                }
            });
            ColorCell();
        }

        private void Dawlebtn_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();
            rows.ForEach(row =>
            {
                if ("Mode Changed" == row.action)
                {
                    if (row.value == "Dawle")
                    {
                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
                        if (rowstart >= startdate && rowstart <= enddatetime)
                        {
                            if (rowstart.ToString("dd") != DateTime.Now.ToString("dd"))
                            {
                                this.dataGridView1.Rows.Add("Yesterday " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                            }
                            if (rowstart.ToString("dd") == DateTime.Now.ToString("dd"))
                            {
                                this.dataGridView1.Rows.Add("Today " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                            }
                        }
                    }
                }
            });
            ColorCell();

        }
        private void Motorbtn_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();
            rows.ForEach(row =>
            {
                if ("Mode Changed" == row.action)
                {
                    if (row.value == "Motor")
                    {
                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
                        if (rowstart >= startdate && rowstart <= enddatetime)
                        {
                            if (rowstart.ToString("dd") != DateTime.Now.ToString("dd"))
                            {
                                this.dataGridView1.Rows.Add("Yesterday " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                            }
                            if (rowstart.ToString("dd") == DateTime.Now.ToString("dd"))
                            {
                                this.dataGridView1.Rows.Add("Today " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                            }
                        }
                    }
                }
            });
            ColorCell();
        }
        private void Solar_Click(object sender, EventArgs e, List<Logsrow> rows)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();
            rows.ForEach(row =>
            {
                if ("Mode Changed" == row.action)
                {
                    if (row.value == "Solar")
                    {
                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
                        if (rowstart >= startdate && rowstart <= enddatetime)
                        {
                            if (rowstart.ToString("dd") != DateTime.Now.ToString("dd"))
                            {
                                this.dataGridView1.Rows.Add("Yesterday " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                            }
                            if (rowstart.ToString("dd") == DateTime.Now.ToString("dd"))
                            {
                                this.dataGridView1.Rows.Add("Today " + row.datetime.ToString("HH:mm:ss"), row.action, row.value);
                            }
                        }
                    }
                }
            });
            ColorCell();

        }

        private void DailyElecLogs_Load(object sender, EventArgs e)
        {

        }
    }
}
