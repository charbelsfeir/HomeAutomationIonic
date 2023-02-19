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
using Home.Inverter;

namespace Home
{

    public partial class logsform : Form
    {
        private bool clicked = false;
        private Mainform mainform;
        private List<SaveEnergy> saveEnergies;
        private List<SaveDailyEnergy> saveDailyEnergies;
        private SaveInvInfo saveInvInfo;

        public logsform(List<Device> devices, List<Logsrow> rows, Mainform mainform, List<deviceamper> deviceampers, List<HourlyGraph> hourlyGraphs, List<SaveEnergy> saveEnergies, List<SaveDailyEnergy> saveDailyEnergies,SaveInvInfo saveInvInfo)
        {
            InitializeComponent();
            this.mainform = mainform;
            this.saveEnergies = saveEnergies;
            this.saveDailyEnergies = saveDailyEnergies;
            this.saveInvInfo = saveInvInfo;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler((sender, e) => this.backgroundWorker1_DoWork(sender, e, mainform));
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            startime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            endtime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            label3.Text = DateTime.Now.ToString();
            clickbtn1(deviceampers, devices, hourlyGraphs, mainform);
            groupBox3.Visible = false;
            this.FormClosing += Logsgraph_FormClosing;
            //groupBox1.MouseMove += GroupBox1_MouseMove;
            cleanscreenLabel.Click += new EventHandler((sender, e) => CleanscreenLabel_Click(sender, e, mainform));
            this.tabcontrol1.MouseMove += new MouseEventHandler((sender, e) => TabControl1_MouseMove(sender, e, mainform));
            cleanscreenLabel.Size = new System.Drawing.Size(this.Width, this.Height);
            cleanscreenLabel.Visible = false;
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
            comboBox1.Items.Add("Application");
            comboBox1.Items.Add("All");
            nametextbox.Items.AddRange(ItemObject);
            nametextbox.Items.Add("Alarm");
            nametextbox.Items.Add("Overload");
            nametextbox.Items.Add("Timer");
            nametextbox.Items.Add("Total Ampere");
            nametextbox.Items.Add("Power");
            nametextbox.Items.Add("Voltage");
            nametextbox.Items.Add("Mode Changed");
            nametextbox.Items.Add("Status Changed");
            nametextbox.Items.Add("Daily Alarm");
            dataGridView2.Visible = false;
            emptygrid.Visible = false;
            progresspercen.Visible = false;
            progressBar1.Visible = false;
            dataGridView3.Visible = true;
        }

        private void GroupBox1_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            //mainform.Showlabel.Interval = 60010; // 3 seconds.
            //mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            //mainform.Showlabel.Start();
            //mousePosition = e.Location;
            //Showlabel.Interval = 60010; // 3 seconds.
            //Showlabel.Tick += Showlabel_Ticks;
            Showlabel.Start();
        }

        System.Windows.Forms.Timer Showlabel = new System.Windows.Forms.Timer();

        private void TabControl1_MouseMove(object sender, MouseEventArgs e, Mainform mainform)
        {
            mainform.Showlabel.Stop();
            Showlabel.Stop();
            //mainform.Showlabel.Interval = 60010; // 3 seconds.
            //mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            //mainform.Showlabel.Start();
            //mousePosition = e.Location;
            //Showlabel.Interval = 60010; // 3 seconds.
            //Showlabel.Tick += Showlabel_Ticks;/
            Showlabel.Start();
        }
        private void Showlabel_Ticks(object sender, EventArgs e)
        {
            cleanscreenLabel.Visible = true;
            Showlabel.Stop();

        }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e, Mainform mainform)
        {
            if (clicked == true)
            {
                for (int i = 1; i <= 100; i++)
                {
                    Thread.Sleep(100);
                    backgroundWorker1.ReportProgress(i);
                    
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
            progressBar1.Value = e.ProgressPercentage;
            progresspercen.Text = e.ProgressPercentage.ToString() + "%";
            if (progressBar1.Value == 100)
            {
                clicked = false;
                timerHideLabel.Stop();
                emptygrid.Visible = false;
                this.Cursor = Cursors.Default;
                if (this.dataGridView2.Rows.Count == 0)
                {
                    emptygrid.Text = "Nothing was Found";
                    //this.Cursor = Cursors.Default;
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
                mainform.stopspecificBackgroundworker_Timer = false;
                mainform.stopspecificBackgroundworker_Timer = false;
                mainform.stopspecificBackgroundworker_DailyAlarm = false;
                object[] parametersDailyalarm = new object[] { mainform.devices, mainform.isClosing };
                mainform.backgroundWorkerDailyalarm.RunWorkerAsync(parametersDailyalarm);
                object[] parameters = new object[] { mainform.devices, mainform.isClosing };
                mainform.backgroundWorker.RunWorkerAsync(parameters);
                object[] alarmparameters = new object[] { mainform.devices, mainform.isClosing };
                mainform.backgroundWorkers.RunWorkerAsync(alarmparameters);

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
                        {
                            cell.Style.ForeColor = Color.Green;

                            cell.Style.SelectionBackColor = Color.White;
                            cell.Style.SelectionForeColor = Color.Green;
                        }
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
            this.Cursor = Cursors.Default;
            this.Close();
        }


        private void clickbtn1(List<deviceamper> deviceampers, List<Device> devices, List<HourlyGraph> hourlyGraphs, Mainform mainform)
        {
            button1.Click += new EventHandler((sender, e) => Button1_Click(sender, e, deviceampers, devices, hourlyGraphs, mainform));
        }
        private void Button1_Click(object sender, EventArgs e, List<deviceamper> deviceampers, List<Device> devices, List<HourlyGraph> hourlyGraphs, Mainform mainform)
        {
            Graph form = new Graph(deviceampers, devices, hourlyGraphs, mainform);
            form.ShowDialog();
        }
        private void applyclicked(List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {

            button2.Click += new EventHandler((sender, e) => Button2_Click(sender, e, devices, rows, mainform));

        }
        private void Button2_Click(object sender, EventArgs e, List<Device> devices, List<Logsrow> rows, Mainform mainform)
        {
            if (clicked == false)
            {
                var combotwo = comboBox1.FindStringExact(comboBox1.Text);
                var combothree = actionCombobox.FindStringExact(actionCombobox.Text);
                if (combotwo > -1)
                {
                    label9.Hide();
                    if (combothree > -1)
                    {
                        clicked = true;
                        this.Cursor = Cursors.AppStarting;
                        emptygrid.Text = "Searching for the logs...";
                        emptygrid.Visible = true;
                        this.dataGridView3.Visible = true;
                        this.dataGridView2.Visible = false;
                        //mainform.StopBackgroundworker = true;
                        mainform.stopspecificBackgroundworker_Timer = true;
                        mainform.stopspecificBackgroundworker_Alarm = true;
                        mainform.stopspecificBackgroundworker_DailyAlarm = true;
                        backgroundWorker1.WorkerReportsProgress = true;
                        backgroundWorker1.RunWorkerAsync();
                        tabcontrol1.SelectedTab = logspage;
                        dataGridView2.Rows.Clear();
                        dataGridView2.Refresh();
                        Device dev = devices.Find(device => device.deviceid == combotwo);
                        rows.ForEach(row =>
                        {
                            if (comboBox1.Text == "All")
                            {
                                if (actionCombobox.Text == "All")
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
                                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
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
                                else if (actionCombobox.Text == row.action)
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
                                        DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                                        DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                                        DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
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
                            }

                            else if (comboBox1.Text == row.name)
                            {
                                if (timebox.Checked == true)
                                {
                                    DateTime startdatetime = Convert.ToDateTime(startime.Text);
                                    DateTime enddatetime = Convert.ToDateTime(endtime.Text);
                                    if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                    {
                                        if (actionCombobox.Text == row.action)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                        else if (actionCombobox.Text == "All")
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                    }

                                }
                                else if (todaylogs.Checked == true)
                                {
                                    DateTime startdate = Convert.ToDateTime(DateTime.Now.ToString("s")).AddHours(-24);
                                    DateTime enddatetime = Convert.ToDateTime(DateTime.Now.ToString("s"));
                                    DateTime rowstart = Convert.ToDateTime(row.datetime.ToString("s"));
                                    if (rowstart >= startdate && rowstart <= enddatetime)
                                    {
                                        if (actionCombobox.Text == row.action)
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                        else if (actionCombobox.Text == "All")
                                        {
                                            this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                        }
                                    }
                                }
                                else
                                {
                                    if (actionCombobox.Text == row.action)
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }
                                    else if (actionCombobox.Text == "All")
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }
                                }
                            }
                            
                            //bool ElecstateLogs = false;
                            //comboboxstring = "";
                            //getRowValue = "";
                            //test();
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
        private string comboboxstring;
        private string getRowValue;
        private void test()
        {

            for (int i = 0; i <= comboBox1.Items.Count - 1; i++)
            {
                comboboxstring += comboBox1.GetItemText(comboBox1.Items[i]);
            }
            for (int x = 0; x <= actionCombobox.Items.Count - 1; x++)
            {
                comboboxstring += actionCombobox.GetItemText(actionCombobox.Items[x]);
            }
            foreach (DataGridViewRow rowdata in dataGridView2.Rows)
            {
                foreach (DataGridViewCell cell in rowdata.Cells)
                {
                    /*if (cell.Value.ToString().Contains("Dawle")|| cell.Value.ToString().Contains("Motor") || cell.Value.ToString().Contains("Solar"))
                    {
                        if (ElecstateLogs == false)
                        {
                            ElecstateLogs = true;
                            nametextbox.Items.Add("Dawle");
                            nametextbox.Items.Add("Motor");
                            nametextbox.Items.Add("Solar");
                        }
                    }*/
                    if (cell.Value != null)
                        if (comboboxstring.Contains(cell.Value.ToString()))
                            if (!getRowValue.Contains(cell.Value.ToString()))
                            {
                                getRowValue += cell.Value.ToString() + " ";
                                Debug.WriteLine(getRowValue);
                                nametextbox.Items.Add(cell.Value.ToString());
                            }
                }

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
            tabcontrol1.SelectedTab = keyboard;
            groupBox3.Visible = true;
            startime.Select();
        }

        private void stopbox(object sender, MouseEventArgs e)
        {
            tabcontrol1.SelectedTab = keyboard;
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
            tabcontrol1.SelectedTab = logspage;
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
        }

        private void Button2_Click(object sender, EventArgs e)
        {

        }

        private void Button3_Click(object sender, EventArgs e)
        {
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
                                cell.Style.BackColor = color;
                            }
                    }
                }
            }
        }
        private void Colorcombobox_Click(object sender, EventArgs e)
        {
            Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void CleanscreenLabel_Click(object sender, EventArgs e, Mainform mainform)
        {
            cleanscreenLabel.Visible = false;
            //mainform.cleanscreenLabel.Visible = false;
        }

        private void Energybtn_Click(object sender, EventArgs e)
        {
            if (motorbox.Checked)
            {
                if (monthtextbox.Text != "")
                {
                    saveEnergies.ForEach(energylogs =>
                    {
                        if (energylogs.monthdate.ToString("yyyy/MM") == monthtextbox.Text)
                        {
                            if (energylogs.Elec_Mode == ElecStates.Motor)
                                this.dataGridView4.Rows.Add(energylogs.monthdate.ToString("yyyy/MM"), energylogs.EnergyCount,"Motor");
                        }
                    });
                }
                else if (daytextbox.Text != "")
                {
                    saveDailyEnergies.ForEach(energylogs =>
                    {
                        if (energylogs.dayDate.ToString("yyyy/MM/dd") == daytextbox.Text)

                        {
                            if (energylogs.Elec_Mode == ElecStates.Motor)
                                this.dataGridView4.Rows.Add(energylogs.dayDate.ToString("yyyy/MM/dd"), energylogs.DailyEnergy,"Motor");
                        }
                    });
                }
            }
            else if (dawlebox.Checked)
            {
                if (monthtextbox.Text != "")
                {
                    saveEnergies.ForEach(energylogs =>
                    {
                        if (energylogs.monthdate.ToString("yyyy/MM") == monthtextbox.Text)
                        {
                            if (energylogs.Elec_Mode == ElecStates.Dawle)
                                this.dataGridView4.Rows.Add(energylogs.monthdate.ToString("yyyy/MM"), energylogs.EnergyCount,"Dawle");
                        }
                    });
                }
                else if (daytextbox.Text != "")
                {
                    saveDailyEnergies.ForEach(energylogs =>
                    {
                        if (energylogs.dayDate.ToString("yyyy/MM/dd") == daytextbox.Text)

                        {
                            if (energylogs.Elec_Mode == ElecStates.Dawle)
                                this.dataGridView4.Rows.Add(energylogs.dayDate.ToString("yyyy/MM/dd"), energylogs.DailyEnergy, "Dawle");
                        }
                    });
                }
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (monthtextbox.Text != "")
            {
                DateTime datetime = Convert.ToDateTime(monthtextbox.Text);
                datetime = datetime.AddMonths(1);
                monthtextbox.Text = datetime.ToString("yyyy/MM");
            }
            if (daytextbox.Text != "")
            {
                DateTime datetime = Convert.ToDateTime(daytextbox.Text);
                datetime = datetime.AddDays(1);
                daytextbox.Text = datetime.ToString("yyyy/MM/dd");
            }
        }

        private void Remove_Click(object sender, EventArgs e)
        {
            if (monthtextbox.Text != "")
            {
                DateTime datetime = Convert.ToDateTime(monthtextbox.Text);
                datetime = datetime.AddMonths(-1);
                monthtextbox.Text = datetime.ToString("yyyy/MM");
            }
            if (daytextbox.Text != "")
            {
                DateTime datetime = Convert.ToDateTime(daytextbox.Text);
                datetime = datetime.AddDays(-1);
                daytextbox.Text = datetime.ToString("yyyy/MM/dd");
            }
        }

        private void Monthtextbox_Click(object sender, EventArgs e)
        {
            monthtextbox.Text = DateTime.Now.ToString("yyyy/MM");
            daytextbox.Text = "";
        }

        private void Daytextbox_Click(object sender, EventArgs e)
        {
            daytextbox.Text = DateTime.Now.ToString("yyyy/MM/dd");
            monthtextbox.Text = "";
        }

        private void Labe8_Click(object sender, EventArgs e)
        {
            monthtextbox.Text = DateTime.Now.ToString("yyyy/MM");
            daytextbox.Text = "";
        }

        private void Label8_Click(object sender, EventArgs e)
        {
            daytextbox.Text = DateTime.Now.ToString("yyyy/MM/dd");
            monthtextbox.Text = "";
        }

        private void Cleargrid4_Click(object sender, EventArgs e)
        {
            dataGridView4.Rows.Clear();
        }

        private void Dawlebox_Click(object sender, EventArgs e)
        {
            motorbox.Checked = false;
        }

        private void Motorbox_Click(object sender, EventArgs e)
        {
            dawlebox.Checked = false;
        }

        private void AddPeakdate_Click(object sender, EventArgs e)
        {
            if (powerpeakDate.Text != "")
            {
                DateTime datetime = Convert.ToDateTime(powerpeakDate.Text);
                datetime = datetime.AddDays(1);
                powerpeakDate.Text = datetime.ToString("yyyy/MM/dd");
            }
            else
            {
                powerpeakDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            }
        }

        private void PowerpeakDate_Click(object sender, EventArgs e)
        {
            powerpeakDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
        }

        private void RemovePeakDate_Click(object sender, EventArgs e)
        {
            if (powerpeakDate.Text != "")
            {
                DateTime datetime = Convert.ToDateTime(powerpeakDate.Text);
                datetime = datetime.AddDays(-1);
                powerpeakDate.Text = datetime.ToString("yyyy/MM/dd");
            }
            else
            {
                powerpeakDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            }

        }

        private void SearchPowerPeak_Click(object sender, EventArgs e)
        {
            if(powerpeakDate.Text != "" && !displayallcheckbox.Checked)
            {
                var peaklogs = saveInvInfo.PowerPeakLogs.Find(logs => logs.power_DateTime.ToString("dd") == Convert.ToDateTime( powerpeakDate.Text).ToString("dd"));
                this.dataGridView5.Rows.Add(peaklogs.power_DateTime, peaklogs.max_power + " W");
            }
            else if(displayallcheckbox.Checked)
            {
                saveInvInfo.PowerPeakLogs.ForEach(peaklogs => {
                    this.dataGridView5.Rows.Add(peaklogs.power_DateTime, peaklogs.max_power + " W");
                });
            }
        }

        private void ClearPowerPeaktable_Click(object sender, EventArgs e)
        {
            this.dataGridView5.Rows.Clear();
        }
    }
}
