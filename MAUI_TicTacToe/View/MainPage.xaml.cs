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
