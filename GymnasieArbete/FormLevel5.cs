using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class FormLevel5 : Form
    {
        private List<string> frågor;
        private List<List<string>> rättSvar; // Flera giltiga svar per fråga
        private List<List<string>> alternativ;
        private List<int> felaktigaFrågor;

        private int aktuellFrågaIndex = 0;
        private int ordinarieFrågaIndex = 0;
        private int felrundaFrågaNummer = 0;
        private int totaltFelFrågor = 0;
        private int totaltAntalFrågor;

        private string valtSvar = "";
        private Button valtKnapp = null;
        private bool ärFelRunda = false;

        // Konfetti
        private Timer konfettiTimer;
        private Random rand = new Random();
        private List<Label> konfettiBitar = new List<Label>();

        public FormLevel5()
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
            rättSvar = new List<List<string>>();
            alternativ = new List<List<string>>();
            felaktigaFrågor = new List<int>();

            // Frågor och svar
            frågor.Add("Hur tar du reda på vilken Windows-version du har?");
            rättSvar.Add(new List<string> { "windows+r, skriv “winver” + enter", "settings → system → about" });
            alternativ.Add(new List<string> {
                "settings → system → about",
                "ctrl+r",
                "REN gammalfilnamn nyfilnamn",
                "touch + filnamn",
                "windows+r, skriv “winver” + enter"
            });

            frågor.Add("Hur rensar man papperskorgen via inställningarna?");
            rättSvar.Add(new List<string> { "inställningar + lagring + rekommendationer för rensning + tryck på papperskorgen och sedan tryck på rensa knappen" });
            alternativ.Add(new List<string> {
                "cmd → del C:\\$Recycle.Bin\\* /s",
                "inställningar + lagring + rekommendationer för rensning + tryck på papperskorgen och sedan tryck på rensa knappen",
                "högerklicka på skrivbordet → rensa papperskorgen",
                "ctrl+r",
                "windows+r, skriv “winver” + enter"
            });

            frågor.Add("Vilken tangentkombination kan du använda för att ta en skärmdump?");
            rättSvar.Add(new List<string> { "windows + shift + s", "prtsc" });
            alternativ.Add(new List<string> {
                "alt + f4",
                "f12",
                "prtsc",
                "windows + shift + s",
                "ctrl + prtsc"
            });

            frågor.Add("Hur öppnar man CMD (Kommandotolken) snabbt via Windows-knappen? ");
            rättSvar.Add(new List<string> { "windows + r, skriv cmd + enter" });
            alternativ.Add(new List<string> {
                "windows + x → välj 'Command Prompt'",
                "windows + r, skriv cmd + enter",
                "start → kör",
                "ctrl + alt + x",
                "ctrl + r"
            });

            frågor.Add("Hur byter man namn på en fil i kommandotolken?");
            rättSvar.Add(new List<string> { "ren gammalfilnamn nyfilnamn" });
            alternativ.Add(new List<string> {
                "mv gammalfilnamn nyfilnamn",
                "ren gammalfilnamn nyfilnamn",
                "rename-fil gammalfilnamn nyfilnamn",
                "ctrl + r",
                "touch nyfilnamn"
            });

            frågor.Add("Hur skapar man en ny fil i kommandotolken?");
            rättSvar.Add(new List<string> { "touch + filnamn" });
            alternativ.Add(new List<string> {
                "touch + filnamn",
                "copy nul filnamn.txt",
                "echo > filnamn.txt",
                "kdir filnamn",
                "ren filnamn nyttnamn"
            });

            totaltAntalFrågor = frågor.Count;
        }

        private void KnytKnappar()
        {
            btnL5_1.Click += SvarKnapp_Click;
            btnL5_2.Click += SvarKnapp_Click;
            btnL5_3.Click += SvarKnapp_Click;
            btnL5_4.Click += SvarKnapp_Click;
            btnL5_5.Click += SvarKnapp_Click;
        }

        private void VisaFråga()
        {
            if (aktuellFrågaIndex >= frågor.Count)
            {
                if (felaktigaFrågor.Count > 0)
                {
                    // Starta felrunda
                    List<string> nyaFrågor = new List<string>();
                    List<List<string>> nyaRättSvar = new List<List<string>>();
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

                    totaltFelFrågor = frågor.Count;
                    felrundaFrågaNummer = 0;
                    aktuellFrågaIndex = 0;
                    ärFelRunda = true;

                    felaktigaFrågor.Clear();

                    MessageBox.Show("Du måste göra om frågorna som du svarade fel på!");
                    VisaFråga();
                    return;
                }
                else
                {
                    // Alla frågor klara
                    GameState.Level5Klar = true;
                    GameState.SpeletKlarat = true;

                    // Starta konfetti i bakgrunden
                    StartKonfetti();

                    // Visa slutmeddelande efter liten fördröjning
                    Timer t = new Timer();
                    t.Interval = 500;
                    t.Tick += (s, e) =>
                    {
                        t.Stop();
                        VisaSlutVal();
                    };
                    t.Start();
                    return;
                }
            }

            // Visa frågetext och alternativ
            lblFråga1.Text = frågor[aktuellFrågaIndex];
            btnL5_1.Text = alternativ[aktuellFrågaIndex][0];
            btnL5_2.Text = alternativ[aktuellFrågaIndex][1];
            btnL5_3.Text = alternativ[aktuellFrågaIndex][2];
            btnL5_4.Text = alternativ[aktuellFrågaIndex][3];
            btnL5_5.Text = alternativ[aktuellFrågaIndex][4];

            valtSvar = "";
            if (valtKnapp != null)
            {
                valtKnapp.BackColor = SystemColors.Control;
                valtKnapp = null;
            }

            lblFrågeNummer.Text = ärFelRunda
                ? $"Felrunda: Fråga {felrundaFrågaNummer + 1} av {totaltFelFrågor}"
                : $"Fråga {ordinarieFrågaIndex + 1} av {totaltAntalFrågor}";
        }

        private void SvarKnapp_Click(object sender, EventArgs e)
        {
            Button knapp = sender as Button;
            valtSvar = knapp.Text; // Vi jämför case-insensitive senare

            if (valtKnapp != null)
                valtKnapp.BackColor = SystemColors.Control;

            knapp.BackColor = Color.LightBlue;
            valtKnapp = knapp;
        }

        private void btnNästa1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(valtSvar))
            {
                MessageBox.Show("Välj ett svar innan du trycker på Nästa!");
                return;
            }

            // Case-insensitive kontroll av flera giltiga svar
            bool korrekt = false;
            foreach (var s in rättSvar[aktuellFrågaIndex])
            {
                if (string.Equals(s, valtSvar, StringComparison.OrdinalIgnoreCase))
                {
                    korrekt = true;
                    break;
                }
            }

            if (korrekt)
            {
                MessageBox.Show("Rätt!");
                if (!ärFelRunda) GameState.Score += 5;
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + string.Join(", ", rättSvar[aktuellFrågaIndex]));
                if (!felaktigaFrågor.Contains(aktuellFrågaIndex))
                    felaktigaFrågor.Add(aktuellFrågaIndex);
            }

            UppdateraScore();

            aktuellFrågaIndex++;
            if (!ärFelRunda) ordinarieFrågaIndex++;
            if (ärFelRunda) felrundaFrågaNummer++;

            VisaFråga();
        }

        private void UppdateraScore()
        {
            lblScore5.Text = "Poäng: " + GameState.Score;
        }

        private void StartKonfetti()
        {
            for (int i = 0; i < 100; i++)
            {
                Label konfetti = new Label();
                konfetti.BackColor = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
                konfetti.Size = new Size(5, 5);
                konfetti.Location = new Point(rand.Next(this.ClientSize.Width), rand.Next(-100, 0));
                this.Controls.Add(konfetti);
                konfettiBitar.Add(konfetti);
            }

            konfettiTimer = new Timer();
            konfettiTimer.Interval = 50;
            konfettiTimer.Tick += KonfettiTimer_Tick;
            konfettiTimer.Start();
        }

        private void KonfettiTimer_Tick(object sender, EventArgs e)
        {
            foreach (var konfetti in konfettiBitar)
            {
                konfetti.Top += 5;
                konfetti.Left += rand.Next(-2, 3);

                if (konfetti.Top > this.ClientSize.Height)
                {
                    konfetti.Top = rand.Next(-50, 0);
                    konfetti.Left = rand.Next(this.ClientSize.Width);
                }
            }
        }

        private void VisaSlutVal()
        {
            // Konfetti fortsätter falla tills användaren gjort sitt val
            DialogResult result = MessageBox.Show(
                $"Grattis! Du klarade spelet!\n\nDin poäng: {GameState.Score}\n\nVill du göra om levels?",
                "Spelet klart",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Stoppa konfetti
            if (konfettiTimer != null)
                konfettiTimer.Stop();

            if (result == DialogResult.Yes)
            {
                GameState.Score = 0;
                GameState.Level1Klar = false;
                GameState.Level2Klar = false;
                GameState.Level3Klar = false;
                GameState.Level4Klar = false;
                GameState.Level5Klar = false;
                GameState.SpeletKlarat = false;

                GameState.VisaGenvägar = true;  

                Levels levels = new Levels();
                levels.Show();
                this.Hide();
            }
            else
            {
                Application.Exit();
            }
        }

        private void btnL5_5_Click(object sender, EventArgs e) { }
        private void lblFråga1_Click(object sender, EventArgs e) { }
    }
}
