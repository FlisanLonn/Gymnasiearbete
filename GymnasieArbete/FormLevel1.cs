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

        //private bool chordMode = false;
        //private string firstChord = "";

        private int totaltAntalFrågor;
        private int ordinarieFrågaIndex = 0;      // Ordinarie runda
        private int felrundaFrågaNummer = 0;      // Felrundor
        private int totaltFelFrågor = 0;          // Antal frågor i felrundan
        private bool ärFelRunda = false;          // Är vi i felrundan?

        public FormLevel1()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;

            this.KeyDown += FormLevel1_KeyDown;

            // Initiera frågor och svar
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
            frågaText[0] = "Hur kopierar man något med hjälp av shortcuts?";
            frågaText[1] = "Hur klistrar man in något med hjälp av shortcuts?";
            frågaText[2] = "Hur klipper man ut något med hjälp av shortcuts?";
            frågaText[3] = "Hur öppnar man en sökruta för att hitta ett specifikt ord eller en fras?";
            frågaText[4] = "Vad trycker man på om man vill ångra mitt föregående steg?";
            frågaText[5] = "Hur skapar man en ny flik i webbläsaren?";
            frågaText[6] = "Hur markerar man allt innehåll i dokumentet, fönstret eller mappen?";
            frågaText[7] = "Hur markerar man text eller celler, tecken för tecken, " +
                           "\rrad för rad eller ord för ord, förlänga markering?";

            totaltAntalFrågor = frågor.Count;

            VisaNyFråga();
        }

        private void VisaNyFråga()
        {
            if (frågor.Count == 0)
            {
                if (felaktigaFrågor.Count > 0)
                {
                    // Starta felrundan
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
                    GameState.Level1Klar = true;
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

        private void FormLevel1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.F4)
                return; // låt Windows hantera stängning

            if (frågor.Count == 0) return;

            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            kombination += e.KeyCode.ToString().ToLower();
            tbxSvar.Text = kombination;

            e.Handled = true;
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

            lblScore.Text = "Poäng: " + GameState.Score;

            // Uppdatera frågenummer
            if (ärFelRunda)
                felrundaFrågaNummer++;
            else
                ordinarieFrågaIndex++;

            frågor.RemoveAt(0);
            VisaNyFråga();
        }

        private void tbxSvar_TextChanged(object sender, EventArgs e) { }
        private void lblFråga_Click(object sender, EventArgs e) { }
        private void FormLevel1_Load(object sender, EventArgs e) { }
    }
}
