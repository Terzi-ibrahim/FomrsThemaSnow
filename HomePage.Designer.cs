namespace LoginPageForms
{
    partial class HomePage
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnOprt3 = new System.Windows.Forms.Button();
            this.btnOprt2 = new System.Windows.Forms.Button();
            this.btnOprt1 = new System.Windows.Forms.Button();
            this.btnAccount = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTitleChildFrom = new System.Windows.Forms.Label();
            this.pnlDesk = new System.Windows.Forms.Panel();
            this.lblclock = new System.Windows.Forms.Label();
            this.timerclock = new System.Windows.Forms.Timer(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pctBx = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlDesk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBx)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightCyan;
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnOprt3);
            this.panel1.Controls.Add(this.btnOprt2);
            this.panel1.Controls.Add(this.btnOprt1);
            this.panel1.Controls.Add(this.btnAccount);
            this.panel1.Controls.Add(this.pctBx);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(172, 553);
            this.panel1.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(0, 501);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(172, 52);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnOprt3
            // 
            this.btnOprt3.BackColor = System.Drawing.Color.LightCyan;
            this.btnOprt3.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOprt3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOprt3.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnOprt3.Location = new System.Drawing.Point(0, 295);
            this.btnOprt3.Name = "btnOprt3";
            this.btnOprt3.Size = new System.Drawing.Size(172, 60);
            this.btnOprt3.TabIndex = 4;
            this.btnOprt3.Text = "Operation3";
            this.btnOprt3.UseVisualStyleBackColor = false;
            this.btnOprt3.Click += new System.EventHandler(this.btnOprt3_Click);
            // 
            // btnOprt2
            // 
            this.btnOprt2.BackColor = System.Drawing.Color.LightCyan;
            this.btnOprt2.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOprt2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOprt2.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnOprt2.Location = new System.Drawing.Point(0, 223);
            this.btnOprt2.Name = "btnOprt2";
            this.btnOprt2.Size = new System.Drawing.Size(172, 72);
            this.btnOprt2.TabIndex = 3;
            this.btnOprt2.Text = "Operation2";
            this.btnOprt2.UseVisualStyleBackColor = false;
            this.btnOprt2.Click += new System.EventHandler(this.btnOprt2_Click);
            // 
            // btnOprt1
            // 
            this.btnOprt1.BackColor = System.Drawing.Color.LightCyan;
            this.btnOprt1.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOprt1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOprt1.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnOprt1.Location = new System.Drawing.Point(0, 155);
            this.btnOprt1.Name = "btnOprt1";
            this.btnOprt1.Size = new System.Drawing.Size(172, 68);
            this.btnOprt1.TabIndex = 2;
            this.btnOprt1.Text = "Operation1";
            this.btnOprt1.UseVisualStyleBackColor = false;
            this.btnOprt1.Click += new System.EventHandler(this.btnOprt1_Click);
            // 
            // btnAccount
            // 
            this.btnAccount.BackColor = System.Drawing.Color.LightCyan;
            this.btnAccount.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAccount.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAccount.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnAccount.Location = new System.Drawing.Point(0, 85);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(172, 70);
            this.btnAccount.TabIndex = 1;
            this.btnAccount.Text = "Account";
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightCyan;
            this.panel2.Controls.Add(this.lblclock);
            this.panel2.Controls.Add(this.lblTitleChildFrom);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(172, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(969, 85);
            this.panel2.TabIndex = 1;
            // 
            // lblTitleChildFrom
            // 
            this.lblTitleChildFrom.AutoSize = true;
            this.lblTitleChildFrom.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitleChildFrom.Location = new System.Drawing.Point(17, 35);
            this.lblTitleChildFrom.Name = "lblTitleChildFrom";
            this.lblTitleChildFrom.Size = new System.Drawing.Size(106, 22);
            this.lblTitleChildFrom.TabIndex = 0;
            this.lblTitleChildFrom.Text = "HomePage";
            // 
            // pnlDesk
            // 
            this.pnlDesk.BackColor = System.Drawing.Color.LightCyan;
            this.pnlDesk.Controls.Add(this.pictureBox2);
            this.pnlDesk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDesk.Location = new System.Drawing.Point(172, 85);
            this.pnlDesk.Name = "pnlDesk";
            this.pnlDesk.Size = new System.Drawing.Size(969, 468);
            this.pnlDesk.TabIndex = 2;
            // 
            // lblclock
            // 
            this.lblclock.AutoSize = true;
            this.lblclock.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblclock.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblclock.Location = new System.Drawing.Point(921, 0);
            this.lblclock.Name = "lblclock";
            this.lblclock.Size = new System.Drawing.Size(48, 22);
            this.lblclock.TabIndex = 1;
            this.lblclock.Text = "Saat";
            // 
            // timerclock
            // 
            this.timerclock.Tick += new System.EventHandler(this.timerclock_Tick);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::LoginPageForms.Properties.Resources.snowman;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(969, 468);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // pctBx
            // 
            this.pctBx.Dock = System.Windows.Forms.DockStyle.Top;
            this.pctBx.Image = global::LoginPageForms.Properties.Resources.deer;
            this.pctBx.Location = new System.Drawing.Point(0, 0);
            this.pctBx.Name = "pctBx";
            this.pctBx.Size = new System.Drawing.Size(172, 85);
            this.pctBx.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctBx.TabIndex = 0;
            this.pctBx.TabStop = false;
            this.pctBx.Click += new System.EventHandler(this.pctBx_Click);
            // 
            // HomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1141, 553);
            this.Controls.Add(this.pnlDesk);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "HomePage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HomePage";
            this.Load += new System.EventHandler(this.HomePage_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlDesk.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBx)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pctBx;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pnlDesk;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnOprt3;
        private System.Windows.Forms.Button btnOprt2;
        private System.Windows.Forms.Button btnOprt1;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblTitleChildFrom;
        private System.Windows.Forms.Label lblclock;
        private System.Windows.Forms.Timer timerclock;
    }
}