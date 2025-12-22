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

        private int totaltAntalFrågor;
        private int ordinarieFrågaIndex = 0;
        private int felrundaFrågaNummer = 0;
        private int totaltFelFrågor = 0;
        private bool ärFelRunda = false;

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
            svar[0] = "ctrl+s";
            svar[1] = "ctrl+p";
            svar[2] = "ctrl+shift+n";
            svar[3] = "f7";
            svar[4] = "shift+right";
            svar[5] = "ctrl+n";
            svar[6] = "ctrl+l";

            // Frågetexter
            frågaText[0] = "Universial shortcut för att spara i ett dataprogram?";
            frågaText[1] = "Hur skriver man ut med hjälp av shortcuts? (Google docs)";
            frågaText[2] = "Hur skapar man en ny mapp med hjälp av shortcuts?";
            frågaText[3] = "Vilken shortcut öppnar stavningskontrollen " +
                           "\ri ett dokument (google docs)?";
            frågaText[4] = "Hur markerar man text/celler stegvis?";
            frågaText[5] = "Hur skapar man en ny flik i webbläsaren?";
            frågaText[6] = "Hur markera man adressfältet med hjälp av shortcuts? (i en webbläsare)";

            totaltAntalFrågor = frågor.Count;
        }

        private void VisaNyFråga()
        {
            if (frågor.Count == 0)
            {
                if (felaktigaFrågor.Count > 0)
                {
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
            if (frågor.Count == 0) return;



            // Bygg tangentkombination
            string kombination = "";
            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            if (e.KeyCode != Keys.ControlKey && e.KeyCode != Keys.ShiftKey && e.KeyCode != Keys.Menu)
            {
                kombination += e.KeyCode.ToString().ToLower();
                tbxSvar.Text = kombination;
            }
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

        // Tomma eventhandlers
        private void tbxSvar_TextChanged(object sender, EventArgs e) { }
        private void lblFråga_Click(object sender, EventArgs e) { }
        private void FormLevel2_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
