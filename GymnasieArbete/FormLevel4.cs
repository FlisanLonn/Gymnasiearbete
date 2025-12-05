using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel4 : Form
    {
        private List<string> frågaText;
        private List<string> svar;
        private List<List<string>> alternativ; // Varje fråga har en lista med knappalternativ
        private int aktuellFråga = 0;
        public FormLevel4()
        {
            InitializeComponent();
        }

        private void btnFörslag1_Click(object sender, EventArgs e)
        {
            Button knapp = sender as Button;
            if (knapp.Text.ToLower() == svar[aktuellFråga].ToLower())
            {
                MessageBox.Show("Rätt!");
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);
            }

            aktuellFråga++;
            VisaNyFråga();
        }
    }
}
