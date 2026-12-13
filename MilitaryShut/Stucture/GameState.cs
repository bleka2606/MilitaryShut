using MilitaryShut.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilitaryShut.Stucture
{
    public class GameState
    {
        public static double SharedBudget { get; set; } = 150;

        private static Dictionary<PlayerType, Player> players = new Dictionary<PlayerType, Player>();

        public static Player GetOrCreatePlayer(PlayerType type)
        {
            if (!players.ContainsKey(type))
            {
                players[type] = new Player(type);
            }
            return players[type];
        }

        public static void SetPlayer(PlayerType type, Player player)
        {
            players[type] = player;
        }
    }
}
