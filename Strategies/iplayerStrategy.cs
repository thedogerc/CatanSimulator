using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;
using CatanSimulator.Actions;

namespace CatanSimulator.Strategies
{
    // 策略接口 - 定义玩家如何做决定
    public interface IPlayerStrategy
    {
        List<IAction> ChooseActions(Game game, Player player);
        string GetName();
    }
}