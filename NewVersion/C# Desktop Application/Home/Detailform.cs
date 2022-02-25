using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class detailform : Form
    {
        public Action<Device> deviceToSave;
        public List<Point> points;
        private Device device;
        //private Displayform Frm2 = new Displayform();
        public detailform(Device device)
        {
            InitializeComponent();
            this.device = device;
            label1.Text = this.device.name;
            label2.Text = this.device.status?"On":"Off";
            label4.Text = this.device.alarm.status?"On":"Off";
            label3.Text = this.device.timer.status ? "On" : "Off";
            label5.Text = this.device.alarm.starttime.ToString("MM/dd || hh:mm");
            label6.Text = this.device.alarm.endtime.ToString("MM/dd || hh:mm");
            label7.Text = this.device.alarm.startstatus?"On":"Off";
            label8.Text = this.device.alarm.endstatus?"On":"Off";
            label9.Text = this.device.timer.time.ToString() +" "+ this.device.timer.timeMode.ToString();
            label10.Text = this.device.timer.onoff?"On":"Off";
            label22.Text = DateTime.Now.ToString();
            label14.Text = this.device.timer.starttime.ToString("( hh:mm )");
        }
        public void SetFromDisplayform(string text)
        {
            label1.Text = text;
        }
        private void Label1_Click(object sender, EventArgs e)
        {
            
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            //Displayform showdisplay = new Displayform();
            //showdisplay.ShowDialog();
            Form form = Application.OpenForms.Cast<Form>().Where(x => x.Name == "Displayform").FirstOrDefault();
            form.Activate();
            form.Visible = true;
            this.Close();
        }

        private void Label22_Click(object sender, EventArgs e)
        {

        }

        private void Label25_Click(object sender, EventArgs e)
        {

        }

        private void Detailform_Load(object sender, EventArgs e)
        {
                
        }
        
        
        
    }
}
