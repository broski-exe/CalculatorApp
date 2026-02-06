using Microsoft.VisualBasic.Devices;
using System.IO.Pipelines;
using System.Text;

namespace CalculatorApp
{
    public partial class Calculator : Form
    {

        BasicMath newoperation = new BasicMath();



        double operand1, operand2;

        bool plusclicked;
        bool subclicked;
        bool multiclicked;
        bool divisionclicked;

        public Calculator()
        {
            InitializeComponent();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "9";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "-";

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtShowNumbers_TextChanged(object sender, EventArgs e)
        {

            StringBuilder stringConcat = new StringBuilder();
            stringConcat.Append(txtShowNumbers.Text);

        }

        private void btnNum1_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "1";
        }

        private void Calculator_Load(object sender, EventArgs e)
        {
        }



        private void btnAddition_Click(object sender, EventArgs e)
        {
            if (!ReadOperand(out double num1))
            {
                MessageBox.Show("No numbers to perform calculations.");
                return;
            }
            operand1 = num1;
            ResetFlags();// calcultor will know that all other operations are off.
            plusclicked = true;
            txtShowNumbers.Clear();

        }


        private void btnNum2_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "2";
        }

        private void btnNum3_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "3";
        }

        private void btnNum4_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "4";
        }

        private void btnNum5_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "5";
        }

        private void btnNum6_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "6";
        }

        private void btnNum7_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "7";

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtShowNumbers.Clear();
            txtShowNumbers.Clear();
            txtResults.Clear();
            operand1 = 0;
            operand2 = 0;
            ResetFlags();

        }


        private void btnMutliplication_Click(object sender, EventArgs e)
        {
            if (!ReadOperand(out double num1))
            {
                MessageBox.Show("Enter a valid first number before choosing an operator.");
                return;
            }
            operand1 = num1;
            ResetFlags();
            multiclicked = true;
            txtShowNumbers.Clear();

        }


        private void btnDivision_Click(object sender, EventArgs e)

        {
            if (!ReadOperand(out double first))
            {
                MessageBox.Show("Enter a valid first number before choosing an operator.");
                return;
            }
            operand1 = (int)first;
            ResetFlags();
            divisionclicked = true;
            txtShowNumbers.Clear();

        }


        private void btnEnter_Click(object sender, EventArgs e)
        {
            //Assumes that my first number has been clicked!!

            if (!ReadOperand(out double num2))
            {
                MessageBox.Show("Enter a valid second number, then press Enter.");
                return;
            }

            operand2 = num2;
            double result;


            if (plusclicked)
            {
                result = newoperation.Add(operand1, operand2);
            }
            else if (subclicked)
            {
                result = newoperation.Subtract(operand1, operand2);
            }
            else if (multiclicked)
            {
                result = newoperation.Multiply(operand1, operand2);
            }
            else if (divisionclicked)
            {
                result = newoperation.Divide(operand1, operand2);
            }
            else
            {
                MessageBox.Show("Choose an operator (+, -, x, /) before pressing Enter.");
                return;
            }

            txtResults.Text = result.ToString();

            ResetFlags();
            txtShowNumbers.Clear();




        }

        private void ResetFlags()
        {
            bool plusclicked = false;
            bool subclicked = false;
            bool multiclicked = false;
            bool divisionclicked = false;
        }


        private bool ReadOperand(out double value)

        ///return a value inside of Num.Text, 
        {
            return double.TryParse(txtShowNumbers.Text.Trim(), out value);
        }


        private void btnSubtraction_Click(object sender, EventArgs e)
        {
            if (!ReadOperand(out double num1))
            {
                MessageBox.Show("Enter a valid first number before choosing an operator.");
                return;
            }
            operand1 = num1;
            ResetFlags();
            subclicked = true;
            txtShowNumbers.Clear();

        }

        private void txtResults_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            txtShowNumbers.Text += "0";
        }
    }
}


