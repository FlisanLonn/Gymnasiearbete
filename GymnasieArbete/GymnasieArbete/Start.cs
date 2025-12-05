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
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Levels levels = new Levels();
            levels.Show();

            // Göm startsidan, men stäng inte programmet
            this.Hide();
        }
    }
}
