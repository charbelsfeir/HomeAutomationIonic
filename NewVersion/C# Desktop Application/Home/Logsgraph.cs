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

namespace Home
{

    public partial class logsform : Form
    {
        //private Device device;
        // private Logsrow logsrow;
        // private Logsrow row = new Logsrow();
        //private List<Logsrow> rows;
        //public DataTable table{get;set; }

        public logsform(List<Device> devices, List<Logsrow> rows)
        {
            InitializeComponent();
            startime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            endtime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            label3.Text = DateTime.Now.ToString();
            groupBox3.Visible = false;
            applyclicked(devices, rows);
            dataGridView2.Visible = true;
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
            //this.dataGridView1.Rows.Add();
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
            this.Close();
        }

        private void Button1_Click(object sender, EventArgs e)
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
        }
        private void applyclicked(List<Device> devices, List<Logsrow> rows)
        {

            button2.Click += new EventHandler((sender, e) => Button2_Click(sender, e, devices, rows));

        }
        private void Button2_Click(object sender, EventArgs e, List<Device> devices, List<Logsrow> rows)
        {
            var combotwo = comboBox1.FindStringExact(comboBox1.Text);
            var combothree = comboBox2.FindStringExact(comboBox2.Text);
            if (combotwo > -1)
            {
                label9.Hide();
                if (combothree > -1)
                {

                    DateTime startdatetime = Convert.ToDateTime(startime.Text);
                    DateTime enddatetime = Convert.ToDateTime(endtime.Text);
                    tabControl1.SelectedTab = logspage;
                    dataGridView2.Visible = true;
                    dataGridView2.Rows.Clear();
                    dataGridView2.Refresh();
                    this.dataGridView2.Rows.Clear();
                    Device dev = devices.Find(device => device.deviceid == combotwo);
                    rows.ForEach(row =>
                    {
                        if (comboBox1.Text == "All")
                        {
                            if (comboBox2.Text == "All")
                            {
                                if (timebox.Checked == true)
                                {

                                    if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                    {
                                        this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    }
                                }
                                else
                                {
                                    // rows.ForEach(row =>
                                    //{
                                    this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                    //});
                                }
                            }
                            else if (comboBox2.Text == row.action)
                            {
                                this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                            }
                        }
                        /*else if(dev == null && comboBox1.Text != "All")
                        {
                            if (timebox.Checked == true)
                            {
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
                        }*/
                        else if(comboBox1.Text == row.name)
                        {
                            if (timebox.Checked == true)
                            {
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
                        }
                    });

                    /* if (comboBox1.Text == "All")
                     {
                         if (comboBox2.Text == "All")
                         {
                             if (timebox.Checked == true)
                             {
                                 devices.ForEach(device =>
                                 {

                                     foreach (Logsrow row in device.rows)
                                     {

                                         if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                         {
                                             this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                         }
                                     }

                                 });
                                 rowalls.ForEach(row =>
                                 {
                                     if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                     {
                                         this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                     }
                                 });
                             }
                             else
                             {
                                 devices.ForEach(device =>
                                 {

                                     foreach (Logsrow row in device.rows)
                                     {
                                         this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                     }

                                 });
                                 rowalls.ForEach(row =>
                                 {
                                     this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                 });
                             }


                         }
                         else
                         {
                             if (timebox.Checked == true)
                             {
                                 devices.ForEach(device =>
                                 {
                                     device.rows.Where(row => row.action == comboBox2.Text).ToList().ForEach(row =>
                                     {
                                         if (row.datetime >= startdatetime && row.datetime <= enddatetime)

                                             this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                         // }
                                     });
                                 });
                                 rowalls.Where(row => row.action == comboBox2.Text).ToList().ForEach(row =>
                                 {
                                     if (row.datetime >= startdatetime && row.datetime <= enddatetime)
                                         this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                 });
                             }
                             else
                             {
                                 devices.ForEach(device =>
                                 {
                                     device.rows.Where(row => row.action == comboBox2.Text).ToList().ForEach(row =>
                                     {
                                         this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                     });
                                 });
                                 rowalls.Where(row => row.action == comboBox2.Text).ToList().ForEach(row =>
                                 {
                                     this.dataGridView2.Rows.Add(row.datetime, row.name, row.action, row.value, row.status);
                                 });
                             }


                         }
                         if (nametextbox.Text != "")
                         {
                             foreach (DataGridViewRow row in dataGridView2.Rows)
                             {
                                 foreach (DataGridViewCell cell in row.Cells)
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


                     else if (dev == null)
                     {
                         foreach (Logsrow rowall in row)
                         {
                             if (timebox.Checked == true)
                             {
                                 if (rowall.datetime >= startdatetime && rowall.datetime <= enddatetime)
                                 {
                                     if (comboBox1.Text == rowall.name)
                                     {
                                         if (comboBox2.Text == rowall.action)
                                         {
                                             this.dataGridView2.Rows.Add(rowall.datetime, rowall.name, rowall.action, rowall.value, rowall.status);
                                         }
                                         else if (comboBox2.Text == "All")
                                         {
                                             this.dataGridView2.Rows.Add(rowall.datetime, rowall.name, rowall.action, rowall.value, rowall.status);
                                         }
                                     }
                                 }
                             }
                             if (comboBox1.Text == rowall.name)
                             {
                                 if (comboBox2.Text == rowall.action)
                                 {
                                     this.dataGridView2.Rows.Add(rowall.datetime, rowall.name, rowall.action, rowall.value, rowall.status);
                                 }
                                 else if (comboBox2.Text == "All")
                                 {
                                     this.dataGridView2.Rows.Add(rowall.datetime, rowall.name, rowall.action, rowall.value, rowall.status);
                                 }
                             }
                             if (nametextbox.Text != "")
                             {
                                 foreach (DataGridViewRow row in dataGridView2.Rows)
                                 {
                                     foreach (DataGridViewCell cell in row.Cells)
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
                     }
                     else if (combotwo == dev.deviceid)
                     {
                         if (rows == null)
                         {
                             MessageBox.Show("No logs were found for " + dev.name);
                         }
                         else
                         {
                             foreach (Logsrow row in dev.rows)
                             {
                                 if (timebox.Checked == true)
                                 {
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
                             }
                             if (nametextbox.Text != "")
                             {
                                 foreach (DataGridViewRow row in dataGridView2.Rows)
                                 {
                                     foreach (DataGridViewCell cell in row.Cells)
                                     {
                                         cell.Style.ForeColor = Color.Black;
                                         if (cell.Value.ToString().Contains(nametextbox.Text))
                                             if (colorcombobox.Text != "")
                                             {
                                                 Color color = Color.FromName(colorcombobox.Text);
                                                 cell.Style.ForeColor = color;
                                             }
                                         //cell.Style.SelectionBackColor = Color.White;
                                         //cell.Style.SelectionForeColor = Color.Green;

                                     }
                                 }
                             }
                         }
                     }*/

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
