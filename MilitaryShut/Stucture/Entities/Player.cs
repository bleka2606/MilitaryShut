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
                    Budget = 120;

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
                    Budget = 200;

                    HealthMultiplier = 1.0;
                    MovementMultiplier = 1.1;
                    StrengthMultiplier = 1.1;
                    DefenceMultiplier = 1.0;
                    break;
            }

        }
    }
}
