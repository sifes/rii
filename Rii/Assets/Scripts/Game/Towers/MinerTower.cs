using Rii.Economy;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Майнер: дає золото через рівні проміжки часу, і в будівництві, і під час атаки.
    /// Перша виплата настає через один такт після розміщення.
    /// </summary>
    public sealed class MinerTower : Tower
    {
        public const float CoinSeconds = 0.4f;

        private const float CoinScale = 0.34f;

        private IncomeTimer _income;
        private TimedSprite _coin;

        public bool IsCoinVisible => _coin.IsVisible;

        protected override void OnInit(ShapeFactory shapes)
        {
            _income = new IncomeTimer(Config.IncomeInterval);
            _coin = new TimedSprite(SpriteObjects.Create(transform, "Coin", shapes.Circle, Palette.Gold,
                SortingOrders.Beam, Vector2.zero, CoinScale));
        }

        public override void Tick(float deltaTime)
        {
            _coin.Tick(deltaTime);

            var payouts = _income.Tick(deltaTime);
            if (payouts == 0)
                return;

            Wallet.Add(payouts * Stats.Income);
            _coin.Show(CoinSeconds);
            NotifyActed(Position);
        }

        private void OnDisable() => _coin?.Hide();
    }
}
