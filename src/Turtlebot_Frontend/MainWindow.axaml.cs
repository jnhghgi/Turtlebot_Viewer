using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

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
            MapImage.Source = DrawGrid(map);
            MessageText.IsVisible = false;
        }
        catch (Exception)
        {
            MapImage.Source = null;
            MessageText.Text = "This map does not contain a valid occupancy grid";
            MessageText.IsVisible = true;
        }
    }

    private static WriteableBitmap DrawGrid(RobotMap map)
    {
        var cells = map.DecodeCells();
        int width = map.Width, height = map.Height;
        if (width <= 0 || height <= 0 || cells.Length != width * height)
            throw new FormatException("Grid size does not match width x height.");

        var bitmap = new WriteableBitmap(new PixelSize(width, height), new Vector(96, 96),
            PixelFormat.Bgra8888, AlphaFormat.Opaque);

        using var buffer = bitmap.Lock();
        var row = new byte[width * 4];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                int value = cells[y * width + x];
                // unknown = gray, free = white, occupied = black
                var shade = value < 0 ? (byte)128 : (byte)(255 - Math.Min(value, 100) * 255 / 100);
                row[x * 4] = row[x * 4 + 1] = row[x * 4 + 2] = shade;
                row[x * 4 + 3] = 255;
            }

            // Grid row 0 is at the bottom of the map, bitmap row 0 is at the top
            var target = IntPtr.Add(buffer.Address, (height - 1 - y) * buffer.RowBytes);
            Marshal.Copy(row, 0, target, row.Length);
        }

        return bitmap;
    }

    private void ShowMessage(string message)
    {
        MapImage.Source = null;
        MessageText.Text = message;
        MessageText.IsVisible = true;
        InfoText.Text = "More info about the map";
    }
}