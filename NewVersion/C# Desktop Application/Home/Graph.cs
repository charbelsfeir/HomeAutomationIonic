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

namespace Home
{
    public partial class Graph : Form
    {
        public Graph(List<DailyCheckups> checkups)
        {
            InitializeComponent();

            //cartesianChart1.AxisX.Add(new LiveCharts.Wpf.Axis {
            //     Title = "Hours",
            //     Labels = new[] { "01","02","03","04","05","06","07","08","09","10","11","12","13","14","15","16","17","18","19","20","21","22","23","24" },
            // });
            // cartesianChart1.AxisY.Add(new LiveCharts.Wpf.Axis {
            //     Title = "amper",
            //     LabelFormatter = value => value.ToString("C"),
            // });
            // cartesianChart1.LegendLocation = LiveCharts.LegendLocation.Right;
            clickbtn(checkups);


        }
        private void clickbtn(List<DailyCheckups> checkups)
        {
            button1.Click += new EventHandler((sender, e) => button1_Click(sender, e, checkups));
        }

        private void button1_Click(object sender, EventArgs e, List<DailyCheckups> checkups)
        {
            if (checkBox1.Checked)
            {
                var objChart = chart1.ChartAreas[0];
                objChart.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
                objChart.AxisX.Minimum = 0;
                objChart.AxisX.Maximum = 24;

                objChart.AxisX.LabelStyle.Interval = 1;

                //ChartID.Areas("myChartAreaName").AxisX.LabelStyle.Interval = 1
                objChart.AxisY.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
                objChart.AxisY.Minimum = 0;
                objChart.AxisY.Maximum = 30;
                chart1.Series.Clear();

                objChart.AxisX.MajorGrid.Enabled = false;
                objChart.AxisX.MinorGrid.Enabled = false;
                //objChart.AxisY.MajorGrid.Enabled = false;
                //objChart.AxisY.MinorGrid.Enabled = false;
                //objChart.AxisX.ScaleView.Zoomable = true;
                chart1.Legends[0].Enabled = false;
                objChart.AxisX.ScrollBar.Enabled = true;
                objChart.CursorX.IsUserSelectionEnabled = true;
                string x = "01";
                int test = 0;
                DateTime newdatetime = new DateTime();
                checkups.ForEach(checks =>
                {
                    //if(checks.dateTime == date_time)
                    //{
                    //datetime += Convert.ToString(checks.dateTime) + " , ";
                    //deviceamper += checks.deviceAmper;
                    //}
                    int calculatehourly = 0;
                    chart1.Series.Add(Convert.ToString(checks.dateTime));
                    chart1.Series[Convert.ToString(checks.dateTime)].Color = Color.Green;
                    chart1.Series[Convert.ToString(checks.dateTime)].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                    for (int i = 1; i <= 1; i++)
                    {
                        checks.deviceampers.ForEach(deviceamper =>
                        {
                            if (checks.dateTime.ToString("yyyy/MM/dd") == DateTime.Now.ToString("yyyy/MM/dd"))
                            {
                                if (deviceamper.deviceDateTime.ToString("HH") == x)
                                {
                                    test++;
                                    Debug.WriteLine("numbers :  " + test);
                                    for (int z = 1; z <= test; z++)
                                    {
                                        calculatehourly += deviceamper.deviceAmper;
                                        //Debug.WriteLine("Time : "+ deviceamper.deviceDateTime + "each device : "+deviceamper.deviceAmper +"\nAll "+calculatehourly);
                                        if (z == test)
                                        {
                                            newdatetime = deviceamper.deviceDateTime;
                                            if (checks.hourlyGraphs == null)
                                            {
                                                checks.hourlyGraphs = new List<HourlyGraph>();
                                            }
                                            checks.hourlyGraphs.Add(new HourlyGraph()
                                            {
                                                HdeviceDateTime = newdatetime,
                                                HdeviceAmper = calculatehourly,
                                            });
                                            Debug.WriteLine("counts : " + checks.hourlyGraphs.Count());
                                        }
                                    }
                                }

                                //chart1.Series[Convert.ToString(checks.dateTime)].Points.AddY(deviceamper.deviceAmper);

                            }


                        });

                        if (checks.hourlyGraphs != null)
                        {
                            checks.hourlyGraphs.ForEach(hourlogs =>
                            {
                                chart1.Series[Convert.ToString(checks.dateTime)].Points.AddXY(hourlogs.HdeviceDateTime.ToString("HH"), hourlogs.HdeviceAmper);
                            });
                        }
                    }
                });
            }
        }

        private void Graph_Load(object sender, EventArgs e)
        {

        }
    }
}
