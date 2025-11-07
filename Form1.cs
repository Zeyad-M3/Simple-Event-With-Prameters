using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleEventWithPrameters
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void myUserControl1_OnCalculationComplete(int obj)
        {

        }

        private void myUserControl1_OnCalculationComplete_1(int obj)
        {
            if(obj > 10)
            {
                MessageBox.Show("Result is greater than 10");
            }
            else
            {
                MessageBox.Show("Result is 10 or less");
            }
        }

        private void myUserControl1_Click(object sender, EventArgs e)
        {

        }

        private void myUserControl1_OnCalculationComplete_1(object sender, MyUserControl.CalculationCompleteEventArgs e)
        {

        }

        private void myUserControl1_OnCalculationComplete(object sender, MyUserControl.CalculationCompleteEventArgs e)
        {
           
            MessageBox.Show($"Result: {e.Results}, Val1: {e.Val1}, Val2: {e.Val2}, AVG: {e.AVG}");

        }
    }
}
