using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MAUI_TicTacToe.Model;
using MAUI_TicTacToe.Model.Enums;
using MAUI_TicTacToe.Model.Players;
using MAUI_TicTacToe.Model.Service.Alert;
using MAUI_TicTacToe.Model.Service.History;

namespace MAUI_TicTacToe.ViewModel {
    public partial class GameViewModel :ObservableObject {        
        private readonly IAlertService AlertService;
        private readonly IHistoryService HistoryService;
        Game Game { get; set; }

        [ObservableProperty]
        private string[] cells = new string[9];

        [ObservableProperty]
        private string stats;

        public GameViewModel(IAlertService alertService, IHistoryService historyService) {
            AlertService = alertService;
            HistoryService = historyService;

            Game = new Game();

            Dictionary<GameState, int> stats = HistoryService.GetStats();
            Stats = "CircleWins : " + stats[GameState.CircleWins] + " ; CrossWins : " + stats[GameState.CrossWins] + " ; Draw : " + stats[GameState.Draw];

            UpdateCells();
        }

        [RelayCommand]
        private async Task PlayMove(string position) {
            GameState gameState = Game.Board.GetGameState();

            if(gameState != GameState.InProgress)
                return;

            var coords = position.Split(',');
            short row = short.Parse(coords[0]);
            short col = short.Parse(coords[1]);

            if(Game.PlayMove(row, col)) {
                UpdateCells();
                gameState = Game.Board.GetGameState();
            }

            if(Game.IsBotTurn() && gameState == GameState.InProgress) {
                await Game.PlayBotMove();
                UpdateCells();
                gameState = Game.Board.GetGameState();
            }

            if(gameState != GameState.InProgress) {
                HistoryService.Save(gameState);

                await AlertService.ShowAlert("Game Over", gameState.ToString(), "OK");

                Game = new Game();
                Dictionary<GameState, int> stats = HistoryService.GetStats();
                Stats = "CircleWins : " + stats[GameState.CircleWins] + " ; CrossWins : " + stats[GameState.CrossWins] + " ; Draw : " + stats[GameState.Draw];

                UpdateCells();
            }
        }

        private void UpdateCells() {
            Symbol[,] board = Game.Board.Cells; 
            string[] newCells = new string[9];

            for(int i = 0; i < 3; i++) {
                for(int j = 0; j < 3; j++) {
                    newCells[i * 3 + j] = board[i, j] == Symbol.Empty ? string.Empty : "" + (char) board[i, j];
                }
            }
            
            Cells = newCells;
        }
    }
}
