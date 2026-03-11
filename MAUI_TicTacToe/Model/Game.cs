using MAUI_TicTacToe.Model.Enums;
using MAUI_TicTacToe.Model.InputProviders;
using MAUI_TicTacToe.Model.Players;
using MAUI_TicTacToe.Model.Service.Alert;
using MAUI_TicTacToe.Model.Service.History;

namespace MAUI_TicTacToe.Model {
    public class Game {
        public Board Board { get; set; }
        public Symbol Turn { get; set; }

        public Dictionary<Symbol, Player> Players;

        public Game() {
            Board = new Board();

            IInputProvider inputProvider = new ConsoleInputProvider();

            Players = new Dictionary<Symbol, Player>() {
                {Symbol.Circle , new HumanPlayer(Symbol.Circle, inputProvider)},
                {Symbol.Cross , new BotPlayer(Board, Symbol.Cross)},
            };

            Turn = Symbol.Circle;
        }

        public bool PlayMove(short row, short col) {
            bool played = Board.PlayMove(row, col, Turn);

            if(played) {
                SwitchTurn();
            }

            return played;
        }

        public async Task<bool> PlayBotMove() {
            short[] nextMove = await Players[Turn].GetNextMoveAsync();
            return PlayMove(nextMove[0], nextMove[1]);
        }

        private void SwitchTurn() {
            Turn = Turn == Symbol.Circle ? Symbol.Cross : Symbol.Circle;
        }

        public bool IsBotTurn() {
            return Players[Turn] is BotPlayer;
        }
    }
}
