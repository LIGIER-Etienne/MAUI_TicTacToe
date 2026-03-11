using MAUI_TicTacToe.Model.Enums;

namespace MAUI_TicTacToe.Model.Service.History {
    public interface IHistoryService {
        void Save(GameState gameState);
        Dictionary<GameState, int> GetStats();
    }
}
