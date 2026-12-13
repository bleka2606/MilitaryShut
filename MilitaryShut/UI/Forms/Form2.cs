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
        private Player currentPlayer;

        public Form2(Player player)
        {
            InitializeComponent();
            currentPlayer = player;
            SetupCorpsUI();
        }

        private void SetupCorpsUI()
        {
            switch (currentPlayer.Type)
            {
                case PlayerType.TretiyArmKorpus:
                    lblDescription.Text = "Цей корпус є одним із найефективніших підрозділів...";
                    pictureBox1.Image = Properties.Resources.images__1_;
                    lblName.Text = "Третій армійський корпус";
                    break;

                case PlayerType.PershiyKorpusNGYazov:
                    lblDescription.Text = "Висока мобільність та швидкі маневри...";
                    pictureBox1.Image = Properties.Resources._1st_Azov_Corps_Insignia___First_Version__1_;
                    lblName.Text = "Перший корпус НГУ азов";
                    break;

                case PlayerType.Skelya:
                    lblDescription.Text = "Максимальна витривалість та ударна міць...";
                    pictureBox1.Image = Properties.Resources._425__1_;
                    lblName.Text = "425-й окремий штурмовий полк «Скеля»";
                    break;
            }

            lblLevel.Text = $"Lvl {currentPlayer.Level}";
            lblXP.Text = $"{currentPlayer.CurrentXP} / {currentPlayer.MaxXP} XP";
            lblHP.Text = $"{currentPlayer.MaxHealth}";
            lblMovement.Text = $"{currentPlayer.MaxMovement}";
            lblStrength.Text = $"{currentPlayer.MaxStrength}";
            lblDefence.Text = $"{currentPlayer.MaxDefence}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Shop(currentPlayer));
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
            SceneManager.OpenForm(new War(currentPlayer));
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

        private void lblMovement_Click(object sender, EventArgs e)
        {

        }

        private void lblXP_Click(object sender, EventArgs e)
        {

        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible && currentPlayer != null)
            {
                SetupCorpsUI();
            }
        }
    }
}
