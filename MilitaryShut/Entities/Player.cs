using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Entities
{/*Сила, Витривалість, Спритність, Інтелект
 Здоров’я, Мана, Гроші, Рівень, Досвід
 (Зброя(Weapon), Броня(Armor)) дороблю  пізніше
 Функції для підрахунку атаки та захисту
 Функції для маніпуляції з досвідом / здоров’ям/маною/грошима */

    public class Player
    {
        protected double strength = 100;
        protected double OperationalReadiness = 100;
        protected double Movement = 100;
        protected double Commander = 100;
        protected double Health = 100;
        protected bool Perk = false;
        protected double Budget = 1000;
        protected int level = 0;
        protected int XP = 0;
        
    }
}
