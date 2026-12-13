using MilitaryShut.Entities;
using MilitaryShut.Stucture;
using MilitaryShut.Stucture.Entities;
using MilitaryShut.Stucture.Services;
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
        private GameEngine engine;
        private int roundStep = 0;

        public War(Player player)
        {
            InitializeComponent();
            engine = new GameEngine(player);

            BtnEnd.Visible = false;
            engine.StartNewBattle();
            LoadBattleIcons();

            if (engine.Log.Entries.Count > 0)
            {
                AppendLogToRichTextBox(engine.Log.Entries[0]);
            }

            UpdateUI();
            
        }
        private void LoadBattleIcons()
        {
            switch (engine.CurrentPlayer.Type)
            {
                case PlayerType.Skelya:
                    pbPlayerLogo.Image = Properties.Resources._425__1_;
                    break;

                case PlayerType.PershiyKorpusNGYazov:
                    pbPlayerLogo.Image = Properties.Resources._1st_Azov_Corps_Insignia___First_Version__1_;
                    break;

                case PlayerType.TretiyArmKorpus:
                    pbPlayerLogo.Image = Properties.Resources.images__1_;
                    break;
            }

            pbEnemyLogo.Image = Properties.Resources.EnemyLogo;
        }

        private void War_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            engine.CurrentPlayer.SelectedBrigade = BrigadeType.TankBrigade;
            UpdateBrigadePreview();
            UpdateUI();
        }

        private void pnlHealthBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            SceneManager.OpenForm(new Results(engine.LastBattleResult));
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void BtnAttack_Click(object sender, EventArgs e)
        {
            SetBattleControlsEnabled(false);
            roundStep = 1;
            roundTimer.Start();
        }

        private void BrigadeBtnPlane_Click(object sender, EventArgs e)
        {
            engine.CurrentPlayer.SelectedBrigade = BrigadeType.PlaneBrigade;
            UpdateBrigadePreview();
            UpdateUI();
        }

        private void BrigadeBtnDrone_Click(object sender, EventArgs e)
        {
            engine.CurrentPlayer.SelectedBrigade = BrigadeType.DroneBrigade;
            UpdateBrigadePreview();
            UpdateUI();
        }

        private void BrigadeBtnStromtroopers_Click(object sender, EventArgs e)
        {
            engine.CurrentPlayer.SelectedBrigade = BrigadeType.StormTroopers;
            UpdateBrigadePreview();
            UpdateUI();
        }

        private void roundTimer_Tick(object sender, EventArgs e)
        {
            LogEntry entry = null;

            switch (roundStep)
            {
                case 1:
                    entry = engine.Step1_TryEvent();
                    if (entry != null)
                    {
                        AppendLogToRichTextBox(entry);
                        UpdateUI();
                        roundStep = 2;
                    }
                    else
                    {
                        entry = engine.Step2_PlayerAttack();
                        AppendLogToRichTextBox(entry);
                        UpdateUI();
                        roundStep = 3;
                    }
                    break;

                case 2:
                    entry = engine.Step2_PlayerAttack();
                    AppendLogToRichTextBox(entry);
                    UpdateUI();
                    roundStep = 3;
                    break;

                case 3:
                    entry = engine.Step3_EnemyAttack();
                    AppendLogToRichTextBox(entry);
                    UpdateUI();

                    roundTimer.Stop();
                    roundStep = 0;
                    SetBattleControlsEnabled(true);
                    UpdateUI();
                    break;
            }

            LogEntry endEntry = engine.CheckBattleEnd();
            if (endEntry != null)
            {
                roundTimer.Stop();
                roundStep = 0;
                AppendLogToRichTextBox(endEntry);
                UpdateUI();
                BtnEnd.Visible = true;
            }
        }

        private void SetBattleControlsEnabled(bool enabled)
        {
            BtnAttack.Enabled = enabled;
            BrigadeBtnTank.Enabled = enabled && engine.CurrentPlayer.Points >= 25;
            BrigadeBtnPlane.Enabled = enabled && engine.CurrentPlayer.Points >= 20;
            BrigadeBtnDrone.Enabled = enabled && engine.CurrentPlayer.Points >= 15;
            BrigadeBtnStromtroopers.Enabled = enabled && engine.CurrentPlayer.Points >= 5;
        }

        private void AppendLogToRichTextBox(LogEntry entry)
        {
            if (entry == null) return;

            RtbLog.BackColor = Color.FromArgb(25, 25, 25);
            RtbLog.SelectionStart = RtbLog.TextLength;
            RtbLog.SelectionLength = 0;

            switch (entry.Autor)
            {
                case LogAutor.Player:
                    RtbLog.SelectionColor = Color.LimeGreen;
                    RtbLog.SelectionBackColor = Color.FromArgb(20, 60, 20);
                    RtbLog.SelectionAlignment = HorizontalAlignment.Left;
                    break;

                case LogAutor.Enemy:
                    RtbLog.SelectionColor = Color.Crimson;
                    RtbLog.SelectionBackColor = Color.FromArgb(70, 20, 20);
                    RtbLog.SelectionAlignment = HorizontalAlignment.Right;
                    break;

                case LogAutor.Event:
                    RtbLog.SelectionColor = Color.DeepSkyBlue;
                    RtbLog.SelectionBackColor = Color.FromArgb(20, 45, 75);
                    RtbLog.SelectionAlignment = HorizontalAlignment.Center;
                    break;
            }

            RtbLog.AppendText(entry.Text + Environment.NewLine + Environment.NewLine);
            RtbLog.ScrollToCaret();
        }

        private void UpdateUI()
        {
            var p = engine.CurrentPlayer;
            var en = engine.CurrentEnemy;

            double bonusHp = 0;
            double bonusMove = 0;
            double bonusStr = 0;

            switch (p.SelectedBrigade)
            {
                case BrigadeType.TankBrigade:
                    bonusHp = 15;
                    bonusStr = 25;
                    break;
                case BrigadeType.PlaneBrigade:
                    bonusHp = 5;
                    bonusMove = 15;
                    bonusStr = 10;
                    break;
                case BrigadeType.DroneBrigade:
                    bonusHp = 5;
                    bonusMove = 25;
                    bonusStr = 10;
                    break;
                case BrigadeType.StormTroopers:
                    bonusStr = 5;
                    break;
            }

            bonusHp += p.GetBrigadeHealthBonus(p.SelectedBrigade);
            bonusMove += p.GetBrigadeMovementBonus(p.SelectedBrigade);
            bonusStr += p.GetBrigadeStrengthBonus(p.SelectedBrigade);

            UpdateStatBar(p.CurrentHealth, p.MaxHealth, pnlPlayerHpBg, pnlPlayerHpBar, PlayerHpBarLbl, bonusHp);
            UpdateStatBar(p.CurrentMovement, p.MaxMovement, pnlPlayerMovementBg, pnlPlayerMovementBar, PlayerMovementBarLbl, bonusMove);
            UpdateStatBar(p.CurrentStrength, p.MaxStrength, pnlPlayerStrengthBg, pnlPlayerStrengthBar, PlayerStrengthBarLbl, bonusStr);
            UpdateStatBar(p.CurrentDefence, p.MaxDefence, pnlPlayerDefenceBg, pnlPlayerDefenceBar, PlayerDefenceBarLbl);

            UpdateStatBar(en.CurrentHealth, en.MaxHealth, pnlEnemyHpBg, pnlEnemyHpBar, EnemyHpBarLbl, alignRight: true);
            UpdateStatBar(en.CurrentMovement, en.MaxMovement, pnlEnemyMovementBg, pnlEnemyMovementBar, EnemyMovementBarLbl, alignRight: true);
            UpdateStatBar(en.CurrentStrength, en.MaxStrength, pnlEnemyStrengthBg, pnlEnemyStrengthBar, EnemyStrengthBarLbl, alignRight: true);
            UpdateStatBar(en.CurrentDefence, en.MaxDefence, pnlEnemyDefenceBg, pnlEnemyDefenceBar, EnemyDefenceBarLbl, alignRight: true);

            lblPoints.Text = $"{p.Points} / {p.MaxPoints}";

            BrigadeBtnTank.Enabled = !engine.IsBattleOver && p.Points >= 25;
            BrigadeBtnPlane.Enabled = !engine.IsBattleOver && p.Points >= 20;
            BrigadeBtnDrone.Enabled = !engine.IsBattleOver && p.Points >= 15;
            BrigadeBtnStromtroopers.Enabled = !engine.IsBattleOver && p.Points >= 5;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void UpdateBrigadePreview()
        {
            var p = engine.CurrentPlayer;
            var en = engine.CurrentEnemy;

            int cost = p.GetBrigadeCost(p.SelectedBrigade);
            double expectedDmg = p.PreviewDamage(en);
            string brigadeName = BattleLog.GetBrigadeUANames(p.SelectedBrigade);

            double upgStr = p.GetBrigadeStrengthBonus(p.SelectedBrigade);
            double upgMove = p.GetBrigadeMovementBonus(p.SelectedBrigade);
            double upgHp = p.GetBrigadeHealthBonus(p.SelectedBrigade);

            string buffInfo = "";
            switch (p.SelectedBrigade)
            {
                case BrigadeType.TankBrigade:
                    buffInfo = $"+{25 + upgStr} Сила, +{15 + upgHp} HP";
                    break;
                case BrigadeType.PlaneBrigade:
                    buffInfo = $"+{10 + upgStr} Сила, +{15 + upgMove} Швидкість, +{5 + upgHp} HP";
                    break;
                case BrigadeType.DroneBrigade:
                    buffInfo = $"+{10 + upgStr} Сила, +{25 + upgMove} Швидкість, +{5 + upgHp} HP";
                    break;
                case BrigadeType.StormTroopers:
                    buffInfo = $"+{5 + upgStr} Сила, +{upgHp} HP";
                    break;
                default:
                    buffInfo = "Без бафів";
                    break;
            }

            lblBattleInfo.Text = $"Обрано: {brigadeName} (Ціна: {cost} очок)\n" +
                                 $"Бафи: {buffInfo}\nПрогноз урону: ~{expectedDmg} HP";
        }

        private void pnlPlayerHpBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UpdateStatBar(double current, double max, Panel bgPanel, Panel fillPanel, Label textLabel, double bonus = 0, bool alignRight = false)
        {
            if (max <= 0) max = 1;

            if (textLabel != null)
            {
                if (bonus > 0)
                    textLabel.Text = $"{Math.Round(current)} (+{bonus}) / {Math.Round(max)}";
                else
                    textLabel.Text = $"{Math.Round(current)} / {Math.Round(max)}";
            }

            double percent = (current + bonus) / max;
            if (percent < 0) percent = 0;
            if (percent > 1) percent = 1;

            int newWidth = (int)(bgPanel.Width * percent);
            fillPanel.Width = newWidth;

            if (alignRight)
            {
                fillPanel.Left = bgPanel.Width - newWidth;
            }
            else
            {
                fillPanel.Left = 0;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
