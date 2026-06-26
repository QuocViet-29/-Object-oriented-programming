namespace PTB1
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
            this.txtHSA = new System.Windows.Forms.TextBox();
            this.lblHSA = new System.Windows.Forms.Label();
            this.lblHSB = new System.Windows.Forms.Label();
            this.txtHSB = new System.Windows.Forms.TextBox();
            this.lblKQ = new System.Windows.Forms.Label();
            this.txtKQ = new System.Windows.Forms.TextBox();
            this.bntGiai = new System.Windows.Forms.Button();
            this.bntDong = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtHSA
            // 
            this.txtHSA.Location = new System.Drawing.Point(350, 84);
            this.txtHSA.Name = "txtHSA";
            this.txtHSA.Size = new System.Drawing.Size(205, 22);
            this.txtHSA.TabIndex = 0;
            // 
            // lblHSA
            // 
            this.lblHSA.AutoSize = true;
            this.lblHSA.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHSA.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblHSA.Location = new System.Drawing.Point(218, 84);
            this.lblHSA.Name = "lblHSA";
            this.lblHSA.Size = new System.Drawing.Size(99, 29);
            this.lblHSA.TabIndex = 1;
            this.lblHSA.Text = "Hệ Số a";
            // 
            // lblHSB
            // 
            this.lblHSB.AutoSize = true;
            this.lblHSB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHSB.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblHSB.Location = new System.Drawing.Point(218, 136);
            this.lblHSB.Name = "lblHSB";
            this.lblHSB.Size = new System.Drawing.Size(100, 29);
            this.lblHSB.TabIndex = 2;
            this.lblHSB.Text = "Hệ Số b";
            // 
            // txtHSB
            // 
            this.txtHSB.Location = new System.Drawing.Point(350, 136);
            this.txtHSB.Name = "txtHSB";
            this.txtHSB.Size = new System.Drawing.Size(205, 22);
            this.txtHSB.TabIndex = 3;
            // 
            // lblKQ
            // 
            this.lblKQ.AutoSize = true;
            this.lblKQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKQ.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblKQ.Location = new System.Drawing.Point(217, 199);
            this.lblKQ.Name = "lblKQ";
            this.lblKQ.Size = new System.Drawing.Size(95, 29);
            this.lblKQ.TabIndex = 4;
            this.lblKQ.Text = "Kết quả";
            // 
            // txtKQ
            // 
            this.txtKQ.Enabled = false;
            this.txtKQ.Location = new System.Drawing.Point(350, 199);
            this.txtKQ.Name = "txtKQ";
            this.txtKQ.Size = new System.Drawing.Size(205, 22);
            this.txtKQ.TabIndex = 5;
            // 
            // bntGiai
            // 
            this.bntGiai.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntGiai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.bntGiai.Location = new System.Drawing.Point(262, 260);
            this.bntGiai.Name = "bntGiai";
            this.bntGiai.Size = new System.Drawing.Size(142, 42);
            this.bntGiai.TabIndex = 6;
            this.bntGiai.Text = "Giải";
            this.bntGiai.UseVisualStyleBackColor = true;
            this.bntGiai.Click += new System.EventHandler(this.bntGiai_Click);
            // 
            // bntDong
            // 
            this.bntDong.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.bntDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.bntDong.Location = new System.Drawing.Point(423, 260);
            this.bntDong.Name = "bntDong";
            this.bntDong.Size = new System.Drawing.Size(104, 42);
            this.bntDong.TabIndex = 7;
            this.bntDong.Text = "Đóng";
            this.bntDong.UseVisualStyleBackColor = false;
            this.bntDong.Click += new System.EventHandler(this.bntDong_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bntDong);
            this.Controls.Add(this.bntGiai);
            this.Controls.Add(this.txtKQ);
            this.Controls.Add(this.lblKQ);
            this.Controls.Add(this.txtHSB);
            this.Controls.Add(this.lblHSB);
            this.Controls.Add(this.lblHSA);
            this.Controls.Add(this.txtHSA);
            this.Name = "Form1";
            this.Text = "GIAI PHUONG TRINH BAC NHAT";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtHSA;
        private System.Windows.Forms.Label lblHSA;
        private System.Windows.Forms.Label lblHSB;
        private System.Windows.Forms.TextBox txtHSB;
        private System.Windows.Forms.Label lblKQ;
        private System.Windows.Forms.TextBox txtKQ;
        private System.Windows.Forms.Button bntGiai;
        private System.Windows.Forms.Button bntDong;
    }
}

