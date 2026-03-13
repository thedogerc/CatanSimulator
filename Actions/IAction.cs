using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;

namespace CatanSimulator.Actions
{
    // 命令模式：每个行动都是一个命令
    public interface IAction
    {
        bool Execute(Game game, Player player);
        bool CanExecute(Game game, Player player);
        string GetDescription();
    }
}