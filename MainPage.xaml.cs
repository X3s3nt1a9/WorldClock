using System;
using Microsoft.Maui.Controls;

namespace WorldClock;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        worldClock.Offset = TimeSpan.FromHours(3);
        CityLabel.Text = "Москва";
    }

    private void CityClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            string cityName = button.Text.Split(' ')[0];
            CityLabel.Text = cityName;

            if (button.Text.Contains("Мегион"))
                worldClock.Offset = TimeSpan.FromHours(5);
            else if (button.Text.Contains("Москва"))
                worldClock.Offset = TimeSpan.FromHours(3);
            else if (button.Text.Contains("Берлин"))
                worldClock.Offset = TimeSpan.FromHours(1);
            else if (button.Text.Contains("Нью-Йорк"))
                worldClock.Offset = TimeSpan.FromHours(-4);
        }
    }
}