namespace EmptyWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.numTest = new System.Windows.Forms.NumericUpDown();
            this.tbTest = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numTest)).BeginInit();
            this.SuspendLayout();
            // 
            // numTest
            // 
            this.numTest.DecimalPlaces = 3;
            this.numTest.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.numTest.Increment = new decimal(new int[] {
            1317,
            0,
            0,
            196608});
            this.numTest.Location = new System.Drawing.Point(79, 15);
            this.numTest.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTest.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.numTest.Name = "numTest";
            this.numTest.Size = new System.Drawing.Size(120, 27);
            this.numTest.TabIndex = 0;
            this.numTest.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbTest
            // 
            this.tbTest.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.tbTest.Location = new System.Drawing.Point(79, 55);
            this.tbTest.Name = "tbTest";
            this.tbTest.Size = new System.Drawing.Size(120, 27);
            this.tbTest.TabIndex = 1;
            this.tbTest.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(278, 98);
            this.Controls.Add(this.tbTest);
            this.Controls.Add(this.numTest);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(17, 12, 17, 12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTest)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numTest;
        private System.Windows.Forms.TextBox tbTest;
    }
}
