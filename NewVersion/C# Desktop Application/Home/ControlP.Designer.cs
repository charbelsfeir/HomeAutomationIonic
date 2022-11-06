namespace Home
{
    partial class ControlP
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
            this.label4 = new System.Windows.Forms.Label();
            this.timerSave = new System.Windows.Forms.Button();
            this.Timerbox = new System.Windows.Forms.RichTextBox();
            this.hourbox = new System.Windows.Forms.CheckBox();
            this.Minutebox = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.savealarm = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.off = new System.Windows.Forms.CheckBox();
            this.on = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.startalarm = new System.Windows.Forms.RichTextBox();
            this.endalarm = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.addAlarmbtn = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.slash = new System.Windows.Forms.Label();
            this.am = new System.Windows.Forms.Label();
            this.pm = new System.Windows.Forms.Label();
            this.enter = new System.Windows.Forms.Label();
            this.doubledot = new System.Windows.Forms.Label();
            this.dot = new System.Windows.Forms.Label();
            this.zero = new System.Windows.Forms.Label();
            this.nine = new System.Windows.Forms.Label();
            this.eight = new System.Windows.Forms.Label();
            this.seven = new System.Windows.Forms.Label();
            this.six = new System.Windows.Forms.Label();
            this.five = new System.Windows.Forms.Label();
            this.four = new System.Windows.Forms.Label();
            this.three = new System.Windows.Forms.Label();
            this.two = new System.Windows.Forms.Label();
            this.one = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.selectType = new System.Windows.Forms.ComboBox();
            this.removenum = new System.Windows.Forms.Label();
            this.addnum = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.deletetimeralarm = new System.Windows.Forms.Button();
            this.canceltimer = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.dailyalarm = new System.Windows.Forms.Button();
            this.deviceannounce = new System.Windows.Forms.Label();
            this.dawlecheckbox = new System.Windows.Forms.CheckBox();
            this.motorcheckbox = new System.Windows.Forms.CheckBox();
            this.solarCheckbox = new System.Windows.Forms.CheckBox();
            this.editAlarm = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(11, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 14;
            this.label4.Text = "Timer:";
            this.label4.Click += new System.EventHandler(this.Label4_Click);
            // 
            // timerSave
            // 
            this.timerSave.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.timerSave.ForeColor = System.Drawing.SystemColors.ControlText;
            this.timerSave.Location = new System.Drawing.Point(61, 97);
            this.timerSave.Name = "timerSave";
            this.timerSave.Size = new System.Drawing.Size(75, 29);
            this.timerSave.TabIndex = 16;
            this.timerSave.Text = "Save";
            this.timerSave.UseVisualStyleBackColor = true;
            // 
            // Timerbox
            // 
            this.Timerbox.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Timerbox.Location = new System.Drawing.Point(73, 28);
            this.Timerbox.Name = "Timerbox";
            this.Timerbox.Size = new System.Drawing.Size(100, 25);
            this.Timerbox.TabIndex = 20;
            this.Timerbox.Text = "";
            this.Timerbox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.timerbox);
            this.Timerbox.TextChanged += new System.EventHandler(this.Timerbox_TextChanged);
            // 
            // hourbox
            // 
            this.hourbox.AutoSize = true;
            this.hourbox.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.hourbox.ForeColor = System.Drawing.SystemColors.ControlText;
            this.hourbox.Location = new System.Drawing.Point(25, 67);
            this.hourbox.Name = "hourbox";
            this.hourbox.Size = new System.Drawing.Size(65, 24);
            this.hourbox.TabIndex = 21;
            this.hourbox.Text = "Hour";
            this.hourbox.UseVisualStyleBackColor = true;
            this.hourbox.CheckedChanged += new System.EventHandler(this.Hourbox_CheckedChanged);
            this.hourbox.Click += new System.EventHandler(this.Hourbox_Click);
            this.hourbox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.hour_Click);
            // 
            // Minutebox
            // 
            this.Minutebox.AutoSize = true;
            this.Minutebox.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.Minutebox.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Minutebox.Location = new System.Drawing.Point(96, 67);
            this.Minutebox.Name = "Minutebox";
            this.Minutebox.Size = new System.Drawing.Size(79, 24);
            this.Minutebox.TabIndex = 22;
            this.Minutebox.Text = "Minute";
            this.Minutebox.UseVisualStyleBackColor = true;
            this.Minutebox.CheckedChanged += new System.EventHandler(this.Minutebox_CheckedChanged);
            this.Minutebox.Click += new System.EventHandler(this.Minutebox_Click);
            this.Minutebox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.minute_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.RosyBrown;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label8.Location = new System.Drawing.Point(416, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 22);
            this.label8.TabIndex = 36;
            this.label8.Text = "label8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.RosyBrown;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label9.Location = new System.Drawing.Point(94, 4);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 22);
            this.label9.TabIndex = 37;
            this.label9.Text = "label9";
            this.label9.Click += new System.EventHandler(this.Label9_Click);
            // 
            // savealarm
            // 
            this.savealarm.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.savealarm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.savealarm.Location = new System.Drawing.Point(16, 97);
            this.savealarm.Name = "savealarm";
            this.savealarm.Size = new System.Drawing.Size(75, 29);
            this.savealarm.TabIndex = 50;
            this.savealarm.Text = "Save";
            this.savealarm.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(15, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 20);
            this.label1.TabIndex = 49;
            this.label1.Text = "Start";
            // 
            // off
            // 
            this.off.AutoSize = true;
            this.off.BackColor = System.Drawing.SystemColors.Control;
            this.off.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.off.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.off.Location = new System.Drawing.Point(308, 75);
            this.off.Name = "off";
            this.off.Size = new System.Drawing.Size(61, 24);
            this.off.TabIndex = 48;
            this.off.Text = "OFF";
            this.off.UseVisualStyleBackColor = false;
            this.off.Click += new System.EventHandler(this.Off_Click);
            this.off.MouseClick += new System.Windows.Forms.MouseEventHandler(this.off_Click);
            // 
            // on
            // 
            this.on.AutoSize = true;
            this.on.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.on.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.on.Location = new System.Drawing.Point(308, 117);
            this.on.Name = "on";
            this.on.Size = new System.Drawing.Size(54, 24);
            this.on.TabIndex = 47;
            this.on.Text = "ON";
            this.on.UseVisualStyleBackColor = true;
            this.on.CheckedChanged += new System.EventHandler(this.On_CheckedChanged);
            this.on.Click += new System.EventHandler(this.On_Click);
            this.on.MouseClick += new System.Windows.Forms.MouseEventHandler(this.On_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(15, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 55;
            this.label2.Text = "Stop";
            // 
            // startalarm
            // 
            this.startalarm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.startalarm.Location = new System.Drawing.Point(73, 27);
            this.startalarm.Name = "startalarm";
            this.startalarm.Size = new System.Drawing.Size(160, 25);
            this.startalarm.TabIndex = 56;
            this.startalarm.Text = "";
            this.startalarm.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textboxclicked);
            this.startalarm.TextChanged += new System.EventHandler(this.Startalarm_TextChanged);
            // 
            // endalarm
            // 
            this.endalarm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.endalarm.Location = new System.Drawing.Point(73, 61);
            this.endalarm.Name = "endalarm";
            this.endalarm.Size = new System.Drawing.Size(160, 25);
            this.endalarm.TabIndex = 57;
            this.endalarm.Text = "";
            this.endalarm.MouseClick += new System.Windows.Forms.MouseEventHandler(this.stoptextbox);
            this.endalarm.TextChanged += new System.EventHandler(this.Endalarm_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.addAlarmbtn);
            this.groupBox1.Controls.Add(this.endalarm);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.savealarm);
            this.groupBox1.Controls.Add(this.startalarm);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkOrange;
            this.groupBox1.Location = new System.Drawing.Point(34, 44);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(239, 137);
            this.groupBox1.TabIndex = 60;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Alarm";
            // 
            // addAlarmbtn
            // 
            this.addAlarmbtn.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.addAlarmbtn.ForeColor = System.Drawing.SystemColors.ControlText;
            this.addAlarmbtn.Location = new System.Drawing.Point(158, 97);
            this.addAlarmbtn.Name = "addAlarmbtn";
            this.addAlarmbtn.Size = new System.Drawing.Size(75, 29);
            this.addAlarmbtn.TabIndex = 58;
            this.addAlarmbtn.Text = "Add";
            this.addAlarmbtn.UseVisualStyleBackColor = true;
            this.addAlarmbtn.Click += new System.EventHandler(this.AddAlarmbtn_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Timerbox);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.hourbox);
            this.groupBox2.Controls.Add(this.Minutebox);
            this.groupBox2.Controls.Add(this.timerSave);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.DarkOrange;
            this.groupBox2.Location = new System.Drawing.Point(407, 43);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 137);
            this.groupBox2.TabIndex = 61;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Timer";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.RosyBrown;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label3.Location = new System.Drawing.Point(6, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(666, 22);
            this.label3.TabIndex = 62;
            // 
            // slash
            // 
            this.slash.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.slash.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slash.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.slash.Location = new System.Drawing.Point(6, 156);
            this.slash.Name = "slash";
            this.slash.Size = new System.Drawing.Size(46, 43);
            this.slash.TabIndex = 78;
            this.slash.Text = "/";
            this.slash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.slash.Click += new System.EventHandler(this.Slash_Click);
            // 
            // am
            // 
            this.am.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.am.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.am.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.am.Location = new System.Drawing.Point(162, 108);
            this.am.Name = "am";
            this.am.Size = new System.Drawing.Size(98, 43);
            this.am.TabIndex = 77;
            this.am.Text = "AM";
            this.am.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.am.Click += new System.EventHandler(this.Am_Click);
            // 
            // pm
            // 
            this.pm.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pm.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pm.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pm.Location = new System.Drawing.Point(162, 59);
            this.pm.Name = "pm";
            this.pm.Size = new System.Drawing.Size(98, 43);
            this.pm.TabIndex = 76;
            this.pm.Text = "PM";
            this.pm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pm.Click += new System.EventHandler(this.Pm_Click);
            // 
            // enter
            // 
            this.enter.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.enter.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.enter.Location = new System.Drawing.Point(162, 10);
            this.enter.Name = "enter";
            this.enter.Size = new System.Drawing.Size(98, 43);
            this.enter.TabIndex = 75;
            this.enter.Text = "Enter";
            this.enter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.enter.Click += new System.EventHandler(this.Enter_Click);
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
            // dot
            // 
            this.dot.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dot.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dot.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dot.Location = new System.Drawing.Point(162, 156);
            this.dot.Name = "dot";
            this.dot.Size = new System.Drawing.Size(46, 43);
            this.dot.TabIndex = 73;
            this.dot.Text = "<";
            this.dot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dot.Click += new System.EventHandler(this.Dot_Click);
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
            this.one.Click += new System.EventHandler(this.One_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.selectType);
            this.groupBox3.Controls.Add(this.removenum);
            this.groupBox3.Controls.Add(this.addnum);
            this.groupBox3.Controls.Add(this.label5);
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
            this.groupBox3.Controls.Add(this.dot);
            this.groupBox3.Controls.Add(this.five);
            this.groupBox3.Controls.Add(this.three);
            this.groupBox3.Controls.Add(this.six);
            this.groupBox3.Controls.Add(this.enter);
            this.groupBox3.Controls.Add(this.doubledot);
            this.groupBox3.Location = new System.Drawing.Point(175, 191);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(357, 210);
            this.groupBox3.TabIndex = 79;
            this.groupBox3.TabStop = false;
            this.groupBox3.Visible = false;
            // 
            // selectType
            // 
            this.selectType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectType.FormattingEnabled = true;
            this.selectType.Items.AddRange(new object[] {
            "Hour",
            "Minute",
            "Month",
            "Year",
            "Day"});
            this.selectType.Location = new System.Drawing.Point(266, 18);
            this.selectType.Name = "selectType";
            this.selectType.Size = new System.Drawing.Size(85, 24);
            this.selectType.TabIndex = 82;
            this.selectType.Text = "Hour";
            // 
            // removenum
            // 
            this.removenum.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.removenum.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.removenum.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.removenum.Location = new System.Drawing.Point(266, 108);
            this.removenum.Name = "removenum";
            this.removenum.Size = new System.Drawing.Size(46, 43);
            this.removenum.TabIndex = 81;
            this.removenum.Text = "-1";
            this.removenum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.removenum.Click += new System.EventHandler(this.Removenum_Click);
            // 
            // addnum
            // 
            this.addnum.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.addnum.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addnum.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.addnum.Location = new System.Drawing.Point(266, 59);
            this.addnum.Name = "addnum";
            this.addnum.Size = new System.Drawing.Size(46, 43);
            this.addnum.TabIndex = 80;
            this.addnum.Text = "+1";
            this.addnum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.addnum.Click += new System.EventHandler(this.Addnum_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(214, 156);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 43);
            this.label5.TabIndex = 79;
            this.label5.Text = ">";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label5.Click += new System.EventHandler(this.Label5_Click);
            // 
            // deletetimeralarm
            // 
            this.deletetimeralarm.BackColor = System.Drawing.SystemColors.Control;
            this.deletetimeralarm.FlatAppearance.BorderSize = 0;
            this.deletetimeralarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deletetimeralarm.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.deletetimeralarm.Image = global::Home.Properties.Resources.delete;
            this.deletetimeralarm.Location = new System.Drawing.Point(89, 334);
            this.deletetimeralarm.Name = "deletetimeralarm";
            this.deletetimeralarm.Size = new System.Drawing.Size(83, 86);
            this.deletetimeralarm.TabIndex = 59;
            this.deletetimeralarm.UseVisualStyleBackColor = false;
            // 
            // canceltimer
            // 
            this.canceltimer.BackColor = System.Drawing.SystemColors.Control;
            this.canceltimer.FlatAppearance.BorderSize = 0;
            this.canceltimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.canceltimer.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.canceltimer.Image = global::Home.Properties.Resources.exit_76x7;
            this.canceltimer.Location = new System.Drawing.Point(537, 334);
            this.canceltimer.Name = "canceltimer";
            this.canceltimer.Size = new System.Drawing.Size(81, 86);
            this.canceltimer.TabIndex = 35;
            this.canceltimer.UseVisualStyleBackColor = false;
            this.canceltimer.Click += new System.EventHandler(this.Button1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.OrangeRed;
            this.label6.Location = new System.Drawing.Point(277, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 45);
            this.label6.TabIndex = 80;
            this.label6.Text = "label6";
            this.label6.Visible = false;
            // 
            // dailyalarm
            // 
            this.dailyalarm.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.dailyalarm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dailyalarm.Location = new System.Drawing.Point(283, 151);
            this.dailyalarm.Name = "dailyalarm";
            this.dailyalarm.Size = new System.Drawing.Size(110, 29);
            this.dailyalarm.TabIndex = 58;
            this.dailyalarm.Text = "Daily Alarm";
            this.dailyalarm.UseVisualStyleBackColor = true;
            // 
            // deviceannounce
            // 
            this.deviceannounce.BackColor = System.Drawing.Color.Black;
            this.deviceannounce.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deviceannounce.ForeColor = System.Drawing.Color.White;
            this.deviceannounce.Location = new System.Drawing.Point(4, 315);
            this.deviceannounce.Name = "deviceannounce";
            this.deviceannounce.Size = new System.Drawing.Size(668, 20);
            this.deviceannounce.TabIndex = 81;
            this.deviceannounce.Text = "this device will turn ON after 9 hours and turn off after 9 hours\r\n";
            this.deviceannounce.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dawlecheckbox
            // 
            this.dawlecheckbox.AutoSize = true;
            this.dawlecheckbox.Location = new System.Drawing.Point(611, 73);
            this.dawlecheckbox.Name = "dawlecheckbox";
            this.dawlecheckbox.Size = new System.Drawing.Size(56, 17);
            this.dawlecheckbox.TabIndex = 82;
            this.dawlecheckbox.Text = "Dawle";
            this.dawlecheckbox.UseVisualStyleBackColor = true;
            // 
            // motorcheckbox
            // 
            this.motorcheckbox.AutoSize = true;
            this.motorcheckbox.Location = new System.Drawing.Point(611, 107);
            this.motorcheckbox.Name = "motorcheckbox";
            this.motorcheckbox.Size = new System.Drawing.Size(53, 17);
            this.motorcheckbox.TabIndex = 83;
            this.motorcheckbox.Text = "Motor";
            this.motorcheckbox.UseVisualStyleBackColor = true;
            // 
            // solarCheckbox
            // 
            this.solarCheckbox.AutoSize = true;
            this.solarCheckbox.Location = new System.Drawing.Point(611, 140);
            this.solarCheckbox.Name = "solarCheckbox";
            this.solarCheckbox.Size = new System.Drawing.Size(50, 17);
            this.solarCheckbox.TabIndex = 84;
            this.solarCheckbox.Text = "Solar";
            this.solarCheckbox.UseVisualStyleBackColor = true;
            // 
            // editAlarm
            // 
            this.editAlarm.BackColor = System.Drawing.SystemColors.Control;
            this.editAlarm.FlatAppearance.BorderSize = 0;
            this.editAlarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editAlarm.Font = new System.Drawing.Font("Times New Roman", 13F);
            this.editAlarm.Image = global::Home.Properties.Resources.edit;
            this.editAlarm.Location = new System.Drawing.Point(320, 333);
            this.editAlarm.Name = "editAlarm";
            this.editAlarm.Size = new System.Drawing.Size(81, 86);
            this.editAlarm.TabIndex = 85;
            this.editAlarm.UseVisualStyleBackColor = false;
            this.editAlarm.Click += new System.EventHandler(this.EditAlarm_Click);
            // 
            // ControlP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(676, 423);
            this.ControlBox = false;
            this.Controls.Add(this.solarCheckbox);
            this.Controls.Add(this.motorcheckbox);
            this.Controls.Add(this.dawlecheckbox);
            this.Controls.Add(this.deviceannounce);
            this.Controls.Add(this.dailyalarm);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.deletetimeralarm);
            this.Controls.Add(this.off);
            this.Controls.Add(this.on);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.canceltimer);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.editAlarm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Location = new System.Drawing.Point(200, 0);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ControlP";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ControlP_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button timerSave;
        private System.Windows.Forms.RichTextBox Timerbox;
        private System.Windows.Forms.CheckBox hourbox;
        private System.Windows.Forms.CheckBox Minutebox;
        private System.Windows.Forms.Button canceltimer;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button savealarm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox off;
        private System.Windows.Forms.CheckBox on;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox startalarm;
        private System.Windows.Forms.RichTextBox endalarm;
        private System.Windows.Forms.Button deletetimeralarm;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label slash;
        private System.Windows.Forms.Label am;
        private System.Windows.Forms.Label pm;
        private System.Windows.Forms.Label enter;
        private System.Windows.Forms.Label doubledot;
        private System.Windows.Forms.Label dot;
        private System.Windows.Forms.Label zero;
        private System.Windows.Forms.Label nine;
        private System.Windows.Forms.Label eight;
        private System.Windows.Forms.Label seven;
        private System.Windows.Forms.Label six;
        private System.Windows.Forms.Label five;
        private System.Windows.Forms.Label four;
        private System.Windows.Forms.Label three;
        private System.Windows.Forms.Label two;
        private System.Windows.Forms.Label one;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button dailyalarm;
        private System.Windows.Forms.Label deviceannounce;
        private System.Windows.Forms.Button addAlarmbtn;
        private System.Windows.Forms.ComboBox selectType;
        private System.Windows.Forms.Label removenum;
        private System.Windows.Forms.Label addnum;
        private System.Windows.Forms.CheckBox dawlecheckbox;
        private System.Windows.Forms.CheckBox motorcheckbox;
        private System.Windows.Forms.CheckBox solarCheckbox;
        private System.Windows.Forms.Button editAlarm;
    }
}