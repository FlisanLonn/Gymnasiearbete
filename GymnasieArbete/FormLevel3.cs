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
        private bool ärFelRunda = false;

        private bool chordMode = false;
        private string firstChord = "";

        public FormLevel3()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;



            this.KeyDown += FormLevel3_KeyDown;

            frågor = new List<int> { 0, 1, 2, 3, 4, 5, 6 };
            felaktigaFrågor = new List<int>();
            svar = new Dictionary<int, string>();
            frågaText = new Dictionary<int, string>();

            // Svar (utan mellanslag, lowercase)
            svar[0] = "f12";
            svar[1] = "f5";                // F5 eller Ctrl+R hanteras separat
            svar[2] = "ctrl++";            // Zoom in / out
            svar[3] = "windows+shift+s";   // Alternativ PrtSc hanteras separat
            svar[4] = "windows";
            svar[5] = "ctrl+alt+x";
            svar[6] = "ctrl+k+c";

            // Frågetexter
            frågaText[0] = "Vilken tangent trycker du på i en webbläsare för att öppna utvecklarverktygen?";
            frågaText[1] = "Vilken tangent eller tangentkombination kan du använda för att " +
                            "\r uppdatera en webbsida?";
            frågaText[2] = "Vilken tangentkombination använder du för att " +
                            "\r ändra zoom (förstora/förminska) i webbläsaren?";
            frågaText[3] = "Vilken tangentkombination kan du använda för att ta en skärmdump?";
            frågaText[4] = "Vilken tangent trycker du på för att öppna startmenyn (Windows)?";
            frågaText[5] = "Vilken tangentkombination använder du för att skapa" +
                            "\r en ny fil eller ett nytt fönster i Visual Studio?";
            frågaText[6] = "Vilken tangentkombination använder du för att " +
                            "\r kommentera flera rader kod i Visual Studio?";

            VisaNyFråga();
        }

        private void VisaNyFråga()
        {
            if (frågor.Count == 0)
            {
                if (!ärFelRunda && felaktigaFrågor.Count > 0)
                {
                    MessageBox.Show("Nu får du svara på frågorna som blev fel!");
                    frågor = new List<int>(felaktigaFrågor);
                    felaktigaFrågor.Clear();
                    ärFelRunda = true;
                    VisaNyFråga();
                    return;
                }
                else
                {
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
        }

        private void FormLevel3_KeyDown(object sender, KeyEventArgs e)
        {
            // Tillåt Alt+F4 och Ctrl+F4 att stänga form
            if ((e.Alt && e.KeyCode == Keys.F4) || (e.Control && e.KeyCode == Keys.F4))
            {
                return; // låt Windows hantera
            }

            if (frågor.Count == 0) return;

            // Chord start: Ctrl+K
            if (e.Control && e.KeyCode == Keys.K)
            {
                chordMode = true;
                firstChord = "ctrl+k";
                tbxSvar.Text = firstChord + "+...";
                return;
            }

            // Chord slut
            if (chordMode)
            {
                string second = e.KeyCode.ToString().ToLower();
                tbxSvar.Text = firstChord + "+" + second;
                chordMode = false;
                return;
            }

            // Ignorera rena modifierartangenter
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            // Vanliga kombinationer
            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            kombination += e.KeyCode.ToString().ToLower();
            tbxSvar.Text = kombination;
        }

        // Fånga TAB-tangent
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
                case 1: // Uppdatera webbsida
                    godkändaSvar = new List<string> { "f5", "ctrl+r" };
                    break;
                case 2: // Zoom in / zoom out
                    godkändaSvar = new List<string> { "ctrl++", "ctrl+-" };
                    break;
                case 3: // Skärmdump
                    godkändaSvar = new List<string> { "windows+shift+s", "prtsc" };
                    break;
                default:
                    godkändaSvar = new List<string> { svar[aktuellFråga] };
                    break;
            }

            if (godkändaSvar.Contains(användarSvar))
            {
                MessageBox.Show("Rätt!");
                GameState.Score += 5;
            }
            else
            {
                if (aktuellFråga == 1)
                    MessageBox.Show("Fel! Rätt svar är: F5 eller Ctrl+R");
                else if (aktuellFråga == 3)
                    MessageBox.Show("Fel! Rätt svar är: Windows+Shift+S eller PrtSc");
                else
                    MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);

                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);
            }

            lblScore.Text = "Poäng: " + GameState.Score;

            frågor.RemoveAt(0);
            VisaNyFråga();
        }



        private void lblFråga_Click(object sender, EventArgs e) { }

        private void tbxSvar_TextChanged(object sender, EventArgs e) { }
    }
}
