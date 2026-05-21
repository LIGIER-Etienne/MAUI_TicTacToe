using MAUI_TicTacToe.Enums;

namespace MAUI_TicTacToe.Dtos;

public class GameStateDto
{
    public required Symbol[][] Board { get; set; }
    public required GameState CurrentGameState { get; set; }
    public required Symbol CurrentPlayer { get; set; }
}
