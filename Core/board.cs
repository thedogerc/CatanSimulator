using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace CatanSimulator.Core
{
    public class Board
    {
        public List<Hex> Hexes { get; set; }
        public List<Settlement> Settlements { get; set; }

        // 定居点位置到相邻六边形的映射
        private Dictionary<int, List<int>> settlementToHexes;

        public Board()
        {
            Hexes = new List<Hex>();
            Settlements = new List<Settlement>();
            settlementToHexes = new Dictionary<int, List<int>>();
        }

        // 从配置文件加载棋盘
        public static Board LoadFromFile(string filePath)
        {
            try
            {
                string jsonString = File.ReadAllText(filePath);
                BoardConfig config = JsonSerializer.Deserialize<BoardConfig>(jsonString);

                Board board = new Board();

                // 创建六边形
                for (int i = 0; i < config.Hexes.Count; i++)
                {
                    var hexConfig = config.Hexes[i];
                    board.Hexes.Add(new Hex(i, hexConfig.Terrain, hexConfig.Number));
                }

                // 创建定居点位置
                for (int i = 0; i < config.SettlementPositions.Count; i++)
                {
                    var pos = config.SettlementPositions[i];
                    board.settlementToHexes[i] = pos.AdjacentHexes;
                }

                return board;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载棋盘失败: {ex.Message}");
                return CreateDefaultBoard(); // 如果失败，创建默认棋盘
            }
        }

        // 创建默认棋盘（用于测试）
        public static Board CreateDefaultBoard()
        {
            Board board = new Board();

            // 添加6个六边形
            board.Hexes.Add(new Hex(0, TerrainType.Forest, 6));    // 森林
            board.Hexes.Add(new Hex(1, TerrainType.Pasture, 8));   // 牧场
            board.Hexes.Add(new Hex(2, TerrainType.Mountain, 5));  // 山脉
            board.Hexes.Add(new Hex(3, TerrainType.Hill, 4));      // 丘陵
            board.Hexes.Add(new Hex(4, TerrainType.Field, 3));     // 农田
            board.Hexes.Add(new Hex(5, TerrainType.Desert, 7));    // 沙漠

            // 定义定居点位置（简单版）
            // 位置0：相邻六边形 0,1
            board.settlementToHexes[0] = new List<int> { 0, 1 };
            // 位置1：相邻六边形 0,2
            board.settlementToHexes[1] = new List<int> { 0, 2 };
            // 位置2：相邻六边形 1,3
            board.settlementToHexes[2] = new List<int> { 1, 3 };
            // 位置3：相邻六边形 2,4
            board.settlementToHexes[3] = new List<int> { 2, 4 };
            // 位置4：相邻六边形 3,5
            board.settlementToHexes[4] = new List<int> { 3, 5 };

            return board;
        }

        // 获取定居点相邻的六边形
        public List<int> GetAdjacentHexes(int settlementId)
        {
            return settlementToHexes.ContainsKey(settlementId)
                ? settlementToHexes[settlementId]
                : new List<int>();
        }

        // 添加定居点
        public bool AddSettlement(int positionId, int playerId)
        {
            if (settlementToHexes.ContainsKey(positionId))
            {
                // 检查位置是否已被占用
                foreach (var s in Settlements)
                {
                    if (s.Id == positionId)
                        return false;
                }

                var settlement = new Settlement(
                    positionId,
                    playerId,
                    settlementToHexes[positionId]
                );
                Settlements.Add(settlement);
                return true;
            }
            return false;
        }

        // 升级定居点到城市
        public bool UpgradeSettlement(int positionId)
        {
            var settlement = Settlements.FirstOrDefault(s => s.Id == positionId);
            if (settlement != null && settlement.Type == SettlementType.Village)
            {
                settlement.UpgradeToCity();
                return true;
            }
            return false;
        }

        // 当骰子掷出某个数字时，收集资源
        public void CollectResources(int diceRoll, List<Player> players)
        {
            // 找出所有掷出这个数字的六边形
            var producingHexes = Hexes.Where(h => h.Number == diceRoll).ToList();

            foreach (var hex in producingHexes)
            {
                string resource = hex.GetResourceType();
                if (resource == "None") continue; // 沙漠不产资源

                // 找出所有相邻的定居点
                foreach (var settlement in Settlements)
                {
                    if (settlement.AdjacentHexIds.Contains(hex.Id))
                    {
                        var player = players.First(p => p.Id == settlement.PlayerId);
                        int amount = settlement.Type == SettlementType.Village ? 1 : 2;
                        player.AddResource(resource, amount);

                        Console.WriteLine($"{player.Name} 从 {hex.Terrain} 获得 {amount} {resource}");
                    }
                }
            }
        }
    }

    // 配置类（用于JSON反序列化）
    public class BoardConfig
    {
        public List<HexConfig> Hexes { get; set; }
        public List<SettlementPosition> SettlementPositions { get; set; }
    }

    public class HexConfig
    {
        public TerrainType Terrain { get; set; }
        public int Number { get; set; }
    }

    public class SettlementPosition
    {
        public List<int> AdjacentHexes { get; set; }
    }
}