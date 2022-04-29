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
    public partial class ConfirmSave : Form
    {
        public ConfirmSave(Editdevice editdevice)
        {
            InitializeComponent();
            clickbtns(editdevice);
        }
        private void clickbtns(Editdevice editdevice)
        {
            button1.Click += new EventHandler((sender, e) => Yesbtn_clicked(sender, e, editdevice));
            button2.Click += new EventHandler((sender, e) => Nobtn_clicked(sender, e, editdevice));
            button3.Click += new EventHandler((sender, e) => Cancelbtn_clicked(sender, e, editdevice));
        }

        private void Cancelbtn_clicked(object sender, EventArgs e, Editdevice editdevice)
        {
            this.Close();
            editdevice.ConfirmChanges = 2;
            
        }

        private void Nobtn_clicked(object sender, EventArgs e, Editdevice editdevice)
        {
            editdevice.ConfirmChanges = 0;
            this.Close();
        }

        private void Yesbtn_clicked(object sender, EventArgs e, Editdevice editdevice)
        {
            editdevice.ConfirmChanges = 1;
            this.Close();
        }

        private void ConfirmSave_Load(object sender, EventArgs e)
        {

        }
    }
}
