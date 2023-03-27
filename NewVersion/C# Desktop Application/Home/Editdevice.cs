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
    public partial class Editdevice : Form
    {
        private Device device;
        private bool SaveDawleEnable = false;
        private bool SaveDawleStartup = false;
        private bool SaveMotorEnable = false;
        private bool SaveMotorStartup = false;
        private bool SaveSolarEnable = false;
        private bool SaveSolarStartup = false;
        private bool enableExitLabel = true;


        private bool current_Dawle_Enable;
        private bool current_Dawle_Startup;
        private bool current_Motor_Enable;
        private bool current_Motor_Startup;
        private bool current_Solar_Enable;
        private bool current_Solar_Startup;

        public int ConfirmChanges = -1;

        private Mainform mainform;
        public Editdevice(Device device, List<Device> devices, Mainform mainform)
        {
            InitializeComponent();
            this.device = device;
            this.mainform = mainform;
            mainform.editdeviceID = device.deviceid;
            saveall.Enabled = false;
            //exitLabel.Enabled = true;
            //label1.Text = this.device.name + " " + DateTime.Now.ToString();
            Denablelabel.Image = this.device.dawleEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            DstartupLabel.Image = this.device.dawleStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Menablelabel.Image = this.device.moteurEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            MstartupLabel.Image = this.device.moteurStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Senablelabel.Image = this.device.solarEnable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            SstartupLabel.Image = this.device.solarStartup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Menablelabel.Text = this.device.moteurEnable ? "Enabled" : "Disabled";
            Denablelabel.Text = this.device.dawleEnable ? "Enabled" : "Disabled";
            DstartupLabel.Text = this.device.dawleStartup ? "ON" : "OFF";
            MstartupLabel.Text = this.device.moteurStartup ? "ON" : "OFF";
            Senablelabel.Text = this.device.solarEnable ? "Enabled" : "Disabled";
            SstartupLabel.Text = this.device.solarStartup ? "ON" : "OFF";
            ///
            current_Dawle_Enable = this.device.dawleEnable;
            current_Dawle_Startup = this.device.dawleStartup;
            current_Motor_Enable = this.device.moteurEnable;
            current_Motor_Startup = this.device.moteurStartup;
            current_Solar_Enable = this.device.solarEnable;
            current_Solar_Startup = this.device.solarStartup;
            ///
            if (device.bitmap_image != null)
            {
                showpictureBox.Checked = true;
                imagebtn.BackColor = Color.Lime;
            }
            ///
            if (this.device.alarm.status == true)
            {
                label53.Text = this.device.alarm.status ? "On" : "Off";
                label55.Text = this.device.alarm.starttime.ToString("MM/dd || hh:mm");
                label56.Text = this.device.alarm.endtime.ToString("MM/dd || hh:mm");
                label54.Text = this.device.alarm.startstatus ? "On" : "Off";
                label51.Text = this.device.alarm.endstatus ? "On" : "Off";
            }
            if (this.device.timer.status == true)
            {
                label62.Text = this.device.timer.status ? "On" : "Off";
                label63.Text = this.device.timer.time.ToString() + " " + this.device.timer.timeMode.ToString();
                label60.Text = this.device.timer.onoff ? "On" : "Off";
                label59.Text = this.device.timer.starttime.ToString("( hh:mm )");
            }
            if (this.device.dailyalarm.status == true)
            {
                label35.Text = this.device.dailyalarm.status ? "On" : "Off";
                label36.Text = this.device.dailyalarm.startstatus ? "On" : "Off";
                label37.Text = this.device.dailyalarm.starttime.ToString("hh:mm:ss");
                label33.Text = this.device.dailyalarm.endstatus ? "On" : "Off";
                label38.Text = this.device.dailyalarm.endtime.ToString("hh:mm:ss");
                label41.Text = this.device.dailyalarm.DayName;
                if (this.device.dailyalarm.elecstate == ElecStates.Dawle)
                {
                    label44.Text = "Dawle";
                }
                if (this.device.dailyalarm.elecstate == ElecStates.Motor)
                {
                    label44.Text = "Motor";
                }
                if (this.device.dailyalarm.elecstate == ElecStates.Solar)
                {
                    label44.Text = "Solar";
                }
            }
            if (this.device.alarm.status == false)
            {
                label53.Text = "";
                label55.Text = "";
                label56.Text = "";
                label54.Text = "";
                label51.Text = "";
            }
            if (this.device.timer.status == false)
            {
                label62.Text = "";
                label63.Text = "";
                label60.Text = "";
                label59.Text = "";
            }
            if (this.device.dailyalarm.status == false)
            {
                label35.Text = "";
                label36.Text = "";
                label37.Text = "";
                label33.Text = "";
                label38.Text = "";
                label41.Text = "";
                label44.Text = "";
            }
            clicksall(devices);

            devname.Text = this.device.name;
            devxMax.Text = Convert.ToString(this.device.area.xMax);
            devxMin.Text = Convert.ToString(this.device.area.xMin);
            devyMax.Text = Convert.ToString(this.device.area.yMax);
            devyMin.Text = Convert.ToString(this.device.area.yMin);
            savedetails(devices, this.device, mainform);
            clickeditlabel(mainform);
            devname.TextChanged += Devname_TextChanged;
            devxMax.TextChanged += DevxMax_TextChanged;
            devxMin.TextChanged += DevxMin_TextChanged;
            devyMax.TextChanged += DevyMax_TextChanged;
            devyMin.TextChanged += DevyMin_TextChanged;
            groupBox1.MouseMove += GroupBox1_MouseMove;
            Process.Start("C:\\windows\\system32\\osk.exe");
        }

        private void GroupBox1_MouseMove(object sender, MouseEventArgs e)
        {
            mainform.Showlabel.Stop();
            //Showlabel.Stop();
            mainform.Showlabel.Interval = 60010; // 3 seconds.
            mainform.Showlabel.Tick += mainform.Showlabel_Ticks;
            mainform.Showlabel.Start();
            //mousePosition = e.Location;
            /* Showlabel.Interval = 60010; // 3 seconds.
             Showlabel.Tick += Showlabel_Ticks;
             Showlabel.Start();*/
        }

        private void Editdevice_Load(object sender, EventArgs e)
        {

        }

        private void savedetails(List<Device> devices, Device device, Mainform mainform)
        {
            saveall.Click += new EventHandler((sender, e) => Savedevice_Click(sender, e, devices, device, mainform));
            exitLabel.Click += new EventHandler((sender, e) => Label10_Click(sender, e, devices, mainform));
        }
        private void Savedevice_Click(object sender, EventArgs e, List<Device> devices, Device device, Mainform mainform)
        {
            //if (comboBox1.SelectedIndex > -1)
            //{
            //Device dev = devices.Find(device => device.deviceid == comboBox1.SelectedIndex);
            enableExitLabel = true;
            savedevices(device, devices, mainform);

        }
        private void savedevices(Device device, List<Device> devices, Mainform mainform)
        {
            this.device = device;
            device.name = devname.Text;
            //exitLabel.Enabled = true;
            saveall.Enabled = false;
            device.area.xMax = Convert.ToInt32(devxMax.Text);
            device.area.xMin = Convert.ToInt32(devxMin.Text);
            device.area.yMax = Convert.ToInt32(devyMax.Text);
            device.area.yMin = Convert.ToInt32(devyMin.Text);

            label64.Visible = true;
            label64.Text = "Saved";
            timerHideLabel.Interval = 2000; // Five seconds.
            timerHideLabel.Tick += TimerHideLabel_Tick;
            timerHideLabel.Start();
            if (SaveDawleEnable == true)
            {
                device.dawleEnable = !device.dawleEnable;

            }
            if (SaveDawleStartup == true)
            {
                device.dawleStartup = !device.dawleStartup;

            }
            if (SaveMotorEnable == true)
            {
                device.moteurEnable = !device.moteurEnable;

            }
            if (SaveMotorStartup == true)
            {
                device.moteurStartup = !device.moteurStartup;
            }
            if (SaveSolarEnable == true)
            {
                device.solarEnable = !device.solarEnable;

            }
            if (SaveSolarStartup == true)
            {
                device.solarStartup = !device.solarStartup;
            }
            if (mainform.currentElecState == ElecStates.Dawle)
            {
                if (device.dawleEnable == true)
                {
                    device.area.areaLabel.Enabled = true;
                }
            }
            else if (mainform.currentElecState == ElecStates.Motor)
            {
                if (device.moteurEnable == true)
                {
                    device.area.areaLabel.Enabled = true;
                }
            }
            else if (mainform.currentElecState == ElecStates.Solar)
            {
                if (device.solarEnable == true)
                {
                    device.area.areaLabel.Enabled = true;
                }
            }
            updateAreas(device);
            Save_devices(devices);
        }
        private void Save_devices(List<Device> devices)
        {
            string strResulatJson = JsonConvert.SerializeObject(devices);
            //File.WriteAllText("D:\\shared\\C# Desktop Application\\AreaInfo.json", strResulatJson);
            File.WriteAllText("C:\\automat\\C# Desktop Application\\AreaInfo.json", strResulatJson);
            //File.WriteAllText(@"AreaInfo.json", strResulatJson);
        }
        System.Windows.Forms.Timer timerHideLabel = new System.Windows.Forms.Timer();
        private void TimerHideLabel_Tick(object sender, EventArgs e)
        {
            label64.Visible = false;

            timerHideLabel.Stop();
        }
        private void clickeditlabel(Mainform mainform)
        {
            editlabelPos.Click += new EventHandler((sender, e) => editlabel_Click(sender, e, mainform));
        }

        private void editlabel_Click(object sender, EventArgs e, Mainform mainform)
        {
            mainform.editlabelPos = true;

            this.Close();
        }

        private void updateAreas(Device device)
        {
            device.area.areaLabel.Location = new System.Drawing.Point(device.area.xMin, device.area.yMin);
            device.area.areaLabel.Size = new System.Drawing.Size(device.area.xMax - device.area.xMin, device.area.yMax - device.area.yMin);
            device.area.labelCurrentValue.Location = new System.Drawing.Point((device.area.xMax + device.area.xMin) / 2 - 35, (device.area.yMax + device.area.yMin) / 2 + 25);
            device.area.areaLabel.Text = device.name;
            if (showpictureBox.Checked)
            {
                Bitmap myBitmap = new Bitmap(device.bitmap_image);
                Image.GetThumbnailImageAbort myCallback =
                            new Image.GetThumbnailImageAbort(ThumbnailCallback);
                Image myThumbnail = myBitmap.GetThumbnailImage((device.area.xMax - device.area.xMin) - 10, (device.area.yMax - device.area.yMin) - 10,
                        myCallback, IntPtr.Zero);
                device.area.areaLabel.Image = myThumbnail;
                device.area.areaLabel.Text = "";
            }
            else
            {
                device.bitmap_image = null;
                device.area.areaLabel.Image = null;
                device.area.areaLabel.Text = device.name;
            }
        }

        private void clicksall(List<Device> devices)
        {
            Denablelabel.Click += new EventHandler((sender, e) => Denablelabel_Click(sender, e, devices));
            DstartupLabel.Click += new EventHandler((sender, e) => DstartupLabel_Click(sender, e, devices));
            Menablelabel.Click += new EventHandler((sender, e) => Menablelabel_Click(sender, e, devices));
            MstartupLabel.Click += new EventHandler((sender, e) => MstartupLabel_Click(sender, e, devices));
            Senablelabel.Click += new EventHandler((sender, e) => Senablelabel_Click(sender, e, devices));
            SstartupLabel.Click += new EventHandler((sender, e) => SstartupLabel_Click(sender, e, devices));
        }
        private void Denablelabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            SaveDawleEnable = true;
            current_Dawle_Enable = !current_Dawle_Enable;
            Denablelabel.Image = current_Dawle_Enable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Denablelabel.Text = current_Dawle_Enable ? "Enabled" : "Disabled";
            //Save_devices(devices);
            enableExitLabel = false;

            saveall.Enabled = true;
            saveall.BackColor = Color.White;
        }

        private void DstartupLabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            current_Dawle_Startup = !current_Dawle_Startup;
            DstartupLabel.Image = current_Dawle_Startup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            DstartupLabel.Text = current_Dawle_Startup ? "ON" : "OFF";
            enableExitLabel = false;
            SaveDawleStartup = true;
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            //Save_devices(devices);
        }

        private void Menablelabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            current_Motor_Enable = !current_Motor_Enable;
            Menablelabel.Image = current_Motor_Enable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Menablelabel.Text = current_Motor_Enable ? "Enabled" : "Disabled";
            //Save_devices(devices);
            SaveMotorEnable = true;
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            enableExitLabel = false;

        }

        private void MstartupLabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            current_Motor_Startup = !current_Motor_Startup;
            MstartupLabel.Image = current_Motor_Startup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            MstartupLabel.Text = current_Motor_Startup ? "ON" : "OFF";
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            enableExitLabel = false;
            SaveMotorStartup = true;
            //Save_devices(devices);
        }

        private void Senablelabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            current_Solar_Enable = !current_Solar_Enable;
            Senablelabel.Image = current_Solar_Enable ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            Senablelabel.Text = current_Solar_Enable ? "Enabled" : "Disabled";
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            enableExitLabel = false;
            SaveSolarEnable = true;
        }

        private void SstartupLabel_Click(object sender, EventArgs e, List<Device> devices)
        {
            current_Solar_Startup = !current_Solar_Startup;
            SstartupLabel.Image = current_Solar_Startup ? global::Home.Properties.Resources.EnableEdited : global::Home.Properties.Resources.DisableEdited;
            SstartupLabel.Text = current_Solar_Startup ? "ON" : "OFF";
            saveall.Enabled = true;

            enableExitLabel = false;
            SaveSolarStartup = true;
            //Save_devices(devices);
            saveall.BackColor = Color.White;
        }

        private void Label10_Click(object sender, EventArgs e, List<Device> devices, Mainform mainform)
        {
            if (enableExitLabel == true)
            {
                this.Close();
            }
            else
            {
                //this.BackColor = Color.Gray;
                ConfirmSave form = new ConfirmSave(this);
                form.ShowDialog();
                if (ConfirmChanges == 0)
                {
                    this.Close();
                }
                else if (ConfirmChanges == 1)
                {
                    savedevices(device, devices, mainform);
                    this.Close();
                }
            }
        }

        private void Devname_TextChanged(object sender, EventArgs e)
        {
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            enableExitLabel = false;
        }

        private void DevyMin_TextChanged(object sender, EventArgs e)
        {
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            //exitLabel.Enabled = false;
            enableExitLabel = false;

        }

        private void DevxMin_TextChanged(object sender, EventArgs e)
        {
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            //exitLabel.Enabled = false;
            enableExitLabel = false;

        }

        private void DevyMax_TextChanged(object sender, EventArgs e)
        {
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            //exitLabel.Enabled = false;
            enableExitLabel = false;

        }

        private void DevxMax_TextChanged(object sender, EventArgs e)
        {
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            //exitLabel.Enabled = false;
            enableExitLabel = false;


        }
        public bool ThumbnailCallback()
        {
            return false;
        }
        private void Imagebtn_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.Filter =
"Images (*.BMP;*.JPG;*.GIF,*.PNG,*.TIFF)|*.BMP;*.JPG;*.GIF;*.PNG;*.TIFF|" +
"All files (*.*)|*.*";

            this.openFileDialog1.Multiselect = false;
            this.openFileDialog1.Title = "Select Photo";

            DialogResult dr = this.openFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                // foreach (String file in openFileDialog1.FileNames)
                //{
                string file = openFileDialog1.FileName;
                try
                {
                    PictureBox imageControl = new PictureBox();
                    imageControl.Height = 400;
                    imageControl.Width = 400;

                    Image.GetThumbnailImageAbort myCallback =
                            new Image.GetThumbnailImageAbort(ThumbnailCallback);
                    Bitmap myBitmap = new Bitmap(file);
                    Image myThumbnail = myBitmap.GetThumbnailImage((device.area.xMax - device.area.xMin) - 10, (device.area.yMax - device.area.yMin) - 10,
                        myCallback, IntPtr.Zero);
                    imageControl.Image = myThumbnail;
                    device.bitmap_image = file;
                    device.area.areaLabel.Image = myThumbnail;
                    showpictureBox.Checked = true;
                    // label1.Image = myThumbnail;
                    //   PhotoGallary.Controls.Add(imageControl);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                saveall.Enabled = true;
                saveall.BackColor = Color.White;
                enableExitLabel = false;
                //  }
            }

        }

        private void Devname_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void ShowpictureBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ShowpictureBox_CheckedChanged_1(object sender, EventArgs e)
        {
            saveall.Enabled = true;
            saveall.BackColor = Color.White;
            enableExitLabel = false;
            if (showpictureBox.Checked)
            {
                imagebtn.BackColor = Color.Lime; 
            }
            else
            {
                imagebtn.BackColor = Color.Red;
            }
        }
    }
}
