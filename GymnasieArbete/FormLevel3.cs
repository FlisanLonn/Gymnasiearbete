using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel3 : Form
    {
        private List<int> frågor;
        private List<int> felaktigaFrågor;
        private Dictionary<int, string> svar;
        private Dictionary<int, string> frågaText;
        private int aktuellFråga;

        private bool chordMode = false;
        private string firstChord = "";

        private int totaltAntalFrågor;
        private int ordinarieFrågaIndex = 0;      // Ordinarie runda
        private int felrundaFrågaNummer = 0;      // Felrundor
        private int totaltFelFrågor = 0;          // Antal frågor i felrundan
        private bool ärFelRunda = false;          // Är vi i felrundan?

        public FormLevel3()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;

            this.KeyDown += FormLevel3_KeyDown;

            // Initiera frågor och svar
            frågor = new List<int> { 0, 1, 2, 3, 4, 5 };
            felaktigaFrågor = new List<int>();
            svar = new Dictionary<int, string>();
            frågaText = new Dictionary<int, string>();

            svar[0] = "f12";
            svar[1] = "f5";
            svar[2] = "ctrl+add";
            svar[3] = "home";
            svar[4] = "ctrl+n";
            svar[5] = "ctrl+k+c";

            frågaText[0] = "Vilken tangent trycker du på i en webbläsare för att " +
                           "\röppna utvecklarverktygen?";
            frågaText[1] = "Vilken tangent eller tangentkombination kan du använda " +
                            "\rför att uppdatera en webbsida?";
            frågaText[2] = "Vilken tangentkombination använder du för att ändra zooma " +
                            "\rin eller ut (förstora/förminska) i webbläsaren eller i ett dokument?";
            frågaText[3] = "Vilken tangent trycker man på för att flytta markören " +
                            "\rtill början av en rad?";
            frågaText[4] = "Vilken tangentkombination använder du för att skapa en " +
                            "\rny fil eller ett nytt fönster?";
            frågaText[5] = "Vilken tangentkombination använder du för att kommentera " +
                            "\rflera rader kod i Visual Studio?";

            totaltAntalFrågor = frågor.Count;

            VisaNyFråga();
            UppdateraScore();
        }

        private void VisaNyFråga()
        {
            if (frågor.Count == 0)
            {
                if (felaktigaFrågor.Count > 0)
                {
                    // Starta ny felrunda
                    List<int> nyaFrågor = new List<int>(felaktigaFrågor);
                    felaktigaFrågor.Clear();

                    frågor = nyaFrågor;
                    aktuellFråga = 0;
                    felrundaFrågaNummer = 0;
                    totaltFelFrågor = frågor.Count;
                    ärFelRunda = true;

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                    VisaNyFråga();
                    return;
                }
                else
                {
                    // Alla frågor är korrekt besvarade
                    GameState.Level3Klar = true;
                    MessageBox.Show("Alla frågor rätt! Du kan gå vidare!");

                    Levels levels = new Levels();
                    levels.Show();
                    this.Hide();
                    return;
                }
            }

            aktuellFråga = frågor[0];
            lblFråga.Text = frågaText[aktuellFråga];
            tbxSvar.Clear();
            chordMode = false;
            firstChord = "";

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

        private void FormLevel3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.F4)
            {
                e.Handled = false;
                return;
            }

            if (frågor.Count == 0) return;

            if (e.Control && e.KeyCode == Keys.K)
            {
                chordMode = true;
                firstChord = "ctrl+k";
                tbxSvar.Text = firstChord + "+...";
                return;
            }

            if (chordMode)
            {
                string second = e.KeyCode.ToString().ToLower();
                tbxSvar.Text = firstChord + "+" + second;
                chordMode = false;
                return;
            }

            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            kombination += e.KeyCode.ToString().ToLower();
            tbxSvar.Text = kombination;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Tab)
            {
                tbxSvar.Text = "tab";
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnNästa_Click(object sender, EventArgs e)
        {
            if (frågor.Count == 0) return;

            string användarSvar = tbxSvar.Text.ToLower().Trim();
            List<string> godkändaSvar;

            switch (aktuellFråga)
            {
                case 1: godkändaSvar = new List<string> { "f5", "ctrl+r" }; break;
                case 2: godkändaSvar = new List<string> { "ctrl+add", "ctrl+subtract" }; break;
                default: godkändaSvar = new List<string> { svar[aktuellFråga] }; break;
            }

            if (godkändaSvar.Contains(användarSvar))
            {
                MessageBox.Show("Rätt!");
                if (!ärFelRunda) GameState.Score += 5;
            }
            else
            {
                if (aktuellFråga == 1)
                    MessageBox.Show("Fel! Rätt svar är: f5 eller ctrl+r");
                else if (aktuellFråga == 2)
                    MessageBox.Show("Fel! Rätt svar är: ctrl+add eller ctrl+subtract");
                else
                    MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);

                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);
            }

            UppdateraScore();

            // Uppdatera frågenummer beroende på runda
            if (ärFelRunda)
                felrundaFrågaNummer++;
            else
                ordinarieFrågaIndex++;

            frågor.RemoveAt(0);
            VisaNyFråga();
        }

        private void UppdateraScore()
        {
            lblScore3.Text = "Poäng: " + GameState.Score;
        }

        private void lblFråga_Click(object sender, EventArgs e) { }
        private void tbxSvar_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void FormLevel3_Load(object sender, EventArgs e) { }
    }
}
