using MAUI_TicTacToe.Dtos;
using MAUI_TicTacToe.Enums;

namespace MAUI_TicTacToe;

public partial class MainPage : ContentPage
{
    private readonly GameService _gameService;
    private GameState _currentGameState = GameState.InProgress;
    private Symbol _currentPlayer = Symbol.Circle;
    private Symbol[,] _board = new Symbol[3, 3];
    private Dictionary<string, Button> _buttonMap = new();

    public MainPage(GameService gameService)
    {
        InitializeComponent();
        _gameService = gameService;
        InitializeGame();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        // Cache button references
        if (Content is Grid grid)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    foreach (var child in grid.Children)
                    {
                        if (child is Button btn && btn.CommandParameter?.ToString() == $"{row},{col}")
                        {
                            _buttonMap[$"{row},{col}"] = btn;
                        }
                    }
                }
            }
        }
    }

    private async void InitializeGame()
    {
        try
        {
            var gameState = await _gameService.GetState();
            UpdateBoardFromDto(gameState);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to initialize game: {ex.Message}", "OK");
        }
    }
    private void UpdateBoardFromDto(GameStateDto gameState)
    {
        _board = FromJagged(gameState.Board);
        _currentGameState = gameState.CurrentGameState;
        _currentPlayer = gameState.CurrentPlayer;

        UpdateUIFromBoard();
    }

    private void UpdateUIFromBoard()
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                var key = $"{row},{col}";
                if (_buttonMap.TryGetValue(key, out var button))
                {
                    button.Text = _board[row, col] switch
                    {
                        Symbol.Circle => "O",
                        Symbol.Cross => "X",
                        _ => ""
                    };
                    button.IsEnabled = _board[row, col] == Symbol.Empty && _currentGameState == GameState.InProgress;
                }
            }
        }
    }

    private async void OnCellClicked(object sender, EventArgs e)
    {
        if (_currentGameState != GameState.InProgress)
        {
            await DisplayAlert("Game Over", _currentGameState.ToString(), "OK");
            return;
        }

        if (sender is Button button && button.CommandParameter is string pos)
        {
            string[] coords = pos.Split(',');
            if (int.TryParse(coords[0], out int row) && int.TryParse(coords[1], out int col))
            {
                await MakeMove(row, col);
            }
        }
    }

    private async Task MakeMove(int row, int col)
    {
        try
        {
            var response = await _gameService.Move(row, col);

            if (response.Success)
            {
                UpdateBoardFromDto(response.GameState);

                if (_currentGameState != GameState.InProgress)
                {
                    await DisplayAlert("Game Over", _currentGameState.ToString(), "OK");
                }
            }
            else
            {
                await DisplayAlert("Invalid Move", response.Error ?? "The move was rejected by the server.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to make move: {ex.Message}", "OK");
        }
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        try
        {
            var gameState = await _gameService.Reset();
            UpdateBoardFromDto(gameState);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to reset game: {ex.Message}", "OK");
        }
    }

    private static Symbol[,] FromJagged(Symbol[][] board)
    {
        int rows = board.Length;
        int cols = board[0].Length;

        Symbol[,] result = new Symbol[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = board[i][j];
            }
        }

        return result;
    }
}
