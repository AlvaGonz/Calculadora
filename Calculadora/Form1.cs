using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Calculadora : Form
    {
        double valor1;
        double valor2;
        double resultado;
        string opera;
    


        public Calculadora()
        {
            InitializeComponent();
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }

        private void Calculadora_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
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

        private void button21_Click(object sender, EventArgs e)
        {
            valor2 = double.Parse(textBox1.Text);
            switch (opera) 
            {
                //suma
                case "+":
                    resultado = valor1 + valor2;
                    textBox1.Text = resultado.ToString();
                    break;
                //resta
                case "-":
                    resultado = valor1 - valor2;
                    textBox1.Text = resultado.ToString();
                    break;
                //multiplicacion
                case "*":
                    resultado = valor1 * valor2;
                    textBox1.Text = resultado.ToString();
                    break;
                //division
                case "/":
                    resultado = valor1 / valor2;
                    textBox1.Text = resultado.ToString();
                    break;
            }
            textBox2.Clear();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            opera = "+";
            valor1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            textBox2.Text = valor1.ToString() + " +"; 
        }

        private void button14_Click(object sender, EventArgs e)
        {
            opera = "-";
            valor1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            textBox2.Text = valor1.ToString() + " -";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            opera = "*";
            valor1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            textBox2.Text = valor1.ToString() + " x";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            opera = "/";
            valor1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            textBox2.Text = valor1.ToString() + " ÷";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            //CE
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            opera = "raiz";
            valor1 = double.Parse(textBox1.Text);
            resultado = valor1;
            textBox1.Text = Math.Sqrt(valor1).ToString();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            
        }

        private void button16_Click(object sender, EventArgs e)
        {   //borrado
            if (textBox1.Text.Length == 1)
                textBox1.Text = "";
            else
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
         
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text += ".";
        }
    }
}
