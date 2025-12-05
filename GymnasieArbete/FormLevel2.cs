using GymnasieArbete;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel2 : Form
    {
        private List<int> frågor;
        private List<int> felaktigaFrågor;
        private Dictionary<int, string> svar;
        private Dictionary<int, string> frågaText;
        private int aktuellFråga;
        private bool ärFelRunda = false;

        // Chord-system för t.ex. Ctrl+K, C
        private bool chordMode = false;
        private string firstChord = "";

        public FormLevel2()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += FormLevel1_KeyDown;

            frågor = new List<int> { 0, 1, 2, 3, 4, 5 };
            felaktigaFrågor = new List<int>();
            svar = new Dictionary<int, string>();
            frågaText = new Dictionary<int, string>();

            // Rätt svar
            svar[0] = "ctrl+k+c";
            svar[1] = "ctrl+k+u";
            svar[2] = "tab";
            svar[3] = "ctrl+up";
            svar[4] = "shift+right";
            svar[5] = "ctrl+n";

            // Frågor
            frågaText[0] = "Hur kommenterar man många rader kod?";
            frågaText[1] = "Hur avkommenterar man många rader kod?";
            frågaText[2] = "Vilken knapp trycker man för rätt radavstånd?";
            frågaText[3] = "Hur stannar man i samma rad?";
            frågaText[4] = "Hur markerar man text/celler stegvis?";
            frågaText[5] = "Hur öppnar man en ny fil/fönster?";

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
                }
                else
                {
                    MessageBox.Show("Alla frågor rätt! Du kan gå vidare!");
                    GameState.Level1Klar = true;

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


        private void FormLevel1_KeyDown(object sender, KeyEventArgs e)
        {
            if (frågor.Count == 0)
                return;

            // 1. Fånga chord-start: Ctrl + K
            if (e.Control && e.KeyCode == Keys.K)
            {
                chordMode = true;
                firstChord = "ctrl+k";
                tbxSvar.Text = firstChord + "+...";
                return;
            }

            // 2. Fånga chord-slut (t.ex. C eller U)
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

            // 3. Vanliga tangentkombinationer
            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            kombination += e.KeyCode.ToString().ToLower();
            tbxSvar.Text = kombination;
        }

        // === Fånga TAB-tangenten ===
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Tab)
            {
                tbxSvar.Text = "tab";
                return true; // Stoppa att Tab hoppar mellan kontroller
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void btnNästa_Click_1(object sender, EventArgs e)
        {
            if (frågor.Count == 0) return;

            string användarSvar = tbxSvar.Text.ToLower().Trim();

            if (användarSvar == svar[aktuellFråga])
            {
                MessageBox.Show("Rätt!");
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);

                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);
            }

            frågor.RemoveAt(0);
            VisaNyFråga();
        }
    }
}
