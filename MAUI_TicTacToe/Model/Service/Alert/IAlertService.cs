namespace MAUI_TicTacToe.Model.Service.Alert {
    public interface IAlertService {
        Task ShowAlert(string title, string message, string cancel);
    }
}
