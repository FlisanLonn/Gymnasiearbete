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

            frågor = new List<int> { 0, 1, 2, 3, 4, 5 };
            felaktigaFrågor = new List<int>();
            svar = new Dictionary<int, string>();
            frågaText = new Dictionary<int, string>();

            // Rätt svar
            svar[0] = "f12";
            svar[1] = "f5";                // F5 eller Ctrl+R hanteras separat
            svar[2] = "ctrl+add";          // Zoom in / out
            svar[3] = "home";
            svar[4] = "ctrl+alt+x";
            svar[5] = "ctrl+k+c";

            // Frågetexter
            frågaText[0] = "Vilken tangent trycker du på i en webbläsare för att " +
                           "\röppna utvecklarverktygen?";
            frågaText[1] = "Vilken tangent eller tangentkombination kan du använda för att " +
                            "\ruppdatera en webbsida?";
            frågaText[2] = "Vilken tangentkombination använder du för att ändra zoom " +
                            "\r(förstora/förminska) i webbläsaren?";
            frågaText[3] = "Vilken tangent trycker man på för att flytta markören till början av en rad?";
            frågaText[4] = "Vilken tangentkombination använder du för att " +
                           "\rskapa en ny fil eller ett nytt fönster i Visual Studio?";
            frågaText[5] = "Vilken tangentkombination använder du för att " +
                           "\rkommentera flera rader kod i Visual Studio?";

            VisaNyFråga();
            UppdateraScore();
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
                case 1: // Uppdatera webbsida
                    godkändaSvar = new List<string> { "f5", "ctrl+r" };
                    break;
                case 2: // Zoom in / zoom out
                    godkändaSvar = new List<string> { "ctrl+add", "ctrl+subtract" };
                    break;
                default:
                    godkändaSvar = new List<string> { svar[aktuellFråga] };
                    break;
            }

            if (godkändaSvar.Contains(användarSvar))
            {
                MessageBox.Show("Rätt!");

                // Lägg bara till poäng om det inte är felrunda
                if (!ärFelRunda)
                {
                    GameState.Score += 5;
                }
            }
            else
            {
                if (aktuellFråga == 1)
                    MessageBox.Show("Fel! Rätt svar är: F5 eller Ctrl+R");
                else if (aktuellFråga == 2)
                    MessageBox.Show("Fel! Rätt svar är: Ctrl+Add eller Ctrl+Subtract");
                else
                    MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);

                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);
            }

            UppdateraScore();
            frågor.RemoveAt(0);
            VisaNyFråga();
        }

        private void UppdateraScore()
        {
            lblScore3.Text = "Poäng: " + GameState.Score; // ✅ Uppdaterad label
        }

        private void lblFråga_Click(object sender, EventArgs e) { }
        private void tbxSvar_TextChanged(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
