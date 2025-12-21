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

        private bool chordMode = false;
        private string firstChord = "";

        private int totaltAntalFrågor;
        private int ordinarieFrågaIndex = 0;   // Ordinarie runda
        private int felrundaFrågaNummer = 0;   // Felrundor
        private int totaltFelFrågor = 0;       // Antal frågor i felrundan
        private bool ärFelRunda = false;       // Är vi i felrundan?

        public FormLevel2()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;
            this.KeyDown += FormLevel2_KeyDown;

            InitieraFrågorOchSvar();
            VisaNyFråga();
        }

        private void InitieraFrågorOchSvar()
        {
            frågor = new List<int> { 0, 1, 2, 3, 4, 5, 6 };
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
            svar[6] = "shift+tab";

            // Frågetexter
            frågaText[0] = "Vilken tangentkombination använder du för att \rkommentera flera rader kod i Visual Studio?";
            frågaText[1] = "Vilken tangentkombination använder man för att \ravkommentera många rader kod i Visual Studio?";
            frågaText[2] = "Vilken knapp trycker man för rätt radavstånd i din kod?";
            frågaText[3] = "Hur skrollar jag med hjälp av tagentbordet i Visual Studio?";
            frågaText[4] = "Hur markerar man text/celler stegvis?";
            frågaText[5] = "Hur skapar man ett nytt fönster i webbläsaren?";
            frågaText[6] = "Hur flyttar du ett markerat kodblock \reller rad åt vänster (minskar indentering)?";

            totaltAntalFrågor = frågor.Count;
        }

        private void VisaNyFråga()
        {
            if (frågor.Count == 0)
            {
                if (felaktigaFrågor.Count > 0)
                {
                    // Starta felrundan
                    frågor = new List<int>(felaktigaFrågor);
                    felaktigaFrågor.Clear();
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
                    GameState.Level2Klar = true;
                    MessageBox.Show("Alla frågor rätt! Du kan gå vidare till nästa nivå!");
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

        private void FormLevel2_KeyDown(object sender, KeyEventArgs e)
        {
            // Ignorera Alt+F4 / Ctrl+F4
            if ((e.Alt && e.KeyCode == Keys.F4) || (e.Control && e.KeyCode == Keys.F4))
                return;

            if (frågor.Count == 0) return;

            // Hantera chord-mode (ctrl+k)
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

            // Ignorera modifieringstangenter
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            // Bygg tangentkombination
            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";
            kombination += e.KeyCode.ToString().ToLower();
            tbxSvar.Text = kombination;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Kolla om Tab trycks med Shift
            if ((keyData & Keys.KeyCode) == Keys.Tab)
            {
                if ((keyData & Keys.Shift) == Keys.Shift)
                {
                    tbxSvar.Text = "shift+tab";
                }
                else
                {
                    tbxSvar.Text = "tab";
                }
                return true; // Stoppar vidare hantering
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
                if (!ärFelRunda) GameState.Score += 5;
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);
                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);
            }

            UppdateraScore();

            // Uppdatera frågenummer
            if (ärFelRunda)
                felrundaFrågaNummer++;
            else
                ordinarieFrågaIndex++;

            frågor.RemoveAt(0);
            VisaNyFråga();
        }

        private void UppdateraScore()
        {
            lblScore.Text = "Poäng: " + GameState.Score;
        }

        // Eventhandlers som är tomma
        private void tbxSvar_TextChanged(object sender, EventArgs e) { }
        private void lblFråga_Click(object sender, EventArgs e) { }
        private void FormLevel2_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
