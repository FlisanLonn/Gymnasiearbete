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
            frågor.Add("Vilket kommando listar alla filer och mappar i den aktuella katalogen?");
            rättSvar.Add("dir");
            alternativ.Add(new List<string> { "dir", "ls", "cd", "mkdir", "md" });

            frågor.Add("Vilket kommando används för att gå in i en mapp/katalog?");
            rättSvar.Add("cd + fil");
            alternativ.Add(new List<string> { "cd + fil", "go", "open folder", "cd..", "dir" });

            frågor.Add("Vilket kommando skapar en ny tom fil?");
            rättSvar.Add("touch + filnamn");
            alternativ.Add(new List<string> { "touch + filnamn", "newfile", "makefile", "cls", "mkdir" });

            frågor.Add("Vilket kommando går upp en nivå i katalogstrukturen?");
            rättSvar.Add("cd..");
            alternativ.Add(new List<string> { "cd..", "cd /up", "exit", "back", "return" });

            frågor.Add("Vilket kommando skapar en ny mapp?");
            rättSvar.Add("mkdir");
            alternativ.Add(new List<string> { "mkdir", "newfolder", "createmap", "dir", "md" });

            frågor.Add("Vilket kommando rensar terminalens text?");
            rättSvar.Add("cls");
            alternativ.Add(new List<string> { "cls", "clearterminal", "wipe", "reset", "clear" });

            frågor.Add("Vilket kommando används för att söka efter text i filer?");
            rättSvar.Add("find");
            alternativ.Add(new List<string> { "find", "search", "grep", "locate", "dir /s" });

            frågor.Add("Vilket kommando byter namn på en fil?");
            rättSvar.Add("ren gammalfilnamn nyfilnamn");
            alternativ.Add(new List<string> { "ren gammalfilnamn nyfilnamn", "renamefile", "mv", "newname", "setname" });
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
                // Om det finns felaktiga frågor, repetera dem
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
                    ärFelRunda = true; // ← här sätter vi felrundan till true

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                    VisaFråga();
                    return;
                    
                }
                else
                {
                    // Alla frågor är rätt – gå vidare till nästa level
                    GameState.Level4Klar = true;
                    MessageBox.Show("Grattis! Du klarade Level 4. Nu går vi vidare till Level 5.");

                    FormLevel5 level5 = new FormLevel5();
                    level5.Show();
                    this.Close();
                    
                    return;
                }
            }

            // Visa nästa fråga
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

            if (valtSvar.ToLower() == rättSvar[aktuellFrågaIndex].ToLower())
            {
                MessageBox.Show("Rätt!");
                if (!ärFelRunda) // ← poäng bara om det inte är felrundan
                {
                    GameState.Score += 5;
                }
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + rättSvar[aktuellFrågaIndex]);
                if (!felaktigaFrågor.Contains(aktuellFrågaIndex))
                    felaktigaFrågor.Add(aktuellFrågaIndex);
            }

            UppdateraScore();
            aktuellFrågaIndex++;
            VisaFråga();
        }

        private void UppdateraScore()
        {
            lblScore4.Text = "Poäng: " + GameState.Score; // OBS: använder labeln från designern
        }

        private void lblFråga_Click(object sender, EventArgs e)
        {
        }

        private void btnFörslag4_Click(object sender, EventArgs e)
        {

        }
    }
}
