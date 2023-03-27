namespace Home
{
    partial class Settings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.moteurbox = new System.Windows.Forms.RichTextBox();
            this.dawlebox = new System.Windows.Forms.RichTextBox();
            this.heatertempbox = new System.Windows.Forms.RichTextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.three = new System.Windows.Forms.Label();
            this.one = new System.Windows.Forms.Label();
            this.slash = new System.Windows.Forms.Label();
            this.two = new System.Windows.Forms.Label();
            this.eight = new System.Windows.Forms.Label();
            this.nine = new System.Windows.Forms.Label();
            this.am = new System.Windows.Forms.Label();
            this.four = new System.Windows.Forms.Label();
            this.seven = new System.Windows.Forms.Label();
            this.zero = new System.Windows.Forms.Label();
            this.pm = new System.Windows.Forms.Label();
            this.five = new System.Windows.Forms.Label();
            this.six = new System.Windows.Forms.Label();
            this.enter = new System.Windows.Forms.Label();
            this.dot = new System.Windows.Forms.Label();
            this.doubledot = new System.Windows.Forms.Label();
            this.solarbox = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.savelimit = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.password = new System.Windows.Forms.RichTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.username = new System.Windows.Forms.RichTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.passone = new System.Windows.Forms.Label();
            this.passtwo = new System.Windows.Forms.Label();
            this.checkforupdate = new System.Windows.Forms.Button();
            this.ShutdownBox = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.addhour = new System.Windows.Forms.Button();
            this.removehour = new System.Windows.Forms.Button();
            this.removemin = new System.Windows.Forms.Button();
            this.addmin = new System.Windows.Forms.Button();
            this.Hour = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.disableshutdowncheckbox = new System.Windows.Forms.CheckBox();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Moteur Limit";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Dawle Limit";
            this.label2.Click += new System.EventHandler(this.Label2_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(31, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "Heater Temp";
            this.label5.Click += new System.EventHandler(this.Label5_Click);
            // 
            // moteurbox
            // 
            this.moteurbox.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.moteurbox.Location = new System.Drawing.Point(136, 8);
            this.moteurbox.Name = "moteurbox";
            this.moteurbox.Size = new System.Drawing.Size(100, 22);
            this.moteurbox.TabIndex = 6;
            this.moteurbox.Text = "";
            this.moteurbox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.moteurlimit);
            this.moteurbox.TextChanged += new System.EventHandler(this.Moteurbox_TextChanged);
            // 
            // dawlebox
            // 
            this.dawlebox.Location = new System.Drawing.Point(136, 49);
            this.dawlebox.Name = "dawlebox";
            this.dawlebox.Size = new System.Drawing.Size(100, 22);
            this.dawlebox.TabIndex = 7;
            this.dawlebox.Text = "";
            this.dawlebox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dawlelimit);
            this.dawlebox.TextChanged += new System.EventHandler(this.Dawlebox_TextChanged);
            // 
            // heatertempbox
            // 
            this.heatertempbox.Location = new System.Drawing.Point(136, 141);
            this.heatertempbox.Name = "heatertempbox";
            this.heatertempbox.Size = new System.Drawing.Size(100, 22);
            this.heatertempbox.TabIndex = 8;
            this.heatertempbox.Text = "";
            this.heatertempbox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.heaterlimit);
            this.heatertempbox.TextChanged += new System.EventHandler(this.Heatertempbox_TextChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.three);
            this.groupBox3.Controls.Add(this.one);
            this.groupBox3.Controls.Add(this.slash);
            this.groupBox3.Controls.Add(this.two);
            this.groupBox3.Controls.Add(this.eight);
            this.groupBox3.Controls.Add(this.nine);
            this.groupBox3.Controls.Add(this.am);
            this.groupBox3.Controls.Add(this.four);
            this.groupBox3.Controls.Add(this.seven);
            this.groupBox3.Controls.Add(this.zero);
            this.groupBox3.Controls.Add(this.pm);
            this.groupBox3.Controls.Add(this.five);
            this.groupBox3.Controls.Add(this.six);
            this.groupBox3.Controls.Add(this.enter);
            this.groupBox3.Controls.Add(this.dot);
            this.groupBox3.Controls.Add(this.doubledot);
            this.groupBox3.Location = new System.Drawing.Point(252, 124);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(258, 210);
            this.groupBox3.TabIndex = 80;
            this.groupBox3.TabStop = false;
            this.groupBox3.Enter += new System.EventHandler(this.GroupBox3_Enter);
            // 
            // three
            // 
            this.three.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.three.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.three.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.three.Location = new System.Drawing.Point(110, 10);
            this.three.Name = "three";
            this.three.Size = new System.Drawing.Size(46, 43);
            this.three.TabIndex = 65;
            this.three.Text = "3";
            this.three.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.three.Click += new System.EventHandler(this.Three_Click);
            // 
            // one
            // 
            this.one.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.one.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.one.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.one.Location = new System.Drawing.Point(6, 10);
            this.one.Name = "one";
            this.one.Size = new System.Drawing.Size(46, 43);
            this.one.TabIndex = 63;
            this.one.Text = "1";
            this.one.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.one.Click += new System.EventHandler(this.One_Click_1);
            // 
            // slash
            // 
            this.slash.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.slash.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slash.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.slash.Location = new System.Drawing.Point(162, 156);
            this.slash.Name = "slash";
            this.slash.Size = new System.Drawing.Size(91, 43);
            this.slash.TabIndex = 78;
            this.slash.Text = "<";
            this.slash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.slash.Click += new System.EventHandler(this.Slash_Click);
            // 
            // two
            // 
            this.two.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.two.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.two.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.two.Location = new System.Drawing.Point(58, 10);
            this.two.Name = "two";
            this.two.Size = new System.Drawing.Size(46, 43);
            this.two.TabIndex = 64;
            this.two.Text = "2";
            this.two.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.two.Click += new System.EventHandler(this.Two_Click);
            // 
            // eight
            // 
            this.eight.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.eight.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eight.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.eight.Location = new System.Drawing.Point(58, 108);
            this.eight.Name = "eight";
            this.eight.Size = new System.Drawing.Size(46, 43);
            this.eight.TabIndex = 70;
            this.eight.Text = "8";
            this.eight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.eight.Click += new System.EventHandler(this.Eight_Click);
            // 
            // nine
            // 
            this.nine.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.nine.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nine.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.nine.Location = new System.Drawing.Point(110, 108);
            this.nine.Name = "nine";
            this.nine.Size = new System.Drawing.Size(46, 43);
            this.nine.TabIndex = 71;
            this.nine.Text = "9";
            this.nine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.nine.Click += new System.EventHandler(this.Nine_Click);
            // 
            // am
            // 
            this.am.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.am.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.am.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.am.Location = new System.Drawing.Point(162, 108);
            this.am.Name = "am";
            this.am.Size = new System.Drawing.Size(91, 43);
            this.am.TabIndex = 77;
            this.am.Text = "AM";
            this.am.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.am.Click += new System.EventHandler(this.Am_Click);
            // 
            // four
            // 
            this.four.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.four.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.four.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.four.Location = new System.Drawing.Point(6, 59);
            this.four.Name = "four";
            this.four.Size = new System.Drawing.Size(46, 43);
            this.four.TabIndex = 66;
            this.four.Text = "4";
            this.four.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.four.Click += new System.EventHandler(this.Four_Click);
            // 
            // seven
            // 
            this.seven.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.seven.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.seven.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.seven.Location = new System.Drawing.Point(6, 108);
            this.seven.Name = "seven";
            this.seven.Size = new System.Drawing.Size(46, 43);
            this.seven.TabIndex = 69;
            this.seven.Text = "7";
            this.seven.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.seven.Click += new System.EventHandler(this.Seven_Click);
            // 
            // zero
            // 
            this.zero.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.zero.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zero.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.zero.Location = new System.Drawing.Point(58, 156);
            this.zero.Name = "zero";
            this.zero.Size = new System.Drawing.Size(46, 43);
            this.zero.TabIndex = 72;
            this.zero.Text = "0";
            this.zero.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.zero.Click += new System.EventHandler(this.Zero_Click);
            // 
            // pm
            // 
            this.pm.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pm.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pm.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pm.Location = new System.Drawing.Point(162, 59);
            this.pm.Name = "pm";
            this.pm.Size = new System.Drawing.Size(91, 43);
            this.pm.TabIndex = 76;
            this.pm.Text = "PM";
            this.pm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pm.Click += new System.EventHandler(this.Pm_Click);
            // 
            // five
            // 
            this.five.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.five.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.five.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.five.Location = new System.Drawing.Point(58, 59);
            this.five.Name = "five";
            this.five.Size = new System.Drawing.Size(46, 43);
            this.five.TabIndex = 67;
            this.five.Text = "5";
            this.five.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.five.Click += new System.EventHandler(this.Five_Click);
            // 
            // six
            // 
            this.six.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.six.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.six.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.six.Location = new System.Drawing.Point(110, 59);
            this.six.Name = "six";
            this.six.Size = new System.Drawing.Size(46, 43);
            this.six.TabIndex = 68;
            this.six.Text = "6";
            this.six.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.six.Click += new System.EventHandler(this.Six_Click);
            // 
            // enter
            // 
            this.enter.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.enter.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.enter.Location = new System.Drawing.Point(162, 10);
            this.enter.Name = "enter";
            this.enter.Size = new System.Drawing.Size(91, 43);
            this.enter.TabIndex = 75;
            this.enter.Text = "Enter";
            this.enter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.enter.Click += new System.EventHandler(this.Enter_Click);
            // 
            // dot
            // 
            this.dot.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dot.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dot.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dot.Location = new System.Drawing.Point(6, 156);
            this.dot.Name = "dot";
            this.dot.Size = new System.Drawing.Size(46, 43);
            this.dot.TabIndex = 73;
            this.dot.Text = ".";
            this.dot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dot.Click += new System.EventHandler(this.Dot_Click);
            // 
            // doubledot
            // 
            this.doubledot.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.doubledot.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.doubledot.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.doubledot.Location = new System.Drawing.Point(110, 156);
            this.doubledot.Name = "doubledot";
            this.doubledot.Size = new System.Drawing.Size(46, 43);
            this.doubledot.TabIndex = 74;
            this.doubledot.Text = ":";
            this.doubledot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.doubledot.Click += new System.EventHandler(this.Doubledot_Click);
            // 
            // solarbox
            // 
            this.solarbox.Location = new System.Drawing.Point(136, 94);
            this.solarbox.Name = "solarbox";
            this.solarbox.Size = new System.Drawing.Size(100, 22);
            this.solarbox.TabIndex = 88;
            this.solarbox.Text = "";
            this.solarbox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.solarlimit);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(31, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 19);
            this.label3.TabIndex = 87;
            this.label3.Text = "Solar Limit";
            // 
            // savelimit
            // 
            this.savelimit.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savelimit.Location = new System.Drawing.Point(171, 293);
            this.savelimit.Name = "savelimit";
            this.savelimit.Size = new System.Drawing.Size(75, 23);
            this.savelimit.TabIndex = 90;
            this.savelimit.Text = "Save";
            this.savelimit.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Times New Roman", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.OrangeRed;
            this.label12.Location = new System.Drawing.Point(77, 322);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(142, 45);
            this.label12.TabIndex = 91;
            this.label12.Text = "label12";
            this.label12.Visible = false;
            this.label12.Click += new System.EventHandler(this.Label12_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(60, 88);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 92;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.password);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.username);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(257, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 117);
            this.groupBox1.TabIndex = 93;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Login settings";
            // 
            // password
            // 
            this.password.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password.Location = new System.Drawing.Point(92, 55);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(100, 22);
            this.password.TabIndex = 97;
            this.password.Text = "";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(8, 56);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(72, 19);
            this.label14.TabIndex = 96;
            this.label14.Text = "Password";
            // 
            // username
            // 
            this.username.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.Location = new System.Drawing.Point(92, 24);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(100, 22);
            this.username.TabIndex = 95;
            this.username.Text = "";
            this.username.Click += new System.EventHandler(this.usernameClick);
            this.username.TextChanged += new System.EventHandler(this.Username_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(6, 24);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(81, 19);
            this.label13.TabIndex = 94;
            this.label13.Text = "User-name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.RosyBrown;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(479, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 29);
            this.label4.TabIndex = 94;
            this.label4.Text = "X";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.Click += new System.EventHandler(this.Label4_Click);
            // 
            // passone
            // 
            this.passone.Location = new System.Drawing.Point(1, 311);
            this.passone.Name = "passone";
            this.passone.Size = new System.Drawing.Size(27, 23);
            this.passone.TabIndex = 95;
            this.passone.Click += new System.EventHandler(this.Passone_Click);
            // 
            // passtwo
            // 
            this.passtwo.Location = new System.Drawing.Point(478, 54);
            this.passtwo.Name = "passtwo";
            this.passtwo.Size = new System.Drawing.Size(27, 23);
            this.passtwo.TabIndex = 96;
            this.passtwo.Click += new System.EventHandler(this.Passtwo_Click);
            // 
            // checkforupdate
            // 
            this.checkforupdate.AutoSize = true;
            this.checkforupdate.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkforupdate.Location = new System.Drawing.Point(12, 291);
            this.checkforupdate.Name = "checkforupdate";
            this.checkforupdate.Size = new System.Drawing.Size(118, 26);
            this.checkforupdate.TabIndex = 97;
            this.checkforupdate.Text = "Check for Update";
            this.checkforupdate.UseVisualStyleBackColor = true;
            this.checkforupdate.Click += new System.EventHandler(this.Checkforupdate_Click);
            // 
            // ShutdownBox
            // 
            this.ShutdownBox.Location = new System.Drawing.Point(136, 183);
            this.ShutdownBox.Name = "ShutdownBox";
            this.ShutdownBox.Size = new System.Drawing.Size(100, 22);
            this.ShutdownBox.TabIndex = 99;
            this.ShutdownBox.Text = "";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(31, 183);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 19);
            this.label6.TabIndex = 98;
            this.label6.Text = "Shut-Down";
            // 
            // addhour
            // 
            this.addhour.Location = new System.Drawing.Point(35, 232);
            this.addhour.Name = "addhour";
            this.addhour.Size = new System.Drawing.Size(31, 23);
            this.addhour.TabIndex = 100;
            this.addhour.Text = "+1";
            this.addhour.UseVisualStyleBackColor = true;
            this.addhour.Click += new System.EventHandler(this.Addhour_Click);
            // 
            // removehour
            // 
            this.removehour.Location = new System.Drawing.Point(90, 232);
            this.removehour.Name = "removehour";
            this.removehour.Size = new System.Drawing.Size(31, 23);
            this.removehour.TabIndex = 101;
            this.removehour.Text = "-1";
            this.removehour.UseVisualStyleBackColor = true;
            this.removehour.Click += new System.EventHandler(this.Removehour_Click);
            // 
            // removemin
            // 
            this.removemin.Location = new System.Drawing.Point(208, 232);
            this.removemin.Name = "removemin";
            this.removemin.Size = new System.Drawing.Size(31, 23);
            this.removemin.TabIndex = 103;
            this.removemin.Text = "-1";
            this.removemin.UseVisualStyleBackColor = true;
            this.removemin.Click += new System.EventHandler(this.Removemin_Click);
            // 
            // addmin
            // 
            this.addmin.Location = new System.Drawing.Point(162, 232);
            this.addmin.Name = "addmin";
            this.addmin.Size = new System.Drawing.Size(31, 23);
            this.addmin.TabIndex = 102;
            this.addmin.Text = "+1";
            this.addmin.UseVisualStyleBackColor = true;
            this.addmin.Click += new System.EventHandler(this.Addmin_Click);
            // 
            // Hour
            // 
            this.Hour.AutoSize = true;
            this.Hour.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hour.Location = new System.Drawing.Point(35, 213);
            this.Hour.Name = "Hour";
            this.Hour.Size = new System.Drawing.Size(36, 16);
            this.Hour.TabIndex = 104;
            this.Hour.Text = "Hour";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(159, 213);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 16);
            this.label7.TabIndex = 105;
            this.label7.Text = "Minute";
            // 
            // disableshutdowncheckbox
            // 
            this.disableshutdowncheckbox.AutoSize = true;
            this.disableshutdowncheckbox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.disableshutdowncheckbox.Location = new System.Drawing.Point(85, 265);
            this.disableshutdowncheckbox.Name = "disableshutdowncheckbox";
            this.disableshutdowncheckbox.Size = new System.Drawing.Size(130, 20);
            this.disableshutdowncheckbox.TabIndex = 106;
            this.disableshutdowncheckbox.Text = "Disable Shutdown";
            this.disableshutdowncheckbox.UseVisualStyleBackColor = true;
            // 
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 367);
            this.ControlBox = false;
            this.Controls.Add(this.disableshutdowncheckbox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Hour);
            this.Controls.Add(this.removemin);
            this.Controls.Add(this.addmin);
            this.Controls.Add(this.removehour);
            this.Controls.Add(this.addhour);
            this.Controls.Add(this.ShutdownBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.checkforupdate);
            this.Controls.Add(this.passtwo);
            this.Controls.Add(this.passone);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.savelimit);
            this.Controls.Add(this.solarbox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.heatertempbox);
            this.Controls.Add(this.dawlebox);
            this.Controls.Add(this.moteurbox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Location = new System.Drawing.Point(400, 60);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Settings";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Settings_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox moteurbox;
        private System.Windows.Forms.RichTextBox dawlebox;
        private System.Windows.Forms.RichTextBox heatertempbox;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label one;
        private System.Windows.Forms.Label slash;
        private System.Windows.Forms.Label two;
        private System.Windows.Forms.Label eight;
        private System.Windows.Forms.Label nine;
        private System.Windows.Forms.Label am;
        private System.Windows.Forms.Label four;
        private System.Windows.Forms.Label seven;
        private System.Windows.Forms.Label zero;
        private System.Windows.Forms.Label pm;
        private System.Windows.Forms.Label five;
        private System.Windows.Forms.Label three;
        private System.Windows.Forms.Label six;
        private System.Windows.Forms.Label enter;
        private System.Windows.Forms.Label dot;
        private System.Windows.Forms.Label doubledot;
        private System.Windows.Forms.RichTextBox solarbox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button savelimit;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox password;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.RichTextBox username;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label passone;
        private System.Windows.Forms.Label passtwo;
        private System.Windows.Forms.Button checkforupdate;
        private System.Windows.Forms.RichTextBox ShutdownBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button addhour;
        private System.Windows.Forms.Button removehour;
        private System.Windows.Forms.Button removemin;
        private System.Windows.Forms.Button addmin;
        private System.Windows.Forms.Label Hour;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox disableshutdowncheckbox;
    }
}