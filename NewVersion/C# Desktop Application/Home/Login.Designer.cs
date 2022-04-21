namespace Home
{
    partial class Login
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Cancel = new System.Windows.Forms.Button();
            this.Error1 = new System.Windows.Forms.Label();
            this.Passerror = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.userbox = new System.Windows.Forms.TextBox();
            this.passbox = new System.Windows.Forms.TextBox();
            this.log = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightSalmon;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 55);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Username";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.LightSalmon;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 121);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Password";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Cancel
            // 
            this.Cancel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Cancel.FlatAppearance.BorderSize = 0;
            this.Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cancel.Location = new System.Drawing.Point(146, 184);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(75, 28);
            this.Cancel.TabIndex = 7;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = false;
            this.Cancel.Click += new System.EventHandler(this.Button2_Click);
            // 
            // Error1
            // 
            this.Error1.AutoSize = true;
            this.Error1.BackColor = System.Drawing.Color.Transparent;
            this.Error1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Error1.ForeColor = System.Drawing.Color.DarkRed;
            this.Error1.Location = new System.Drawing.Point(38, 83);
            this.Error1.Name = "Error1";
            this.Error1.Size = new System.Drawing.Size(227, 13);
            this.Error1.TabIndex = 8;
            this.Error1.Text = "You have entered the wrong Username";
            this.Error1.Visible = false;
            this.Error1.Click += new System.EventHandler(this.Error1_Click);
            // 
            // Passerror
            // 
            this.Passerror.AutoSize = true;
            this.Passerror.BackColor = System.Drawing.Color.Transparent;
            this.Passerror.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passerror.ForeColor = System.Drawing.Color.DarkRed;
            this.Passerror.Location = new System.Drawing.Point(37, 152);
            this.Passerror.Name = "Passerror";
            this.Passerror.Size = new System.Drawing.Size(226, 13);
            this.Passerror.TabIndex = 9;
            this.Passerror.Text = "You have entered the wrong Password";
            this.Passerror.Visible = false;
            this.Passerror.Click += new System.EventHandler(this.Passerror_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Coral;
            this.label3.Location = new System.Drawing.Point(76, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 39);
            this.label3.TabIndex = 10;
            this.label3.Text = "Login ";
            this.label3.Click += new System.EventHandler(this.Label3_Click);
            // 
            // userbox
            // 
            this.userbox.Location = new System.Drawing.Point(111, 60);
            this.userbox.Name = "userbox";
            this.userbox.Size = new System.Drawing.Size(154, 20);
            this.userbox.TabIndex = 11;
            this.userbox.TextChanged += new System.EventHandler(this.Userbox_TextChanged);
            // 
            // passbox
            // 
            this.passbox.Location = new System.Drawing.Point(109, 121);
            this.passbox.Name = "passbox";
            this.passbox.PasswordChar = '*';
            this.passbox.Size = new System.Drawing.Size(154, 20);
            this.passbox.TabIndex = 12;
            this.passbox.TextChanged += new System.EventHandler(this.Passbox_TextChanged);
            // 
            // log
            // 
            this.log.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.log.FlatAppearance.BorderSize = 0;
            this.log.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.log.Location = new System.Drawing.Point(41, 184);
            this.log.Name = "log";
            this.log.Size = new System.Drawing.Size(75, 28);
            this.log.TabIndex = 6;
            this.log.Text = "Login";
            this.log.UseVisualStyleBackColor = false;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(276, 221);
            this.ControlBox = false;
            this.Controls.Add(this.passbox);
            this.Controls.Add(this.userbox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Passerror);
            this.Controls.Add(this.Error1);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.log);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(400, 60);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Login";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button log;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Label Error1;
        private System.Windows.Forms.Label Passerror;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox userbox;
        private System.Windows.Forms.TextBox passbox;
    }
}