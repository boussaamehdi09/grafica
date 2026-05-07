namespace grafica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n1, n2, somma;
            n1 = Convert.ToInt32(num1txt.Text);
            n2 = Convert.ToInt32(num2txt.Text);
            somma = n1 + n2;
            lblrisultato.Text = "Risultato: " + somma;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int n1, n2, mul;
            n1 = Convert.ToInt32(num1txt.Text);
            n2 = Convert.ToInt32(num2txt.Text);
            mul  = n1 * n2;
            lblrisultato.Text = "Risultato: " + mul;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int n1, n2, sot;
            n1 = Convert.ToInt32(num1txt.Text);
            n2 = Convert.ToInt32(num2txt.Text);
            sot = n1 - n2;
            lblrisultato.Text = "Risultato: " + sot;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double div, n1, n2;
            
            n1 = Convert.ToDouble(num1txt.Text);
            n2 = Convert.ToDouble(num2txt.Text);
            div = n1 / n2;
            
            lblrisultato.Text = "Risultato: " + div;
        }
    }
}
