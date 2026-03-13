using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatanSimulator.Core
{
    // 地块类型枚举
    public enum TerrainType
    {
        Forest,     // 森林（产木头）
        Pasture,    // 牧场（产羊毛）
        Mountain,   // 山脉（产矿石）
        Hill,       // 丘陵（产砖头）
        Field,      // 农田（产麦子）
        Desert      // 沙漠（不产资源）
    }

    // 六边形地块类
    public class Hex
    {
        public int Id { get; set; }                // 地块编号
        public TerrainType Terrain { get; set; }   // 地形类型
        public int Number { get; set; }            // 骰子点数（2-12）
        public List<int> AdjacentSettlements { get; set; } // 相邻的定居点ID

        public Hex(int id, TerrainType terrain, int number)
        {
            Id = id;
            Terrain = terrain;
            Number = number;
            AdjacentSettlements = new List<int>();
        }

        // 根据地形获取资源类型
        public string GetResourceType()
        {
            switch (Terrain)
            {
                case TerrainType.Forest: return "Wood";
                case TerrainType.Pasture: return "Wool";
                case TerrainType.Mountain: return "Ore";
                case TerrainType.Hill: return "Brick";
                case TerrainType.Field: return "Wheat";
                default: return "None";
            }
        }
    }
}