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
            button2.MouseEnter += Button2_MouseEnter;
            button2.MouseLeave += Button2_MouseLeave;
            button1.MouseEnter += Button1_MouseEnter;
            button1.MouseLeave += Button1_MouseLeave;
            button3.MouseEnter += Button3_MouseEnter;
            button3.MouseLeave += Button3_MouseLeave;
        }

        private void Button3_MouseLeave(object sender, EventArgs e)
        {
            button3.ForeColor = Color.Black;
        }

        private void Button3_MouseEnter(object sender, EventArgs e)
        {
            button3.ForeColor = Color.BlueViolet;
        }

        private void Button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor = Color.Black;
        }

        private void Button1_MouseEnter(object sender, EventArgs e)
        {
            button1.ForeColor = Color.ForestGreen;
        }

        private void Button2_MouseLeave(object sender, EventArgs e)
        {
            button2.ForeColor = Color.Black;
        }

        private void Button2_MouseEnter(object sender, EventArgs e)
        {
            button2.ForeColor = Color.Red;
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
