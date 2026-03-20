using System;
using System.Windows.Forms;

namespace wf324
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double velocity = trackBar1.Value;
            double g = 9.81; 
            double height = (velocity * velocity) / (2 * g);

            lblHeight.Text = "h = " + Math.Round(height, 2) + " м";
            lblVelocity.Text = trackBar1.Value.ToString();
        }
    }
}