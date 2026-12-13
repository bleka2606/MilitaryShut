using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using MilitaryShut.Entities;

namespace MilitaryShut.Stucture.Entities
{
    public enum LogAutor
    {
        Player,
        Enemy,
        Event
    }

    public enum EventRarity
    {
        Common,
        Rare,
        Epic
    }

    public class LogEntry
    {
        public string Text { get; set; }
        public LogAutor Autor { get; set; }

        public LogEntry(string text, LogAutor autor)
        {
            Text = text;
            Autor = autor;
        }
    }

    public class BattleEvent
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public EventRarity Rarity { get; set; }
        public Action<Player, Enemy> ApplyEffect { get; set; }
    }

    public class BattleLog
    {
        private static readonly Random rnd = new Random();

        public List<LogEntry> Entries { get; private set; } = new List<LogEntry>();


        public double TotalDamageDealt { get; set; }
        public double TotalDamageTaken { get; set; }
        public int EventsTriggered { get; private set; }
        public int RoundsPlayed { get; set; }

        public void Add(string text, LogAutor autor)
        {
            Entries.Add(new LogEntry(text, autor));
        }

        public void Clear()
        {
            Entries.Clear();
            TotalDamageDealt = 0;
            TotalDamageTaken = 0;
            EventsTriggered = 0;
            RoundsPlayed = 0;
        }

        public static string GetBrigadeUANames(BrigadeType type)
        {
            switch (type)
            {
                case BrigadeType.TankBrigade: return "Танкову бригаду";
                case BrigadeType.PlaneBrigade: return "Авіаційну бригаду";
                case BrigadeType.DroneBrigade: return "Рій дронів";
                case BrigadeType.StormTroopers: return "Штурмовий загін";
                default: return "Піхотні підрозділи";
            }
        }

        public LogEntry TryTriggerRandomEvent(Player player, Enemy enemy)
        {
            if (rnd.Next(100) >= 45)
                return null;

            EventsTriggered++;
            int rarityRoll = rnd.Next(100);

            if(rarityRoll < 60)
            {
                int pick = rnd.Next(3);
                if(pick == 0)
                {
                    player.Points += 5;
                    var entry = new LogEntry("[Звичайний івент] \nПідвіз боєприпасів +5 очок бригад.", LogAutor.Event);
                    Entries.Add(entry);
                    return entry;
                }
                else if (pick == 1)
                {
                    double heal = 10;
                    player.CurrentHealth += heal;
                    var entry = new LogEntry($"[Звичайний івент] \nПольовий медпункт відновив +{heal} HP.", LogAutor.Event);
                    Entries.Add(entry);
                    return entry;
                }
                else
                {
                    double dmg = enemy.TakeDamage(10);
                    TotalDamageDealt += dmg;
                    var entry = new LogEntry($"[Звичайний івент] \nМінометний обстріл ворога: -{Math.Round(dmg, 1)} HP", LogAutor.Event);
                    Entries.Add(entry);
                    return entry;
                }
            }

            else if (rarityRoll < 90)
            {
                int pick = rnd.Next(2);
                if(pick == 0)
                {
                    double dmg = enemy.TakeDamage(22);
                    TotalDamageDealt += dmg;
                    var entry = new LogEntry($"[Рідкісний івент] \nТочний удар артилерії. Ворог втратив -{Math.Round(dmg, 1)} HP.", LogAutor.Event);
                    Entries.Add(entry);
                    return entry;
                }
                else
                {
                    double dmg = player.TakeDamage(15);
                    TotalDamageTaken += dmg;
                    var entry = new LogEntry($"[Рідкісний івент] \nВорог влаштував засітку. Ви втратили -{Math.Round(dmg, 1)} HP.", LogAutor.Event);
                    Entries.Add(entry);
                    return entry;
                }
            }

            else
            {
                double dmg = enemy.TakeDamage(35);
                player.CurrentHealth += 15;
                player.Points += 10;
                TotalDamageDealt += dmg;

                var entry = new LogEntry($"[ЕПІЧНИЙ івент] \nМасовий удар HIMARS та підкріплення. Ворог втратив -{Math.Round(dmg, 1)} HP, ви отримали +15 HP та 10 очок бригади.", LogAutor.Event);
                Entries.Add(entry);
                return entry;
            }
        }

        public string BuildBattleSummary(bool isVictory, int earnedXP, double earnedBudget)
        {
            string status;

            if (isVictory)
            {
                status = "ПЕРЕМОГА!";
            }
            else
            {
                status = "ПОРАЗКА";
            }

            return $"----=== {status} ===----\n" +
                   $"Раундів зіграно: {RoundsPlayed}\n" +
                   $"Завдано шкоди ворогу: {Math.Round(TotalDamageDealt, 1)}\n" +
                   $"Отримано шкоди: {Math.Round(TotalDamageTaken, 1)}\n" +
                   $"Випадкових подій відбулося: {EventsTriggered}\n" +
                   $"Нагорода: +{earnedXP} XP та +{earnedBudget} Бюджету";
        }
    }
}
