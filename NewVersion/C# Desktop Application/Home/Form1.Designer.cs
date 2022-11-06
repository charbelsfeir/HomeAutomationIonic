namespace Home
{
    partial class Form1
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
            this.deviceNameCombo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TimerTypeCombo = new System.Windows.Forms.ComboBox();
            this.StartDateBox = new System.Windows.Forms.TextBox();
            this.EndDateBox = new System.Windows.Forms.TextBox();
            this.ModeLabel = new System.Windows.Forms.Label();
            this.SolarCheckbox = new System.Windows.Forms.CheckBox();
            this.MotorCheckbox = new System.Windows.Forms.CheckBox();
            this.DawleCheckbox = new System.Windows.Forms.CheckBox();
            this.onedaybox = new System.Windows.Forms.CheckBox();
            this.SelectAllbox = new System.Windows.Forms.CheckBox();
            this.SundayBox = new System.Windows.Forms.CheckBox();
            this.Saturdaybox = new System.Windows.Forms.CheckBox();
            this.Fridaybox = new System.Windows.Forms.CheckBox();
            this.Thursdaybox = new System.Windows.Forms.CheckBox();
            this.WednesdayBox = new System.Windows.Forms.CheckBox();
            this.Tuesdaybox = new System.Windows.Forms.CheckBox();
            this.Mondaybox = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.OFFCheckbox = new System.Windows.Forms.CheckBox();
            this.ONCheckbox = new System.Windows.Forms.CheckBox();
            this.dailyOptiongroupbox = new System.Windows.Forms.GroupBox();
            this.EndDateLabel = new System.Windows.Forms.Label();
            this.StartDateLabel = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.addNum = new System.Windows.Forms.Button();
            this.RemoveNum = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.AlarmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Enddatetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.dailyOptiongroupbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // deviceNameCombo
            // 
            this.deviceNameCombo.FormattingEnabled = true;
            this.deviceNameCombo.Location = new System.Drawing.Point(133, 34);
            this.deviceNameCombo.Name = "deviceNameCombo";
            this.deviceNameCombo.Size = new System.Drawing.Size(121, 21);
            this.deviceNameCombo.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Device Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Timer Type";
            // 
            // TimerTypeCombo
            // 
            this.TimerTypeCombo.FormattingEnabled = true;
            this.TimerTypeCombo.Location = new System.Drawing.Point(133, 81);
            this.TimerTypeCombo.Name = "TimerTypeCombo";
            this.TimerTypeCombo.Size = new System.Drawing.Size(121, 21);
            this.TimerTypeCombo.TabIndex = 3;
            this.TimerTypeCombo.SelectedIndexChanged += new System.EventHandler(this.TimerTypeCombo_SelectedIndexChanged);
            // 
            // StartDateBox
            // 
            this.StartDateBox.Location = new System.Drawing.Point(28, 234);
            this.StartDateBox.Name = "StartDateBox";
            this.StartDateBox.Size = new System.Drawing.Size(100, 20);
            this.StartDateBox.TabIndex = 6;
            // 
            // EndDateBox
            // 
            this.EndDateBox.Location = new System.Drawing.Point(172, 234);
            this.EndDateBox.Name = "EndDateBox";
            this.EndDateBox.Size = new System.Drawing.Size(100, 20);
            this.EndDateBox.TabIndex = 7;
            // 
            // ModeLabel
            // 
            this.ModeLabel.AutoSize = true;
            this.ModeLabel.Location = new System.Drawing.Point(25, 173);
            this.ModeLabel.Name = "ModeLabel";
            this.ModeLabel.Size = new System.Drawing.Size(40, 13);
            this.ModeLabel.TabIndex = 10;
            this.ModeLabel.Text = "Mode :";
            // 
            // SolarCheckbox
            // 
            this.SolarCheckbox.AutoSize = true;
            this.SolarCheckbox.Location = new System.Drawing.Point(79, 173);
            this.SolarCheckbox.Name = "SolarCheckbox";
            this.SolarCheckbox.Size = new System.Drawing.Size(50, 17);
            this.SolarCheckbox.TabIndex = 11;
            this.SolarCheckbox.Text = "Solar";
            this.SolarCheckbox.UseVisualStyleBackColor = true;
            // 
            // MotorCheckbox
            // 
            this.MotorCheckbox.AutoSize = true;
            this.MotorCheckbox.Location = new System.Drawing.Point(139, 172);
            this.MotorCheckbox.Name = "MotorCheckbox";
            this.MotorCheckbox.Size = new System.Drawing.Size(53, 17);
            this.MotorCheckbox.TabIndex = 12;
            this.MotorCheckbox.Text = "Motor";
            this.MotorCheckbox.UseVisualStyleBackColor = true;
            // 
            // DawleCheckbox
            // 
            this.DawleCheckbox.AutoSize = true;
            this.DawleCheckbox.Location = new System.Drawing.Point(209, 173);
            this.DawleCheckbox.Name = "DawleCheckbox";
            this.DawleCheckbox.Size = new System.Drawing.Size(56, 17);
            this.DawleCheckbox.TabIndex = 13;
            this.DawleCheckbox.Text = "Dawle";
            this.DawleCheckbox.UseVisualStyleBackColor = true;
            // 
            // onedaybox
            // 
            this.onedaybox.AutoSize = true;
            this.onedaybox.Location = new System.Drawing.Point(6, 84);
            this.onedaybox.Name = "onedaybox";
            this.onedaybox.Size = new System.Drawing.Size(96, 17);
            this.onedaybox.TabIndex = 106;
            this.onedaybox.Text = "One Time Only";
            this.onedaybox.UseVisualStyleBackColor = true;
            // 
            // SelectAllbox
            // 
            this.SelectAllbox.AutoSize = true;
            this.SelectAllbox.Location = new System.Drawing.Point(241, 52);
            this.SelectAllbox.Name = "SelectAllbox";
            this.SelectAllbox.Size = new System.Drawing.Size(75, 17);
            this.SelectAllbox.TabIndex = 105;
            this.SelectAllbox.Text = "Every-Day";
            this.SelectAllbox.UseVisualStyleBackColor = true;
            // 
            // SundayBox
            // 
            this.SundayBox.AutoSize = true;
            this.SundayBox.Location = new System.Drawing.Point(241, 19);
            this.SundayBox.Name = "SundayBox";
            this.SundayBox.Size = new System.Drawing.Size(62, 17);
            this.SundayBox.TabIndex = 104;
            this.SundayBox.Text = "Sunday";
            this.SundayBox.UseVisualStyleBackColor = true;
            // 
            // Saturdaybox
            // 
            this.Saturdaybox.AutoSize = true;
            this.Saturdaybox.Location = new System.Drawing.Point(167, 52);
            this.Saturdaybox.Name = "Saturdaybox";
            this.Saturdaybox.Size = new System.Drawing.Size(68, 17);
            this.Saturdaybox.TabIndex = 103;
            this.Saturdaybox.Text = "Saturday";
            this.Saturdaybox.UseVisualStyleBackColor = true;
            // 
            // Fridaybox
            // 
            this.Fridaybox.AutoSize = true;
            this.Fridaybox.Location = new System.Drawing.Point(167, 19);
            this.Fridaybox.Name = "Fridaybox";
            this.Fridaybox.Size = new System.Drawing.Size(54, 17);
            this.Fridaybox.TabIndex = 102;
            this.Fridaybox.Text = "Friday";
            this.Fridaybox.UseVisualStyleBackColor = true;
            // 
            // Thursdaybox
            // 
            this.Thursdaybox.AutoSize = true;
            this.Thursdaybox.Location = new System.Drawing.Point(76, 52);
            this.Thursdaybox.Name = "Thursdaybox";
            this.Thursdaybox.Size = new System.Drawing.Size(70, 17);
            this.Thursdaybox.TabIndex = 101;
            this.Thursdaybox.Text = "Thursday";
            this.Thursdaybox.UseVisualStyleBackColor = true;
            // 
            // WednesdayBox
            // 
            this.WednesdayBox.AutoSize = true;
            this.WednesdayBox.Location = new System.Drawing.Point(76, 19);
            this.WednesdayBox.Name = "WednesdayBox";
            this.WednesdayBox.Size = new System.Drawing.Size(83, 17);
            this.WednesdayBox.TabIndex = 100;
            this.WednesdayBox.Text = "Wednesday";
            this.WednesdayBox.UseVisualStyleBackColor = true;
            // 
            // Tuesdaybox
            // 
            this.Tuesdaybox.AutoSize = true;
            this.Tuesdaybox.Location = new System.Drawing.Point(6, 52);
            this.Tuesdaybox.Name = "Tuesdaybox";
            this.Tuesdaybox.Size = new System.Drawing.Size(67, 17);
            this.Tuesdaybox.TabIndex = 99;
            this.Tuesdaybox.Text = "Tuesday";
            this.Tuesdaybox.UseVisualStyleBackColor = true;
            // 
            // Mondaybox
            // 
            this.Mondaybox.AutoSize = true;
            this.Mondaybox.Location = new System.Drawing.Point(6, 19);
            this.Mondaybox.Name = "Mondaybox";
            this.Mondaybox.Size = new System.Drawing.Size(64, 17);
            this.Mondaybox.TabIndex = 98;
            this.Mondaybox.Text = "Monday";
            this.Mondaybox.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 130);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 107;
            this.label6.Text = "Status : ";
            // 
            // OFFCheckbox
            // 
            this.OFFCheckbox.AutoSize = true;
            this.OFFCheckbox.Location = new System.Drawing.Point(139, 128);
            this.OFFCheckbox.Name = "OFFCheckbox";
            this.OFFCheckbox.Size = new System.Drawing.Size(46, 17);
            this.OFFCheckbox.TabIndex = 109;
            this.OFFCheckbox.Text = "OFF";
            this.OFFCheckbox.UseVisualStyleBackColor = true;
            // 
            // ONCheckbox
            // 
            this.ONCheckbox.AutoSize = true;
            this.ONCheckbox.Location = new System.Drawing.Point(79, 128);
            this.ONCheckbox.Name = "ONCheckbox";
            this.ONCheckbox.Size = new System.Drawing.Size(42, 17);
            this.ONCheckbox.TabIndex = 108;
            this.ONCheckbox.Text = "ON";
            this.ONCheckbox.UseVisualStyleBackColor = true;
            // 
            // dailyOptiongroupbox
            // 
            this.dailyOptiongroupbox.Controls.Add(this.Mondaybox);
            this.dailyOptiongroupbox.Controls.Add(this.Tuesdaybox);
            this.dailyOptiongroupbox.Controls.Add(this.WednesdayBox);
            this.dailyOptiongroupbox.Controls.Add(this.Thursdaybox);
            this.dailyOptiongroupbox.Controls.Add(this.onedaybox);
            this.dailyOptiongroupbox.Controls.Add(this.Fridaybox);
            this.dailyOptiongroupbox.Controls.Add(this.SelectAllbox);
            this.dailyOptiongroupbox.Controls.Add(this.Saturdaybox);
            this.dailyOptiongroupbox.Controls.Add(this.SundayBox);
            this.dailyOptiongroupbox.Location = new System.Drawing.Point(20, 335);
            this.dailyOptiongroupbox.Name = "dailyOptiongroupbox";
            this.dailyOptiongroupbox.Size = new System.Drawing.Size(319, 109);
            this.dailyOptiongroupbox.TabIndex = 110;
            this.dailyOptiongroupbox.TabStop = false;
            // 
            // EndDateLabel
            // 
            this.EndDateLabel.AutoSize = true;
            this.EndDateLabel.Location = new System.Drawing.Point(169, 212);
            this.EndDateLabel.Name = "EndDateLabel";
            this.EndDateLabel.Size = new System.Drawing.Size(58, 13);
            this.EndDateLabel.TabIndex = 115;
            this.EndDateLabel.Text = "End Date :";
            // 
            // StartDateLabel
            // 
            this.StartDateLabel.AutoSize = true;
            this.StartDateLabel.Location = new System.Drawing.Point(25, 212);
            this.StartDateLabel.Name = "StartDateLabel";
            this.StartDateLabel.Size = new System.Drawing.Size(61, 13);
            this.StartDateLabel.TabIndex = 116;
            this.StartDateLabel.Text = "Start Date :";
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(96, 266);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 117;
            // 
            // addNum
            // 
            this.addNum.Location = new System.Drawing.Point(47, 301);
            this.addNum.Name = "addNum";
            this.addNum.Size = new System.Drawing.Size(75, 23);
            this.addNum.TabIndex = 118;
            this.addNum.Text = "+1";
            this.addNum.UseVisualStyleBackColor = true;
            // 
            // RemoveNum
            // 
            this.RemoveNum.Location = new System.Drawing.Point(191, 301);
            this.RemoveNum.Name = "RemoveNum";
            this.RemoveNum.Size = new System.Drawing.Size(75, 23);
            this.RemoveNum.TabIndex = 119;
            this.RemoveNum.Text = "-1";
            this.RemoveNum.UseVisualStyleBackColor = true;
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
            this.dataGridView1.Location = new System.Drawing.Point(290, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(654, 239);
            this.dataGridView1.TabIndex = 120;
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
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Location = new System.Drawing.Point(449, 279);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(303, 125);
            this.groupBox1.TabIndex = 121;
            this.groupBox1.TabStop = false;
            // 
            // label12
            // 
            this.label12.Image = global::Home.Properties.Resources.off50x23;
            this.label12.Location = new System.Drawing.Point(225, 49);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 46);
            this.label12.TabIndex = 21;
            this.label12.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label11
            // 
            this.label11.Image = global::Home.Properties.Resources.off50x23;
            this.label11.Location = new System.Drawing.Point(119, 49);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 46);
            this.label11.TabIndex = 20;
            this.label11.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 16);
            this.label8.TabIndex = 15;
            this.label8.Text = "Alarm Status";
            // 
            // label10
            // 
            this.label10.Image = global::Home.Properties.Resources.DisableEdited;
            this.label10.Location = new System.Drawing.Point(13, 49);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(67, 46);
            this.label10.TabIndex = 19;
            this.label10.Text = "ON";
            this.label10.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(119, 15);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 16);
            this.label9.TabIndex = 16;
            this.label9.Text = "Start Status";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(225, 16);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(69, 16);
            this.label14.TabIndex = 17;
            this.label14.Text = "End Status";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(952, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.RemoveNum);
            this.Controls.Add(this.addNum);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.StartDateLabel);
            this.Controls.Add(this.EndDateLabel);
            this.Controls.Add(this.dailyOptiongroupbox);
            this.Controls.Add(this.OFFCheckbox);
            this.Controls.Add(this.ONCheckbox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.DawleCheckbox);
            this.Controls.Add(this.MotorCheckbox);
            this.Controls.Add(this.SolarCheckbox);
            this.Controls.Add(this.ModeLabel);
            this.Controls.Add(this.EndDateBox);
            this.Controls.Add(this.StartDateBox);
            this.Controls.Add(this.TimerTypeCombo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.deviceNameCombo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.dailyOptiongroupbox.ResumeLayout(false);
            this.dailyOptiongroupbox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox deviceNameCombo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox TimerTypeCombo;
        private System.Windows.Forms.TextBox StartDateBox;
        private System.Windows.Forms.TextBox EndDateBox;
        private System.Windows.Forms.Label ModeLabel;
        private System.Windows.Forms.CheckBox SolarCheckbox;
        private System.Windows.Forms.CheckBox MotorCheckbox;
        private System.Windows.Forms.CheckBox DawleCheckbox;
        private System.Windows.Forms.CheckBox onedaybox;
        private System.Windows.Forms.CheckBox SelectAllbox;
        private System.Windows.Forms.CheckBox SundayBox;
        private System.Windows.Forms.CheckBox Saturdaybox;
        private System.Windows.Forms.CheckBox Fridaybox;
        private System.Windows.Forms.CheckBox Thursdaybox;
        private System.Windows.Forms.CheckBox WednesdayBox;
        private System.Windows.Forms.CheckBox Tuesdaybox;
        private System.Windows.Forms.CheckBox Mondaybox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox OFFCheckbox;
        private System.Windows.Forms.CheckBox ONCheckbox;
        private System.Windows.Forms.GroupBox dailyOptiongroupbox;
        private System.Windows.Forms.Label EndDateLabel;
        private System.Windows.Forms.Label StartDateLabel;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button addNum;
        private System.Windows.Forms.Button RemoveNum;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlarmID;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn Enddatetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mode;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label14;
    }
}