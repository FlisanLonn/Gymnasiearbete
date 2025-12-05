using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GymnasieArbete;

namespace GymnasieArbete
{
    public partial class Levels : Form
    {
        public Levels()
        {
            InitializeComponent();
        }
        private void btnlevel1_Click(object sender, EventArgs e)
        {
            FormLevel1 level1 = new FormLevel1();
            level1.Show();
            this.Hide();
        }

        private void btnLevel2_Click(object sender, EventArgs e)
        {
            if (!GameState.Level1Klar)
            {
                MessageBox.Show("Du måste klara Level 1 innan du kan spela Level 2!");
                return;
            }

            FormLevel2 level2 = new FormLevel2();
            level2.Show();
            this.Hide();
        }

       

        private void Levels_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnTestLevel3_Click(object sender, EventArgs e)
        {
                   
            FormLevel3 level3 = new FormLevel3();
            level3.Show();
        }
    
    }


}
