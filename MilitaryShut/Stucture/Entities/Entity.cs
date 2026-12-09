using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Entities
{
    public abstract class Entity
    {
        protected double currentHealth;
        protected double currentMovement;
        protected double currentStrength;

        protected double MinHealth { get; set; }
        protected double MinMovement { get; set; }
        protected double MinStrength { get; set; }

        protected double MaxHealth { get; set; }
        protected double MaxMovement { get; set; }
        protected double MaxStrength { get; set; }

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

        protected double Intellegense;
        protected double Budget;
        //protected Brigade ActiveBrigade = Brigade.None;
        protected int level;

        protected Entity()
        {
        }

        protected Entity(double currentHealth, double minHealth, double maxHealth,
            double currentMovement, double minMovement, double maxMovement,
            double currentStrength, double minStrength, double maxStrength)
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
            double baseDamage = (CurrentStrength + CurrentMovement) * (Intellegense / 100.0);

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
            return baseDamage / 10.0;
        }
    }

}
