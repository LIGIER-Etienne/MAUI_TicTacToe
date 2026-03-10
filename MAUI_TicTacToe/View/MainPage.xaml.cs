using MAUI_TicTacToe.Enums;
using MAUI_TicTacToe.InputProviders;
using MAUI_TicTacToe.Players;
using MAUI_TicTacToe.ViewModel;

namespace MAUI_TicTacToe
{
    public partial class MainPage : ContentPage
    {
        public MainPage(GameViewModel vm) {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
