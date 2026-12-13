using MilitaryShut.Entities;
using MilitaryShut.Stucture.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Stucture
{
    public class BattleResultInfo
    {
        public bool IsVictory { get; set; }
        public int EarnedXP { get; set; }
        public double EarnedBudget { get; set; }
        public bool LeveledUp { get; set; }
        public BattleLog Log { get; set; }
    }

    public class GameEngine
    {
        public Player CurrentPlayer { get; private set; }
        public Enemy CurrentEnemy { get; private set; }
        public BattleLog Log { get; private set; }

        public bool IsBattleOver { get; private set; }
        public BattleResultInfo LastBattleResult { get; private set; }

        public GameEngine(Player player)
        {
            CurrentPlayer = player;
            Log = new BattleLog();
        }

        public void StartNewBattle()
        {
            Log.Clear();
            IsBattleOver = false;
            LastBattleResult = null;

            CurrentPlayer.PrepareForBattle(startPoints: 25);
            CurrentEnemy = Enemy.CreateForLevel(CurrentPlayer.Level);

            Log.Add($"Бій почався. Ваш противник: {CurrentEnemy.Name} ({CurrentEnemy.Level} рівень).", LogAutor.Event);
        }

        public LogEntry Step1_TryEvent()
        {
            if (IsBattleOver) return null;

            Log.RoundsPlayed++;
            return Log.TryTriggerRandomEvent(CurrentPlayer, CurrentEnemy);
        }

        public LogEntry Step2_PlayerAttack()
        {
            if (IsBattleOver) return null;

            BrigadeType playerBrigade = CurrentPlayer.SelectedBrigade;
            string pBrigadeName = BattleLog.GetBrigadeUANames(playerBrigade);

            double rawPlayerDmg = CurrentPlayer.Attack();
            double actualPlayerDmg = CurrentEnemy.TakeDamage(rawPlayerDmg);
            Log.TotalDamageDealt += actualPlayerDmg;

            var entry = new LogEntry(
                $"Використано {pBrigadeName} та завдано {Math.Round(actualPlayerDmg, 1)} шкоди.", LogAutor.Player);

            Log.Add(entry.Text, entry.Autor);
            return entry;
        }

        public LogEntry Step3_EnemyAttack()
        {
            if (IsBattleOver) return null;

            BrigadeType enemyBrigade = CurrentEnemy.ChooseBrigade();
            string eBrigadeName = BattleLog.GetBrigadeUANames(enemyBrigade);

            double rawEnemyDmg = CurrentEnemy.Attack();
            double actualEnemyDmg = CurrentPlayer.TakeDamage(rawEnemyDmg);
            Log.TotalDamageTaken += actualEnemyDmg;

            var entry = new LogEntry(
                $"{CurrentEnemy.Name} використав {eBrigadeName} і завдав вам {Math.Round(actualEnemyDmg, 1)} шкоди!",
                LogAutor.Enemy);

            Log.Add(entry.Text, entry.Autor);
            return entry;
        }

        public LogEntry CheckBattleEnd()
        {
            if (IsBattleOver) return null;

            if (CurrentEnemy.CurrentHealth <= 0)
            {
                return FinishBattle(true);
            }
            if (CurrentPlayer.CurrentHealth <= 0)
            {
                return FinishBattle(false);
            }
            return null;
        }

        private LogEntry FinishBattle(bool isVictory)
        {
            IsBattleOver = true;

            int earnedXP = 15;
            double earnedBudget = 15;

            if (isVictory)
            {
                earnedXP = 45 + CurrentEnemy.Level * 15;
                earnedBudget = 60 + CurrentEnemy.Level * 20;
            }

            GameState.SharedBudget += earnedBudget;
            bool leveledUp = CurrentPlayer.AddXP(earnedXP);

            LastBattleResult = new BattleResultInfo
            {
                IsVictory = isVictory,
                EarnedXP = earnedXP,
                EarnedBudget = earnedBudget,
                LeveledUp = leveledUp,
                Log = Log
            };

            string endText;

            if (isVictory)
            {
                endText = $"ПЕРЕМОГА, Ворога знищено. Отримано +{earnedXP} XP та +{earnedBudget} бюджету.";
            }
            else
            {
                endText = $"ПОРАЗКА, Ваші сили вичерпано. Отримано +{earnedXP} XP та +{earnedBudget} бюджету.";
            }

            if (leveledUp)
            {
                endText += $" НОВИЙ РІВЕНЬ ({CurrentPlayer.Level})! Усі характеристики збільшено.";
            }

            var endEntry = new LogEntry(endText, LogAutor.Event);
            Log.Add(endEntry.Text, endEntry.Autor);
            return endEntry;
        }
    }
}
