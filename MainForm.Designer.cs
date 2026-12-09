namespace Password_checker
{
    partial class MainForm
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
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordType = new System.Windows.Forms.Label();
            this.cmbpasswordType = new System.Windows.Forms.ComboBox();
            this.btnAnalyse = new System.Windows.Forms.Button();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblStrength = new System.Windows.Forms.Label();
            this.lblRecommendation = new System.Windows.Forms.Label();
            this.lstPasswords = new System.Windows.Forms.ListBox();
            this.btnReport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(131, 27);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(84, 13);
            this.lblPassword.TabIndex = 0;
            this.lblPassword.Text = "Enter Password:";
            this.lblPassword.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(648, 27);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(121, 20);
            this.txtPassword.TabIndex = 1;
            // 
            // lblPasswordType
            // 
            this.lblPasswordType.AutoSize = true;
            this.lblPasswordType.Location = new System.Drawing.Point(131, 118);
            this.lblPasswordType.Name = "lblPasswordType";
            this.lblPasswordType.Size = new System.Drawing.Size(83, 13);
            this.lblPasswordType.TabIndex = 2;
            this.lblPasswordType.Text = "Password Type:";
            this.lblPasswordType.Click += new System.EventHandler(this.lblPasswordType_Click);
            // 
            // cmbpasswordType
            // 
            this.cmbpasswordType.FormattingEnabled = true;
            this.cmbpasswordType.Items.AddRange(new object[] {
            "Personal",
            "Business",
            "Administrator"});
            this.cmbpasswordType.Location = new System.Drawing.Point(648, 110);
            this.cmbpasswordType.Name = "cmbpasswordType";
            this.cmbpasswordType.Size = new System.Drawing.Size(121, 21);
            this.cmbpasswordType.TabIndex = 3;
            this.cmbpasswordType.SelectedIndexChanged += new System.EventHandler(this.cmbpasswordType_SelectedIndexChanged);
            // 
            // btnAnalyse
            // 
            this.btnAnalyse.Location = new System.Drawing.Point(219, 204);
            this.btnAnalyse.Name = "btnAnalyse";
            this.btnAnalyse.Size = new System.Drawing.Size(132, 44);
            this.btnAnalyse.TabIndex = 4;
            this.btnAnalyse.Text = "Analyse Password";
            this.btnAnalyse.UseVisualStyleBackColor = true;
            this.btnAnalyse.Click += new System.EventHandler(this.btnAnalyse_Click);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(131, 316);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(38, 13);
            this.lblScore.TabIndex = 5;
            this.lblScore.Text = "Score:";
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(410, 316);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(50, 13);
            this.lblStrength.TabIndex = 6;
            this.lblStrength.Text = "Strength:";
            // 
            // lblRecommendation
            // 
            this.lblRecommendation.AutoSize = true;
            this.lblRecommendation.Location = new System.Drawing.Point(676, 316);
            this.lblRecommendation.Name = "lblRecommendation";
            this.lblRecommendation.Size = new System.Drawing.Size(93, 13);
            this.lblRecommendation.TabIndex = 7;
            this.lblRecommendation.Text = "Recommendation:";
            this.lblRecommendation.Click += new System.EventHandler(this.lblRecommendation_Click);
            // 
            // lstPasswords
            // 
            this.lstPasswords.FormattingEnabled = true;
            this.lstPasswords.Location = new System.Drawing.Point(134, 394);
            this.lstPasswords.Name = "lstPasswords";
            this.lstPasswords.Size = new System.Drawing.Size(635, 160);
            this.lstPasswords.TabIndex = 8;
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(474, 205);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(147, 43);
            this.btnReport.TabIndex = 9;
            this.btnReport.Text = "Generate Report";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(883, 562);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.lstPasswords);
            this.Controls.Add(this.lblRecommendation);
            this.Controls.Add(this.lblStrength);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.btnAnalyse);
            this.Controls.Add(this.cmbpasswordType);
            this.Controls.Add(this.lblPasswordType);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordType;
        private System.Windows.Forms.ComboBox cmbpasswordType;
        private System.Windows.Forms.Button btnAnalyse;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblRecommendation;
        private System.Windows.Forms.ListBox lstPasswords;
        private System.Windows.Forms.Button btnReport;
    }
}