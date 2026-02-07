using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ganac_IT202NS_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void labelResults_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textBox1.Text);
            double n2 = Convert.ToDouble(textBox2.Text);
            double n3 = Convert.ToDouble(textBox3.Text);
            double n4 = Convert.ToDouble(textBox4.Text);
            double n5 = Convert.ToDouble(textBox5.Text);

            double max = Math.Max(n1, Math.Max(n2, Math.Max(n3, Math.Max(n4, n5))));
            double min = Math.Min(n1, Math.Min(n2, Math.Min(n3, Math.Min(n4, n5))));

            labelResults.Text =

                "Absolute Values: " +
                Math.Abs(n1) + ", " + Math.Abs(n2) + ", " + Math.Abs(n3) + ", " +
                Math.Abs(n4) + ", " + Math.Abs(n5) + "\n" +

                "Square Roots: " +
                Math.Sqrt(n1) + ", " + Math.Sqrt(n2) + ", " + Math.Sqrt(n3) + ", " +
                Math.Sqrt(n4) + ", " + Math.Sqrt(n5) + "\n" +

                "Floor Values: " +
                Math.Floor(n1) + ", " + Math.Floor(n2) + ", " + Math.Floor(n3) + ", " +
                Math.Floor(n4) + ", " + Math.Floor(n5) + "\n" +

                "Maximum Value: " + max + "\n" +
                "Minimum Value: " + min;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
         
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonClear_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            labelResults.Text = "";
            textBox1.Focus();
        }

        private void buttonExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}

