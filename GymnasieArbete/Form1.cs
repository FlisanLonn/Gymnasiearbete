using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GymnasieArbete
{
    public partial class Form1 : Form
    {
        private List<int> frågor = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 };
        private List<int> felaktigaFrågor = new List<int>();
        private Dictionary<int, string> svar = new Dictionary<int, string>();
        private Dictionary<int, string> frågaText = new Dictionary<int, string>();
        private int aktuellFråga;
        private bool ärFelRunda = false;

        public Form1()
        {
            InitializeComponent();

            // Form kan fånga alla tangenter
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            // Rätt svar
            svar[0] = "ctrl+c";
            svar[1] = "ctrl+v";
            svar[2] = "ctrl+x";
            svar[3] = "ctrl+f";
            svar[4] = "ctrl+z";
            svar[5] = "ctrl+n";
            svar[6] = "ctrl+a";
            svar[7] = "shift+right";  // Shift + Högerpil

            // Frågetexter
            frågaText[0] = "Hur kopierar jag in något med hjälp av shortcuts?";
            frågaText[1] = "Hur klistrar jag in något med hjälp av shortcuts?";
            frågaText[2] = "Hur klipper jag ut något med hjälp av shortcuts?";
            frågaText[3] = "Hur öppnar man en sökruta för att hitta ett specifikt ord eller en fras i ett dokument eller på en webbsida?";
            frågaText[4] = "Vad trycker jag på om jag vill ångra mitt föregående steg?";
            frågaText[5] = "Hur gör man för att skapa en ny fil, fönster eller nytt dokument?";
            frågaText[6] = "Hur markerar man allt innehåll i det aktuella dokumentet, fönstret eller mappen?";
            frågaText[7] = "Hur markerar man text eller celler, tecken för tecken, rad för rad eller ord för ord?";

            VisaNyFråga();
        }

        private void VisaNyFråga()
        {
            if (frågor.Count == 0)
            {
                // Om första rundan är slut och fel-frågor finns
                if (!ärFelRunda && felaktigaFrågor.Count > 0)
                {
                    MessageBox.Show("Nu får du svara på frågorna som blev fel!");
                    frågor = new List<int>(felaktigaFrågor);
                    felaktigaFrågor.Clear();
                    ärFelRunda = true;
                }
                else
                {
                    MessageBox.Show("Alla frågor rätt! Du kan gå vidare till nästa nivå!");
                    lblFråga.Text = "";
                    btnNästa.Enabled = false;
                    return;
                }
            }

            if (frågor.Count > 0)
            {
                aktuellFråga = frågor[0];
                lblFråga.Text = frågaText[aktuellFråga];
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (frågor.Count == 0)
                return;

            // Ignorera om det bara är en modifierartangent
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            string kombination = "";

            if (e.Control) kombination += "ctrl+";
            if (e.Alt) kombination += "alt+";
            if (e.Shift) kombination += "shift+";

            kombination += e.KeyCode.ToString().ToLower(); // t.ex. "c", "v", "right"

            // Matcha med rätt svar
            if (kombination == svar[aktuellFråga])
            {
                frågor.RemoveAt(0);
                VisaNyFråga();
            }
            else
            {
                MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);
                if (!felaktigaFrågor.Contains(aktuellFråga))
                    felaktigaFrågor.Add(aktuellFråga);

                frågor.RemoveAt(0);
                VisaNyFråga();
            }

            e.Handled = true; // hindrar Windows från att göra något med tangenten
        }

        private void btnNästa_Click(object sender, EventArgs e)
        {
            if (frågor.Count == 0)
                return;

            // Om man vill hoppa över frågan läggs den i fel-listan
            if (!felaktigaFrågor.Contains(aktuellFråga))
                felaktigaFrågor.Add(aktuellFråga);

            frågor.RemoveAt(0);
            VisaNyFråga();
        }
    }
}















//namespace GymnasieArbete
//{
//    public partial class Form1 : Form
//    {
//        public int count = 0;
//        public Form1()
//        {
//            InitializeComponent();
//        }


//        private void btnNästa_Click_1(object sender, EventArgs e)
//        {


//            if (count == 0)
//            {
//                lblFråga.Text = "Hur kopierar jag in något med hjälp av shortcuts?";
//                string rättSvar0 = "ctrl + c";

//                if (tbxSvar.Text.ToLower() == rättSvar0)
//                {
//                    count++;
//                    tbxSvar.Clear();
//                }
//                else
//                {   tbxSvar.Clear();
//                    MessageBox.Show("Du hade fel! Svaret är: " + rättSvar0);


//                }
//            }



//            if (count == 1)
//            {

//                lblFråga.Text = "Hur klistrar jag in något med hjälp av shortcuts?";
//                string rättSvar1 = "ctrl + v";

//                if (tbxSvar.Text.ToLower() == rättSvar1)
//                {
//                    count++;
//                }
//                else
//                {
//                    MessageBox.Show("Du hade fel! Svaret är: " + rättSvar1);
//                }
//            }

//            if (count == 2)
//            {

//                lblFråga.Text = "Hur klipper jag ut något med hjälp av shortcuts?";
//            }


//            if (count == 4)
//            {
//                tbxSvar.Text = "ctrl + f";
//                lblFråga.Text = "Hur öppnar man en sökruta för att hitta ett specifikt ord eller en fras i ett " +
//                    "dokument eller på en webbsida?";
//            }

//            if (count == 5)
//            {
//                tbxSvar.Text = "ctrl + z";
//                lblFråga.Text = "Vad trycker jag på om jag vill ångra mitt föregånde steg?";
//            }


//            if (count == 6)
//            {
//                tbxSvar.Text = "ctrl + n";
//                lblFråga.Text = "Hur gör man för att skapa ett ny fil, fönster eller nytt dokument?";
//            }


//            if (count == 7)
//            {
//                tbxSvar.Text = "ctrl + a";
//                lblFråga.Text = "Hur markera man allt innehåll i det aktuella dokumentet, fönstret eller mappen?";
//            }

//            if (count == 8)
//            {
//                tbxSvar.Text = "ctrl + pil";
//                lblFråga.Text = "Hur markera man text eller celler, tecken för tecken, rad för rad eller ord för ord?";
//            }

//        }

//        private void btnKontrollera_Click(object sender, EventArgs e)
//        {

//        }
//    }
//}
