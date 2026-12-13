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

        public int CurrentXP { get; private set; }
        public int MaxXP { get; private set; } = 100;
        public Dictionary<BrigadeType, int> BrigadeLevels { get; private set; } = new Dictionary<BrigadeType, int>()
        {
            { BrigadeType.TankBrigade, 1 },
            { BrigadeType.PlaneBrigade, 1 },
            { BrigadeType.DroneBrigade, 1 },
            { BrigadeType.StormTroopers, 1 }
        };
        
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
            MaxXP = (int)(MaxXP * 1.25);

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

        public void LoadProgress(int savedLevel, int savedXP, Dictionary<BrigadeType, int> savedBrigades)
        {
            while (Level < savedLevel)
            {
                levelUp();
            }

            CurrentXP = savedXP;

            if (savedBrigades != null)
            {
                foreach (var item in savedBrigades)
                {
                    if (BrigadeLevels.ContainsKey(item.Key))
                    {
                        BrigadeLevels[item.Key] = item.Value;
                    }
                }
            }
        }

        public double GetBrigadeStrengthBonus(BrigadeType type)
        {
            int extraLevels = 0;
            if (BrigadeLevels.ContainsKey(type))
            {
                extraLevels = BrigadeLevels[type] - 1;
            }

            if (extraLevels <= 0)
            {
                return 0;
            }

            switch (type)
            {
                case BrigadeType.TankBrigade: return extraLevels * 5.0;
                case BrigadeType.PlaneBrigade: return extraLevels * 3.0;
                case BrigadeType.DroneBrigade: return extraLevels * 3.0;
                case BrigadeType.StormTroopers: return extraLevels * 4.0;
                default: return 0;
            }
        }

        public double GetBrigadeMovementBonus(BrigadeType type)
        {
            int extraLevels = 0;
            if (BrigadeLevels.ContainsKey(type))
            {
                extraLevels = BrigadeLevels[type] - 1;
            }

            if (extraLevels <= 0)
            {
                return 0;
            }

            switch (type)
            {
                case BrigadeType.PlaneBrigade: return extraLevels * 4.0;
                case BrigadeType.DroneBrigade: return extraLevels * 5.0;
                default: return 0;
            }
        }

        public double GetBrigadeHealthBonus(BrigadeType type)
        {
            int extraLevels = 0;
            if (BrigadeLevels.ContainsKey(type))
            {
                extraLevels = BrigadeLevels[type] - 1;
            }

            if (extraLevels <= 0)
            {
                return 0;
            }

            switch (type)
            {
                case BrigadeType.TankBrigade: return extraLevels * 4.0;
                case BrigadeType.PlaneBrigade: return extraLevels * 2.0;
                case BrigadeType.DroneBrigade: return extraLevels * 2.0;
                case BrigadeType.StormTroopers: return extraLevels * 2.0;
                default: return 0;
            }
        }

        protected override double GetUpgradeStrengthBonus(BrigadeType type)
        {
            return GetBrigadeStrengthBonus(type);
        }

        protected override double GetUpgradeMovementBonus(BrigadeType type)
        {
            return GetBrigadeMovementBonus(type);
        }

        protected override double GetUpgradeHealthBonus(BrigadeType type)
        {
            return GetBrigadeHealthBonus(type);
        }
    }
}
