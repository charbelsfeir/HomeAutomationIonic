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
    public partial class Productinfo : Form
    {
        public Productinfo()
        {
            InitializeComponent();
            label4.BackColor = Color.FromArgb(5, 0, 0, 0);
            versionLabel.Text = "Version 2.3";
           // label4.Image = Color.FromArgb(10, 250, 250, 250);
        }

        private void Productinfo_Load(object sender, EventArgs e)
        {

        }
    }
}
