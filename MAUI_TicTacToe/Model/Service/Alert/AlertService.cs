namespace MAUI_TicTacToe.Model.Service.Alert {
    public class AlertService :IAlertService {
        public Task ShowAlert(string title, string message, string cancel) {
            return Application.Current.MainPage.DisplayAlertAsync(title, message, cancel);
        }
    }
}
