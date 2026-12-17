using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Board_game
{
    public partial class FormGioco : Form
    {
        public FormGioco()
        {
            InitializeComponent();
        }
        Random rnd = new Random();
        Random random = new Random();

        private void btn_lancio1_Click(object sender, EventArgs e)
        {

            int numero = rnd.Next(1, 7);            
            int numero2 = random.Next(1, 7);
            int numero3;

            switch (numero)
            {
                case 1:
                    pct_dado.Image = Properties.Resources.dice1;
                    break;
                case 2:
                    pct_dado.Image = Properties.Resources.dice2;
                    break;
                case 3:
                    pct_dado.Image = Properties.Resources.dice3;
                    break;
                case 4:
                    pct_dado.Image = Properties.Resources.dice4;
                    break;
                case 5:
                    pct_dado.Image = Properties.Resources.dice5;
                    break;
                case 6:
                    pct_dado.Image = Properties.Resources.dice6;
                    break;
            }
            switch (numero2)
            {
                case 1:
                    pct_dado.Image = Properties.Resources.dice1;
                    break;
                case 2:
                    pct_dado.Image = Properties.Resources.dice2;
                    break;
                case 3:
                    pct_dado.Image = Properties.Resources.dice3;
                    break;
                case 4:
                    pct_dado.Image = Properties.Resources.dice4;
                    break;
                case 5:
                    pct_dado.Image = Properties.Resources.dice5;
                    break;
                case 6:
                    pct_dado.Image = Properties.Resources.dice6;
                    break;
            }
            numero3 = numero + numero2;
            lbl_risultato.Text = Convert.ToString(numero3);
        }
    }
}
