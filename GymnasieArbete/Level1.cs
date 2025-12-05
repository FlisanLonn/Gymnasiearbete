//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using static GymnasieArbete.Levels;

//namespace GymnasieArbete
//{
//    public partial class Level1
//    {

//        private List<int> frågor;
//        private List<int> felaktigaFrågor;
//        private Dictionary<int, string> svar;
//        private Dictionary<int, string> frågaText;
//        private int aktuellFråga;

//        public FormLevel1()
//        {
//            InitializeComponent();

//            frågor = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 };
//            felaktigaFrågor = new List<int>();
//            svar = new Dictionary<int, string>();
//            frågaText = new Dictionary<int, string>();

//            // fyll i frågor och svar för Level 1
//            svar[0] = "ctrl+c";
//            frågaText[0] = "Hur kopierar jag in något med hjälp av shortcuts?";
//            // fortsätt med övriga frågor...

//            VisaNyFråga();
//        }

//        private void VisaNyFråga()
//        {
//            if (frågor.Count == 0)
//            {
//                GameState.Level1Klar = true; // Level 1 klar!
//                Levels levels = new Levels();
//                levels.Show();
//                this.Hide();
//                return;
//            }

//            aktuellFråga = frågor[0];
//            lblFråga.Text = frågaText[aktuellFråga];
//            tbxSvar.Clear();
//        }

//        private void btnNästa_Click(object sender, EventArgs e)
//        {
//            string användarSvar = tbxSvar.Text.ToLower();
//            if (användarSvar != svar[aktuellFråga])
//            {
//                MessageBox.Show("Fel! Rätt svar är: " + svar[aktuellFråga]);
//                if (!felaktigaFrågor.Contains(aktuellFråga))
//                    felaktigaFrågor.Add(aktuellFråga);
//            }
//            else
//            {
//                MessageBox.Show("Rätt!");
//            }

//            frågor.RemoveAt(0);
//            VisaNyFråga();
//        }
//    }

//}
