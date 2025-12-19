using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class Levels : Form
    {

        public Levels()
        {
            InitializeComponent();


            //this.Load += Levels_Load;

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;
            
            this.Load += Levels_Load_1;  



        }


        
        private void Levels_Load_1(object sender, EventArgs e)
        {
            if (!GameState.VisaGenvägar)
            {
                btnTestLevel2.Visible = false;
                btnTestLevel3.Visible = false;
                btnTestLevel4.Visible = false;
                btnTestLevel5.Visible = false;
            }
            else
            {
                btnTestLevel2.Visible = true;
                btnTestLevel3.Visible = true;
                btnTestLevel4.Visible = true;
                btnTestLevel5.Visible = true;
            }

        }

        private void btnLevel1_Click_1(object sender, EventArgs e)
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

        private void btnLevel3_Click_1(object sender, EventArgs e)
        {
            if (!GameState.Level1Klar || !GameState.Level2Klar)
            {
                MessageBox.Show("Du måste klara Level 1 och 2 innan du kan spela Level 3!");
                return;
            }

            FormLevel3 level3 = new FormLevel3();
            level3.Show();
            this.Hide();
        }

        private void btnLevel4_Click(object sender, EventArgs e)
        {
            if (!GameState.Level1Klar || !GameState.Level2Klar || !GameState.Level3Klar)
            {
                MessageBox.Show("Du måste klara Level 1, 2 och 3 innan du kan spela Level 4!");
                return;
            }

            FormLevel4 level4 = new FormLevel4();
            level4.Show();
            this.Hide();
        }

        private void btnLevel5_Click(object sender, EventArgs e)
        {
            if (!GameState.Level1Klar || !GameState.Level2Klar || !GameState.Level3Klar || !GameState.Level4Klar)
            {
                MessageBox.Show("Du måste klara Level 1, 2, 3 och 4 innan du kan spela Level 5!");
                return;
            }

            FormLevel5 level5 = new FormLevel5();
            level5.Show();
            this.Hide();
        }

        private void btnTestLevel3_Click(object sender, EventArgs e)
        {
            FormLevel3 level3 = new FormLevel3();
            level3.Show();
        }

        private void btnTestLevel2_Click_1(object sender, EventArgs e)
        {
            FormLevel2 level2 = new FormLevel2();
            level2.Show();
        }

        private void btnTestLevel4_Click_1(object sender, EventArgs e)
        {
            FormLevel4 level4 = new FormLevel4();
            level4.Show();
        }

        private void btnTestLevel5_Click(object sender, EventArgs e)
        {
            FormLevel5 level5 = new FormLevel5();
            level5.Show();
        }


    }
}

