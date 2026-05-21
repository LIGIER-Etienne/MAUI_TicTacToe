using MAUI_TicTacToe.Dtos;
using System.Net.Http.Json;
using TicTacToe.Dtos;

namespace MAUI_TicTacToe;

public class GameService
{
    private readonly HttpClient Client = new();
    const string BaseUrl = "https://localhost:7142/api/tictactoe";

    public async Task<GameStateDto> GetState()
    {
        return await Client.GetFromJsonAsync<GameStateDto>($"{BaseUrl}/state") ?? throw new Exception("Failed to retrieve game state.");
    }

    public async Task<MoveResponseDto> Move(int row, int column)
    {
        MoveRequestDto moveRequest = new()
        {
            Row = row,
            Column = column
        };

        var response = await Client.PostAsJsonAsync($"{BaseUrl}/move", moveRequest);
        return await response.Content.ReadFromJsonAsync<MoveResponseDto>() ?? throw new Exception("Failed to parse move response.");
    }

    public async Task<GameStateDto> Reset()
    {
        var response = await Client.PostAsync($"{BaseUrl}/reset", null);
        return await response.Content.ReadFromJsonAsync<GameStateDto>() ?? throw new Exception("Failed to reset game.");
    }
}
