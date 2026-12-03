using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SkiaSharp;
using System;
using System.Drawing;

namespace AutoKresticNolik;

public partial class GameWindow : Window
{
    
    TicTacToe ticTacToe;

    public GameWindow(int fieldSize)
    {
        InitializeComponent();
        ticTacToe = new TicTacToe(fieldSize);

        UniformGrid uniformGrid = new UniformGrid();
        uniformGrid.Columns = ticTacToe.FieldSize;
        for (int i = 0; i < ticTacToe.FieldSize * ticTacToe.FieldSize; i++)
        {
            Image kletka = new Image()
            {
                Source = new Bitmap(@"..\..\..\Images\Empty.png"),
                Name = i.ToString(),
                Width = 40,
                Height = 40
            };
            kletka.Tapped += Update; ;
            uniformGrid.Children.Add(kletka);
        }
        Kletka.Children.Add(uniformGrid);
        uniformGrid.Width = ticTacToe.FieldSize * 40;
        uniformGrid.Height = ticTacToe.FieldSize * 40;
    }

    private void Update(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ticTacToe.IsEmpty(int.Parse((sender as Image).Name)) && ticTacToe.gameOver == false)
        {
            ticTacToe.Change(int.Parse((sender as Image).Name));
            if (ticTacToe.win == true)
            {
                Output.Text = $"выиграл {ticTacToe.hod}!";
            }
            else if (ticTacToe.gameOver == true)
                Output.Text = "Ничья!";

            if (ticTacToe.hod == Type.Krestik)
            {
                (sender as Image).Source = new Bitmap(@"..\..\..\Images\Krest.png");
                ticTacToe.hod = Type.Nolik;
            }
            else if (ticTacToe.hod == Type.Nolik)
            {
                (sender as Image).Source = new Bitmap(@"..\..\..\Images\Nolik.png");
                ticTacToe.hod = Type.Krestik;
            }
        }
    }

    private void Restart_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        GameWindow window = new GameWindow(ticTacToe.FieldSize);
        window.Show();
        this.Close();
    }

    private void MainMenu_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();
    }
}