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
    public partial class Login : Form
    {
        public Login(LoginClass logged)
        {
            InitializeComponent();

            logClicked(logged);
            userbox.Select();
            passbox.KeyUp += new KeyEventHandler(
                (sender, e) => Login_KeyUp(sender, e, logged));
        }

        private void Login_KeyUp(object sender, KeyEventArgs e, LoginClass logged)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!File.Exists("D:\\shared\\C# Desktop Application\\Login.json"))
                {
                    logged.username = "admin";
                    logged.password = "admin";
                }
                if (userbox.Text == logged.username)
                {
                    if (passbox.Text == logged.password)
                    {
                        this.Close();
                        logged.islogged = true;
                    }
                    else if (passbox.Text != logged.password)
                    {
                        Error1.Hide();
                        if (passbox.Text == "")
                        {
                            Passerror.Text = "You have to enter the Password";
                            Passerror.Show();
                        }
                        else
                        {
                            Passerror.Text = "You have entered the wrong Password";
                            Passerror.Show();
                        }

                    }
                }
                else if (userbox.Text != logged.username)
                {
                    Passerror.Hide();
                    Error1.Hide();
                    if (userbox.Text == "")
                    {
                        Error1.Text = "You have to enter the Username";
                        Error1.Show();
                    }
                    else
                    {
                        Error1.Text = "You have entered the wrong Username";
                        Error1.Show();
                    }
                }
            }
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private void logClicked(LoginClass logged)
        {
            log.Click += new EventHandler(
                (sender, e) => button_Click(sender, e, logged)
            );
        }
        private void button_Click(object sender, EventArgs e, LoginClass logged)
        {
            //var weatherpath = new FileInfo(@"Weather.json").Directory.FullName;
            if (!File.Exists("D:\\shared\\C# Desktop Application\\Login.json"))
            {
                logged.username = "admin";
                logged.password = "admin";
            }

            if (userbox.Text == logged.username)
            {
                if (passbox.Text == logged.password)
                {
                    this.Close();
                    logged.islogged = true;

                }
                else if (passbox.Text != logged.password)
                {
                    Error1.Hide();
                    if (passbox.Text == "")
                    {
                        Passerror.Text = "You have to enter the Password";
                        Passerror.Show();
                    }
                    else
                    {
                        Passerror.Text = "You have entered the wrong Password";
                        Passerror.Show();
                    }

                }
            }
            else if (userbox.Text != logged.username)
            {
                Passerror.Hide();
                Error1.Hide();
                if (userbox.Text == "")
                {
                    Error1.Text = "You have to enter the Username";
                    Error1.Show();
                }
                else
                {
                    Error1.Text = "You have entered the wrong Username";
                    Error1.Show();
                }
            }
        }


        private void RichTextBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void RichTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {


            //Mainform otherForm = new Mainform();
            //otherForm.FormClosed += new FormClosedEventHandler(otherForm_FormClosed);
            //this.Hide();
            //  Environment.Exit(0);
            this.Close();
        }



        private void Error1_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Passerror_Click(object sender, EventArgs e)
        {

        }

        private void Userbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Passbox_TextChanged(object sender, EventArgs e)
        {

        }




    }
}
