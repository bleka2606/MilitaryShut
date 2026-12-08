using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Entities
{
    abstract class Entity
    {
        protected double Health = 100;
        protected double MinHealth = 0;
        protected double MaxHealth = 100;

        protected double Movement = 50;
        protected double MinMovement = 1;
        protected double MaxMovement = 50;

        protected double Strength = 50;
        protected double MinStrength = 1;
        protected double MaxStrength = 50;

        protected double Intellegense = 100; // як IQ короче
        protected double Budget = 1000;
        protected Brigade ActiveBrigade = Brigade.None;
        protected int level = 0;

        public double Attack()
        {
            double baseDamage = (Strength + Movement) * (Intellegense / 100.0);

            switch (Health)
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
