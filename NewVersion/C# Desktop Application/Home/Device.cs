using Home.Repositories;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public class Device
    {
        public int deviceid { get; set; }
        public string name { get; set; }
        public bool status { get; set; }
        [JsonIgnore]
        public float current { get; set; }
        
        public Timer timer { get; set; }

        public Alarm alarm { get; set; }
        [JsonIgnore]
        public RadioButton deviceRadiobtn { get; set; }
        [JsonIgnore]
        public CheckBox devicecheckbox { get; set; } // dawle checkbox
        [JsonIgnore]
        public CheckBox devicestartup { get; set; } // dawle startup checkbox 
        [JsonIgnore]
        public CheckBox deviceMcheckbox { get; set; } // moteur checkbox
        [JsonIgnore]
        public CheckBox deviceMstartup { get; set; } // moteur startup checkbox
        [JsonIgnore]
        public CheckBox deviceScheckbox { get; set; } // solar checkbox
        [JsonIgnore]
        public CheckBox deviceSstartup { get; set; } // solar startup checkbox
        [JsonIgnore]
        public Label Disabledlabel { get; set; }
        [JsonIgnore]
        public Label deviceLabel { get; set; }
        [JsonIgnore]
        public Button btnOnOff { get; set; }
        [JsonIgnore]
        public bool btnclicked { get; set; }
        [JsonIgnore]
        public Button btnDetails { get; set; }
        
        [JsonIgnore]
        public Form form { get; set; }
        

        [JsonIgnore]
     public Mode mode { get; set; }

        public Area area { get; set; }
        public bool dawleEnable { get; set; }
        public bool dawleStartup { get; set; }
        public bool moteurEnable { get; set; }
        public bool moteurStartup { get; set; }
        public bool solarEnable { get; set; }
        public bool solarStartup { get; set; }

        public List<Logsrow> rows { get; set; }
        
        // [JsonIgnore]
        //public Logsrow row { get; set; }
        public void initDevice()
        {
            btnOnOff.Click += BtnOnOff_Click;
            btnDetails.Click += BtnDetails_Click;
            
        }
       //public void inittest()
       // {
         //   area.areaLabel.Click += label_clicked;
        //}

       // private void label_clicked(object sender, EventArgs e)
       // {
          //  area.labelClicked = true;

        //}

        private void BtnDetails_Click(object sender, EventArgs e)
        {
            //this.form.FormClosed += Form_FormClosed;
            this.form.Hide();
            detailform f = new detailform(this);
            f.ShowDialog();


        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void BtnOnOff_Click(object sender, EventArgs e)
        {
            btnclicked = true;
          //  Debug.WriteLine(name + btnclicked);
            ApplianceRepo.changeState(this);
        }
        
    }
    
}
