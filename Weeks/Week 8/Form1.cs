namespace Methods
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            int number1, number2;
            try
            {
                number1 = int.Parse(txtNum1.Text);
                number2 = int.Parse(txtNum2.Text);

                if (number1 > 0 && number2 > 0)
                {
                    // Calling method
                    Sum(number1, number2);
                }
                else
                {
                    MessageBox.Show("Number must be greater than 0");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void Sum(int x, int y)
        {
            int z = x + y;
            int y = x * y;
            lblSum.Text = z.ToString();

            // Named Argument
            // Sum(x: 10, y: 3);
        }

        // Default Argument 
        public void Sums(int A, int B = 4)
        {
            int z = A + B;
            lblSum.Text = z.ToString();

        }
    }
}
