using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;

namespace CatanSimulator.Actions
{
    public class BuildRoadAction : IAction
    {
        private Dictionary<string, int> cost = new Dictionary<string, int>
        {
            { "Wood", 1 },
            { "Brick", 1 }
        };

        public bool CanExecute(Game game, Player player)
        {
            return player.HasEnoughResources(cost);
        }

        public bool Execute(Game game, Player player)
        {
            if (!CanExecute(game, player))
                return false;

            player.PayResources(cost);
            // 简化：直接添加道路
            player.Roads.Add(game.TurnNumber); // 用回合数作为道路ID

            return true;
        }

        public string GetDescription()
        {
            return "建造道路";
        }
    }
}