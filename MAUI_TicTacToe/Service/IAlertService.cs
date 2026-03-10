namespace MAUI_TicTacToe.Service {
    public interface IAlertService {
        Task ShowAlert(string title, string message, string cancel);
    }
}
