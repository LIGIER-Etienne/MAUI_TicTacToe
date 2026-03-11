using MAUI_TicTacToe.Model.Enums;

namespace MAUI_TicTacToe.Model.Service.History {
    public class FakeHistoryService :IHistoryService {
        private Dictionary<GameState, int> Stats;

        public FakeHistoryService() {
            Stats = new() {
                [GameState.CircleWins] = 0,
                [GameState.CrossWins] = 0,
                [GameState.Draw] = 0,
                [GameState.InProgress] = 0
            };
        }

        public Dictionary<GameState, int> GetStats() {
            return Stats;
        }

        public void Save(GameState gameState) {
            switch(gameState) {
                case GameState.CircleWins:
                    Stats[GameState.CircleWins] += 1;
                    break;
                case GameState.CrossWins:
                    Stats[GameState.CrossWins] += 1;
                    break;
                case GameState.Draw:
                    Stats[GameState.Draw] += 1;
                    break;
                case GameState.InProgress:
                    Stats[GameState.InProgress] += 1;
                    break;
                default:
                    break;
            }
        }
    }
}
