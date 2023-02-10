namespace Home.Update
{
    partial class Request_Update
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
            this.yesbtn = new System.Windows.Forms.Button();
            this.nobtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.skipstartupBOX = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // yesbtn
            // 
            this.yesbtn.Location = new System.Drawing.Point(70, 107);
            this.yesbtn.Name = "yesbtn";
            this.yesbtn.Size = new System.Drawing.Size(75, 23);
            this.yesbtn.TabIndex = 0;
            this.yesbtn.Text = "Yes";
            this.yesbtn.UseVisualStyleBackColor = true;
            this.yesbtn.Click += new System.EventHandler(this.Yesbtn_Click);
            // 
            // nobtn
            // 
            this.nobtn.Location = new System.Drawing.Point(258, 107);
            this.nobtn.Name = "nobtn";
            this.nobtn.Size = new System.Drawing.Size(75, 23);
            this.nobtn.TabIndex = 1;
            this.nobtn.Text = "No";
            this.nobtn.UseVisualStyleBackColor = true;
            this.nobtn.Click += new System.EventHandler(this.Nobtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(347, 57);
            this.label1.TabIndex = 3;
            this.label1.Text = "If you update now some devices will be turned off\r\nDo you want to continue?\r\n\r\n";
            this.label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // skipstartupBOX
            // 
            this.skipstartupBOX.AutoSize = true;
            this.skipstartupBOX.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.skipstartupBOX.Location = new System.Drawing.Point(31, 71);
            this.skipstartupBOX.Name = "skipstartupBOX";
            this.skipstartupBOX.Size = new System.Drawing.Size(137, 21);
            this.skipstartupBOX.TabIndex = 4;
            this.skipstartupBOX.Text = "Skip Startup check";
            this.skipstartupBOX.UseVisualStyleBackColor = true;
            // 
            // Request_Update
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(425, 142);
            this.Controls.Add(this.skipstartupBOX);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nobtn);
            this.Controls.Add(this.yesbtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Request_Update";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Request_Update";
            this.Load += new System.EventHandler(this.Request_Update_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button yesbtn;
        private System.Windows.Forms.Button nobtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox skipstartupBOX;
    }
}