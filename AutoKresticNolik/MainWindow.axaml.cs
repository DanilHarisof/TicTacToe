using Avalonia.Controls;

namespace AutoKresticNolik
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (int.TryParse(fieldSize.Text, out int size))
            {
                Error.Content = null;

                GameWindow window = new GameWindow(size);
                window.Show();
                this.Close();
            }
            else
            {
                Error.Content = "¬ведено не число!";
            }
        }
    }
}