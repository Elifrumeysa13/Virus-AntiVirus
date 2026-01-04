namespace SimpleAntivirus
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
            label1 = new Label();
            txtPath = new TextBox();
            btnScan = new Button();
            lstResults = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(138, 23);
            label1.TabIndex = 0;
            label1.Text = "Tarama Klasörü:";
            // 
            // txtPath
            // 
            txtPath.Location = new Point(165, 17);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(388, 27);
            txtPath.TabIndex = 1;
            // 
            // btnScan
            // 
            btnScan.BackColor = Color.ForestGreen;
            btnScan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnScan.ForeColor = Color.White;
            btnScan.Location = new Point(254, 70);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(209, 53);
            btnScan.TabIndex = 2;
            btnScan.Text = "Tara ve Temizle";
            btnScan.UseVisualStyleBackColor = false;
            btnScan.Click += btnScan_Click;
            // 
            // lstResults
            // 
            lstResults.FormattingEnabled = true;
            lstResults.Location = new Point(12, 164);
            lstResults.Name = "lstResults";
            lstResults.Size = new Size(558, 264);
            lstResults.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 453);
            Controls.Add(lstResults);
            Controls.Add(btnScan);
            Controls.Add(txtPath);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Basit Antivirüs Programı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPath;
        private Button btnScan;
        private ListBox lstResults;
    }
}
