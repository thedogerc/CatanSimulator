using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;
using CatanSimulator.Actions;

namespace CatanSimulator.Strategies
{
    // 贪婪策略：尽可能多建东西
    public class GreedyStrategy : IPlayerStrategy
    {
        public List<IAction> ChooseActions(Game game, Player player)
        {
            var actions = new List<IAction>();

            // 优先升级到城市
            var upgradeAction = new UpgradeToCityAction();
            if (upgradeAction.CanExecute(game, player))
            {
                actions.Add(upgradeAction);
            }

            // 然后建定居点
            var buildAction = new BuildSettlementAction();
            if (buildAction.CanExecute(game, player))
            {
                actions.Add(buildAction);
            }

            // 最后建路
            var roadAction = new BuildRoadAction();
            if (roadAction.CanExecute(game, player))
            {
                actions.Add(roadAction);
            }

            return actions;
        }

        public string GetName()
        {
            return "贪婪策略";
        }
    }
}