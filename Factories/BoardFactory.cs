using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;

namespace CatanSimulator.Factories
{
    // 工厂模式：创建不同类型的棋盘
    public static class BoardFactory
    {
        public static Board CreateStandardBoard()
        {
            return Board.CreateDefaultBoard();
        }

        public static Board CreateAdvancedBoard()
        {
            Board board = new Board();

            // 创建更复杂的棋盘（19个六边形）
            board.Hexes.Add(new Hex(0, TerrainType.Forest, 5));
            board.Hexes.Add(new Hex(1, TerrainType.Forest, 2));
            board.Hexes.Add(new Hex(2, TerrainType.Pasture, 6));
            board.Hexes.Add(new Hex(3, TerrainType.Pasture, 8));
            board.Hexes.Add(new Hex(4, TerrainType.Mountain, 3));
            board.Hexes.Add(new Hex(5, TerrainType.Mountain, 10));
            board.Hexes.Add(new Hex(6, TerrainType.Hill, 9));
            board.Hexes.Add(new Hex(7, TerrainType.Hill, 12));
            board.Hexes.Add(new Hex(8, TerrainType.Field, 4));
            board.Hexes.Add(new Hex(9, TerrainType.Field, 11));
            board.Hexes.Add(new Hex(10, TerrainType.Desert, 7));

            // 这里简化：不定义所有定居点位置

            return board;
        }

        public static Board CreateBoardFromConfig(string configPath)
        {
            return Board.LoadFromFile(configPath);
        }
    }
}