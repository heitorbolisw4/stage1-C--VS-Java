namespace calculadora
{
    public partial class Form1 : Form
    {
        decimal num1;
        string operacao;
        decimal num2;
        decimal resultado;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDecimal(textBox1.Text);
            string resultFinal;
            try
            {
                if (operacao == "+")
                {
                    resultado = num1 + num2;

                }
                else if (operacao == "-")
                {
                    resultado = num1 - num2;
                }
                else if (operacao == "*")
                {
                    resultado = num1 * num2;
                }
                else if (operacao == "/")
                {
                    resultado = num1 / num2;
                }
                resultFinal = Convert.ToString(resultado);
                textBox1.Text = resultFinal;

            }
            catch (Exception)
            {
                textBox1.Text = "Operação Inválida";
            }

        }

        private void button15_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDecimal(textBox1.Text);
            operacao = "+";
            textBox1.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDecimal(textBox1.Text);
            operacao = "-";
            textBox1.Text = "";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDecimal(textBox1.Text);
            operacao = "*";
            textBox1.Text = "";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDecimal(textBox1.Text);
            operacao = "/";
            textBox1.Text = "";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            num1 = 0;
            operacao = "";
            num2 = 0;
            resultado = 0;
            textBox1.Text = "";
        }
    }
}
