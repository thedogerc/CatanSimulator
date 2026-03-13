using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Actions;
using CatanSimulator.Strategies;
using CatanSimulator.Decorators;

namespace CatanSimulator.Core
{
    public class Game
    {
        public Board Board { get; set; }
        public List<Player> Players { get; set; }
        public int CurrentPlayerIndex { get; set; }
        public int TurnNumber { get; set; }
        public bool IsGameOver { get; set; }
        public Player Winner { get; set; }

        private Random random = new Random();
        private List<string> gameLog;

        public Game()
        {
            Board = new Board();
            Players = new List<Player>();
            CurrentPlayerIndex = 0;
            TurnNumber = 0;
            IsGameOver = false;
            gameLog = new List<string>();
        }

        // 初始化游戏
        public void Initialize(string configPath)
        {
            Log("=== 游戏初始化 ===");

            // 加载棋盘
            Board = Board.LoadFromFile(configPath);

            // 创建玩家
            // 使用装饰器模式：给玩家添加日志功能
            var player1 = new Player(0, "贪婪的汤姆", new GreedyStrategy());
            var player2 = new Player(1, "随机的杰瑞", new RandomStrategy());

            // 用装饰器包装，记录所有操作
            Players.Add(new LoggingPlayerDecorator(player1, this));
            Players.Add(new LoggingPlayerDecorator(player2, this));

            // 初始放置定居点（简化版：每个玩家自动获得一个定居点）
            Board.AddSettlement(0, 0); // 玩家0在位置0
            Board.AddSettlement(1, 1); // 玩家1在位置1

            Players[0].Settlements.Add(new Settlement(0, 0, Board.GetAdjacentHexes(0)));
            Players[1].Settlements.Add(new Settlement(1, 1, Board.GetAdjacentHexes(1)));

            Players[0].UpdateVictoryPoints();
            Players[1].UpdateVictoryPoints();

            Log($"{Players[0].Name} 在位置0建立了定居点");
            Log($"{Players[1].Name} 在位置1建立了定居点");

            Log("初始化完成");
        }

        // 进行一回合
        public void PlayTurn()
        {
            TurnNumber++;
            var player = Players[CurrentPlayerIndex];

            Log($"\n=== 第{TurnNumber}回合，轮到{player.Name} ===");
            Log(player.ToString());

            // 掷骰子
            int dice1 = random.Next(1, 7);
            int dice2 = random.Next(1, 7);
            int diceRoll = dice1 + dice2;

            Log($"{player.Name} 掷出 {dice1} + {dice2} = {diceRoll}");

            // 收集资源
            Board.CollectResources(diceRoll, Players);

            // 玩家行动（使用策略模式决定做什么）
            var actions = player.Strategy.ChooseActions(this, player);

            foreach (var action in actions)
            {
                if (action.Execute(this, player))
                {
                    Log($"{player.Name} 执行了 {action.GetDescription()}");
                }
            }

            // 更新胜利点数
            player.UpdateVictoryPoints();

            // 检查胜利条件
            if (player.VictoryPoints >= 10)
            {
                IsGameOver = true;
                Winner = player;
                Log($"\n🎉 {player.Name} 获得了胜利！分数：{player.VictoryPoints}");
            }

            // 轮到下一个玩家
            CurrentPlayerIndex = (CurrentPlayerIndex + 1) % Players.Count;
        }

        // 运行整个游戏
        public void Run()
        {
            while (!IsGameOver)
            {
                PlayTurn();

                // 防止无限循环
                if (TurnNumber > 100)
                {
                    Log("\n游戏超过100回合，平局结束");
                    break;
                }
            }

            SaveResults("Data/game_result.txt");
        }

        // 记录日志
        public void Log(string message)
        {
            Console.WriteLine(message);
            gameLog.Add(message);
        }

        // 保存结果
        public void SaveResults(string filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("=== 游戏结果 ===");
                    writer.WriteLine($"总回合数: {TurnNumber}");

                    if (Winner != null)
                    {
                        writer.WriteLine($"胜利者: {Winner.Name} (分数: {Winner.VictoryPoints})");
                    }
                    else
                    {
                        writer.WriteLine("游戏平局");
                    }

                    writer.WriteLine("\n=== 玩家最终状态 ===");
                    foreach (var player in Players)
                    {
                        writer.WriteLine(player.ToString());
                        writer.WriteLine($"  定居点: {player.Settlements.Count}个");
                        writer.WriteLine($"  道路: {player.Roads.Count}条");
                    }

                    writer.WriteLine("\n=== 完整游戏日志 ===");
                    foreach (var log in gameLog)
                    {
                        writer.WriteLine(log);
                    }
                }

                Log($"\n游戏结果已保存到 {filePath}");
            }
            catch (Exception ex)
            {
                Log($"保存结果失败: {ex.Message}");
            }
        }
    }
}