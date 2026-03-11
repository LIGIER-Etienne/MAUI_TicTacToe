using MAUI_TicTacToe.Model.Entities;
using MAUI_TicTacToe.Model.Enums;
using SQLite;

namespace MAUI_TicTacToe.Model.Service.History {
    public class HistoryService :IHistoryService {
        private readonly SQLiteConnection database;

        public HistoryService() {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "tictactoe.db");

            database = new SQLiteConnection(dbPath);

            database.CreateTable<GameHistory>();
        }

        public Dictionary<GameState, int> GetStats() {
            var stats = new Dictionary<GameState, int>() {
                [GameState.CircleWins] = 0,
                [GameState.CrossWins] = 0,
                [GameState.Draw] = 0,
                [GameState.InProgress] = 0
            };

            var results = database.Table<GameHistory>().ToList();

            foreach(var game in results) {
                if(stats.ContainsKey(game.Result))
                    stats[game.Result]++;
            }

            return stats;
        }

        public void Save(GameState gameState) {
            var entry = new GameHistory {
                Result = gameState,
                PlayedAt = DateTime.UtcNow
            };

            database.Insert(entry);
        }
    }
}
