using MilitaryShut.Entities;
using MilitaryShut.Forms;
using MilitaryShut.Stucture.Services;
using MilitaryShut.UI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MilitaryShut
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Shop());
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Upgrade());
        }        
        private void button3_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Upgrade());
        }

        private void war_Click(object sender, EventArgs e)
        {
            Player player = new Player(PlayerType.TretiyArmKorpus);
            SceneManager.OpenForm(new War(player));
        }
            

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SceneManager.GoBack();
        }
    }
}
