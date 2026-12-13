using MilitaryShut.Stucture;
using MilitaryShut.Stucture.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MilitaryShut.UI.Forms
{
    public partial class Results : Form
    {
        private BattleResultInfo resultInfo;

        public Results()
        {
            InitializeComponent();
        }

        public Results(BattleResultInfo info) : this()
        {
            resultInfo = info;
            DisplayResults();
        }

        private void DisplayResults()
        {
            if (resultInfo == null) return;

            if (resultInfo.IsVictory)
            {
                lblResultTitle.Text = "ПЕРЕМОГА";
                lblResultTitle.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblResultTitle.Text = "ПОРАЗКА";
                lblResultTitle.ForeColor = Color.Crimson;
            }

            if (resultInfo.Log != null)
            {
                lblStats.Text =
                    $"Зіграно раундів: {resultInfo.Log.RoundsPlayed}\n" +
                    $"Завдано шкоди ворогу: {Math.Round(resultInfo.Log.TotalDamageDealt, 1)} HP\n" +
                    $"Отримано шкоди: {Math.Round(resultInfo.Log.TotalDamageTaken, 1)} HP\n" +
                    $"Випадкових подій: {resultInfo.Log.EventsTriggered}";
            }

            string rewardText = $"Отримано досвіду: +{resultInfo.EarnedXP} XP\nОтримано бюджету: +{resultInfo.EarnedBudget} $";

            if (resultInfo.LeveledUp)
            {
                rewardText += "\n\n!НОВИЙ РІВЕНЬ! Усі характеристики корпусу збільшено";
            }

            lblRewards.Text = rewardText;
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            SaveService.SaveGame();
            SceneManager.GoToMainMenu();
        }
    }
}
