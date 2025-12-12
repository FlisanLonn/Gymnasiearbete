using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel1 : Form
    {
        private List<int> frågor;
        private List<int> felaktigaFrågor;
        private Dictionary<int, string> svar;
        private Dictionary<int, string> frågaText;
        private int aktuellFråga;
        private bool ärFelRunda = false;

        public FormLevel1()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;


            // Gör att form kan fånga alla tangenter
            this.KeyPreview = true;
            this.KeyDown += FormLevel1_KeyDown;

            // Initiera listor och dictionary
            frågor = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 };
            felaktigaFrågor = new List<int>();
            svar = new Dictionary<int, string>();
            frågaText = new Dictionary<int, string>();

            // Rätt svar
            svar[0] = "ctrl+c";
            svar[1] = "ctrl+v";
            svar[2] = "ctrl+x";
            svar[3] = "ctrl+f";
            svar[4] = "ctrl+z";
            svar[5] = "ctrl+n";
            svar[6] = "ctrl+a";
            svar[7] = "shift+right";

            // Frågetexter
            frågaText[0] = "Hur kopierar jag in något med hjälp av shortcuts?";
            frågaText[1] = "Hur klistrar jag in något med hjälp av shortcuts?";
            frågaText[2] = "Hur klipper jag ut något med hjälp av shortcuts?";
            frågaText[3] = "Hur öppnar man en sökruta för att hitta ett " +
                            "\r specifikt ord eller en fras i ett dokument eller på en webbsida?";
            frågaText[4] = "Vad trycker jag på om jag vill ångra mitt föregående steg?";
            frågaText[5] = "Hur gör man för att skapa en ny fil, fönster eller nytt dokument?";
            frågaText[6] = "Hur markerar man allt innehåll i det aktuella dokumentet, " +
                            "\r fönstret eller mappen?";
            frågaText[7] = "Hur markerar man text eller celler, tecken för tecken, " +
                            "\r rad för rad eller ord för ord?";

            VisaNyFråga();
        }

        private void VisaNyFråga()
        {
            // Om inga frågor kvar
            if (frågor.Count == 0)
            {
                if (!ärFelRunda && felaktigaFrågor.Count > 0)
                {
                    // Starta felrundan
                    MessageBox.Show("Nu får du svara på frågorna som blev fel!");
                    frågor = new List<int>(felaktigaFrågor);
                    felaktigaFrågor.Clear();
                    ärFelRunda = true;
                    VisaNyFråga(); // visa första frågan direkt
                    return;
                }
                else
                {
                    // Alla frågor, inklusive felrundan, är klara
                    GameState.Level1Klar = true;
                    MessageBox.Show("Alla frågor rätt! Du kan gå vidare till nästa nivå!");

                    Levels levels = new Levels();
                    levels.Show();
                    this.Hide();
                    return;
                }
            }

            // Visa nästa fråga
            aktuellFråga = frågor[0];
            lblFråga.Text = frågaText[aktuellFråga];
            tbxSvar.Clear();
        }

        private void FormLevel1_KeyDown(object sender, KeyEventArgs e)
        {
            // Tillåt Alt+F4 att stänga form
            if (e.Alt && e.KeyCode == Keys.F4)
            {
                return; // låt Windows hantera stängning
            }

            if (frågor.Count == 0) return;

            // Ignorera rena modifierartangenter
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            kombination += e.KeyCode.ToString().ToLower();

            // Visa tangentkombinationen i textrutan
            tbxSvar.Text = kombination;

            e.Handled = true; // endast egna kombinationer
        }

        private void btnNästa_Click(object sender, EventArgs e)
        {
            if (frågor.Count == 0) return;

            string användarSvar = tbxSvar.Text.ToLower().Trim();

            if (användarSvar == svar[aktuellFråga])
            {
                MessageBox.Show("Rätt!");

                // Lägg till poäng **bara om det inte är felrunda**
                if (!ärFelRunda)
                {
                    GameState.Score += 5;
                }
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);
                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);
            }

            lblScore.Text = "Poäng: " + GameState.Score;

            // Ta bort aktuell fråga och visa nästa
            frågor.RemoveAt(0);
            VisaNyFråga();
        }



        private void tbxSvar_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblFråga_Click(object sender, EventArgs e)
        {

        }
    }
}
