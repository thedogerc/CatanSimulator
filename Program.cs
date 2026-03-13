using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;
using CatanSimulator.Factories;

namespace CatanSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 殖民者游戏模拟器 ===\n");

            try
            {
                // 创建游戏实例
                Game game = new Game();

                // 初始化游戏（使用配置文件或默认设置）
                string configPath = "Data/board_config.json";

                if (System.IO.File.Exists(configPath))
                {
                    game.Initialize(configPath);
                }
                else
                {
                    Console.WriteLine("配置文件不存在，使用默认棋盘");
                    game.Board = BoardFactory.CreateStandardBoard();

                    // 简单初始化玩家
                    var player1 = new Player(0, "玩家A", new Strategies.GreedyStrategy());
                    var player2 = new Player(1, "玩家B", new Strategies.RandomStrategy());

                    game.Players.Add(player1);
                    game.Players.Add(player2);

                    // 初始定居点
                    game.Board.AddSettlement(0, 0);
                    game.Board.AddSettlement(1, 1);
                    player1.Settlements.Add(new Settlement(0, 0, game.Board.GetAdjacentHexes(0)));
                    player2.Settlements.Add(new Settlement(1, 1, game.Board.GetAdjacentHexes(1)));
                }

                // 运行游戏
                game.Run();

                Console.WriteLine("\n游戏结束，按任意键退出...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"程序运行错误: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Console.ReadKey();
            }
        }
    }
}