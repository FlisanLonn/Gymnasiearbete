using System;
using System.Collections.Generic;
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

        public FormLevel5()
        {
            InitializeComponent();
            InitData();
            KnytKnappar();
            VisaFråga();
        }

        private void InitData()
        {
            frågor = new List<string>();
            rättSvar = new List<string>();
            alternativ = new List<List<string>>();
            felaktigaFrågor = new List<int>();

            // 1
            frågor.Add("Hur tar du reda på vilken Windows-version du har?");
            rättSvar.Add("windows+r, skriv “winver” + enter");
            alternativ.Add(new List<string> { "windows+r, skriv “winver” + enter", "ctrl+r", "touch + filnamn", "REN gammalfilnamn nyfilnamn", "windows knappen + r, cmd enter" });

            // 2
            frågor.Add("Hur rensar man papperskorgen via inställningarna?");
            rättSvar.Add("inställningar + lagring + rekommendationer för rensning + tryck på papperskorgen och sedan tryck på rensa knappen");
            alternativ.Add(new List<string> { "inställningar + lagring + rekommendationer för rensning + tryck på papperskorgen och sedan tryck på rensa knappen",
                                             "windows+r, skriv “winver” + enter",
                                             "ctrl+r",
                                             "REN gammalfilnamn nyfilnamn",
                                             "touch + filnamn" });

            // 3
            frågor.Add("Hur uppdaterar man en sida?");
            rättSvar.Add("ctrl+r");
            alternativ.Add(new List<string> { "ctrl+r", "windows+r, skriv “winver” + enter", "touch + filnamn", "REN gammalfilnamn nyfilnamn", "windows knappen + r, cmd enter" });

            // 4
            frågor.Add("Hur öppnar man CMD snabbt via Windows-knappen?");
            rättSvar.Add("windows knappen + r, cmd enter");
            alternativ.Add(new List<string> { "windows knappen + r, cmd enter", "ctrl+r", "touch + filnamn", "REN gammalfilnamn nyfilnamn", "windows+r, skriv “winver” + enter" });

            // 5
            frågor.Add("Hur byter man namn på en fil?");
            rättSvar.Add("REN gammalfilnamn nyfilnamn");
            alternativ.Add(new List<string> { "REN gammalfilnamn nyfilnamn", "windows+r, skriv “winver” + enter", "ctrl+r", "touch + filnamn", "windows knappen + r, cmd enter" });

            // 6
            frågor.Add("Hur skapar man en ny fil?");
            rättSvar.Add("touch + filnamn");
            alternativ.Add(new List<string> { "touch + filnamn", "REN gammalfilnamn nyfilnamn", "ctrl+r", "windows+r, skriv “winver” + enter", "windows knappen + r, cmd enter" });
        }

        private void KnytKnappar()
        {
            btnFörslag1.Click += SvarKnapp_Click;
            btnFörslag2.Click += SvarKnapp_Click;
            btnFörslag3.Click += SvarKnapp_Click;
            btnFörslag4.Click += SvarKnapp_Click;
            btnFörslag5.Click += SvarKnapp_Click;
        }

        private void VisaFråga()
        {
            if (aktuellFrågaIndex >= frågor.Count)
            {
                if (felaktigaFrågor.Count > 0)
                {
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

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                }
                else
                {
                    MessageBox.Show("Alla frågor klara!");
                    GameState.Level4Klar = true;

                    Levels levels = new Levels();
                    levels.Show();
                    this.Hide();
                    return;
                }
            }

            if (aktuellFrågaIndex < frågor.Count)
            {
                lblFråga.Text = frågor[aktuellFrågaIndex];
                btnFörslag1.Text = alternativ[aktuellFrågaIndex][0];
                btnFörslag2.Text = alternativ[aktuellFrågaIndex][1];
                btnFörslag3.Text = alternativ[aktuellFrågaIndex][2];
                btnFörslag4.Text = alternativ[aktuellFrågaIndex][3];
                btnFörslag5.Text = alternativ[aktuellFrågaIndex][4];
            }
        }

        private void SvarKnapp_Click(object sender, EventArgs e)
        {
            Button knapp = sender as Button;
            string användarSvar = knapp.Text;

            if (användarSvar.ToLower() == rättSvar[aktuellFrågaIndex].ToLower())
            {
                MessageBox.Show("Rätt!");
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + rättSvar[aktuellFrågaIndex]);
                if (!felaktigaFrågor.Contains(aktuellFrågaIndex))
                    felaktigaFrågor.Add(aktuellFrågaIndex);
            }

            aktuellFrågaIndex++;
            VisaFråga();
        }
    }
}
