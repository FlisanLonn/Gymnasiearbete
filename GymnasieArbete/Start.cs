using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GymnasieArbete;

namespace GymnasieArbete
{
    public partial class Start : Form
    {
        public Start()
        {
            InitializeComponent();

            GameState.VisaGenvägar = false;

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;

            // CENTRERING
            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Levels levels = new Levels();
            levels.Show();

            // Göm startsidan, men stäng inte programmet
            this.Hide();
        }

        private void CenterControls()
        {
            foreach (Control c in this.Controls)
            {
                c.Left = (this.ClientSize.Width - c.Width) / 2;
            }
        }

        private void Start_Load(object sender, EventArgs e)
        {

        }
    }
}
