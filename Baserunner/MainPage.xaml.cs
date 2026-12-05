using System;
using Windows.Devices.Input;
using Windows.Gaming.Input;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace Baserunner
{
    public sealed partial class MainPage : Page
    {
        private DispatcherTimer _timer;
        private double _cx = 100, _cy = 100;
        private GamepadButtons _prevButtons = GamepadButtons.None;

        public MainPage()
        {
            this.InitializeComponent();
            this.Loaded += MainPage_Loaded;
        }

        private void Log(string msg)
        {
            string line = DateTime.Now.ToString("HH:mm:ss") + "  " + msg;
            LogList.Items.Add(line);
            if (LogList.Items.Count > 200) LogList.Items.RemoveAt(0);
            LogList.ScrollIntoView(line);
        }

        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Capabilities snapshot — the decisive hardware facts
            try
            {
                var kb = new KeyboardCapabilities();
                var mouse = new MouseCapabilities();
                var touch = new TouchCapabilities();
                CapsText.Text = string.Format(
                    "KeyboardPresent={0}  MousePresent={1} (buttons={2}, wheel={3})  TouchPresent={4} (contacts={5})  Gamepads={6}",
                    kb.KeyboardPresent, mouse.MousePresent, mouse.NumberOfButtons, mouse.VerticalWheelPresent,
                    touch.TouchPresent, touch.Contacts, Gamepad.Gamepads.Count);
                Log("Caps: " + CapsText.Text);
            }
            catch (Exception ex) { Log("Caps error: " + ex.Message); }

            // CoreWindow pointer + key events (physical mouse/keyboard path)
            var cw = Window.Current.CoreWindow;
            cw.PointerMoved += (s, a) => { MoveDot(a.CurrentPoint.Position.X, a.CurrentPoint.Position.Y, true); };
            cw.PointerPressed += (s, a) => Log(string.Format("PointerPressed id={0} type={1} pos=({2:0},{3:0})",
                a.CurrentPoint.PointerId, a.CurrentPoint.PointerDevice.PointerDeviceType,
                a.CurrentPoint.Position.X, a.CurrentPoint.Position.Y));
            cw.KeyDown += (s, a) => Log("KeyDown: " + a.VirtualKey);
            cw.CharacterReceived += (s, a) => Log("Char: '" + (char)a.KeyCode + "' (" + a.KeyCode + ")");

            // Gamepad polling: stick -> cursor, A/B edges -> log
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick += Timer_Tick;
            _timer.Start();

            UpdateMemory();
            Log("Baserunner v0.1 probe ready. Move stick / mouse, type, press A.");
        }

        private void Timer_Tick(object sender, object e)
        {
            if (Gamepad.Gamepads.Count > 0)
            {
                var pad = Gamepad.Gamepads[0];
                var r = pad.GetCurrentReading();
                double dx = r.LeftThumbstickX, dy = r.LeftThumbstickY;
                if (Math.Abs(dx) > 0.15 || Math.Abs(dy) > 0.15)
                {
                    _cx += dx * 8.0;
                    _cy -= dy * 8.0;
                    MoveDot(_cx, _cy, false);
                }
                var pressed = r.Buttons & ~_prevButtons;
                if (pressed != GamepadButtons.None) Log("Gamepad pressed: " + pressed);
                _prevButtons = r.Buttons;
            }
            UpdateMemory();
        }

        private void MoveDot(double x, double y, bool fromPointer)
        {
            // Pointer coords are window coords; stage is offset — clamp into stage for display
            double w = Stage.ActualWidth > 0 ? Stage.ActualWidth : 600;
            double h = Stage.ActualHeight > 0 ? Stage.ActualHeight : 220;
            if (fromPointer)
            {
                var pt = Stage.TransformToVisual(Window.Current.Content).TransformPoint(new Windows.Foundation.Point(0, 0));
                _cx = x - pt.X; _cy = y - pt.Y;
            }
            _cx = Math.Max(0, Math.Min(w - 22, _cx));
            _cy = Math.Max(0, Math.Min(h - 22, _cy));
            Canvas.SetLeft(CursorDot, _cx);
            Canvas.SetTop(CursorDot, _cy);
        }

        private void UpdateMemory()
        {
            try
            {
                ulong used = MemoryManager.AppMemoryUsage;
                ulong limit = MemoryManager.AppMemoryUsageLimit;
                MemText.Text = string.Format("mem: {0:0} / {1:0} MB", used / 1048576.0, limit / 1048576.0);
            }
            catch { }
        }

        private async void PickFileBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var picker = new FileOpenPicker
                {
                    SuggestedStartLocation = PickerLocationId.ComputerFolder,
                    ViewMode = PickerViewMode.List
                };
                picker.FileTypeFilter.Add(".txt");
                StorageFile file = await picker.PickSingleFileAsync();
                if (file == null) { Log("File picker: cancelled"); return; }
                string text = await FileIO.ReadTextAsync(file);
                Log("File opened: " + file.Name + " (" + text.Length + " chars)");
                FileText.Text = text.Length > 500 ? text.Substring(0, 500) + "..." : text;
            }
            catch (Exception ex) { Log("File picker error: " + ex.Message); }
        }

        private async void LoadWebBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log("WebView2: ensuring core...");
                await Web.EnsureCoreWebView2Async();
                Web.Source = new Uri("https://example.com");
                Log("WebView2: navigated to example.com");
            }
            catch (Exception ex) { Log("WebView2 error: " + ex.Message); }
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            if (_timer != null) _timer.Stop();
            base.OnNavigatedFrom(e);
        }
    }
}
