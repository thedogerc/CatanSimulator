using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;

namespace CatanSimulator.Actions
{
    public class BuildSettlementAction : IAction
    {
        private Dictionary<string, int> cost = new Dictionary<string, int>
        {
            { "Wood", 1 },
            { "Brick", 1 },
            { "Wool", 1 },
            { "Wheat", 1 }
        };

        public bool CanExecute(Game game, Player player)
        {
            return player.HasEnoughResources(cost);
        }

        public bool Execute(Game game, Player player)
        {
            if (!CanExecute(game, player))
                return false;

            // 找空位置建定居点
            for (int i = 0; i < 10; i++) // 简化：检查前10个位置
            {
                if (game.Board.AddSettlement(i, player.Id))
                {
                    player.PayResources(cost);
                    player.Settlements.Add(new Settlement(i, player.Id, game.Board.GetAdjacentHexes(i)));
                    return true;
                }
            }

            return false;
        }

        public string GetDescription()
        {
            return "建造定居点";
        }
    }
}