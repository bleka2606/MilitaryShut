using MilitaryShut.Entities;
using MilitaryShut.Stucture.Services;
using MilitaryShut.UI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MilitaryShut
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SceneManager.GoBack();
        }

        private void war_Click(object sender, EventArgs e)
        {
            Player player = new Player(PlayerType.PershiyKorpusNGYazov);
            SceneManager.OpenForm(new War(player));
        }
    }
}
