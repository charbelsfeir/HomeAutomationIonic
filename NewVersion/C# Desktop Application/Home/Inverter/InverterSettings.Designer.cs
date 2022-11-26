namespace Home
{
    partial class InverterSettings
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.exitlabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ComboBoxChargeSource = new System.Windows.Forms.ComboBox();
            this.ApplyChargeSource = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.secondaply = new System.Windows.Forms.Button();
            this.maxchargeCurrentCombo = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.DisbaleinvCon = new System.Windows.Forms.Button();
            this.soundbtn = new System.Windows.Forms.Button();
            this.soundtextbox = new System.Windows.Forms.TextBox();
            this.ratetext = new System.Windows.Forms.TextBox();
            this.volumetext = new System.Windows.Forms.TextBox();
            this.saveSoundsettings = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.notificationmsg = new System.Windows.Forms.TextBox();
            this.sendnotificationbtn = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.notificationtitle = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(26, 318);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 23);
            this.textBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(26, 362);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Custom Send";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(131, 322);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Received : ";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(199, 318);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(508, 82);
            this.label2.TabIndex = 3;
            this.label2.Text = "ssssss";
            this.label2.Click += new System.EventHandler(this.Label2_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(719, 142);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 4;
            this.button2.Text = "Enable";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(154, 406);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 5;
            this.button3.Text = "Message";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.Button3_Click);
            // 
            // exitlabel
            // 
            this.exitlabel.Image = global::Home.Properties.Resources.exit_76x7;
            this.exitlabel.Location = new System.Drawing.Point(713, 322);
            this.exitlabel.Name = "exitlabel";
            this.exitlabel.Size = new System.Drawing.Size(81, 80);
            this.exitlabel.TabIndex = 6;
            this.exitlabel.Click += new System.EventHandler(this.Exitlabel_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 17);
            this.label3.TabIndex = 7;
            this.label3.Text = "Charger source priority";
            // 
            // ComboBoxChargeSource
            // 
            this.ComboBoxChargeSource.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBoxChargeSource.FormattingEnabled = true;
            this.ComboBoxChargeSource.Location = new System.Drawing.Point(162, 37);
            this.ComboBoxChargeSource.Name = "ComboBoxChargeSource";
            this.ComboBoxChargeSource.Size = new System.Drawing.Size(121, 25);
            this.ComboBoxChargeSource.TabIndex = 8;
            // 
            // ApplyChargeSource
            // 
            this.ApplyChargeSource.Location = new System.Drawing.Point(302, 37);
            this.ApplyChargeSource.Name = "ApplyChargeSource";
            this.ApplyChargeSource.Size = new System.Drawing.Size(75, 23);
            this.ApplyChargeSource.TabIndex = 9;
            this.ApplyChargeSource.Text = "Apply";
            this.ApplyChargeSource.UseVisualStyleBackColor = true;
            this.ApplyChargeSource.Click += new System.EventHandler(this.ApplyChargeSource_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(713, 34);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 10;
            this.button4.Text = "Keyboard";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.Button4_Click);
            // 
            // secondaply
            // 
            this.secondaply.Location = new System.Drawing.Point(302, 86);
            this.secondaply.Name = "secondaply";
            this.secondaply.Size = new System.Drawing.Size(75, 23);
            this.secondaply.TabIndex = 12;
            this.secondaply.Text = "Apply";
            this.secondaply.UseVisualStyleBackColor = true;
            this.secondaply.Click += new System.EventHandler(this.Secondaply_Click);
            // 
            // maxchargeCurrentCombo
            // 
            this.maxchargeCurrentCombo.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxchargeCurrentCombo.FormattingEnabled = true;
            this.maxchargeCurrentCombo.Location = new System.Drawing.Point(162, 86);
            this.maxchargeCurrentCombo.Name = "maxchargeCurrentCombo";
            this.maxchargeCurrentCombo.Size = new System.Drawing.Size(121, 25);
            this.maxchargeCurrentCombo.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 89);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "Max Charging Current";
            // 
            // DisbaleinvCon
            // 
            this.DisbaleinvCon.Location = new System.Drawing.Point(719, 86);
            this.DisbaleinvCon.Name = "DisbaleinvCon";
            this.DisbaleinvCon.Size = new System.Drawing.Size(75, 23);
            this.DisbaleinvCon.TabIndex = 14;
            this.DisbaleinvCon.Text = "Disbale";
            this.DisbaleinvCon.UseVisualStyleBackColor = true;
            this.DisbaleinvCon.Click += new System.EventHandler(this.DisbaleinvCon_Click);
            // 
            // soundbtn
            // 
            this.soundbtn.Location = new System.Drawing.Point(477, 34);
            this.soundbtn.Name = "soundbtn";
            this.soundbtn.Size = new System.Drawing.Size(75, 23);
            this.soundbtn.TabIndex = 15;
            this.soundbtn.Text = "Sound";
            this.soundbtn.UseVisualStyleBackColor = true;
            this.soundbtn.Click += new System.EventHandler(this.Soundbtn_Click);
            // 
            // soundtextbox
            // 
            this.soundtextbox.Location = new System.Drawing.Point(466, 71);
            this.soundtextbox.Name = "soundtextbox";
            this.soundtextbox.Size = new System.Drawing.Size(100, 20);
            this.soundtextbox.TabIndex = 16;
            // 
            // ratetext
            // 
            this.ratetext.Location = new System.Drawing.Point(466, 115);
            this.ratetext.Name = "ratetext";
            this.ratetext.Size = new System.Drawing.Size(29, 20);
            this.ratetext.TabIndex = 17;
            this.ratetext.Text = "8";
            // 
            // volumetext
            // 
            this.volumetext.Location = new System.Drawing.Point(537, 115);
            this.volumetext.Name = "volumetext";
            this.volumetext.Size = new System.Drawing.Size(29, 20);
            this.volumetext.TabIndex = 18;
            this.volumetext.Text = "100";
            // 
            // saveSoundsettings
            // 
            this.saveSoundsettings.Location = new System.Drawing.Point(477, 142);
            this.saveSoundsettings.Name = "saveSoundsettings";
            this.saveSoundsettings.Size = new System.Drawing.Size(75, 23);
            this.saveSoundsettings.TabIndex = 19;
            this.saveSoundsettings.Text = "Save";
            this.saveSoundsettings.UseVisualStyleBackColor = true;
            this.saveSoundsettings.Click += new System.EventHandler(this.SaveSoundsettings_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 21);
            this.label5.TabIndex = 20;
            this.label5.Text = "Notification ";
            // 
            // notificationmsg
            // 
            this.notificationmsg.Location = new System.Drawing.Point(162, 259);
            this.notificationmsg.Name = "notificationmsg";
            this.notificationmsg.Size = new System.Drawing.Size(100, 20);
            this.notificationmsg.TabIndex = 21;
            // 
            // sendnotificationbtn
            // 
            this.sendnotificationbtn.Location = new System.Drawing.Point(302, 258);
            this.sendnotificationbtn.Name = "sendnotificationbtn";
            this.sendnotificationbtn.Size = new System.Drawing.Size(75, 23);
            this.sendnotificationbtn.TabIndex = 22;
            this.sendnotificationbtn.Text = "Send";
            this.sendnotificationbtn.UseVisualStyleBackColor = true;
            this.sendnotificationbtn.Click += new System.EventHandler(this.Sendnotificationbtn_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 218);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 21);
            this.label6.TabIndex = 23;
            this.label6.Text = "Notification title";
            // 
            // notificationtitle
            // 
            this.notificationtitle.Location = new System.Drawing.Point(162, 220);
            this.notificationtitle.Name = "notificationtitle";
            this.notificationtitle.Size = new System.Drawing.Size(100, 20);
            this.notificationtitle.TabIndex = 24;
            // 
            // InverterSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.notificationtitle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.sendnotificationbtn);
            this.Controls.Add(this.notificationmsg);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.saveSoundsettings);
            this.Controls.Add(this.volumetext);
            this.Controls.Add(this.ratetext);
            this.Controls.Add(this.soundtextbox);
            this.Controls.Add(this.soundbtn);
            this.Controls.Add(this.DisbaleinvCon);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.secondaply);
            this.Controls.Add(this.maxchargeCurrentCombo);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.ApplyChargeSource);
            this.Controls.Add(this.ComboBoxChargeSource);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.exitlabel);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InverterSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InverterSettings";
            this.Load += new System.EventHandler(this.InverterSettings_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label exitlabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ComboBoxChargeSource;
        private System.Windows.Forms.Button ApplyChargeSource;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button secondaply;
        private System.Windows.Forms.ComboBox maxchargeCurrentCombo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button DisbaleinvCon;
        private System.Windows.Forms.Button soundbtn;
        private System.Windows.Forms.TextBox soundtextbox;
        private System.Windows.Forms.TextBox ratetext;
        private System.Windows.Forms.TextBox volumetext;
        private System.Windows.Forms.Button saveSoundsettings;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox notificationmsg;
        private System.Windows.Forms.Button sendnotificationbtn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox notificationtitle;
    }
}