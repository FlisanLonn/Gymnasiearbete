using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel4 : Form
    {
        private List<string> frågor;
        private List<string> rättSvar;
        private List<List<string>> alternativ;
        private List<int> felaktigaFrågor; // Index på frågor som spelaren svarat fel på
        private int aktuellFrågaIndex = 0;

        public FormLevel4()
        {
            InitializeComponent();
            InitData();
            KnytKnappar();
            VisaFråga();
        }

        private void InitData()
        {
            frågor = new List<string>();
            rättSvar = new List<string>();
            alternativ = new List<List<string>>();
            felaktigaFrågor = new List<int>();

            // 1
            frågor.Add("Vilket kommando listar alla filer och mappar i den aktuella katalogen?");
            rättSvar.Add("dir");
            alternativ.Add(new List<string> { "dir", "ls", "cd", "mkdir", "md" });

            // 2
            frågor.Add("Vilket kommando används för att gå in i en mapp/katalog?");
            rättSvar.Add("cd + fil");
            alternativ.Add(new List<string> { "cd + fil", "go", "open folder", "cd..", "dir" });

            // 3
            frågor.Add("Vilket kommando skapar en ny tom fil?");
            rättSvar.Add("touch + filnamn");
            alternativ.Add(new List<string> { "touch + filnamn", "newfile", "makefile", "cls", "mkdir" });

            // 4
            frågor.Add("Vilket kommando går upp en nivå i katalogstrukturen?");
            rättSvar.Add("cd..");
            alternativ.Add(new List<string> { "cd..", "cd /up", "exit", "back", "return" });

            // 5
            frågor.Add("Vilket kommando skapar en ny mapp?");
            rättSvar.Add("mkdir");
            alternativ.Add(new List<string> { "mkdir", "newfolder", "createmap", "dir", "md" });

            // 6
            frågor.Add("Vilket kommando rensar terminalens text?");
            rättSvar.Add("cls");
            alternativ.Add(new List<string> { "cls", "clearterminal", "wipe", "reset", "clear" });

            // 7
            frågor.Add("Vilket kommando används för att söka efter text i filer?");
            rättSvar.Add("find");
            alternativ.Add(new List<string> { "find", "search", "grep", "locate", "dir /s" });

            // 8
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
                // Om det finns frågor som fortfarande är felaktiga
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

                    // Ersätt listorna med endast de felaktiga frågorna
                    frågor = nyaFrågor;
                    rättSvar = nyaRättSvar;
                    alternativ = nyaAlternativ;

                    felaktigaFrågor.Clear();
                    aktuellFrågaIndex = 0;

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                }
                else
                {
                    // Alla frågor klara!
                    MessageBox.Show("Alla frågor klara!");
                    GameState.Level4Klar = true;

                    Levels levels = new Levels();
                    levels.Show();
                    this.Hide();
                    return;
                }
            }

            // Visa nästa fråga
            if (aktuellFrågaIndex < frågor.Count)
            {
                lblFråga.Text = frågor[aktuellFrågaIndex];
                btnFörslag1.Text = alternativ[aktuellFrågaIndex][0];
                btnFörslag2.Text = alternativ[aktuellFrågaIndex][1];
                btnFörslag3.Text = alternativ[aktuellFrågaIndex][2];
                btnFörslag4.Text = alternativ[aktuellFrågaIndex][3];
                btnFörslag5.Text = alternativ[aktuellFrågaIndex][4];
            }
        }

        private void SvarKnapp_Click(object sender, EventArgs e)
        {
            Button knapp = sender as Button;
            string användarSvar = knapp.Text;

            if (användarSvar.ToLower() == rättSvar[aktuellFrågaIndex].ToLower())
            {
                MessageBox.Show("Rätt!");
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + rättSvar[aktuellFrågaIndex]);

                if (!felaktigaFrågor.Contains(aktuellFrågaIndex))
                    felaktigaFrågor.Add(aktuellFrågaIndex);
            }

            aktuellFrågaIndex++;
            VisaFråga();
        }
    }
}
