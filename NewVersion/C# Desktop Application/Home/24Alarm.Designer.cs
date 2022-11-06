namespace Home
{
    partial class _24Alarm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.deviceNameCombo = new System.Windows.Forms.ComboBox();
            this.AlarmIDCombo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.HourStarttime = new System.Windows.Forms.TextBox();
            this.MinuteStarttime = new System.Windows.Forms.TextBox();
            this.MinuteEndTime = new System.Windows.Forms.TextBox();
            this.HourEndTime = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.Dawlecheckbox = new System.Windows.Forms.CheckBox();
            this.MotorCheckbox = new System.Windows.Forms.CheckBox();
            this.solarCheckbox = new System.Windows.Forms.CheckBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            this.AlarmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Enddatetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AlarmID,
            this.StartDateTime,
            this.Enddatetime,
            this.Status,
            this.StartStatus,
            this.EndStatus,
            this.Mode});
            this.dataGridView1.Location = new System.Drawing.Point(12, 10);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(654, 239);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = global::Home.Properties.Resources.exit_76x7;
            this.label1.Location = new System.Drawing.Point(683, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 76);
            this.label1.TabIndex = 1;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // deviceNameCombo
            // 
            this.deviceNameCombo.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deviceNameCombo.FormattingEnabled = true;
            this.deviceNameCombo.Location = new System.Drawing.Point(12, 266);
            this.deviceNameCombo.Name = "deviceNameCombo";
            this.deviceNameCombo.Size = new System.Drawing.Size(121, 25);
            this.deviceNameCombo.TabIndex = 2;
            this.deviceNameCombo.SelectedIndexChanged += new System.EventHandler(this.ComboBox1_SelectedIndexChanged);
            // 
            // AlarmIDCombo
            // 
            this.AlarmIDCombo.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AlarmIDCombo.FormattingEnabled = true;
            this.AlarmIDCombo.Location = new System.Drawing.Point(166, 266);
            this.AlarmIDCombo.Name = "AlarmIDCombo";
            this.AlarmIDCombo.Size = new System.Drawing.Size(121, 25);
            this.AlarmIDCombo.TabIndex = 6;
            this.AlarmIDCombo.SelectedIndexChanged += new System.EventHandler(this.AlarmIDCombo_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Start Date-Time";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "End Date-Time";
            // 
            // HourStarttime
            // 
            this.HourStarttime.Location = new System.Drawing.Point(116, 30);
            this.HourStarttime.Name = "HourStarttime";
            this.HourStarttime.Size = new System.Drawing.Size(31, 20);
            this.HourStarttime.TabIndex = 9;
            // 
            // MinuteStarttime
            // 
            this.MinuteStarttime.Location = new System.Drawing.Point(164, 30);
            this.MinuteStarttime.Name = "MinuteStarttime";
            this.MinuteStarttime.Size = new System.Drawing.Size(30, 20);
            this.MinuteStarttime.TabIndex = 10;
            // 
            // MinuteEndTime
            // 
            this.MinuteEndTime.Location = new System.Drawing.Point(164, 70);
            this.MinuteEndTime.Name = "MinuteEndTime";
            this.MinuteEndTime.Size = new System.Drawing.Size(30, 20);
            this.MinuteEndTime.TabIndex = 12;
            // 
            // HourEndTime
            // 
            this.HourEndTime.Location = new System.Drawing.Point(116, 70);
            this.HourEndTime.Name = "HourEndTime";
            this.HourEndTime.Size = new System.Drawing.Size(31, 20);
            this.HourEndTime.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(120, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(18, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "H";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(168, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(20, 17);
            this.label5.TabIndex = 14;
            this.label5.Text = "M";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(222, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Alarm Status";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(335, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Start Status";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(441, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "End Status";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(584, 11);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 16);
            this.label9.TabIndex = 18;
            this.label9.Text = "Mode";
            // 
            // label10
            // 
            this.label10.Image = global::Home.Properties.Resources.DisableEdited;
            this.label10.Location = new System.Drawing.Point(229, 44);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(67, 46);
            this.label10.TabIndex = 19;
            this.label10.Text = "ON";
            this.label10.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label10.Click += new System.EventHandler(this.Label10_Click);
            // 
            // label11
            // 
            this.label11.Image = global::Home.Properties.Resources.off50x23;
            this.label11.Location = new System.Drawing.Point(335, 44);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 46);
            this.label11.TabIndex = 20;
            this.label11.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label11.Click += new System.EventHandler(this.Label11_Click);
            // 
            // label12
            // 
            this.label12.Image = global::Home.Properties.Resources.off50x23;
            this.label12.Location = new System.Drawing.Point(441, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 46);
            this.label12.TabIndex = 21;
            this.label12.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label12.Click += new System.EventHandler(this.Label12_Click);
            // 
            // Dawlecheckbox
            // 
            this.Dawlecheckbox.AutoSize = true;
            this.Dawlecheckbox.Location = new System.Drawing.Point(548, 44);
            this.Dawlecheckbox.Name = "Dawlecheckbox";
            this.Dawlecheckbox.Size = new System.Drawing.Size(56, 17);
            this.Dawlecheckbox.TabIndex = 22;
            this.Dawlecheckbox.Text = "Dawle";
            this.Dawlecheckbox.UseVisualStyleBackColor = true;
            this.Dawlecheckbox.Click += new System.EventHandler(this.Dawlecheckbox_Click);
            // 
            // MotorCheckbox
            // 
            this.MotorCheckbox.AutoSize = true;
            this.MotorCheckbox.Location = new System.Drawing.Point(548, 73);
            this.MotorCheckbox.Name = "MotorCheckbox";
            this.MotorCheckbox.Size = new System.Drawing.Size(53, 17);
            this.MotorCheckbox.TabIndex = 23;
            this.MotorCheckbox.Text = "Motor";
            this.MotorCheckbox.UseVisualStyleBackColor = true;
            this.MotorCheckbox.Click += new System.EventHandler(this.MotorCheckbox_Click);
            // 
            // solarCheckbox
            // 
            this.solarCheckbox.AutoSize = true;
            this.solarCheckbox.Location = new System.Drawing.Point(548, 99);
            this.solarCheckbox.Name = "solarCheckbox";
            this.solarCheckbox.Size = new System.Drawing.Size(50, 17);
            this.solarCheckbox.TabIndex = 24;
            this.solarCheckbox.Text = "Solar";
            this.solarCheckbox.UseVisualStyleBackColor = true;
            this.solarCheckbox.Click += new System.EventHandler(this.SolarCheckbox_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(116, 99);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(31, 23);
            this.button3.TabIndex = 25;
            this.button3.Text = "+1";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.Button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(163, 99);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(31, 23);
            this.button4.TabIndex = 26;
            this.button4.Text = "-1";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.Button4_Click);
            // 
            // savebtn
            // 
            this.savebtn.FlatAppearance.BorderSize = 0;
            this.savebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.savebtn.Image = global::Home.Properties.Resources.saveimage1;
            this.savebtn.Location = new System.Drawing.Point(678, 365);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(85, 84);
            this.savebtn.TabIndex = 96;
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.Savebtn_Click);
            // 
            // AlarmID
            // 
            this.AlarmID.HeaderText = "Alarm ID";
            this.AlarmID.Name = "AlarmID";
            this.AlarmID.Width = 50;
            // 
            // StartDateTime
            // 
            this.StartDateTime.HeaderText = "Start Date-Time";
            this.StartDateTime.Name = "StartDateTime";
            this.StartDateTime.ReadOnly = true;
            // 
            // Enddatetime
            // 
            this.Enddatetime.HeaderText = "End Date-Time";
            this.Enddatetime.Name = "Enddatetime";
            this.Enddatetime.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.HeaderText = "Alarm Status";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // StartStatus
            // 
            this.StartStatus.HeaderText = "Start Status";
            this.StartStatus.Name = "StartStatus";
            this.StartStatus.ReadOnly = true;
            // 
            // EndStatus
            // 
            this.EndStatus.HeaderText = "End Status";
            this.EndStatus.Name = "EndStatus";
            this.EndStatus.ReadOnly = true;
            // 
            // Mode
            // 
            this.Mode.HeaderText = "Mode";
            this.Mode.Name = "Mode";
            this.Mode.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.MinuteStarttime);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.HourStarttime);
            this.groupBox1.Controls.Add(this.solarCheckbox);
            this.groupBox1.Controls.Add(this.HourEndTime);
            this.groupBox1.Controls.Add(this.MotorCheckbox);
            this.groupBox1.Controls.Add(this.MinuteEndTime);
            this.groupBox1.Controls.Add(this.Dawlecheckbox);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Location = new System.Drawing.Point(9, 304);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(657, 125);
            this.groupBox1.TabIndex = 97;
            this.groupBox1.TabStop = false;
            // 
            // _24Alarm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 451);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.AlarmIDCombo);
            this.Controls.Add(this.deviceNameCombo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "_24Alarm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "_24Alarm";
            this.Load += new System.EventHandler(this._24Alarm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox deviceNameCombo;
        private System.Windows.Forms.ComboBox AlarmIDCombo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox HourStarttime;
        private System.Windows.Forms.TextBox MinuteStarttime;
        private System.Windows.Forms.TextBox MinuteEndTime;
        private System.Windows.Forms.TextBox HourEndTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.CheckBox Dawlecheckbox;
        private System.Windows.Forms.CheckBox MotorCheckbox;
        private System.Windows.Forms.CheckBox solarCheckbox;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlarmID;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn Enddatetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mode;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}