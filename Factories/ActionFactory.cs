using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Actions;

namespace CatanSimulator.Factories
{
    // 工厂模式：创建行动对象
    public static class ActionFactory
    {
        public static IAction CreateAction(string actionType)
        {
            switch (actionType.ToLower())
            {
                case "road":
                case "buildroad":
                    return new BuildRoadAction();

                case "settlement":
                case "buildsettlement":
                    return new BuildSettlementAction();

                case "city":
                case "upgradetocity":
                    return new UpgradeToCityAction();

                default:
                    throw new ArgumentException($"未知的行动类型: {actionType}");
            }
        }

        public static List<IAction> CreateAllActions()
        {
            return new List<IAction>
            {
                new BuildRoadAction(),
                new BuildSettlementAction(),
                new UpgradeToCityAction()
            };
        }
    }
}
