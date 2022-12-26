using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home.Update
{
    public partial class Request_Update : Form
    {
        private Mainform mainform;
        public Request_Update(Mainform mainform)
        {
            this.mainform = mainform;
            InitializeComponent();
        }

        private void Request_Update_Load(object sender, EventArgs e)
        {
        }

        private void Yesbtn_Click(object sender, EventArgs e)
        {
            mainform.confirm_update = 1;
            this.Close();
        }

        private void Nobtn_Click(object sender, EventArgs e)
        {
            mainform.confirm_update = 0;
            this.Close();
        }
    }
}
