using MAUI_TicTacToe.Model.Enums;
using MAUI_TicTacToe.Model.Service.Alert;
using MAUI_TicTacToe.Model.Service.History;
using MAUI_TicTacToe.ViewModel;
using Moq;

public class GameViewModelTests {
    [Fact]
    public void Constructor_ShouldInitializeBoardAndStats() {
        var alertMock = new Mock<IAlertService>();

        var historyMock = new Mock<IHistoryService>();
        historyMock.Setup(h => h.GetStats()).Returns(new Dictionary<GameState, int>
        {
            {GameState.CircleWins,1},
            {GameState.CrossWins,2},
            {GameState.Draw,3}
        });

        var vm = new GameViewModel(alertMock.Object, historyMock.Object);

        Assert.Equal(9, vm.Cells.Length);
        Assert.Contains("CircleWins : 1", vm.Stats);
    }
}