using MAUI_TicTacToe.Model.Enums;
using SQLite;

namespace MAUI_TicTacToe.Model.Entities {
    public class GameHistory {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public GameState Result { get; set; }

        public DateTime PlayedAt { get; set; }
    }
}
