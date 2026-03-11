namespace MAUI_TicTacToe.Model.InputProviders {
    public interface IInputProvider {
        string? ReadLine();
        void WriteLine(string message);
    }
}
