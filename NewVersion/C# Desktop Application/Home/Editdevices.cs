using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class Editdevices : Form
    {
        public Editdevices(List<Device> devices)
        {
            InitializeComponent();
            comboBox(devices);
            label7.Text = DateTime.Now.ToString();
            System.Object[] ItemObject = new System.Object[devices.Count];
            for (int i = 0; i <= devices.Count - 1; i++)
            {
                Device dev = devices.Find(device => device.deviceid == i);
                ItemObject[i] = dev.name;
            }
            comboBox1.Items.AddRange(ItemObject);
            saveBox(devices);
        }
        private void comboBox(List<Device> devices)
        {
            comboBox1.SelectedIndexChanged += new EventHandler((sender, e) => ComboBox1_SelectedIndexChanged(sender, e, devices));
        }
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e, List<Device> devices)
        {
            if (comboBox1.SelectedIndex > -1)
            {
                this.Height = 327;
                button2.Location = new System.Drawing.Point(157, 297);
                Device dev = devices.Find(device => device.deviceid == comboBox1.SelectedIndex);
                devname.Text = dev.name;
                devxMax.Text = Convert.ToString(dev.area.xMax);
                devxMin.Text = Convert.ToString(dev.area.xMin);
                devyMax.Text = Convert.ToString(dev.area.yMax);
                devyMin.Text = Convert.ToString(dev.area.yMin);
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void saveBox(List<Device> devices)
        {
            savedevice.Click += new EventHandler((sender, e) => Savedevice_Click(sender, e, devices));
        }
        private void Savedevice_Click(object sender, EventArgs e, List<Device> devices)
        {
            if (comboBox1.SelectedIndex > -1)
            {
                Device dev = devices.Find(device => device.deviceid == comboBox1.SelectedIndex);
                dev.name = devname.Text;
                dev.area.xMax = Convert.ToInt32(devxMax.Text);
                dev.area.xMin = Convert.ToInt32(devxMin.Text);
                dev.area.yMax = Convert.ToInt32(devyMax.Text);
                dev.area.yMin = Convert.ToInt32(devyMin.Text);
                //var weatherpath = new FileInfo(@"Weather.json").Directory.FullName;
                string strResulatJson = JsonConvert.SerializeObject(devices);
                File.WriteAllText(@"AreaInfo.json", strResulatJson);
                updateAreas(devices);
            }
        }
        private void updateAreas(List<Device> devices)
        {
            //  devices.ForEach(device =>
            //{
            Device device = devices.Find(dev => dev.deviceid == comboBox1.SelectedIndex);
            if (device.area == null)
                    device.area = new Area();
                device.area.areaLabel.Location = new System.Drawing.Point(device.area.xMin, device.area.yMin);
                device.area.areaLabel.Size = new System.Drawing.Size(device.area.xMax - device.area.xMin, device.area.yMax - device.area.yMin);
                device.area.labelCurrentValue.Location = new System.Drawing.Point((device.area.xMax + device.area.xMin) / 2 - 35, (device.area.yMax + device.area.yMin) / 2 + 25);
                device.deviceScheckbox.Text = device.name;
                device.deviceMcheckbox.Text = device.name;
                device.deviceSstartup.Text = device.name;
                device.deviceMstartup.Text = device.name;
                device.devicecheckbox.Text = device.name;
                device.devicestartup.Text = device.name;
                /*if (device.timer.status == true || device.alarm.status == true)
                {
                    if (device.timer.status == true)
                    {
                        device.area.areaLabel.Text = device.name + "\nTimer : " + device.timer.status;
                    }
                    else if (device.alarm.status == true)
                    {
                        device.area.areaLabel.Text = device.name + "\nAlarm : " + device.alarm.status;
                    }
                }
                else
                {
                    device.area.areaLabel.Text = device.name;
                }*/
          //  });
        }

        private void Editdevices_Load(object sender, EventArgs e)
        {

        }
    }
}
