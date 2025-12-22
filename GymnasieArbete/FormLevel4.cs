using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel4 : Form
    {
        private List<string> frågor;
        private List<string> rättSvar;
        private List<List<string>> alternativ;
        private List<int> felaktigaFrågor;
        private int aktuellFrågaIndex = 0;
        private string valtSvar = ""; // Lagrar användarens val
        private Button valtKnapp = null; // Håller koll på vilken knapp som är vald
        private bool ärFelRunda = false;

        private int totaltAntalFrågor;
        private int ordinarieFrågaIndex = 0; // Håller koll på vilken fråga man är på i ordinarie runda
        private int felrundaFrågaNummer = 0; // Håller koll på frågenummer i felrundan
        private int totaltFelFrågor = 0; // Totalt antal frågor i felrundan

        public FormLevel4()
        {
            InitializeComponent();
            InitData();
            KnytKnappar();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;

            UppdateraScore();
            VisaFråga();
        }

        private void InitData()
        {
            frågor = new List<string>();
            rättSvar = new List<string>();
            alternativ = new List<List<string>>();
            felaktigaFrågor = new List<int>();

            // Frågor och svar
            frågor.Add("Vilket program/verkyg kan användas för att tvinga ett program att stängas av?");
            rättSvar.Add("aktivitetshanteraren");
            alternativ.Add(new List<string> { "Spotify", "Steam", "Utforskan", "Aktivitetshanteraren", "alt+f4" });

            frågor.Add("Hur öppnar man kommandotolken?");
            rättSvar.Add("win+r, skriv cmd, enter");
            alternativ.Add(new List<string> { "win+r, skriv cmd, enter", "tryck på spacebar fem gånger", "f4", "ctrl+alt+del", "alt+ctrl+win" });

            frågor.Add("Hur öppnar man emoji-panelen?");
            rättSvar.Add("Win+. (punkt) eller Win+; (semikolon)");
            alternativ.Add(new List<string> { "f7", "Win+. (punkt) eller Win+; (semikolon)", "f3", "alt+f4", "ctrl+c" });

            frågor.Add("Hur öppnar man aktivitetshanteraren?");
            rättSvar.Add("ctrl+shift+esc");
            alternativ.Add(new List<string> { "shift+tab", "tab", "ctrl+shift+esc", "ctrl+pilupp", "ctrl+pilhöger" });

            frågor.Add("Hur öppnar man Inställningar snabbt");
            rättSvar.Add("win+i");
            alternativ.Add(new List<string> { "shift+3", "f5", "ctrl+minustecken", "win+r", "win+i" });

            frågor.Add("Hur byter man mellan öppna fönster med shortcuts?");
            rättSvar.Add("alt+tab");
            alternativ.Add(new List<string> { "ctrl+/", "home", "tab", "alt+f4", "alt+tab" });

            frågor.Add("Vilken genväg låser datorn snabbt?");
            rättSvar.Add("win+l");
            alternativ.Add(new List<string> { "ctrl+alt+del", "win+d", "win+l", "alt+f4", "ctrl+l" });

            frågor.Add("Vilken genväg öppnar Utforskaren?");
            rättSvar.Add("win+e");
            alternativ.Add(new List<string> { "win+f", "ctrl+e", "win+e", "alt+e", "ctrl+shift+e" });

            totaltAntalFrågor = frågor.Count;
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
                // Starta felrunda om det finns felaktiga frågor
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

                    totaltFelFrågor = frågor.Count;
                    felrundaFrågaNummer = 0; // starta från första felrundan

                    felaktigaFrågor.Clear();
                    aktuellFrågaIndex = 0;
                    ärFelRunda = true;

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                    VisaFråga();
                    return;
                }
                else
                {
                    // Alla frågor är rätt
                    GameState.Level4Klar = true;
                    MessageBox.Show("Grattis! Du klarade Level 4. Nu går vi vidare till Level 5.");

                    Levels levels = new Levels();
                    levels.Show();
                    this.Hide();
                    
                    return;
                }
            }

            // Visa frågetext och alternativ
            lblFråga.Text = frågor[aktuellFrågaIndex];
            btnFörslag1.Text = alternativ[aktuellFrågaIndex][0];
            btnFörslag2.Text = alternativ[aktuellFrågaIndex][1];
            btnFörslag3.Text = alternativ[aktuellFrågaIndex][2];
            btnFörslag4.Text = alternativ[aktuellFrågaIndex][3];
            btnFörslag5.Text = alternativ[aktuellFrågaIndex][4];

            valtSvar = "";

            if (valtKnapp != null)
            {
                valtKnapp.BackColor = SystemColors.Control;
                valtKnapp = null;
            }

            // Visa frågenummer
            if (ärFelRunda)
            {
                lblFrågeNummer.Text = $"Felrunda: Fråga {felrundaFrågaNummer + 1} av {totaltFelFrågor}";
            }
            else
            {
                lblFrågeNummer.Text = $"Fråga {ordinarieFrågaIndex + 1} av {totaltAntalFrågor}";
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
            if (string.IsNullOrEmpty(valtSvar))
            {
                MessageBox.Show("Välj ett svar innan du trycker på Nästa!");
                return;
            }

            // Kontrollera rätt/fel
            if (valtSvar.ToLower() == rättSvar[aktuellFrågaIndex].ToLower())
            {
                MessageBox.Show("Rätt!");
                if (!ärFelRunda) GameState.Score += 5;
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + rättSvar[aktuellFrågaIndex]);
                if (!felaktigaFrågor.Contains(aktuellFrågaIndex)) felaktigaFrågor.Add(aktuellFrågaIndex);
            }

            UppdateraScore();

            // Öka index
            aktuellFrågaIndex++;

            // Om vi är i ordinarie runda, uppdatera ordinarieFrågaIndex
            if (!ärFelRunda) ordinarieFrågaIndex++;

            // Om vi är i felrunda, uppdatera felrunda nummer
            if (ärFelRunda) felrundaFrågaNummer++;

            // Visa nästa fråga direkt
            VisaFråga();
        }

        private void UppdateraScore()
        {
            lblScore4.Text = "Poäng: " + GameState.Score;
        }

        private void lblFråga_Click(object sender, EventArgs e) { }
        private void btnFörslag4_Click(object sender, EventArgs e) { }
        private void FormLevel4_Load(object sender, EventArgs e) { }
    }
}
