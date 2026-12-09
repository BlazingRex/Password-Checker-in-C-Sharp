namespace Password_checker
{
    partial class ReportForm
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
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblHighest = new System.Windows.Forms.Label();
            this.lblLowest = new System.Windows.Forms.Label();
            this.lblWeakCount = new System.Windows.Forms.Label();
            this.lblModerateCount = new System.Windows.Forms.Label();
            this.lblStrongCount = new System.Windows.Forms.Label();
            this.lblVeryStrongCount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(93, 9);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(35, 13);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "label1";
            this.lblTotal.Click += new System.EventHandler(this.lblTotal_Click);
            // 
            // lblAverage
            // 
            this.lblAverage.AutoSize = true;
            this.lblAverage.Location = new System.Drawing.Point(93, 69);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(35, 13);
            this.lblAverage.TabIndex = 1;
            this.lblAverage.Text = "label2";
            // 
            // lblHighest
            // 
            this.lblHighest.AutoSize = true;
            this.lblHighest.Location = new System.Drawing.Point(93, 129);
            this.lblHighest.Name = "lblHighest";
            this.lblHighest.Size = new System.Drawing.Size(35, 13);
            this.lblHighest.TabIndex = 2;
            this.lblHighest.Text = "label3";
            // 
            // lblLowest
            // 
            this.lblLowest.AutoSize = true;
            this.lblLowest.Location = new System.Drawing.Point(93, 184);
            this.lblLowest.Name = "lblLowest";
            this.lblLowest.Size = new System.Drawing.Size(35, 13);
            this.lblLowest.TabIndex = 3;
            this.lblLowest.Text = "label4";
            // 
            // lblWeakCount
            // 
            this.lblWeakCount.AutoSize = true;
            this.lblWeakCount.Location = new System.Drawing.Point(93, 235);
            this.lblWeakCount.Name = "lblWeakCount";
            this.lblWeakCount.Size = new System.Drawing.Size(35, 13);
            this.lblWeakCount.TabIndex = 4;
            this.lblWeakCount.Text = "label5";
            // 
            // lblModerateCount
            // 
            this.lblModerateCount.AutoSize = true;
            this.lblModerateCount.Location = new System.Drawing.Point(93, 287);
            this.lblModerateCount.Name = "lblModerateCount";
            this.lblModerateCount.Size = new System.Drawing.Size(35, 13);
            this.lblModerateCount.TabIndex = 5;
            this.lblModerateCount.Text = "label6";
            // 
            // lblStrongCount
            // 
            this.lblStrongCount.AutoSize = true;
            this.lblStrongCount.Location = new System.Drawing.Point(93, 340);
            this.lblStrongCount.Name = "lblStrongCount";
            this.lblStrongCount.Size = new System.Drawing.Size(35, 13);
            this.lblStrongCount.TabIndex = 6;
            this.lblStrongCount.Text = "label7";
            // 
            // lblVeryStrongCount
            // 
            this.lblVeryStrongCount.AutoSize = true;
            this.lblVeryStrongCount.Location = new System.Drawing.Point(93, 397);
            this.lblVeryStrongCount.Name = "lblVeryStrongCount";
            this.lblVeryStrongCount.Size = new System.Drawing.Size(35, 13);
            this.lblVeryStrongCount.TabIndex = 7;
            this.lblVeryStrongCount.Text = "label8";
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblVeryStrongCount);
            this.Controls.Add(this.lblStrongCount);
            this.Controls.Add(this.lblModerateCount);
            this.Controls.Add(this.lblWeakCount);
            this.Controls.Add(this.lblLowest);
            this.Controls.Add(this.lblHighest);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblTotal);
            this.Name = "ReportForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblHighest;
        private System.Windows.Forms.Label lblLowest;
        private System.Windows.Forms.Label lblWeakCount;
        private System.Windows.Forms.Label lblModerateCount;
        private System.Windows.Forms.Label lblStrongCount;
        private System.Windows.Forms.Label lblVeryStrongCount;
    }
}