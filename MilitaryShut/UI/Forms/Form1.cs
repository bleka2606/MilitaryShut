using MilitaryShut.Entities;
using MilitaryShut.Stucture.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MilitaryShut.Stucture;

namespace MilitaryShut
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Form2(GameState.GetOrCreatePlayer(PlayerType.TretiyArmKorpus)));
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Form2(GameState.GetOrCreatePlayer(PlayerType.PershiyKorpusNGYazov)));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Form2(GameState.GetOrCreatePlayer(PlayerType.Skelya)));
        }
        
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string picture = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"UI", "Picture");

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;

            pictureBox1.Image = Image.FromFile(Path.Combine(picture, "images (1).png"));

            pictureBox2.Image = Image.FromFile(Path.Combine(picture, "1st_Azov_Corps_Insignia_-_First_Version (1).png"));

            pictureBox3.Image = Image.FromFile(Path.Combine(picture, "425 (1).jpg"));
        }

        private void Form1_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnLoadSave_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON файли збережень (*.json)|*.json|Усі файли (*.*)|*.*";
            dialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            dialog.Title = "Оберіть файл збереження гри";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                bool loaded = SaveService.LoadGame(dialog.FileName);
                if (loaded)
                {
                    MessageBox.Show("Збереження успішно завантажено. Оберіть корпус для продовження гри.", "Йес!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Не вдалося прочитати файл збереження.", "О ні :(", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
