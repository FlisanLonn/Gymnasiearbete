using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel5 : Form
    {
        private List<string> frågor;
        private List<string> rättSvar;
        private List<List<string>> alternativ;
        private List<int> felaktigaFrågor;
        private int aktuellFrågaIndex = 0;
        private string valtSvar = ""; // användarens val
        private Label lblScore;       // label för poäng
        private Button valtKnapp = null; // den knapp som användaren valt
        private bool ärFelRunda = false;

        public FormLevel5()
        {
            InitializeComponent();
            InitData();
            KnytKnappar();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;

            // Skapa label för poäng
            lblScore = new Label();
            lblScore.Location = new Point(10, 10);
            lblScore.AutoSize = true;
            this.Controls.Add(lblScore);
            UppdateraScore();

            VisaFråga();
        }

        private void InitData()
        {
            frågor = new List<string>();
            rättSvar = new List<string>();
            alternativ = new List<List<string>>();
            felaktigaFrågor = new List<int>();

            // Exempel på frågor
            frågor.Add("Hur tar du reda på vilken Windows-version du har?");
            rättSvar.Add("windows+r, skriv “winver” + enter");
            alternativ.Add(new List<string> { "windows+r, skriv “winver” + enter", "ctrl+r", "touch + filnamn", "REN gammalfilnamn nyfilnamn", "windows knappen + r, cmd enter" });

            frågor.Add("Hur rensar man papperskorgen via inställningarna?");
            rättSvar.Add("inställningar + lagring + rekommendationer för rensning + tryck på papperskorgen och sedan tryck på rensa knappen");
            alternativ.Add(new List<string> { "inställningar + lagring + rekommendationer för rensning + tryck på papperskorgen och sedan tryck på rensa knappen", "windows+r, skriv “winver” + enter", "ctrl+r", "REN gammalfilnamn nyfilnamn", "touch + filnamn" });

            frågor.Add("Hur uppdaterar man en sida?");
            rättSvar.Add("ctrl+r");
            alternativ.Add(new List<string> { "ctrl+r", "windows+r, skriv “winver” + enter", "touch + filnamn", "REN gammalfilnamn nyfilnamn", "windows knappen + r, cmd enter" });

            frågor.Add("Hur öppnar man CMD snabbt via Windows-knappen?");
            rättSvar.Add("windows knappen + r, cmd enter");
            alternativ.Add(new List<string> { "windows knappen + r, cmd enter", "ctrl+r", "touch + filnamn", "REN gammalfilnamn nyfilnamn", "windows+r, skriv “winver” + enter" });

            frågor.Add("Hur byter man namn på en fil?");
            rättSvar.Add("REN gammalfilnamn nyfilnamn");
            alternativ.Add(new List<string> { "REN gammalfilnamn nyfilnamn", "windows+r, skriv “winver” + enter", "ctrl+r", "touch + filnamn", "windows knappen + r, cmd enter" });

            frågor.Add("Hur skapar man en ny fil?");
            rättSvar.Add("touch + filnamn");
            alternativ.Add(new List<string> { "touch + filnamn", "REN gammalfilnamn nyfilnamn", "ctrl+r", "windows+r, skriv “winver” + enter", "windows knappen + r, cmd enter" });
        }

        private void KnytKnappar()
        {
            btnL5_1.Click += SvarKnapp_Click;
            btnL5_2.Click += SvarKnapp_Click;
            btnL5_3.Click += SvarKnapp_Click;
            btnL5_4.Click += SvarKnapp_Click;
            btnL5_5.Click += SvarKnapp_Click;

            btnNästa.Click += btnNästa_Click;
        }

        private void VisaFråga()
        {
            if (aktuellFrågaIndex >= frågor.Count)
            {
                if (!ärFelRunda && felaktigaFrågor.Count > 0)
                {
                    // Starta felrundan
                    List<string> nyaFrågor = new List<string>();
                    List<string> nyaRättSvar = new List<string>();
                    List<List<string>> nyaAlternativ = new List<List<string>>();

                    foreach (int i in felaktigaFrågor)
                    {
                        nyaFrågor.Add(frågor[i]);
                        nyaRättSvar.Add(rättSvar[i]);
                        nyaAlternativ.Add(alternativ[i]);
                    }

                    frågor = nyaFrågor;
                    rättSvar = nyaRättSvar;
                    alternativ = nyaAlternativ;

                    felaktigaFrågor.Clear();
                    aktuellFrågaIndex = 0;
                    ärFelRunda = true;

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                    VisaFråga();
                    return;
                }
                else
                {
                    // Alla frågor klara
                    GameState.Level5Klar = true;
                    MessageBox.Show("Alla frågor klara! Din slutliga poäng: " + GameState.Score);

                    Levels levels = new Levels();
                    levels.Show();
                    this.Hide();
                    return;
                }
            }

            // Visa aktuell fråga
            lblFråga.Text = frågor[aktuellFrågaIndex];
            btnL5_1.Text = alternativ[aktuellFrågaIndex][0];
            btnL5_2.Text = alternativ[aktuellFrågaIndex][1];
            btnL5_3.Text = alternativ[aktuellFrågaIndex][2];
            btnL5_4.Text = alternativ[aktuellFrågaIndex][3];
            btnL5_5.Text = alternativ[aktuellFrågaIndex][4];

            valtSvar = "";
            if (valtKnapp != null)
            {
                valtKnapp.BackColor = SystemColors.Control;
                valtKnapp = null;
            }
        }

        private void SvarKnapp_Click(object sender, EventArgs e)
        {
            Button knapp = sender as Button;
            valtSvar = knapp.Text;

            if (valtKnapp != null)
                valtKnapp.BackColor = SystemColors.Control;

            knapp.BackColor = Color.LightBlue;
            valtKnapp = knapp;
        }

        private void btnNästa_Click(object sender, EventArgs e)
        {
        }
            

        private void UppdateraScore()
        {
            if (lblScore != null)
                lblScore.Text = "Poäng: " + GameState.Score;
        }

        private void btnNästa__Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(valtSvar))
            {
                MessageBox.Show("Välj ett svar innan du trycker på Nästa!");
                return;
            }

            if (valtSvar.ToLower() == rättSvar[aktuellFrågaIndex].ToLower())
            {
                MessageBox.Show("Rätt!");
                GameState.Score += 5;
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + rättSvar[aktuellFrågaIndex]);
                if (!felaktigaFrågor.Contains(aktuellFrågaIndex))
                    felaktigaFrågor.Add(aktuellFrågaIndex);
            }

            UppdateraScore();
            aktuellFrågaIndex++;
            VisaFråga();
        }
        //private void CenterControls()
        //{
        //    foreach (Control c in this.Controls)
        //    {
        //        c.Left = (this.ClientSize.Width - c.Width) / 2;
        //    }
        //}

        private void btnL5_2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnL5_5_Click(object sender, EventArgs e)
        {

        }
    }
}
