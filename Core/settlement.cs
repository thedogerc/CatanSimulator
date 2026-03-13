using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatanSimulator.Core
{
    public enum SettlementType
    {
        Village,    // 村庄（1分）
        City        // 城市（2分）
    }

    public class Settlement
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public SettlementType Type { get; set; }
        public List<int> AdjacentHexIds { get; set; }  // 相邻的地块ID

        public Settlement(int id, int playerId, List<int> adjacentHexIds)
        {
            Id = id;
            PlayerId = playerId;
            Type = SettlementType.Village;
            AdjacentHexIds = adjacentHexIds;
        }

        public int GetVictoryPoints()
        {
            return Type == SettlementType.Village ? 1 : 2;
        }

        public void UpgradeToCity()
        {
            Type = SettlementType.City;
        }
    }
}