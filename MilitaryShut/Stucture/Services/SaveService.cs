using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using MilitaryShut.Entities;

namespace MilitaryShut.Stucture.Services
{
    public class CorpsSaveData
    {
        public PlayerType Type { get; set; }
        public int Level { get; set; }
        public int CurrentXP { get; set; }
        public Dictionary<BrigadeType, int> BrigadeLevels { get; set; }
    }

    public class GameSaveData
    {
        public double SharedBudget { get; set; }
        public List<CorpsSaveData> CorpsList { get; set; } = new List<CorpsSaveData>();
    }

    public static class SaveService
    {
        public static string DefaultSavePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "savegame.json"); }
        }

        public static void SaveGame(string filePath = null)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = DefaultSavePath;
            }

            GameSaveData data = new GameSaveData();
            data.SharedBudget = GameState.SharedBudget;

            PlayerType[] allTypes = { PlayerType.TretiyArmKorpus, PlayerType.PershiyKorpusNGYazov, PlayerType.Skelya };

            foreach (PlayerType type in allTypes)
            {
                Player p = GameState.GetOrCreatePlayer(type);
                CorpsSaveData corpsData = new CorpsSaveData
                {
                    Type = p.Type,
                    Level = p.Level,
                    CurrentXP = p.CurrentXP,
                    BrigadeLevels = new Dictionary<BrigadeType, int>(p.BrigadeLevels)
                };
                data.CorpsList.Add(corpsData);
            }

            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public static bool LoadGame(string filePath = null)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = DefaultSavePath;
            }

            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                GameSaveData data = JsonConvert.DeserializeObject<GameSaveData>(json);

                if (data == null) return false;

                GameState.SharedBudget = data.SharedBudget;

                foreach (CorpsSaveData corpsData in data.CorpsList)
                {
                    Player freshPlayer = new Player(corpsData.Type);
                    freshPlayer.LoadProgress(corpsData.Level, corpsData.CurrentXP, corpsData.BrigadeLevels);
                    GameState.SetPlayer(corpsData.Type, freshPlayer);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}