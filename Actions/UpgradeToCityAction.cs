using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;

namespace CatanSimulator.Actions
{
    public class UpgradeToCityAction : IAction
    {
        private Dictionary<string, int> cost = new Dictionary<string, int>
        {
            { "Wheat", 2 },
            { "Ore", 3 }
        };

        public bool CanExecute(Game game, Player player)
        {
            return player.HasEnoughResources(cost);
        }

        public bool Execute(Game game, Player player)
        {
            if (!CanExecute(game, player))
                return false;

            // 找到玩家的一个村庄升级
            var village = player.Settlements.FirstOrDefault(s => s.Type == SettlementType.Village);
            if (village != null && game.Board.UpgradeSettlement(village.Id))
            {
                player.PayResources(cost);
                village.UpgradeToCity();
                return true;
            }

            return false;
        }

        public string GetDescription()
        {
            return "升级到城市";
        }
    }
}