using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Strategies;

namespace CatanSimulator.Core
{
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // 资源
        public int Wood { get; set; }      // 木头
        public int Brick { get; set; }     // 砖头
        public int Wool { get; set; }      // 羊毛
        public int Wheat { get; set; }     // 麦子
        public int Ore { get; set; }        // 矿石

        // 建筑
        public List<Settlement> Settlements { get; set; }
        public List<int> Roads { get; set; }  // 道路位置ID

        public int VictoryPoints { get; set; }

        // 策略模式：玩家可以有不同的行为
        public IPlayerStrategy Strategy { get; set; }

        public Player(int id, string name, IPlayerStrategy strategy)
        {
            Id = id;
            Name = name;
            Strategy = strategy;

            // 初始资源
            Wood = 0;
            Brick = 0;
            Wool = 0;
            Wheat = 0;
            Ore = 0;

            Settlements = new List<Settlement>();
            Roads = new List<int>();
            VictoryPoints = 0;
        }

        // 添加资源
        public void AddResource(string resourceType, int amount)
        {
            switch (resourceType)
            {
                case "Wood": Wood += amount; break;
                case "Brick": Brick += amount; break;
                case "Wool": Wool += amount; break;
                case "Wheat": Wheat += amount; break;
                case "Ore": Ore += amount; break;
            }
        }

        // 检查是否有足够资源
        public bool HasEnoughResources(Dictionary<string, int> cost)
        {
            foreach (var item in cost)
            {
                switch (item.Key)
                {
                    case "Wood": if (Wood < item.Value) return false; break;
                    case "Brick": if (Brick < item.Value) return false; break;
                    case "Wool": if (Wool < item.Value) return false; break;
                    case "Wheat": if (Wheat < item.Value) return false; break;
                    case "Ore": if (Ore < item.Value) return false; break;
                }
            }
            return true;
        }

        // 支付资源
        public void PayResources(Dictionary<string, int> cost)
        {
            foreach (var item in cost)
            {
                switch (item.Key)
                {
                    case "Wood": Wood -= item.Value; break;
                    case "Brick": Brick -= item.Value; break;
                    case "Wool": Wool -= item.Value; break;
                    case "Wheat": Wheat -= item.Value; break;
                    case "Ore": Ore -= item.Value; break;
                }
            }
        }

        // 更新胜利点数
        public void UpdateVictoryPoints()
        {
            int total = 0;
            foreach (var s in Settlements)
            {
                total += s.GetVictoryPoints();
            }
            VictoryPoints = total;
        }

        public override string ToString()
        {
            return $"{Name} (资源: 木{Wood} 砖{Brick} 羊{Wool} 麦{Wheat} 矿{Ore} | 分数: {VictoryPoints})";
        }
    }
}