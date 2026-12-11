namespace calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            Button clicked = (Button)sender!;

            if (!double.TryParse(txtFirst.Text, out double a) ||
                !double.TryParse(txtSecond.Text, out double b))
            {
                MessageBox.Show("Please enter valid numbers in both boxes.",
                    "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((clicked.Text == "÷" || clicked.Text == "/") && b == 0)
            {
                MessageBox.Show("Cannot divide by zero.",
                    "Math error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResult.Text = "";
                return;
            }

            txtResult.Text = Calculate(a, b, clicked.Text).ToString();
        }

        private double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "×":
                case "*": return a * b;
                case "÷":
                case "/": return a / b;
                default: throw new ArgumentException("Unknown operator");
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
    }
}