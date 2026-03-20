namespace wf324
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
            trackBar1 = new TrackBar();
            label1 = new Label();
            lblVelocity = new Label();
            button1 = new Button();
            lblHeight = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(12, 15);
            trackBar1.Margin = new Padding(3, 4, 3, 4);
            trackBar1.Maximum = 50;
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(260, 56);
            trackBar1.TabIndex = 0;
            trackBar1.TickFrequency = 5;
            trackBar1.Value = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 89);
            label1.Name = "label1";
            label1.Size = new Size(139, 20);
            label1.TabIndex = 1;
            label1.Text = "Начальная V (м/с):";
            // 
            // lblVelocity
            // 
            lblVelocity.AutoSize = true;
            lblVelocity.Location = new Point(157, 90);
            lblVelocity.Name = "lblVelocity";
            lblVelocity.Size = new Size(17, 20);
            lblVelocity.TabIndex = 2;
            lblVelocity.Text = "1";
            // 
            // button1
            // 
            button1.Location = new Point(12, 114);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(260, 29);
            button1.TabIndex = 3;
            button1.Text = "Рассчитать высоту";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(12, 160);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(0, 20);
            lblHeight.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(292, 201);
            Controls.Add(lblHeight);
            Controls.Add(button1);
            Controls.Add(lblVelocity);
            Controls.Add(label1);
            Controls.Add(trackBar1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Калькулятор высоты";
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblVelocity;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblHeight;
    }
}