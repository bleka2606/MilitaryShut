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

        public BrigadeType SelectedBrigade { get; set; } = BrigadeType.None;

        protected double MinHealth { get; set; }
        protected double MinMovement { get; set; }
        protected double MinStrength  { get; set; }
        protected double MinDefence { get; set; }

        protected double MaxHealth { get; set; }
        protected double MaxMovement { get; set; }
        protected double MaxStrength { get; set; }
        protected double MaxDefence { get; set; }
        protected int Points { get; set; } = 10; 

        public double CurrentHealth
        {
            get { return currentHealth; }
            set { currentHealth = Clamp(value, MinHealth, MaxHealth); }
        }
        public double CurrentMovement
        {
            get { return currentMovement; }
            set { currentMovement = Clamp(value, MinMovement, MaxMovement); }
        }
        public double CurrentStrength
        {
            get { return currentStrength; }
            set { currentStrength = Clamp(value, MinStrength, MaxStrength); }
        }

        public double CurrentDefence
        {
            get { return currentDefence; }
            set { currentDefence = Clamp(value, MinDefence, MaxDefence); }
        }

        protected double Intellegense;
        protected double Budget;
        //protected Brigade ActiveBrigade = Brigade.None;
        protected int level = 1;

        protected Entity()
        {
        }

        protected Entity(double currentHealth, double minHealth, double maxHealth,
              double currentMovement, double minMovement, double maxMovement,
              double currentStrength, double minStrength, double maxStrength,
              double currentDefence, double minDefence, double maxDefence,
              double intellegense, int points, BrigadeType type = BrigadeType.None)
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
            Points = points;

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
        private double Clamp(double value, double min, double max)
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
            double baseDamage = (tempStrength + tempMovement) * (Intellegense / 100.0);

            switch (CurrentHealth)
            {
                case double hp when (hp <= 0):
                    return 0;

                case double hp when (hp < 25):
                    baseDamage *= 0.5;
                    break;

                case double hp when (hp >= 90):
                    baseDamage *= 1.2;
                    break;
            }
            SelectedBrigade = BrigadeType.None;
            return baseDamage / 10.0;
        }

        /* protected bool SetBrigade(BrigadeType type)   Навсяк цей кусок тут побуде, вдруг знадобиться
 {
     switch (type)
     {
         case BrigadeType.TankBrigade when Points >= 25:
             Points -= 25;
             SelectedBrigade = type;
             MaxHealth += 20; CurrentHealth += 15;
             MaxStrength += 20; CurrentStrength += 15;
             MaxDefence += 20; CurrentDefence += 15;
             return true;

         case BrigadeType.PlaneBrigade when Points >= 20:
             Points -= 20;
             SelectedBrigade = type;
             MaxHealth += 10; CurrentHealth += 5;
             MaxMovement += 20; CurrentMovement += 15;
             MaxStrength += 15; CurrentStrength += 10;
             return true;

         case BrigadeType.DroneBrigade when Points >= 15:
             Points -= 15;
             SelectedBrigade = type;
             MaxHealth += 10; CurrentHealth += 5;
             MaxMovement += 20; CurrentMovement += 15;
             MaxStrength += 15; CurrentStrength += 10;
             return true;


         case BrigadeType.StormTroopers when Points >= 5:
             Points -= 5;
             SelectedBrigade = type;
             return true;

         default:
             return false;
     }
 }*/
    }
}
