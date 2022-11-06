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
    public partial class Warningform : Form
    {
        public Warningform(List<warnings> warnings)
        {
            InitializeComponent();
            if (warnings.Count > 0)
                warnings.ForEach(warning =>
                {
                    dataGridView1.Rows.Add(warning.datetime, warning.Warningnumb, warning.WarningMessage);
                });
        }

        private void Label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
