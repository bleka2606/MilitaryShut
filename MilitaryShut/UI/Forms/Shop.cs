using MilitaryShut.Entities;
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

namespace MilitaryShut.Forms
{
    public partial class Shop : Form
    {
        private Player currentPlayer;
        private ShopService shopService;

        public Shop()
        {
            InitializeComponent();
        }

        public Shop(Player player) : this()
        {
            currentPlayer = player;
            shopService = new ShopService();
            UpdateShopUI();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SceneManager.GoBack();
        }

        private void Shop_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnTankPurchase_Click(object sender, EventArgs e)
        {
            BuyUpgrade(BrigadeType.TankBrigade);
        }

        private void btnPlanePurchase_Click(object sender, EventArgs e)
        {
            BuyUpgrade(BrigadeType.PlaneBrigade);
        }

        private void btnDronePurchase_Click(object sender, EventArgs e)
        {
            BuyUpgrade(BrigadeType.DroneBrigade);
        }

        private void btnStormtroopersPurchase_Click(object sender, EventArgs e)
        {
            BuyUpgrade(BrigadeType.StormTroopers);
        }

        private void BuyUpgrade(BrigadeType type)
        {
            if (shopService.TryUpgradeBrigade(currentPlayer, type))
            {
                UpdateShopUI();
            }
            SaveService.SaveGame();
        }

        private void UpdateShopUI()
        {
            if (currentPlayer == null) return;

            lblBudget.Text = Math.Round(GameState.SharedBudget).ToString();

            UpdateBrigadeRow(BrigadeType.TankBrigade, lblTankBrigade, lblTankBrigadeMoney, btnTankPurchase);
            UpdateBrigadeRow(BrigadeType.PlaneBrigade, lblPlaneBrigade, lblPlaneBrigadeMoney, btnPlanePurchase);
            UpdateBrigadeRow(BrigadeType.DroneBrigade, lblDroneBrigade, lblDroneBrigadeMoney, btnDronePurchase);
            UpdateBrigadeRow(BrigadeType.StormTroopers, lblStormtroopers, lblStormtroopersMoney, btnStormtroopersPurchase);
        }

        private void UpdateBrigadeRow(BrigadeType type, Label levelLabel, Label priceLabel, Button buyBtn)
        {
            int level = currentPlayer.BrigadeLevels[type];
            double strB = currentPlayer.GetBrigadeStrengthBonus(type);
            double movB = currentPlayer.GetBrigadeMovementBonus(type);
            double hpB = currentPlayer.GetBrigadeHealthBonus(type);

            levelLabel.Text = $"Рівень {level}/{ShopService.MaxBrigadeLevel} (+{strB} Сил, +{movB} Шв, +{hpB} HP)";

            if (level >= ShopService.MaxBrigadeLevel)
            {
                priceLabel.Text = "МАКС";
                buyBtn.Text = "Максимально";
                buyBtn.Enabled = false;
            }
            else
            {
                int cost = shopService.GetUpgradeCost(currentPlayer, type);
                priceLabel.Text = cost.ToString();
                buyBtn.Text = "Покращити";
                buyBtn.Enabled = GameState.SharedBudget >= cost;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
