using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Entities
{
    public enum BrigadeType
    {
        None,
        TankBrigade,
        PlaneBrigade,
        DroneBrigade,
        StormTroopers
    }

    public abstract class Entity
    {
        protected double currentHealth;
        protected double currentMovement;
        protected double currentStrength;
        protected double currentDefence;
        protected int points { get; set; }

        public BrigadeType SelectedBrigade { get; set; } = BrigadeType.None;

        public double MinHealth { get; protected set; }
        public double MinMovement { get; protected set; }
        public double MinStrength  { get; protected set; }
        public double MinDefence { get; protected set; }

        public double MaxHealth { get; protected set; }
        public double MaxMovement { get; protected set; }
        public double MaxStrength { get; protected set; }
        public double MaxDefence { get; protected set; }

        public int MaxPoints { get; protected set; } = 50;
        public int Points
        {
            get { return points; }
            set
            {
                if (value < 0)
                {
                    points = 0;
                }
                else if (value > MaxPoints)
                {
                    points = MaxPoints;
                }
                else
                    points = value;
            }
        }
        
        public double CurrentHealth
        {
            get { return currentHealth; }
            set { currentHealth = SetMaxAndMin(value, MinHealth, MaxHealth); }
        }
        public double CurrentMovement
        {
            get { return currentMovement; }
            set { currentMovement = SetMaxAndMin(value, MinMovement, MaxMovement); }
        }
        public double CurrentStrength
        {
            get { return currentStrength; }
            set { currentStrength = SetMaxAndMin(value, MinStrength, MaxStrength); }
        }

        public double CurrentDefence
        {
            get { return currentDefence; }
            set { currentDefence = SetMaxAndMin(value, MinDefence, MaxDefence); }
        }

        public double Intellegense { get; protected set; }
        public int Level { get; protected set; } = 1;

        protected Entity()
        {
        }

        protected Entity(double currentHealth, double minHealth, double maxHealth,
              double currentMovement, double minMovement, double maxMovement,
              double currentStrength, double minStrength, double maxStrength,
              double currentDefence, double minDefence, double maxDefence,
              double intellegense, int startPoints)
        {
            MinHealth = minHealth;
            MaxHealth = maxHealth;
            CurrentHealth = currentHealth;

            MinMovement = minMovement;
            MaxMovement = maxMovement;
            CurrentMovement = currentMovement;

            MinStrength = minStrength;
            MaxStrength = maxStrength;
            CurrentStrength = currentStrength;

            MinDefence = minDefence;
            MaxDefence = maxDefence;
            CurrentDefence = currentDefence;

            Intellegense = intellegense;
            Points = startPoints;

        }
        public int GetBrigadeCost(BrigadeType type)
        {
            switch (type)
            {
                case BrigadeType.TankBrigade: return 25;
                case BrigadeType.PlaneBrigade: return 20;
                case BrigadeType.DroneBrigade: return 15;
                case BrigadeType.StormTroopers: return 5;
                default: return 0;
            }
        }
        private double SetMaxAndMin(double value, double min, double max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }

        public double Attack()
        {
            if (CurrentHealth <= 0)
                return 0;

            int cost = GetBrigadeCost(SelectedBrigade);

            if (Points < cost)
            {
                SelectedBrigade = BrigadeType.None;
                cost = 0;
            }
            Points -= cost;

            double tempStrength = CurrentStrength;
            double tempMovement = CurrentMovement;
            switch (SelectedBrigade)
            {
                case BrigadeType.TankBrigade:
                    CurrentHealth += 15;
                    tempStrength += 25;
                    break;

                case BrigadeType.PlaneBrigade:
                    CurrentHealth += 5;
                    tempMovement += 15;
                    tempStrength += 10;
                    break;

                case BrigadeType.DroneBrigade:
                    CurrentHealth += 5;
                    tempMovement += 25;
                    tempStrength += 10;
                    break;

                case BrigadeType.StormTroopers:
                    tempStrength += 5;
                    break;
            }
            CurrentHealth += GetUpgradeHealthBonus(SelectedBrigade);
            tempStrength += GetUpgradeStrengthBonus(SelectedBrigade);
            tempMovement += GetUpgradeMovementBonus(SelectedBrigade);
            double baseDamage = (tempStrength + tempMovement) * (Intellegense / 100.0);

            if (CurrentHealth < 25)
            {
                baseDamage *= 0.5;
            }
            else if (CurrentHealth >= 90)
            {
                baseDamage *= 1.2;
            }

            Points += 5;
            SelectedBrigade = BrigadeType.None;

            return baseDamage / 10.0;
        }

        public double PreviewDamage(Entity target)
        {
            if (CurrentHealth <= 0 || target == null)
                return 0;

            int cost = GetBrigadeCost(SelectedBrigade);
            BrigadeType effectiveBrigade = (Points >= cost) ? SelectedBrigade : BrigadeType.None;

            double tempStrength = CurrentStrength;
            double tempMovement = CurrentMovement;

            switch (effectiveBrigade)
            {
                case BrigadeType.TankBrigade:
                    tempStrength += 25;
                    break;
                case BrigadeType.PlaneBrigade:
                    tempMovement += 15;
                    tempStrength += 10;
                    break;
                case BrigadeType.DroneBrigade:
                    tempMovement += 25;
                    tempStrength += 10;
                    break;
                case BrigadeType.StormTroopers:
                    tempStrength += 5;
                    break;
            }
            tempStrength += GetUpgradeStrengthBonus(effectiveBrigade);
            tempMovement += GetUpgradeMovementBonus(effectiveBrigade);
            double baseDamage = (tempStrength + tempMovement) * (Intellegense / 100.0);

            if (CurrentHealth < 25)
                baseDamage *= 0.5;
            else if (CurrentHealth >= 90)
                baseDamage *= 1.2;

            double rawDamage = baseDamage / 10.0;

            double reductionPercent = Math.Min(0.70, (target.CurrentDefence / 100.0) * 0.35);
            double finalDamage = Math.Max(1.0, rawDamage * (1.0 - reductionPercent));

            return Math.Round(finalDamage, 1);
        }

        public double TakeDamage(double incomingDamage)
        {
            if (incomingDamage <= 0)
            {
                return 0;
            }

            double reductionPercent = Math.Min(0.70, (CurrentDefence / 100.0) * 0.35);
            double actualDamage = Math.Max(1.0, incomingDamage * (1.0 - reductionPercent));

            CurrentHealth -= actualDamage;
            return actualDamage;
        }

        public void PrepareForBattle(int startPoints = 25)
        {
            CurrentHealth = MaxHealth;
            Points = startPoints;
            SelectedBrigade = BrigadeType.None;
        }

        protected virtual double GetUpgradeBonus(BrigadeType type)
        {
            return 0;
        }

        protected virtual double GetUpgradeStrengthBonus(BrigadeType type)
        {
            return 0;
        }

        protected virtual double GetUpgradeMovementBonus(BrigadeType type)
        {
            return 0;
        }

        protected virtual double GetUpgradeHealthBonus(BrigadeType type)
        {
            return 0;
        }
    }
}
