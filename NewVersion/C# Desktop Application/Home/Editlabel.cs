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

        public Editlabel(Area area)
        {
            InitializeComponent();
            this.area = area;
            label3.Text = "Label ID: " + Convert.ToString(area.areaCount);
            // var labels = tempArea.label;
            //label3.Text = "";
            
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.TextLength > 0)
            {
                richTextBox1.SelectAll();
                // Debug.WriteLine(richTextBox1.Text);
                //Debug.WriteLine(Convert.ToString(areas.Count));
                //tempArea.label.Name = richTextBox1.Text;
                Device device = new Device()
                {
                    deviceid = area.areaCount,
                    name = richTextBox1.Text,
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
                        starttime = new DateTime()
                    },
                   
                };
                deviceToSave(device);
                this.Close();
            }
            else
            {
                MessageBox.Show("ok");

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
