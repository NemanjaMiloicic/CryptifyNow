namespace CryptifyNow
{
    partial class Server_Client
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
            this.listenBtn = new System.Windows.Forms.Button();
            this.portTxt1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.ipTxt = new System.Windows.Forms.TextBox();
            this.portTxt2 = new System.Windows.Forms.TextBox();
            this.stopServerBtn = new System.Windows.Forms.Button();
            this.stopClientBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listenBtn
            // 
            this.listenBtn.Location = new System.Drawing.Point(454, 45);
            this.listenBtn.Name = "listenBtn";
            this.listenBtn.Size = new System.Drawing.Size(189, 103);
            this.listenBtn.TabIndex = 0;
            this.listenBtn.Text = "Server";
            this.listenBtn.UseVisualStyleBackColor = true;
            this.listenBtn.Click += new System.EventHandler(this.listenBtn_Click);
            // 
            // portTxt1
            // 
            this.portTxt1.Location = new System.Drawing.Point(78, 85);
            this.portTxt1.Name = "portTxt1";
            this.portTxt1.Size = new System.Drawing.Size(100, 22);
            this.portTxt1.TabIndex = 1;
            this.portTxt1.Text = "5000";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(454, 195);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(189, 103);
            this.button1.TabIndex = 2;
            this.button1.Text = "Client";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ipTxt
            // 
            this.ipTxt.Location = new System.Drawing.Point(78, 235);
            this.ipTxt.Name = "ipTxt";
            this.ipTxt.Size = new System.Drawing.Size(144, 22);
            this.ipTxt.TabIndex = 3;
            this.ipTxt.Text = "127.0.0.1";
            // 
            // portTxt2
            // 
            this.portTxt2.Location = new System.Drawing.Point(266, 235);
            this.portTxt2.Name = "portTxt2";
            this.portTxt2.Size = new System.Drawing.Size(137, 22);
            this.portTxt2.TabIndex = 4;
            this.portTxt2.Text = "5000";
            // 
            // stopServerBtn
            // 
            this.stopServerBtn.Enabled = false;
            this.stopServerBtn.Location = new System.Drawing.Point(714, 45);
            this.stopServerBtn.Name = "stopServerBtn";
            this.stopServerBtn.Size = new System.Drawing.Size(185, 102);
            this.stopServerBtn.TabIndex = 5;
            this.stopServerBtn.Text = "Stop server";
            this.stopServerBtn.UseVisualStyleBackColor = true;
            this.stopServerBtn.Click += new System.EventHandler(this.stopServerBtn_Click);
            // 
            // stopClientBtn
            // 
            this.stopClientBtn.Enabled = false;
            this.stopClientBtn.Location = new System.Drawing.Point(714, 194);
            this.stopClientBtn.Name = "stopClientBtn";
            this.stopClientBtn.Size = new System.Drawing.Size(184, 103);
            this.stopClientBtn.TabIndex = 6;
            this.stopClientBtn.Text = "Stop client";
            this.stopClientBtn.UseVisualStyleBackColor = true;
            this.stopClientBtn.Click += new System.EventHandler(this.stopClientBtn_Click);
            // 
            // Server_Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 450);
            this.Controls.Add(this.stopClientBtn);
            this.Controls.Add(this.stopServerBtn);
            this.Controls.Add(this.portTxt2);
            this.Controls.Add(this.ipTxt);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.portTxt1);
            this.Controls.Add(this.listenBtn);
            this.Name = "Server_Client";
            this.Text = "Server_Client";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button listenBtn;
        private System.Windows.Forms.TextBox portTxt1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox ipTxt;
        private System.Windows.Forms.TextBox portTxt2;
        private System.Windows.Forms.Button stopServerBtn;
        private System.Windows.Forms.Button stopClientBtn;
    }
}