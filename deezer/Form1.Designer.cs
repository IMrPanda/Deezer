namespace deezer
{
    partial class DEEZER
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
            components = new System.ComponentModel.Container();
            mainpanel = new Panel();
            panel7 = new Panel();
            panel6 = new Panel();
            panel5 = new Panel();
            panel4 = new Panel();
            panel3 = new Panel();
            panel2 = new Panel();
            panel1 = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            mainpanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainpanel
            // 
            mainpanel.BorderStyle = BorderStyle.FixedSingle;
            mainpanel.Controls.Add(panel7);
            mainpanel.Controls.Add(panel6);
            mainpanel.Controls.Add(panel5);
            mainpanel.Controls.Add(panel4);
            mainpanel.Controls.Add(panel3);
            mainpanel.Controls.Add(panel2);
            mainpanel.Controls.Add(panel1);
            mainpanel.Location = new Point(5, 5);
            mainpanel.Name = "mainpanel";
            mainpanel.Size = new Size(531, 396);
            mainpanel.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.BackColor = Color.LimeGreen;
            panel7.Location = new Point(455, 9);
            panel7.Name = "panel7";
            panel7.Size = new Size(69, 387);
            panel7.TabIndex = 1;
            // 
            // panel6
            // 
            panel6.BackColor = Color.MidnightBlue;
            panel6.Location = new Point(380, 9);
            panel6.Name = "panel6";
            panel6.Size = new Size(69, 387);
            panel6.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Indigo;
            panel5.Location = new Point(305, 9);
            panel5.Name = "panel5";
            panel5.Size = new Size(69, 387);
            panel5.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Purple;
            panel4.Location = new Point(230, 9);
            panel4.Name = "panel4";
            panel4.Size = new Size(69, 387);
            panel4.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Orange;
            panel3.Location = new Point(155, 9);
            panel3.Name = "panel3";
            panel3.Size = new Size(69, 387);
            panel3.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Goldenrod;
            panel2.Location = new Point(80, 9);
            panel2.Name = "panel2";
            panel2.Size = new Size(69, 387);
            panel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gold;
            panel1.Location = new Point(5, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(69, 387);
            panel1.TabIndex = 0;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // DEEZER
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 408);
            Controls.Add(mainpanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DEEZER";
            Text = "DEEZER";
            mainpanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel mainpanel;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel1;
        private System.Windows.Forms.Timer timer1;
    }
}
