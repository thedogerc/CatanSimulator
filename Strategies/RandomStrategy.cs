using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;
using CatanSimulator.Actions;

namespace CatanSimulator.Strategies
{
    // 随机策略：随机选择行动
    public class RandomStrategy : IPlayerStrategy
    {
        private Random random = new Random();

        public List<IAction> ChooseActions(Game game, Player player)
        {
            var actions = new List<IAction>();

            // 随机决定做1-2个行动
            int actionCount = random.Next(1, 3);

            var possibleActions = new List<IAction>
            {
                new BuildRoadAction(),
                new BuildSettlementAction(),
                new UpgradeToCityAction()
            };

            for (int i = 0; i < actionCount; i++)
            {
                var action = possibleActions[random.Next(possibleActions.Count)];
                if (action.CanExecute(game, player))
                {
                    actions.Add(action);
                }
            }

            return actions;
        }

        public string GetName()
        {
            return "随机策略";
        }
    }
}