using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Entities
{
    public class Enemy : Entity
    {
        private static readonly Random rnd = new Random();

        public string Name { get; private set; }

        public Enemy(string name, int level,    //страшна многа всякого
            double maxHealth, double maxMovement,
            double maxStrength, double maxDefence,
            double intellegense, int startPoints = 20) 
            :base(maxHealth, 0, maxHealth,
            maxMovement, 0, maxMovement,
            maxStrength, 0, maxStrength,
            maxDefence, 0, maxDefence,
            intellegense, startPoints)
        {
            Name = name;
            Level = level;
        }

        public static Enemy CreateForLevel(int playerLevel)
        {
            double variance = 0.95 + (rnd.NextDouble() * 0.15);

            double hp = Math.Round((125 + (playerLevel - 1) * 22) * variance);
            double move = Math.Round((65 + (playerLevel - 1) * 8) * variance);
            double str = Math.Round((72 + (playerLevel - 1) * 10) * variance);
            double def = Math.Round((75 + (playerLevel - 1) * 10) * variance);
            double intel = 85 + (playerLevel - 1) * 6;

            string[] enemyNames =
            {
                "Штурмовий батальйон Zлих",
                "Механізована бригада негадяїV",
                "Танкова рота роZбійникіV",
                "Тактична група <<Zльо>> "
            };
            string randomName = enemyNames[rnd.Next(enemyNames.Length)];

            return new Enemy(randomName, playerLevel, hp, move, str, def, intel, startPoints: 25);
        }

        // enemy AI 
        public BrigadeType ChooseBrigade()
        {
            if (CurrentHealth < MaxHealth * 0.5 && Points >= 25)
            {
                SelectedBrigade = BrigadeType.TankBrigade;
                return SelectedBrigade;
            }

            if (Points >= 25)
            {
                int roll = rnd.Next(3);
                if (roll == 0)
                {
                    SelectedBrigade = BrigadeType.TankBrigade;
                }
                else if (roll == 1)
                {
                    SelectedBrigade = BrigadeType.PlaneBrigade;
                }
                else
                {
                    SelectedBrigade = BrigadeType.DroneBrigade;
                }
                return SelectedBrigade;
            }

            if (Points >= 20 && rnd.Next(100) < 70)
            {
                SelectedBrigade = BrigadeType.PlaneBrigade;
                return SelectedBrigade;
            }

            if (Points >= 15 && rnd.Next(100) < 60)
            {
                SelectedBrigade = BrigadeType.DroneBrigade;
                return SelectedBrigade;
            }

            if (Points >= 5 && rnd.Next(100) < 25)
            {
                SelectedBrigade = BrigadeType.StormTroopers;
                return SelectedBrigade;
            }

            SelectedBrigade = BrigadeType.None;
            return SelectedBrigade;
        }
    }
}
