using AncientLoot.Data.GameState;
using AncientLoot.Data.Settings;

namespace AncientLoot.SaveState
{
    public interface ISaveStateProvider
    {
        public ISettingsState SettingsState { get; }
        public IGameState GameState { get; }
    }
}
