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
    public partial class MyUserControl : UserControl
    {
        public class CalculationCompleteEventArgs : EventArgs
        {
            public float Results { get; }
            public float Val1 { get; }
            public float Val2 { get; }
            public float AVG { get; }

            public CalculationCompleteEventArgs(float Results, float Val1, float Val2,  float AVG)
            {
                this.Results = Results;
                this.Val1 = Val1;
                this.Val2 = Val2;
                
                this.AVG = AVG;
            }
        }

        public event EventHandler<CalculationCompleteEventArgs> OnCalculationComplete;



        protected virtual void RaiseOnCalulationComplete(float Results, float Val1, float Val2, float Avg)
        {
            CalculationCompleteEventArgs e = new CalculationCompleteEventArgs(Results, Val1, Val2, Avg);
            OnCalculationComplete?.Invoke(this, e);
        }




        public MyUserControl()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            float Val1, Val2;
            Val1 = Convert.ToInt32(txtNumber1.Text);
            Val2 = Convert.ToInt32(txtNumber2.Text);
            

            float Result = Val1 + Val2 ;

            float AVG = Result / 2;

            if (OnCalculationComplete != null) RaiseOnCalulationComplete(Result, Val1, Val2, AVG);


        }
    }
}
