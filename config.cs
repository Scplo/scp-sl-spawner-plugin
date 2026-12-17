using System.ComponentModel;

namespace SpawnerPlugin
{
    public class Config
    {
        [Description("How many Coins to spawn around the map when a round starts.")]
        public int CoinCount { get; set; } = 15;

        [Description("How many SCP-500 pills to spawn around the map when a round starts.")]
        public int Scp500Count { get; set; } = 5;
    }
}
