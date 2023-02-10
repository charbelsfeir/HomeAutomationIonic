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

namespace Home.Update
{
    public partial class Request_Update : Form
    {
        private Mainform mainform;
        private AppVersion version;
        public Request_Update(Mainform mainform,AppVersion version)
        {
            this.mainform = mainform;
            this.version = version;
            InitializeComponent();
        }
        private string Load_Save_Path = "D:\\shared\\C# Desktop Application\\";
        private void Request_Update_Load(object sender, EventArgs e)
        {
        }

        private void Yesbtn_Click(object sender, EventArgs e)
        {
            mainform.confirm_update = 1;
            if(skipstartupBOX.Checked)
            {
                version.skip_startup = true;
            }
            else
            {
                version.skip_startup = false;
            }
            string strResulatJson = JsonConvert.SerializeObject(version);
            File.WriteAllText(Load_Save_Path + "version.json", strResulatJson);
            this.Close();
        }

        private void Nobtn_Click(object sender, EventArgs e)
        {
            mainform.confirm_update = 0;
            this.Close();
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }
    }
}
