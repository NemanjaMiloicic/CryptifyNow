namespace CryptifyNow
{
    partial class CryptifyNow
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
            this.Key_lbl = new System.Windows.Forms.Label();
            this.Key_txt = new System.Windows.Forms.TextBox();
            this.Crypt_btn = new System.Windows.Forms.Button();
            this.Decrypt_btn = new System.Windows.Forms.Button();
            this.Input_File_lbl = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Lea_rb = new System.Windows.Forms.RadioButton();
            this.Tea_rb = new System.Windows.Forms.RadioButton();
            this.Error_lbl = new System.Windows.Forms.Label();
            this.cryptAndSend = new System.Windows.Forms.Button();
            this.chooseFileBtn = new System.Windows.Forms.Button();
            this.fswCb = new System.Windows.Forms.CheckBox();
            this.lb1 = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Key_lbl
            // 
            this.Key_lbl.AutoSize = true;
            this.Key_lbl.Location = new System.Drawing.Point(31, 32);
            this.Key_lbl.Name = "Key_lbl";
            this.Key_lbl.Size = new System.Drawing.Size(30, 16);
            this.Key_lbl.TabIndex = 0;
            this.Key_lbl.Text = "Key";
            // 
            // Key_txt
            // 
            this.Key_txt.Location = new System.Drawing.Point(92, 30);
            this.Key_txt.Name = "Key_txt";
            this.Key_txt.Size = new System.Drawing.Size(161, 22);
            this.Key_txt.TabIndex = 1;
            // 
            // Crypt_btn
            // 
            this.Crypt_btn.Enabled = false;
            this.Crypt_btn.Location = new System.Drawing.Point(493, 26);
            this.Crypt_btn.Name = "Crypt_btn";
            this.Crypt_btn.Size = new System.Drawing.Size(159, 31);
            this.Crypt_btn.TabIndex = 2;
            this.Crypt_btn.Text = "Crypt";
            this.Crypt_btn.UseVisualStyleBackColor = true;
            this.Crypt_btn.Click += new System.EventHandler(this.Crypt_btn_Click);
            // 
            // Decrypt_btn
            // 
            this.Decrypt_btn.Enabled = false;
            this.Decrypt_btn.Location = new System.Drawing.Point(691, 25);
            this.Decrypt_btn.Name = "Decrypt_btn";
            this.Decrypt_btn.Size = new System.Drawing.Size(157, 31);
            this.Decrypt_btn.TabIndex = 3;
            this.Decrypt_btn.Text = "Decrypt";
            this.Decrypt_btn.UseVisualStyleBackColor = true;
            this.Decrypt_btn.Click += new System.EventHandler(this.Decrypt_btn_Click);
            // 
            // Input_File_lbl
            // 
            this.Input_File_lbl.AutoSize = true;
            this.Input_File_lbl.Location = new System.Drawing.Point(17, 89);
            this.Input_File_lbl.Name = "Input_File_lbl";
            this.Input_File_lbl.Size = new System.Drawing.Size(60, 16);
            this.Input_File_lbl.TabIndex = 4;
            this.Input_File_lbl.Text = "Input File";
            this.Input_File_lbl.Click += new System.EventHandler(this.Data_lbl_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Lea_rb);
            this.groupBox1.Controls.Add(this.Tea_rb);
            this.groupBox1.Location = new System.Drawing.Point(301, 18);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(164, 133);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Algorithm";
            // 
            // Lea_rb
            // 
            this.Lea_rb.AutoSize = true;
            this.Lea_rb.Location = new System.Drawing.Point(21, 59);
            this.Lea_rb.Name = "Lea_rb";
            this.Lea_rb.Size = new System.Drawing.Size(94, 20);
            this.Lea_rb.TabIndex = 1;
            this.Lea_rb.TabStop = true;
            this.Lea_rb.Text = "LEA + CTR";
            this.Lea_rb.UseVisualStyleBackColor = true;
            // 
            // Tea_rb
            // 
            this.Tea_rb.AutoSize = true;
            this.Tea_rb.Location = new System.Drawing.Point(21, 21);
            this.Tea_rb.Name = "Tea_rb";
            this.Tea_rb.Size = new System.Drawing.Size(55, 20);
            this.Tea_rb.TabIndex = 0;
            this.Tea_rb.TabStop = true;
            this.Tea_rb.Text = "TEA";
            this.Tea_rb.UseVisualStyleBackColor = true;
            // 
            // Error_lbl
            // 
            this.Error_lbl.AutoSize = true;
            this.Error_lbl.ForeColor = System.Drawing.Color.Red;
            this.Error_lbl.Location = new System.Drawing.Point(17, 278);
            this.Error_lbl.Name = "Error_lbl";
            this.Error_lbl.Size = new System.Drawing.Size(44, 16);
            this.Error_lbl.TabIndex = 9;
            this.Error_lbl.Text = "label1";
            this.Error_lbl.Visible = false;
            // 
            // cryptAndSend
            // 
            this.cryptAndSend.Enabled = false;
            this.cryptAndSend.Location = new System.Drawing.Point(492, 82);
            this.cryptAndSend.Name = "cryptAndSend";
            this.cryptAndSend.Size = new System.Drawing.Size(159, 35);
            this.cryptAndSend.TabIndex = 12;
            this.cryptAndSend.Text = "Crypt and send ";
            this.cryptAndSend.UseVisualStyleBackColor = true;
            this.cryptAndSend.Click += new System.EventHandler(this.cryptAndSend_Click);
            // 
            // chooseFileBtn
            // 
            this.chooseFileBtn.Location = new System.Drawing.Point(92, 67);
            this.chooseFileBtn.Name = "chooseFileBtn";
            this.chooseFileBtn.Size = new System.Drawing.Size(161, 50);
            this.chooseFileBtn.TabIndex = 13;
            this.chooseFileBtn.Text = "Choose file to crypt/decrypt";
            this.chooseFileBtn.UseVisualStyleBackColor = true;
            this.chooseFileBtn.Click += new System.EventHandler(this.chooseFileBtn_Click);
            // 
            // fswCb
            // 
            this.fswCb.AutoSize = true;
            this.fswCb.Location = new System.Drawing.Point(311, 172);
            this.fswCb.Name = "fswCb";
            this.fswCb.Size = new System.Drawing.Size(59, 20);
            this.fswCb.TabIndex = 14;
            this.fswCb.Text = "FSW";
            this.fswCb.UseVisualStyleBackColor = true;
            this.fswCb.CheckedChanged += new System.EventHandler(this.fswCb_CheckedChanged);
            // 
            // lb1
            // 
            this.lb1.FormattingEnabled = true;
            this.lb1.ItemHeight = 16;
            this.lb1.Location = new System.Drawing.Point(493, 172);
            this.lb1.Name = "lb1";
            this.lb1.Size = new System.Drawing.Size(312, 196);
            this.lb1.TabIndex = 15;
            this.lb1.Visible = false;
            // 
            // CryptifyNow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 488);
            this.Controls.Add(this.lb1);
            this.Controls.Add(this.fswCb);
            this.Controls.Add(this.chooseFileBtn);
            this.Controls.Add(this.cryptAndSend);
            this.Controls.Add(this.Error_lbl);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.Input_File_lbl);
            this.Controls.Add(this.Decrypt_btn);
            this.Controls.Add(this.Crypt_btn);
            this.Controls.Add(this.Key_txt);
            this.Controls.Add(this.Key_lbl);
            this.Name = "CryptifyNow";
            this.Text = "CryptifyNow";
            this.Load += new System.EventHandler(this.CryptifyNow_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Key_lbl;
        private System.Windows.Forms.TextBox Key_txt;
        private System.Windows.Forms.Button Crypt_btn;
        private System.Windows.Forms.Button Decrypt_btn;
        private System.Windows.Forms.Label Input_File_lbl;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton Lea_rb;
        private System.Windows.Forms.RadioButton Tea_rb;
        private System.Windows.Forms.Label Error_lbl;
        private System.Windows.Forms.Button cryptAndSend;
        private System.Windows.Forms.Button chooseFileBtn;
        private System.Windows.Forms.CheckBox fswCb;
        private System.Windows.Forms.ListBox lb1;
    }
}

