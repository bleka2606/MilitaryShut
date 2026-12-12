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
            double variability = 0.9 + (rnd.NextDouble() * 0.2);

            double hp = Math.Round((95 + (playerLevel - 1) * 18) * variability);
            double move = Math.Round((55 + (playerLevel - 1) * 6) * variability);
            double stre = Math.Round((55 + (playerLevel - 1) * 8) * variability);
            double defe = Math.Round((60 + (playerLevel - 1) * 8) * variability);
            double intell = 65 + (playerLevel - 1) * 5;

            string[] enemyNames =
            {
                "Штурмовий батальйон злих",
                "Механізована бригада негадяїв",
                "Танкова рота розбійників",
                "Тактична група <<Зльо>> "
            };
            string randomName = enemyNames[rnd.Next(enemyNames.Length)];

            return new Enemy(randomName, playerLevel, hp, move, stre, defe, intell, startPoints: 20);
        }

        // іішка
        public BrigadeType ChooseBrigade()
        {
            //Я напишу що тут робиться щоб все було понятніше ок?

            //Якщо у ворога мало хп але багата очок, то він вибере танкі, шоб похілиться 
            if (CurrentHealth < MaxHealth * 0.45 && Points >= GetBrigadeCost(BrigadeType.TankBrigade))
            {
                SelectedBrigade = BrigadeType.TankBrigade;
                return SelectedBrigade;
            }

            //Якщо у ворога все норм, і в нього багато очок, то він просто на рандом вибере бригаду, але не саму дешеву, він же багатий
            if (Points >= 25)
            {
                int roll = rnd.Next(3);
                if (roll == 0)
                    SelectedBrigade = BrigadeType.TankBrigade;
                else if (roll == 1)
                    SelectedBrigade = BrigadeType.PlaneBrigade;
                else
                    SelectedBrigade = BrigadeType.DroneBrigade;
                return SelectedBrigade;
            }

            // Тут він бере якщо є 20 то літаки, а якщо є хочаб 15 то дрони
            if (Points  >= 20 && rnd.Next(2) == 0)
            {
                SelectedBrigade = BrigadeType.PlaneBrigade;
                return SelectedBrigade;
            }
            if (Points >= 15)
            {
                SelectedBrigade = BrigadeType.DroneBrigade;
                return SelectedBrigade;
            }

            //А якщо очок менш чим 14але більше чим 5 то іноді беремо штурмовиків
            if (Points >= 5 && rnd.Next(2) == 0)
            {
                SelectedBrigade = BrigadeType.StormTroopers;
                return SelectedBrigade;
            }

            //Ну а якщо вообще пічально то економить на всьому
            SelectedBrigade = BrigadeType.None;
            return SelectedBrigade;
        }
    }
}
