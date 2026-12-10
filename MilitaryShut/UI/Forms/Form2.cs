using MilitaryShut.Forms;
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
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e) //shops
        {
            Shop newForm = new Shop();
            newForm.Show();
            
        }

        private void progressBar1_Click(object sender, EventArgs e) //lvl,XP
        {

        }        
        private void button3_Click(object sender, EventArgs e) //Upgrade
        {
            Upgrade newForm = new Upgrade();
            newForm.Show();
        }

        private void war_Click(object sender, EventArgs e)
        {
            War newForm = new War();
            newForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Load(object sender, EventArgs e)
        {
            string picture = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UI", "Picture");
      
            pictureBox1.Image = Image.FromFile(Path.Combine(picture, "images (1).png"));
        }

       
    }
}
