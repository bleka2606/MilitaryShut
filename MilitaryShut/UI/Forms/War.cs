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

namespace MilitaryShut.UI.Forms
{
    public partial class War : Form
    {
        public War()
        {
            InitializeComponent();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        
       


        private void War_Load(object sender, EventArgs e)
        {
            string picture = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UI", "Picture");

            pictureBox1.Image = Image.FromFile(Path.Combine(picture, "images (1).png"));
            pictureBox2.Image = Image.FromFile(Path.Combine(picture, "HP.png"));
            pictureBox3.Image = Image.FromFile(Path.Combine(picture, "XP.png"));
            pictureBox4.Image = Image.FromFile(Path.Combine(picture, "1gvardiuckabrugada.png"));
            pictureBox5.Image = Image.FromFile(Path.Combine(picture, "HP.png"));
            pictureBox6.Image = Image.FromFile(Path.Combine(picture, "XP.png"));
        }
    }
}
