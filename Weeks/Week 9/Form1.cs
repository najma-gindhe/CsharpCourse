using System.Security.Cryptography.X509Certificates;

namespace Result_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Reading Marks
                double programming, database, networking;

                programming = double.Parse(txtProgramming.Text);
                database = double.Parse(txtDatabase.Text);
                networking = double.Parse(txtNetworking.Text);

                // Reading Student Name
                // Creating Variable to store Student Name

                string FullName;
                FullName = txtStudentName.Text.Trim();

                if (FullName == "")
                {

                    MessageBox.Show("Fadlan soo gali magacada");
                    return;
                }

                // Checking if name contains digits

                if (FullName.Any(char.IsDigit))
                {
                    MessageBox.Show("Fullname is not allowed to contain digits");
                    return;

                }

                // Check if the student name is in uppercase using isUppercase check
                if (!char.IsUpper(FullName[0]))
                {
                    MessageBox.Show("Fullname should start with an uppercase letter");
                    return;
                }

                // Checking Length 
                if (FullName.Length < 12)
                {
                    MessageBox.Show("Please Insert Fullname");
                    return;
                }




                if (!validatemarks(programming, database, networking))
                {
                    MessageBox.Show("marks input between 0 _ 100");
                    return;
                }

                // calling sum function
                double summarks = Sum(programming, database, networking);
                // display 
                lblTotal.Text = summarks.ToString();

                // calling avg
                double avg;
                avg = Average(summarks);
                lblAverage.Text = avg.ToString();
            }





            catch (Exception ex)

            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(" Marks waxa lo ogolyahay double kaliya");
            }

        } // end of button

        // Validating Marks 
        public bool validatemarks(double p, double d, double n)
        {
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                MessageBox.Show("Marks between (1-100)");
                return false;
            }
            return true;
        }

        // create function using sum
        public double Sum (double p, double d, double n)
        {   
            // create local variable
            double Sum = p + d + n;
            return Sum;
        }

        // Create function calculating marks
        public double Average(double total)
        {
            double avg;
            avg = total / 3;
            return avg;
        }

        //
        public String grades(double grade)
        {
            if(grade>=90)
            {
                return "A";
            }

            if (grade>=80)
            {  
                return "B";
            }

            return "F";

        }

        // status
        public string status(double status)
        {
            if (status >= 50)
            {
                return "pass";
            }
            else
            {
                return "false";
            }
        }


              
    }
}
