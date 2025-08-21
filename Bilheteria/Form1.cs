using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bilheteria
{
    public partial class Form1 : Form
    {
        private RadioButton myRadioButton;
        private Label myLabel;
        private CheckBox[,] assentos;
        private int faturamento = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeMyComponents();
            InitializeMatrizAssentos();
        }

        private void InitializeMyComponents()
        {
            myRadioButton = new RadioButton();
            myRadioButton.Parent = this;
            myRadioButton.Text = "Faturamento";
            myRadioButton.Location = new Point(60, 130);
            myRadioButton.AutoSize = true;
            myRadioButton.Click += new EventHandler(showFaturamento);
            myLabel = new Label();
            myLabel.Parent = this;
            myLabel.Location = new Point(360, 60);
            myLabel.AutoSize = true;
            myLabel.Visible = false;
        }

        private void InitializeMatrizAssentos()
        {
            assentos = new CheckBox[15, 40];

            for(int i = 0; i<15; i++)
            {
                for(int j = 0; j < 40; j++)
                {
                    assentos[i, j] = new CheckBox();
                    assentos[i, j].Parent = this;
                    assentos[i, j].Text = ".";
                    assentos[i, j].Tag = (i + 1).ToString();
                    assentos[i, j].Top = (i * 20) + 20;
                    assentos[i, j].Left = (j * 50) + 50;
                    assentos[i, j].Width = 40;
                    assentos[i, j].Location = new Point(360 + (j * 45), 60 + (i * 30));
                    assentos[i, j].Click += new EventHandler(clicouNaCaixinha);
                    assentos[i, j].Visible = false;
                }
            }
        }

        private void hideAllAssentos(object sender, EventArgs e)
        {
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 40; j++)
                {
                    assentos[i, j].Visible = false;
                }
            }
        }

        private void clicouNaCaixinha(object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            int i = int.Parse((string)checkBox.Tag);

            checkBox.Text = (checkBox.Checked ? "#" : ".");

            if (checkBox.Checked)
            {
                if (i <= 5)
                {
                    faturamento += 50; // Cada assento custa 50
                }
                else if (i <= 10)
                {
                    faturamento += 30; // Cada assento custa 30
                }
                else
                {
                    faturamento += 15; // Cada assento custa 15
                }
            }
            else
            {
                if (i <= 5)
                {
                    faturamento -= 50; // Cada assento custa 50
                }
                else if (i <= 10)
                {
                    faturamento -= 30; // Cada assento custa 30
                }
                else
                {
                    faturamento -= 15; // Cada assento custa 15
                }
            }
        }

        private void reservarAssento(object sender, EventArgs e)
        {
            myLabel.Visible = false;

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 40; j++)
                {
                    assentos[i, j].Visible = true;
                    assentos[i, j].Enabled = true;
                    if (!assentos[i, j].Checked)
                    {
                        assentos[i, j].AutoCheck = true;
                    }
                }
            }
        }

        private void showAssentos(object sender, EventArgs e)
        {
            myLabel.Visible = false;

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 40; j++)
                {
                    assentos[i, j].Visible = true;
                    assentos[i, j].Enabled = false;
                }
            }
        }

        private void showFaturamento(object sender, EventArgs e)
        {
            hideAllAssentos(sender, e);
            myLabel.Text = "Faturamento: R$ " + faturamento;
            myLabel.Visible = true;
        }

        private void finalizarBilheteria(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
