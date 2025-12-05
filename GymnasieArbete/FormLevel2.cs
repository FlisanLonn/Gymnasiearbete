
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymnasieArbete;

namespace GymnasieArbete
{
    public partial class FormLevel2 : Form
    {
        public FormLevel2()
        {
            InitializeComponent();

            // Kontrollera att Level 1 är klar
            if (!GameState.Level1Klar)
            {
                MessageBox.Show("Du måste klara Level 1 först!");
                this.Close();
                return;
            }

            // Här kan du fylla på Level 2-frågor
        }
    }
}
