using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MAUI_TicTacToe.Enums;
using MAUI_TicTacToe.InputProviders;
using MAUI_TicTacToe.Players;
using MAUI_TicTacToe.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace MAUI_TicTacToe.ViewModel {
    public partial class GameViewModel :ObservableObject {
        private Board Board { get; set; }

        private Dictionary<Symbol, Player> Players;

        private Symbol Turn;
        
        private readonly IAlertService alertService;

        [ObservableProperty]
        private string[] cells = new string[9];

        public GameViewModel(IAlertService alertService) {
            this.alertService = alertService;

            Board = new Board();

            IInputProvider inputProvider = new ConsoleInputProvider();

            Players = new Dictionary<Symbol, Player>()
            {
                {Symbol.Circle , new HumanPlayer(Symbol.Circle, inputProvider)},
                {Symbol.Cross , new BotPlayer(Board, Symbol.Cross)},
            };

            Turn = Symbol.Circle;

            UpdateCells();
        }

        private void SwitchTurn() {
            Turn = Turn == Symbol.Circle ? Symbol.Cross : Symbol.Circle;
        }

        [RelayCommand]
        private async Task PlayMove(string position) {
            GameState gameState = Board.GetGameState();

            if(gameState != GameState.InProgress)
                return;

            var coords = position.Split(',');
            short row = short.Parse(coords[0]);
            short col = short.Parse(coords[1]);

            if(Board.PlayMove(row, col, Players[Turn].Symbol)) {
                UpdateCells();
                SwitchTurn();
                gameState = Board.GetGameState();
            }

            if(gameState != GameState.InProgress) {
                await alertService.ShowAlert("Game Over", gameState.ToString(), "OK");
            }
        }

        private void UpdateCells() {
            string[] newCells = new string[9];

            for(int i = 0; i < 3; i++) {
                for(int j = 0; j < 3; j++) {
                    newCells[i * 3 + j] = "" + (char) Board.Cells[i, j];
                }
            }
            
            Cells = newCells;
        }
    }
}
