namespace Home
{
    partial class Graph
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.hourBox1 = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.DailyBox = new System.Windows.Forms.CheckBox();
            this.Firsttext = new System.Windows.Forms.TextBox();
            this.Secondtext = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.hourlytextbox = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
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
            this.three = new System.Windows.Forms.Label();
            this.six = new System.Windows.Forms.Label();
            this.enter = new System.Windows.Forms.Label();
            this.dot = new System.Windows.Forms.Label();
            this.doubledot = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.editmaxY = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // chart1
            // 
            this.chart1.BackColor = System.Drawing.Color.PaleGreen;
            this.chart1.BackSecondaryColor = System.Drawing.Color.White;
            this.chart1.BorderlineColor = System.Drawing.Color.DarkRed;
            this.chart1.BorderlineWidth = 10;
            chartArea2.AxisX.MaximumAutoSize = 10F;
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(-31, 44);
            this.chart1.Name = "chart1";
            series2.BackSecondaryColor = System.Drawing.Color.White;
            series2.BorderColor = System.Drawing.Color.White;
            series2.BorderWidth = 5;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
            series2.Legend = "Legend1";
            series2.MarkerBorderColor = System.Drawing.Color.Red;
            series2.MarkerBorderWidth = 50;
            series2.MarkerColor = System.Drawing.Color.Red;
            series2.MarkerSize = 10;
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(1213, 520);
            this.chart1.TabIndex = 1;
            this.chart1.Text = "chart1";
            // 
            // hourBox1
            // 
            this.hourBox1.AutoSize = true;
            this.hourBox1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hourBox1.Location = new System.Drawing.Point(175, 22);
            this.hourBox1.Name = "hourBox1";
            this.hourBox1.Size = new System.Drawing.Size(69, 23);
            this.hourBox1.TabIndex = 2;
            this.hourBox1.Text = "Hourly";
            this.hourBox1.UseVisualStyleBackColor = true;
            this.hourBox1.CheckedChanged += new System.EventHandler(this.HourBox1_CheckedChanged);
            //this.hourBox1.Click += new System.EventHandler(this.HourBox1_Click);
            // 
            // button1
            // 
            this.button1.AutoSize = true;
            this.button1.BackColor = System.Drawing.Color.RosyBrown;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(808, 20);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 29);
            this.button1.TabIndex = 3;
            this.button1.Text = "Display";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(32, 19);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 25);
            this.comboBox1.TabIndex = 4;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.ComboBox1_SelectedIndexChanged);
            // 
            // DailyBox
            // 
            this.DailyBox.AutoSize = true;
            this.DailyBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DailyBox.Location = new System.Drawing.Point(256, 22);
            this.DailyBox.Name = "DailyBox";
            this.DailyBox.Size = new System.Drawing.Size(53, 23);
            this.DailyBox.TabIndex = 5;
            this.DailyBox.Text = "Day";
            this.DailyBox.UseVisualStyleBackColor = true;
            this.DailyBox.CheckedChanged += new System.EventHandler(this.DailyBox_CheckedChanged);
            this.DailyBox.Click += new System.EventHandler(this.DailyBox_Click);
            // 
            // Firsttext
            // 
            this.Firsttext.Location = new System.Drawing.Point(58, 22);
            this.Firsttext.Name = "Firsttext";
            this.Firsttext.Size = new System.Drawing.Size(100, 23);
            this.Firsttext.TabIndex = 6;
            this.Firsttext.Click += new System.EventHandler(this.Startbox);
            // 
            // Secondtext
            // 
            this.Secondtext.Location = new System.Drawing.Point(223, 22);
            this.Secondtext.Name = "Secondtext";
            this.Secondtext.Size = new System.Drawing.Size(100, 23);
            this.Secondtext.TabIndex = 7;
            this.Secondtext.Click += new System.EventHandler(this.endbox);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 17);
            this.label1.TabIndex = 8;
            this.label1.Text = "Start ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(177, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 17);
            this.label2.TabIndex = 9;
            this.label2.Text = "End";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Firsttext);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.Secondtext);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(459, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(335, 57);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Day";
            this.groupBox1.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.hourlytextbox);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(324, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(126, 57);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Hourly";
            this.groupBox2.Visible = false;
            // 
            // hourlytextbox
            // 
            this.hourlytextbox.Location = new System.Drawing.Point(15, 22);
            this.hourlytextbox.Name = "hourlytextbox";
            this.hourlytextbox.Size = new System.Drawing.Size(100, 23);
            this.hourlytextbox.TabIndex = 10;
            this.hourlytextbox.Click += new System.EventHandler(this.Hourlytextbox);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label10);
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
            this.groupBox3.Controls.Add(this.three);
            this.groupBox3.Controls.Add(this.six);
            this.groupBox3.Controls.Add(this.enter);
            this.groupBox3.Controls.Add(this.dot);
            this.groupBox3.Controls.Add(this.doubledot);
            this.groupBox3.Location = new System.Drawing.Point(376, 149);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(271, 210);
            this.groupBox3.TabIndex = 81;
            this.groupBox3.TabStop = false;
            this.groupBox3.Visible = false;
            this.groupBox3.Enter += new System.EventHandler(this.GroupBox3_Enter);
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label10.Location = new System.Drawing.Point(214, 156);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(46, 43);
            this.label10.TabIndex = 79;
            this.label10.Text = ">";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label10.Click += new System.EventHandler(this.Label10_Click);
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
            this.am.Size = new System.Drawing.Size(98, 43);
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
            this.pm.Size = new System.Drawing.Size(98, 43);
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
            this.enter.Size = new System.Drawing.Size(98, 43);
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
            this.dot.Location = new System.Drawing.Point(162, 156);
            this.dot.Name = "dot";
            this.dot.Size = new System.Drawing.Size(46, 43);
            this.dot.TabIndex = 73;
            this.dot.Text = "<";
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
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.RosyBrown;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1151, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 24);
            this.label3.TabIndex = 82;
            this.label3.Text = "X";
            this.label3.Click += new System.EventHandler(this.Label3_Click);
            // 
            // editmaxY
            // 
            this.editmaxY.Location = new System.Drawing.Point(992, 25);
            this.editmaxY.Name = "editmaxY";
            this.editmaxY.Size = new System.Drawing.Size(32, 20);
            this.editmaxY.TabIndex = 83;
            this.editmaxY.Text = "15";
            this.editmaxY.Click += new System.EventHandler(this.EditmaxY_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(900, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 13);
            this.label4.TabIndex = 84;
            this.label4.Text = "Axis(Y) Maximum";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1057, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 13);
            this.label5.TabIndex = 85;
            this.label5.Text = "label5";
            //this.label5.Click += new System.EventHandler(this.Label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1057, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 13);
            this.label6.TabIndex = 86;
            this.label6.Text = "label6";
            // 
            // Graph
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.ClientSize = new System.Drawing.Size(1184, 557);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.editmaxY);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.DailyBox);
            this.Controls.Add(this.hourBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.chart1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Graph";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Graph";
            this.Load += new System.EventHandler(this.Graph_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.CheckBox hourBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.CheckBox DailyBox;
        private System.Windows.Forms.TextBox Firsttext;
        private System.Windows.Forms.TextBox Secondtext;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox hourlytextbox;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label10;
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
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox editmaxY;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}