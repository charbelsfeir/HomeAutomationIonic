namespace Home
{
    partial class Displayform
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
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.voltage = new System.Windows.Forms.Label();
            this.ampere = new System.Windows.Forms.Label();
            this.power = new System.Windows.Forms.Label();
            this.heatertemp = new System.Windows.Forms.Label();
            this.housetemp = new System.Windows.Forms.Label();
            this.solarlimit = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.moteurlimitnum = new System.Windows.Forms.Label();
            this.dawlelimitnum = new System.Windows.Forms.Label();
            this.heaterlimitnum = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label29 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label7.Location = new System.Drawing.Point(253, 82);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(181, 22);
            this.label7.TabIndex = 40;
            this.label7.Text = "Solar Limit               :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(6, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 22);
            this.label6.TabIndex = 39;
            this.label6.Text = "Voltage            :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(5, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 22);
            this.label5.TabIndex = 38;
            this.label5.Text = "Power             :";
            this.label5.Click += new System.EventHandler(this.Label5_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(253, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(180, 22);
            this.label3.TabIndex = 37;
            this.label3.Text = "House Temperature  :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(6, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 22);
            this.label2.TabIndex = 36;
            this.label2.Text = "Total Ampere  :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15F);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(253, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 22);
            this.label1.TabIndex = 35;
            this.label1.Text = "Heater Temperature :";
            // 
            // voltage
            // 
            this.voltage.AutoSize = true;
            this.voltage.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.voltage.ForeColor = System.Drawing.SystemColors.ControlText;
            this.voltage.Location = new System.Drawing.Point(148, 27);
            this.voltage.Name = "voltage";
            this.voltage.Size = new System.Drawing.Size(40, 23);
            this.voltage.TabIndex = 55;
            this.voltage.Text = "233";
            this.voltage.Click += new System.EventHandler(this.Label8_Click);
            // 
            // ampere
            // 
            this.ampere.AutoSize = true;
            this.ampere.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.ampere.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ampere.Location = new System.Drawing.Point(148, 55);
            this.ampere.Name = "ampere";
            this.ampere.Size = new System.Drawing.Size(45, 23);
            this.ampere.TabIndex = 56;
            this.ampere.Text = "23.3";
            // 
            // power
            // 
            this.power.AutoSize = true;
            this.power.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.power.ForeColor = System.Drawing.SystemColors.ControlText;
            this.power.Location = new System.Drawing.Point(148, 84);
            this.power.Name = "power";
            this.power.Size = new System.Drawing.Size(45, 23);
            this.power.TabIndex = 57;
            this.power.Text = "23.3";
            // 
            // heatertemp
            // 
            this.heatertemp.AutoSize = true;
            this.heatertemp.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.heatertemp.ForeColor = System.Drawing.SystemColors.ControlText;
            this.heatertemp.Location = new System.Drawing.Point(439, 26);
            this.heatertemp.Name = "heatertemp";
            this.heatertemp.Size = new System.Drawing.Size(30, 23);
            this.heatertemp.TabIndex = 58;
            this.heatertemp.Text = "23";
            // 
            // housetemp
            // 
            this.housetemp.AutoSize = true;
            this.housetemp.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.housetemp.ForeColor = System.Drawing.SystemColors.ControlText;
            this.housetemp.Location = new System.Drawing.Point(439, 54);
            this.housetemp.Name = "housetemp";
            this.housetemp.Size = new System.Drawing.Size(30, 23);
            this.housetemp.TabIndex = 59;
            this.housetemp.Text = "23";
            // 
            // solarlimit
            // 
            this.solarlimit.AutoSize = true;
            this.solarlimit.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.solarlimit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.solarlimit.Location = new System.Drawing.Point(439, 81);
            this.solarlimit.Name = "solarlimit";
            this.solarlimit.Size = new System.Drawing.Size(30, 23);
            this.solarlimit.TabIndex = 60;
            this.solarlimit.Text = "23";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.Red;
            this.label14.Location = new System.Drawing.Point(194, 27);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(24, 23);
            this.label14.TabIndex = 61;
            this.label14.Text = "V";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.Location = new System.Drawing.Point(194, 56);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(24, 23);
            this.label15.TabIndex = 62;
            this.label15.Text = "A";
            this.label15.Click += new System.EventHandler(this.Label15_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.Red;
            this.label16.Location = new System.Drawing.Point(194, 84);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(29, 23);
            this.label16.TabIndex = 63;
            this.label16.Text = "W";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.Red;
            this.label17.Location = new System.Drawing.Point(479, 82);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(24, 23);
            this.label17.TabIndex = 66;
            this.label17.Text = "A";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.Color.Red;
            this.label18.Location = new System.Drawing.Point(475, 54);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(32, 23);
            this.label18.TabIndex = 65;
            this.label18.Text = "°C";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.Red;
            this.label19.Location = new System.Drawing.Point(475, 25);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(32, 23);
            this.label19.TabIndex = 64;
            this.label19.Text = "°C";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label20.Location = new System.Drawing.Point(6, 89);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(128, 22);
            this.label20.TabIndex = 69;
            this.label20.Text = "Heater Temp  :";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label21.Location = new System.Drawing.Point(6, 58);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(126, 22);
            this.label21.TabIndex = 68;
            this.label21.Text = "Dawle Limit  :";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label22.Location = new System.Drawing.Point(6, 29);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(125, 22);
            this.label22.TabIndex = 67;
            this.label22.Text = "Moteur Limit :";
            // 
            // moteurlimitnum
            // 
            this.moteurlimitnum.AutoSize = true;
            this.moteurlimitnum.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.moteurlimitnum.ForeColor = System.Drawing.SystemColors.ControlText;
            this.moteurlimitnum.Location = new System.Drawing.Point(140, 28);
            this.moteurlimitnum.Name = "moteurlimitnum";
            this.moteurlimitnum.Size = new System.Drawing.Size(55, 23);
            this.moteurlimitnum.TabIndex = 70;
            this.moteurlimitnum.Text = "44.44";
            // 
            // dawlelimitnum
            // 
            this.dawlelimitnum.AutoSize = true;
            this.dawlelimitnum.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.dawlelimitnum.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dawlelimitnum.Location = new System.Drawing.Point(140, 55);
            this.dawlelimitnum.Name = "dawlelimitnum";
            this.dawlelimitnum.Size = new System.Drawing.Size(55, 23);
            this.dawlelimitnum.TabIndex = 71;
            this.dawlelimitnum.Text = "44.44";
            // 
            // heaterlimitnum
            // 
            this.heaterlimitnum.AutoSize = true;
            this.heaterlimitnum.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.heaterlimitnum.ForeColor = System.Drawing.SystemColors.ControlText;
            this.heaterlimitnum.Location = new System.Drawing.Point(150, 88);
            this.heaterlimitnum.Name = "heaterlimitnum";
            this.heaterlimitnum.Size = new System.Drawing.Size(30, 23);
            this.heaterlimitnum.TabIndex = 72;
            this.heaterlimitnum.Text = "60";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.Red;
            this.label26.Location = new System.Drawing.Point(183, 88);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(32, 23);
            this.label26.TabIndex = 73;
            this.label26.Text = "°C";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.Red;
            this.label27.Location = new System.Drawing.Point(191, 29);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(24, 23);
            this.label27.TabIndex = 74;
            this.label27.Text = "A";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.label28.ForeColor = System.Drawing.Color.Red;
            this.label28.Location = new System.Drawing.Point(191, 58);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(24, 23);
            this.label28.TabIndex = 75;
            this.label28.Text = "A";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.label28);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.label27);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.label26);
            this.groupBox1.Controls.Add(this.moteurlimitnum);
            this.groupBox1.Controls.Add(this.heaterlimitnum);
            this.groupBox1.Controls.Add(this.dawlelimitnum);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Orange;
            this.groupBox1.Location = new System.Drawing.Point(645, 48);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(223, 126);
            this.groupBox1.TabIndex = 76;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Current Limit";
            this.groupBox1.Enter += new System.EventHandler(this.GroupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.voltage);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.ampere);
            this.groupBox2.Controls.Add(this.solarlimit);
            this.groupBox2.Controls.Add(this.power);
            this.groupBox2.Controls.Add(this.housetemp);
            this.groupBox2.Controls.Add(this.heatertemp);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Orange;
            this.groupBox2.Location = new System.Drawing.Point(34, 48);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(518, 126);
            this.groupBox2.TabIndex = 77;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Display Value";
            this.groupBox2.Enter += new System.EventHandler(this.GroupBox2_Enter);
            // 
            // label29
            // 
            this.label29.BackColor = System.Drawing.Color.RosyBrown;
            this.label29.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(6, 5);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(869, 31);
            this.label29.TabIndex = 78;
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.BackColor = System.Drawing.Color.Tomato;
            this.label24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label24.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(572, 82);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(43, 19);
            this.label24.TabIndex = 79;
            this.label24.Text = "Timer";
            this.label24.Click += new System.EventHandler(this.Label24_Click_1);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.BackColor = System.Drawing.Color.LightSeaGreen;
            this.label25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label25.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(572, 48);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(46, 19);
            this.label25.TabIndex = 80;
            this.label25.Text = "Alarm";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.DarkOrange;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(559, 117);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 19);
            this.label8.TabIndex = 81;
            this.label8.Text = "Daily Alarm";
            // 
            // button1
            // 
            this.button1.AutoSize = true;
            this.button1.BackColor = System.Drawing.Color.RosyBrown;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(843, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(33, 31);
            this.button1.TabIndex = 82;
            this.button1.Text = "X";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.button1.Click += new System.EventHandler(this.Button1_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Lime;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(559, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 19);
            this.label4.TabIndex = 83;
            this.label4.Text = "24H Timer";
            // 
            // Displayform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(883, 401);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label29);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Displayform";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Displayform_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label voltage;
        private System.Windows.Forms.Label ampere;
        private System.Windows.Forms.Label power;
        private System.Windows.Forms.Label heatertemp;
        private System.Windows.Forms.Label housetemp;
        private System.Windows.Forms.Label solarlimit;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label moteurlimitnum;
        private System.Windows.Forms.Label dawlelimitnum;
        private System.Windows.Forms.Label heaterlimitnum;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label button1;
        private System.Windows.Forms.Label label4;
    }
}