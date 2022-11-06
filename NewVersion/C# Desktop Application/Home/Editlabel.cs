using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace Home
{
    public partial class Editlabel : Form
    {
        private Area area;
        public Action<Device> deviceToSave;
        public List<Point> points;
        private int numDevices;

        public Editlabel(Area area, int numDevices)
        {
            InitializeComponent();
            this.area = area;
            this.numDevices = numDevices;
            label3.Text = "Label ID: " + Convert.ToString(numDevices);
            // var labels = tempArea.label;
            //label3.Text = "";

        }

        public void setTopic(string topic)
        {
            textboxTopic.Text = topic;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (textboxDevName.Text.Length > 0)
            {
                //richTextBox1.SelectAll();
                // Debug.WriteLine(richTextBox1.Text);
                //Debug.WriteLine(Convert.ToString(areas.Count));
                //tempArea.label.Name = richTextBox1.Text;
                Device device = new Device()
                {
                    deviceid = numDevices,
                    name = textboxDevName.Text,
                    topic = textboxTopic.Text.Length > 0 ? textboxTopic.Text : null,
                    status = false,
                    timer = new Timer()
                    {
                        status = false,
                        onoff = false,
                        time = 0,
                        timeMode = "None",
                        starttime = new DateTime(),
                        endtime = new DateTime()
                    },
                    alarm = new Alarm()
                    {
                        status = false,
                        endstatus = false,
                        endtime = new DateTime(),
                        startstatus = false,
                        starttime = new DateTime(),
                        elecstate_first = -1,
                        elecstate_second = -1,
                        elecstate_third = -1
                    },
                    dailyalarm = new DailyAlarm()
                    {
                        status = false,
                        starttime = new DateTime(),
                        startstatus = false,
                        endtime = new DateTime(),
                        endstatus = false,
                        DayName = "",
                        elecstate = -1
                    },
                    alarms = new List<Alarm>()
                    {
                       
                    },
                    

                };
                deviceToSave(device);
                this.Close();
            }
            
        }

        private void Editlabel_Load(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }
    }
}
