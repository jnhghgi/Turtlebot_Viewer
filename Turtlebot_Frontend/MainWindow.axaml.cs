using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;

namespace Turtlebot_Frontend;

public partial class MainWindow : Window
{
    private static readonly Robot AllRobots = new(0, "All robots", "");

    private List<MapSession> _sessions = new();
    private List<RobotMap> _maps = new();

    public MainWindow()
    {
        InitializeComponent();
        Opened += (_, _) => LoadData();
    }

    private void OnReload(object? sender, RoutedEventArgs e) => LoadData();

    private async void LoadData()
    {
        ShowMessage("Loading...");
        try
        {
            var api = new Api();
            var robots = await api.GetRobots();
            _sessions = await api.GetSessions();
            _maps = await api.GetMaps();

            RobotBox.ItemsSource = robots.Prepend(AllRobots).ToList();
            RobotBox.SelectedIndex = 0;
            ShowSessions();
        }
        catch (Exception ex)
        {
            ShowMessage($"Could not load data from the backend.\n{ex.Message}");
        }
    }

    private void OnRobotChanged(object? sender, SelectionChangedEventArgs e) => ShowSessions();

    private void ShowSessions()
    {
        var robot = RobotBox.SelectedItem as Robot ?? AllRobots;

        SessionList.SelectedItem = null;
        SessionList.ItemsSource = _sessions
            .Where(s => robot.Id == 0 || s.RobotId == robot.Id)
            .ToList();
        MapList.ItemsSource = null;
        ShowMessage("Select a session");
    }

    private void OnSessionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (SessionList.SelectedItem is not MapSession session) return;

        var maps = _maps.Where(m => m.MapSessionId == session.Id).ToList();
        MapList.SelectedItem = null;
        MapList.ItemsSource = maps;
        ShowMessage(maps.Count == 0 ? "This session has no maps" : "Select a map");
    }

    private void OnMapChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (MapList.SelectedItem is not RobotMap map) return;

        InfoText.Text =
            $"{map.Name}, created with {map.Methode}\n" +
            $"Size: {map.Width} x {map.Height} px, resolution: {map.Resolution} m/px\n" +
            $"Origin: {map.Ursprung}";

        try
        {
            using var stream = new MemoryStream(map.DecodePng());
            MapImage.Source = new Bitmap(stream);
            MessageText.IsVisible = false;
        }
        catch (Exception)
        {
            MapImage.Source = null;
            MessageText.Text = "This map does not contain a valid PNG";
            MessageText.IsVisible = true;
        }
    }

    private void ShowMessage(string message)
    {
        MapImage.Source = null;
        MessageText.Text = message;
        MessageText.IsVisible = true;
        InfoText.Text = "More info about the map";
    }
}