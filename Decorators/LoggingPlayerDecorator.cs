using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatanSimulator.Core;
using CatanSimulator.Strategies;

namespace CatanSimulator.Decorators
{
    // 装饰器模式：给玩家添加日志功能
    public class LoggingPlayerDecorator : Player
    {
        private Player wrappedPlayer;
        private Game game;

        public LoggingPlayerDecorator(Player player, Game game)
            : base(player.Id, player.Name, player.Strategy)
        {
            wrappedPlayer = player;
            this.game = game;

            // 复制属性
            this.Wood = player.Wood;
            this.Brick = player.Brick;
            this.Wool = player.Wool;
            this.Wheat = player.Wheat;
            this.Ore = player.Ore;
            this.Settlements = player.Settlements;
            this.Roads = player.Roads;
            this.VictoryPoints = player.VictoryPoints;
        }

        // 重写添加资源方法，添加日志
        public new void AddResource(string resourceType, int amount)
        {
            wrappedPlayer.AddResource(resourceType, amount);
            base.AddResource(resourceType, amount);

            // 同步属性
            UpdateProperties();

            game.Log($"[装饰器] {wrappedPlayer.Name} 获得了 {amount} {resourceType}");
        }

        // 重写支付资源方法，添加日志
        public new void PayResources(Dictionary<string, int> cost)
        {
            wrappedPlayer.PayResources(cost);
            base.PayResources(cost);

            // 同步属性
            UpdateProperties();

            string costStr = string.Join(", ", cost.Select(kv => $"{kv.Value} {kv.Key}"));
            game.Log($"[装饰器] {wrappedPlayer.Name} 支付了 {costStr}");
        }

        private void UpdateProperties()
        {
            this.Wood = wrappedPlayer.Wood;
            this.Brick = wrappedPlayer.Brick;
            this.Wool = wrappedPlayer.Wool;
            this.Wheat = wrappedPlayer.Wheat;
            this.Ore = wrappedPlayer.Ore;
        }
    }
}