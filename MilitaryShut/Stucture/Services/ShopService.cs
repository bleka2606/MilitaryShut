using MilitaryShut.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Stucture.Services
{
    public class ShopService
    {
        public const int MaxBrigadeLevel = 5;

        public int GetUpgradeCost(Player player, BrigadeType type)
        {
            if (player == null || !player.BrigadeLevels.ContainsKey(type))
                return 0;

            int currentLevel = player.BrigadeLevels[type];
            if (currentLevel >= MaxBrigadeLevel)
                return 0;

            int baseCost = 40;
            switch (type)
            {
                case BrigadeType.TankBrigade: baseCost = 60;
                    break;
                case BrigadeType.PlaneBrigade: baseCost = 50;
                    break;
                case BrigadeType.DroneBrigade: baseCost = 45;
                    break;
                case BrigadeType.StormTroopers: baseCost = 30;
                    break;
            }
            return baseCost * currentLevel;
        }

        public bool TryUpgradeBrigade(Player player, BrigadeType type)
        {
            if (player == null || !player.BrigadeLevels.ContainsKey(type))
                return false;

            int currentLevel = player.BrigadeLevels[type];
            if (currentLevel >= MaxBrigadeLevel)
                return false;

            int cost = GetUpgradeCost(player, type);
            if (GameState.SharedBudget < cost)
                return false;

            GameState.SharedBudget -= cost;
            player.BrigadeLevels[type] = currentLevel + 1;
            return true;
        }
    }
}
