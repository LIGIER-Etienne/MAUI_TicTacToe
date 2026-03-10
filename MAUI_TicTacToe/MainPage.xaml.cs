using MAUI_TicTacToe.Enums;
using MAUI_TicTacToe.InputProviders;
using MAUI_TicTacToe.Players;

namespace MAUI_TicTacToe
{
    public partial class MainPage : ContentPage
    {
        private Board Board { get; set; }
        private Dictionary<Symbol, Player> Players;
        private Symbol Turn;

        public MainPage() {
            InitializeComponent();
            Board = new Board();
            IInputProvider inputProvider = new ConsoleInputProvider();

            Players = new Dictionary<Symbol, Player>() {
                {Symbol.Circle , new HumanPlayer(Symbol.Circle, inputProvider)},
                {Symbol.Cross , new BotPlayer(Board, Symbol.Cross)},
            };

            Turn = Symbol.Circle;
        }
        public MainPage(Dictionary<Symbol, Player> Players) {
            Board = new Board();
            this.Players = Players;
            Turn = Symbol.Circle;
        }
        private void SwitchTurn() {
            Turn = Turn == Symbol.Circle ? Symbol.Cross : Symbol.Circle;
        }

        private void OnCellClicked(object sender, EventArgs e) {
            GameState gameState = Board.GetGameState();

            if(gameState == GameState.InProgress) {
                Button button = (Button) sender;

                string[] pos = button.CommandParameter.ToString().Split(',');
                short row = short.Parse(pos[0]);
                short col = short.Parse(pos[1]);

                if(Board.PlayMove(row, col, Players[Turn].Symbol)) {
                    button.Text = "" + Board.Cells[row, col];

                    SwitchTurn();
                }

                gameState = Board.GetGameState();
            }
            
            if(gameState != GameState.InProgress) {
                DisplayAlertAsync("Game Over", gameState.ToString(), "OK");
            }
        }
    }
}
