using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Entities
{
    public enum PlayerType
    {
        Skelya, 
        PershiyKorpusNGYazov,  
        TretiyArmKorpus   
    }

    public class Player : Entity
    {
        public PlayerType Type { get; private set; }
        public double HealthMultiplier { get; private set; }
        public double MovementMultiplier { get; private set; }
        public double StrengthMultiplier { get; private set; }
        public double DefenceMultiplier { get; private set; }

        public double Budget { get; set; }
        public int CurrentXP { get; private set; }
        public int MaxXP { get; private set; } = 100;

        public Player(PlayerType type, int startingPoints = 25)
        {
            Type = type;
            Points = startingPoints;

            switch (type)
            {
                case PlayerType.Skelya:
                    MinHealth = 0; MaxHealth = 150; CurrentHealth = 150;
                    MinMovement = 0; MaxMovement = 40; CurrentMovement = 40;
                    MinStrength = 0; MaxStrength = 80; CurrentStrength = 80;
                    MinDefence = 0; MaxDefence = 110; CurrentDefence = 110;
                    Intellegense = 50;
                    Budget = 100;

                    HealthMultiplier = 1.5;
                    MovementMultiplier = 0.8;
                    StrengthMultiplier = 1.3;
                    DefenceMultiplier = 1.2;
                    break;

                case PlayerType.PershiyKorpusNGYazov:
                    MinHealth = 0; MaxHealth = 90; CurrentHealth = 90;
                    MinMovement = 0; MaxMovement = 100; CurrentMovement = 100;
                    MinStrength = 0; MaxStrength = 50; CurrentStrength = 50;
                    MinDefence = 0; MaxDefence = 70; CurrentDefence = 70;
                    Intellegense = 75;
                    Budget = 100;

                    HealthMultiplier = 0.9;
                    MovementMultiplier = 1.5;
                    StrengthMultiplier = 1.0;
                    DefenceMultiplier = 0.8;
                    break;

                case PlayerType.TretiyArmKorpus:
                    MinHealth = 0; MaxHealth = 100; CurrentHealth = 100;
                    MinMovement = 0; MaxMovement = 60; CurrentMovement = 60;
                    MinStrength = 0; MaxStrength = 60; CurrentStrength = 60;
                    MinDefence = 0; MaxDefence = 90; CurrentDefence = 90;
                    Intellegense = 110;
                    Budget = 100;

                    HealthMultiplier = 1.0;
                    MovementMultiplier = 1.1;
                    StrengthMultiplier = 1.1;
                    DefenceMultiplier = 1.0;
                    break;
            }

        }

        public bool AddXP(int earnedXP)
        {
            CurrentXP += earnedXP;
            bool leveledUp = false;

            while (CurrentXP >= MaxXP)
            {
                CurrentXP -= MaxXP;
                levelUp();
                leveledUp = true;
            }
            return leveledUp;
        }

        public void levelUp()
        {
            Level++;
            MaxXP = (int)(MaxXP * 1.25); //короч, оце інт у дужках поставив для тогощ щоб дабл в інт зробить 

            MaxHealth += Math.Round(10 * HealthMultiplier);
            CurrentHealth = MaxHealth;

            MaxMovement += Math.Round(10 * MovementMultiplier);
            CurrentMovement = MaxMovement;

            MaxStrength += Math.Round(10 * StrengthMultiplier);
            CurrentStrength = MaxStrength;

            MaxDefence += Math.Round(10 * DefenceMultiplier);
            CurrentDefence = MaxDefence;

            Intellegense += 3;
        }
    }
}
