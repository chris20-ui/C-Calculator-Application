using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {
        private CalculatorClass cal;
        private double num1;
        private double num2;
        public FrmCalculator()
        {
            InitializeComponent();
            cal = new CalculatorClass();
            cbOperator.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cbOperator.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                num1 = Convert.ToDouble(txtBoxInput1.Text);
                num2 = Convert.ToDouble(txtBoxInput2.Text);

                cal.Clear();
                string op = cbOperator.SelectedItem?.ToString();

                if (op == "+") cal.CalculateEvent += cal.GetSum;
                else if (op == "-") cal.CalculateEvent += cal.GetDifference;
                else if (op == "*") cal.CalculateEvent += cal.GetProduct;
                else if (op == "/") cal.CalculateEvent += cal.GetQuotient;
                else
                {
                    lblDisplayTotal.Text = "";
                    MessageBox.Show("Select an operator.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                double result = cal.Execute(num1, num2);
                lblDisplayTotal.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
