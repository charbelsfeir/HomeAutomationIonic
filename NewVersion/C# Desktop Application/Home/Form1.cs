using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class Form1 : Form
    {
        private List<Device> devices;
        public Form1(List<Device> devices)
        {
            InitializeComponent();
            this.devices = devices;
            System.Object[] ItemObject = new System.Object[devices.Count];
            for (int i = 0; i <= devices.Count - 1; i++)
            {
                Device dev = devices.Find(deviceSearch => deviceSearch.deviceid == i);
                ItemObject[i] = dev.name;
            }
            deviceNameCombo.Items.AddRange(ItemObject);
            TimerTypeCombo.Items.Add("Timer");
            TimerTypeCombo.Items.Add("Alarm");
            TimerTypeCombo.Items.Add("Daily-Alarm");
            TimerTypeCombo.Items.Add("24h-Alarm");
            //dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            //dateTimePicker1.Format = DateTimePickerFormat.Custom;
            //DateTime dt = dateTimePicker1.Value;
            //textBox1.Text = dt.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void TimerTypeCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TimerTypeCombo.Text == "Timer")
            {
                //StartTimeLabel.Text = "Time : ";
                //EndTimeLabel.Visible = false;
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Hour");
                comboBox1.Items.Add("Minute");
                EndDateBox.Visible = false;
                EndDateLabel.Visible = false;
                StartDateBox.Text = "0";
                dailyOptiongroupbox.Visible = false;
            }
            else
            {
                //StartTimeLabel.Text = "Start Time : ";
                EndDateBox.Visible = true;
                EndDateLabel.Visible = true;
                if (TimerTypeCombo.Text == "Alarm")
                {
                    //EndTimeLabel.Visible = true;
                    //EndHourBox.Visible = true;
                    comboBox1.Items.Clear();
                    comboBox1.Items.Add("Minute");
                    comboBox1.Items.Add("Hour");
                    comboBox1.Items.Add("Day");
                    comboBox1.Items.Add("Month");
                    comboBox1.Items.Add("Year");
                    
                    StartDateBox.Text = DateTime.Now.ToString();
                    EndDateBox.Text = DateTime.Now.ToString();
                    dailyOptiongroupbox.Visible = false;
                }
                else if(TimerTypeCombo.Text == "Daily-Alarm")
                {
                    comboBox1.Items.Clear();
                    comboBox1.Items.Add("Minute");

                    comboBox1.Items.Add("Hour");
                    dailyOptiongroupbox.Visible = true;
                    StartDateBox.Text = DateTime.Now.ToString("HH:mm");
                    EndDateBox.Text = DateTime.Now.ToString("HH:mm");
                }

            }
        }
    }
}
