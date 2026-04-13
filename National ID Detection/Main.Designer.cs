namespace National_ID_Detection
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.NationalID = new System.Windows.Forms.TextBox();
            this.DetectB = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BirthdayL = new System.Windows.Forms.Label();
            this.BirthareaL = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.GenderL = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // NationalID
            // 
            this.NationalID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.NationalID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.NationalID.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.NationalID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.NationalID.Location = new System.Drawing.Point(14, 23);
            this.NationalID.Name = "NationalID";
            this.NationalID.Size = new System.Drawing.Size(320, 17);
            this.NationalID.TabIndex = 0;
            this.NationalID.Text = "National ID";
            this.NationalID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NationalID.Click += new System.EventHandler(this.NationalID_Click);
            this.NationalID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NationalID_KeyDown);
            // 
            // DetectB
            // 
            this.DetectB.BackColor = System.Drawing.Color.WhiteSmoke;
            this.DetectB.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.DetectB.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.DetectB.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.DetectB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DetectB.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DetectB.Location = new System.Drawing.Point(14, 45);
            this.DetectB.Name = "DetectB";
            this.DetectB.Size = new System.Drawing.Size(320, 25);
            this.DetectB.TabIndex = 2;
            this.DetectB.Text = "Detect";
            this.DetectB.UseVisualStyleBackColor = false;
            this.DetectB.Click += new System.EventHandler(this.Detect_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.label2.Location = new System.Drawing.Point(10, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Date Of Birth:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.label3.Location = new System.Drawing.Point(10, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Birth Governorate:";
            // 
            // BirthdayL
            // 
            this.BirthdayL.AutoSize = true;
            this.BirthdayL.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.BirthdayL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.BirthdayL.Location = new System.Drawing.Point(122, 79);
            this.BirthdayL.Name = "BirthdayL";
            this.BirthdayL.Size = new System.Drawing.Size(57, 20);
            this.BirthdayL.TabIndex = 1;
            this.BirthdayL.Text = "______";
            // 
            // BirthareaL
            // 
            this.BirthareaL.AutoSize = true;
            this.BirthareaL.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.BirthareaL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.BirthareaL.Location = new System.Drawing.Point(161, 103);
            this.BirthareaL.Name = "BirthareaL";
            this.BirthareaL.Size = new System.Drawing.Size(57, 20);
            this.BirthareaL.TabIndex = 1;
            this.BirthareaL.Text = "______";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.label6.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.label6.Location = new System.Drawing.Point(14, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(320, 16);
            this.label6.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.label4.Location = new System.Drawing.Point(10, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 20);
            this.label4.TabIndex = 1;
            this.label4.Text = "Gender:";
            // 
            // GenderL
            // 
            this.GenderL.AutoSize = true;
            this.GenderL.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.GenderL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.GenderL.Location = new System.Drawing.Point(86, 127);
            this.GenderL.Name = "GenderL";
            this.GenderL.Size = new System.Drawing.Size(57, 20);
            this.GenderL.TabIndex = 1;
            this.GenderL.Text = "______";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(349, 161);
            this.Controls.Add(this.DetectB);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BirthareaL);
            this.Controls.Add(this.GenderL);
            this.Controls.Add(this.BirthdayL);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.NationalID);
            this.Controls.Add(this.label6);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Egyptian National ID Detector";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox NationalID;
        private System.Windows.Forms.Button DetectB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label BirthdayL;
        private System.Windows.Forms.Label BirthareaL;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label GenderL;
    }
}

