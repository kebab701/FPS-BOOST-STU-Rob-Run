using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace FPSBoostSTU;

// UI element definition (all elements are decorative, no real logic)
public record ItemDef(string Kind, string Text, double Min = 0, double Max = 100, double Value = 50, string Unit = "", bool On = false)
{
    public static ItemDef Toggle(string text, bool on = false) => new("toggle", text, On: on);
    public static ItemDef Slider(string text, double min, double max, double value, string unit = "") => new("slider", text, min, max, value, unit);
    public static ItemDef Button(string text) => new("button", text);
}

public partial class MainWindow : Window
{
    private StackPanel[]? _pages;
    private bool _boosted;
    private bool _busy;

    public MainWindow()
    {
        InitializeComponent();

        _pages = new[]
        {
            new StackPanel(), // Home uses its own panel
            BuildPage("Graphics", "Graphics settings for maximum FPS",
                ("Quality", new[]
                {
                    ItemDef.Toggle("Minimal graphics", true),
                    ItemDef.Toggle("Disable shadows", true),
                    ItemDef.Toggle("Disable particles & effects"),
                    ItemDef.Toggle("Low texture quality"),
                    ItemDef.Toggle("Disable anti-aliasing", true),
                    ItemDef.Toggle("Disable V-Sync"),
                }),
                ("Parameters", new[]
                {
                    ItemDef.Slider("Render distance", 0, 100, 40, "%"),
                    ItemDef.Slider("Graphics quality", 1, 10, 3),
                    ItemDef.Slider("Render resolution", 50, 100, 80, "%"),
                    ItemDef.Slider("FPS limit", 30, 360, 144),
                })),
            BuildPage("CPU", "Priorities and processor load",
                ("Optimization", new[]
                {
                    ItemDef.Toggle("High game process priority", true),
                    ItemDef.Toggle("Game mode", true),
                    ItemDef.Toggle("Disable core parking"),
                    ItemDef.Toggle("Maximum CPU performance"),
                }),
                ("Parameters", new[]
                {
                    ItemDef.Slider("Thread priority", 1, 10, 7),
                    ItemDef.Slider("Cores for the game", 1, 16, 8),
                }),
                ("Actions", new[]
                {
                    ItemDef.Button("Close background processes"),
                    ItemDef.Button("Reset priorities"),
                })),
            BuildPage("Memory", "Free up and tune your RAM",
                ("Optimization", new[]
                {
                    ItemDef.Toggle("Auto RAM cleaner", true),
                    ItemDef.Toggle("Memory compression"),
                    ItemDef.Toggle("Disable page file for the game"),
                }),
                ("Parameters", new[]
                {
                    ItemDef.Slider("RAM allocated to the game", 1, 32, 8, " GB"),
                    ItemDef.Slider("Auto-clean threshold", 40, 95, 75, "%"),
                }),
                ("Actions", new[]
                {
                    ItemDef.Button("Clean RAM"),
                    ItemDef.Button("Clear cache"),
                    ItemDef.Button("Delete temp files"),
                })),
            BuildPage("Network", "Lower your ping and stabilize the connection",
                ("Optimization", new[]
                {
                    ItemDef.Toggle("Ping reducer", true),
                    ItemDef.Toggle("DNS optimization", true),
                    ItemDef.Toggle("Disable Nagle's algorithm"),
                    ItemDef.Toggle("Prioritize game traffic"),
                }),
                ("Parameters", new[]
                {
                    ItemDef.Slider("Packet priority", 1, 10, 6),
                    ItemDef.Slider("Network buffer size", 16, 512, 128, " KB"),
                }),
                ("Actions", new[]
                {
                    ItemDef.Button("Test ping"),
                    ItemDef.Button("Flush DNS cache"),
                })),
            BuildPage("Advanced", "Other application settings",
                ("General", new[]
                {
                    ItemDef.Toggle("Launch with the game", true),
                    ItemDef.Toggle("Show FPS overlay"),
                    ItemDef.Toggle("Sound notifications"),
                    ItemDef.Toggle("Minimize to tray"),
                }),
                ("Parameters", new[]
                {
                    ItemDef.Slider("Window opacity", 30, 100, 100, "%"),
                    ItemDef.Slider("Stats refresh rate", 1, 10, 2, " sec"),
                }),
                ("Actions", new[]
                {
                    ItemDef.Button("Apply"),
                    ItemDef.Button("Reset settings"),
                })),
        };

        InitSmoothScroll();

        // Icons for the left menu tabs (Segoe MDL2 Assets glyphs)
        string[] tabIcons = { "\uE80F", "\uE7F4", "\uE950", "\uE964", "\uE968", "\uE713" };
        foreach (var child in TabsPanel.Children)
        {
            if (child is not RadioButton rb || rb.Content is not string label) continue;
            int idx = int.Parse((string)rb.Tag);
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(new TextBlock
            {
                Text = tabIcons[idx], FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 16,
                Width = 30, VerticalAlignment = VerticalAlignment.Center
            });
            content.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
            rb.Content = content;
        }

        Loaded += (_, _) =>
        {
            SetRingSpeed(8);
            AnimateChildren(HomePanel.Children, 250);
            AnimateIn(Logo, 100);
            AnimateChildren(TabsPanel.Children, 150, 60);
        };
    }

    // ---------- Animation helpers ----------
    private static void AnimateIn(UIElement el, int delayMs, int durMs = 450)
    {
        // Stop any previous animation first so quick tab switching never leaves stale state
        el.BeginAnimation(OpacityProperty, null);
        if (el.RenderTransform is TranslateTransform old) old.BeginAnimation(TranslateTransform.YProperty, null);

        var tt = new TranslateTransform(0, 18);
        el.RenderTransform = tt;
        el.Opacity = 0;

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var begin = TimeSpan.FromMilliseconds(delayMs);
        var dur = TimeSpan.FromMilliseconds(durMs);

        el.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, dur) { BeginTime = begin, EasingFunction = ease });
        tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(18, 0, dur) { BeginTime = begin, EasingFunction = ease });
    }

    // Reset elements to their final visible state and cancel running animations
    private static void ResetAnim(UIElementCollection children)
    {
        foreach (UIElement child in children)
        {
            child.BeginAnimation(OpacityProperty, null);
            if (child.RenderTransform is TranslateTransform tt) tt.BeginAnimation(TranslateTransform.YProperty, null);
            child.Opacity = 1;
            child.RenderTransform = Transform.Identity;
        }
    }

    private static void AnimateChildren(UIElementCollection children, int startDelay = 0, int step = 70, int durMs = 450)
    {
        int i = 0;
        foreach (UIElement child in children)
        {
            AnimateIn(child, startDelay + i * step, durMs);
            i++;
        }
    }

    private void SetRingSpeed(double seconds)
    {
        double from = RingRotate.Angle % 360;
        var anim = new DoubleAnimation(from, from + 360, TimeSpan.FromSeconds(seconds))
        {
            RepeatBehavior = RepeatBehavior.Forever
        };
        RingRotate.BeginAnimation(RotateTransform.AngleProperty, anim);
    }

    private static double EaseOutCubic(double p) => 1 - Math.Pow(1 - p, 3);
    private static double EaseInOut(double p) => p < 0.5 ? 4 * p * p * p : 1 - Math.Pow(-2 * p + 2, 3) / 2;

    private static void Tween(double from, double to, int ms, Action<double> apply, Action? done = null, Func<double, double>? ease = null)
    {
        var sw = Stopwatch.StartNew();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(15) };
        timer.Tick += (_, _) =>
        {
            double p = Math.Min(1, sw.ElapsedMilliseconds / (double)ms);
            double e = ease != null ? ease(p) : p;
            apply(from + (to - from) * e);
            if (p >= 1)
            {
                timer.Stop();
                done?.Invoke();
            }
        };
        timer.Start();
    }

    // ---------- Tabs ----------
    private void Tab_Checked(object sender, RoutedEventArgs e)
    {
        if (_pages == null || sender is not RadioButton rb) return;
        ShowTab(int.Parse((string)rb.Tag));
    }

    // ---------- Smooth mouse-wheel scrolling ----------
    private readonly DispatcherTimer _scrollTimer = new() { Interval = TimeSpan.FromMilliseconds(15) };
    private double _scrollTarget;

    private void InitSmoothScroll()
    {
        PageScroll.PreviewMouseWheel += PageScroll_PreviewMouseWheel;
        _scrollTimer.Tick += (_, _) =>
        {
            double current = PageScroll.VerticalOffset;
            double diff = _scrollTarget - current;
            if (Math.Abs(diff) < 0.5)
            {
                PageScroll.ScrollToVerticalOffset(_scrollTarget);
                _scrollTimer.Stop();
                return;
            }
            PageScroll.ScrollToVerticalOffset(current + diff * 0.2);
        };
    }

    private void PageScroll_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        e.Handled = true;
        if (!_scrollTimer.IsEnabled) _scrollTarget = PageScroll.VerticalOffset;
        _scrollTarget = Math.Clamp(_scrollTarget - e.Delta * 0.9, 0, PageScroll.ScrollableHeight);
        _scrollTimer.Start();
    }

    private void ShowTab(int index)
    {
        if (_pages == null) return;
        _scrollTimer.Stop();

        // Cancel animations of all pages (fast tab switching)
        ResetAnim(HomePanel.Children);
        foreach (var p in _pages) ResetAnim(p.Children);

        if (index == 0)
        {
            PageScroll.Visibility = Visibility.Collapsed;
            HomePanel.Visibility = Visibility.Visible;
            AnimateChildren(HomePanel.Children, 0, 50, 300);
        }
        else
        {
            HomePanel.Visibility = Visibility.Collapsed;
            PageScroll.Content = _pages[index];
            PageScroll.ScrollToTop();
            PageScroll.Visibility = Visibility.Visible;
            AnimateChildren(_pages[index].Children, 0, 50, 300);
        }
    }

    // ---------- Page builder ----------
    private StackPanel BuildPage(string title, string subtitle, params (string Title, ItemDef[] Items)[] sections)
    {
        var page = new StackPanel();

        page.Children.Add(new TextBlock
        {
            Text = title, Foreground = Brushes.White, FontSize = 24, FontWeight = FontWeights.SemiBold
        });
        page.Children.Add(new TextBlock
        {
            Text = subtitle, Foreground = new SolidColorBrush(Color.FromArgb(0xB3, 255, 255, 255)),
            FontSize = 13, Margin = new Thickness(0, 2, 0, 16)
        });

        foreach (var (sectionTitle, items) in sections)
        {
            var card = new Border { Style = (Style)FindResource("Card") };
            var stack = new StackPanel();
            card.Child = stack;

            stack.Children.Add(new TextBlock
            {
                Text = sectionTitle.ToUpperInvariant(),
                Foreground = new SolidColorBrush(Color.FromRgb(0xE9, 0xD5, 0xFF)),
                FontSize = 12, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 6)
            });

            WrapPanel? buttons = null;
            foreach (var item in items)
            {
                if (item.Kind != "button") buttons = null;

                switch (item.Kind)
                {
                    case "toggle":
                        stack.Children.Add(new CheckBox
                        {
                            Style = (Style)FindResource("ToggleSwitch"),
                            Content = item.Text,
                            IsChecked = item.On
                        });
                        break;

                    case "slider":
                        stack.Children.Add(CreateSliderRow(item));
                        break;

                    case "button":
                        if (buttons == null)
                        {
                            buttons = new WrapPanel();
                            stack.Children.Add(buttons);
                        }
                        buttons.Children.Add(CreateFakeButton(item.Text));
                        break;
                }
            }
            page.Children.Add(card);
        }
        return page;
    }

    private UIElement CreateSliderRow(ItemDef item)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 8, 0, 4) };

        var header = new Grid();
        var label = new TextBlock { Text = item.Text, Foreground = Brushes.White, FontSize = 14 };
        var valueText = new TextBlock
        {
            Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0xB3, 0xF0)),
            FontSize = 14, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Right
        };
        header.Children.Add(label);
        header.Children.Add(valueText);

        var slider = new Slider
        {
            Style = (Style)FindResource("GlassSlider"),
            Minimum = item.Min, Maximum = item.Max, Value = item.Value,
            Margin = new Thickness(0, 4, 0, 0)
        };
        slider.ValueChanged += (_, args) => valueText.Text = $"{Math.Round(args.NewValue)}{item.Unit}";
        valueText.Text = $"{Math.Round(item.Value)}{item.Unit}";

        panel.Children.Add(header);
        panel.Children.Add(slider);
        return panel;
    }

    // ---------- REAL: temp files cleanup ----------
    // Deletes files from the current user's %TEMP% that are not in use and were not modified in the last hour.
    // Skips the ".net" folder (single-file app extraction cache) so the running app is never affected.
    private static (int Files, long Bytes) CleanTempFiles()
    {
        int files = 0;
        long bytes = 0;
        var cutoff = DateTime.Now.AddHours(-1);
        string root = Path.GetTempPath();

        void Walk(string dir, bool isRoot)
        {
            IEnumerable<string> entries;
            try { entries = Directory.EnumerateFileSystemEntries(dir).ToList(); }
            catch { return; }

            foreach (var entry in entries)
            {
                try
                {
                    var attr = File.GetAttributes(entry);
                    if ((attr & FileAttributes.ReparsePoint) != 0) continue; // never follow links
                    if ((attr & FileAttributes.Directory) != 0)
                    {
                        if (isRoot && Path.GetFileName(entry).Equals(".net", StringComparison.OrdinalIgnoreCase)) continue;
                        Walk(entry, false);
                        try
                        {
                            if (!Directory.EnumerateFileSystemEntries(entry).Any() &&
                                Directory.GetLastWriteTime(entry) < cutoff)
                                Directory.Delete(entry, false);
                        }
                        catch { }
                    }
                    else
                    {
                        var fi = new FileInfo(entry);
                        if (fi.LastWriteTime > cutoff) continue;
                        long len = fi.Length;
                        fi.IsReadOnly = false;
                        fi.Delete();
                        files++;
                        bytes += len;
                    }
                }
                catch { /* file in use or access denied - skip */ }
            }
        }

        Walk(root, true);
        return (files, bytes);
    }

    private static string FormatSize(long bytes)
    {
        double mb = bytes / 1024.0 / 1024;
        return mb >= 1024 ? $"{mb / 1024:0.0} GB" : mb >= 1 ? $"{mb:0.#} MB" : $"{Math.Max(1, bytes / 1024)} KB";
    }

    private Button CreateFakeButton(string text)
    {
        var button = new Button { Style = (Style)FindResource("ActionButton"), Content = text };
        if (text == "Delete temp files")
        {
            button.Click += async (s, _) =>
            {
                var b = (Button)s;
                b.IsEnabled = false;
                b.Content = "Cleaning...";
                var (files, bytes) = await Task.Run(CleanTempFiles);
                b.Content = files == 0 ? "✓ Nothing to clean" : $"✓ Freed {FormatSize(bytes)} ({files} files)";
                await Task.Delay(3500);
                b.Content = text;
                b.IsEnabled = true;
            };
            return button;
        }

        button.Click += (s, _) =>
        {
            var b = (Button)s;
            b.Content = "✓ Done";
            b.IsEnabled = false;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1200) };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                b.Content = text;
                b.IsEnabled = true;
            };
            timer.Start();
        };
        return button;
    }

    // ---------- BOOST button (fake optimization) ----------
    private void Boost_Click(object sender, RoutedEventArgs e)
    {
        if (_busy) return;

        if (!_analyzed)
        {
            StartAnalyze();
            return;
        }

        if (_boosted)
        {
            _boosted = false;
            BoostButton.Content = "START";
            StatusText.Text = "Boost disabled — press START to boost again";
            Tween(BoostProgress.Value, 0, 500, v => BoostProgress.Value = v, null, EaseOutCubic);
            Tween(41, 78, 600, v => CpuText.Text = $"{(int)v}%", null, EaseOutCubic);
            Tween(61, 74, 600, v => TempText.Text = $"{(int)v}°C", null, EaseOutCubic);
            return;
        }

        _busy = true;
        BoostButton.IsEnabled = false;
        SetRingSpeed(0.9);

        Tween(0, 100, 2800, v =>
        {
            BoostProgress.Value = v;
            StatusText.Text = v < 35 ? "Cleaning memory..."
                            : v < 70 ? "Optimizing CPU..."
                            : "Tuning graphics...";
        }, () =>
        {
            _busy = false;
            _boosted = true;
            BoostButton.IsEnabled = true;
            BoostButton.Content = "ON";
            StatusText.Text = "Boost active";
            SetRingSpeed(8);

            Tween(78, 41, 1100, v => CpuText.Text = $"{(int)v}%", null, EaseOutCubic);
            Tween(74, 61, 1100, v => TempText.Text = $"{(int)v}°C", null, EaseOutCubic);
        }, EaseInOut);
    }

    // ---------- Step 1: analyze the PC ----------
    private bool _analyzed;

    private void StartAnalyze()
    {
        _busy = true;
        BoostButton.IsEnabled = false;
        SetRingSpeed(0.9);
        BoostProgress.Value = 0;

        var info = GatherHardware();
        string[] steps =
        {
            "Scanning CPU...",
            "Scanning graphics card...",
            "Scanning memory...",
            "Scanning storage...",
            "Reading system info..."
        };

        Tween(0, 100, 3200, v =>
        {
            BoostProgress.Value = v;
            StatusText.Text = steps[Math.Min(steps.Length - 1, (int)(v / 20))];
        }, () =>
        {
            _busy = false;
            _analyzed = true;
            BoostButton.IsEnabled = true;
            BoostButton.Content = "START";
            StatusText.Text = $"Scan complete — {info.Count} components found";
            SetRingSpeed(8);
            ShowComponents(info);
            Tween(100, 0, 700, v => BoostProgress.Value = v, null, EaseOutCubic);
        }, EaseInOut);
    }

    private void ShowComponents(List<(string Label, string Value)> info)
    {
        ComponentsList.Children.Clear();

        int i = 0;
        foreach (var (label, value) in info)
        {
            var row = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(92) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var l = new TextBlock
            {
                Text = label,
                Foreground = new SolidColorBrush(Color.FromArgb(0xB3, 255, 255, 255)),
                FontSize = 12, VerticalAlignment = VerticalAlignment.Center
            };
            var v = new TextBlock
            {
                Text = value, Foreground = Brushes.White, FontSize = 13, FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = value
            };
            Grid.SetColumn(v, 1);
            row.Children.Add(l);
            row.Children.Add(v);

            ComponentsList.Children.Add(row);
            AnimateIn(row, 350 + i * 100);
            i++;
        }

        // Optimization tips based on the detected hardware
        TipsList.Children.Clear();
        string Get(string label) => info.FirstOrDefault(x => x.Label == label).Value ?? "";
        var tips = new List<(string Icon, string Text)>();
        var ramDigits = new string(Get("Memory").TakeWhile(char.IsDigit).ToArray());
        if (int.TryParse(ramDigits, out int ramGb) && ramGb < 16)
            tips.Add(("\uE964", $"Only {ramGb} GB RAM — enable Auto RAM cleaner"));
        else
            tips.Add(("\uE964", "Close background apps to free up RAM"));
        tips.Add(("\uE7F4", "Disable shadows & particles for more FPS"));
        tips.Add(("\uE950", "Enable Game mode and high CPU priority"));
        tips.Add(("\uE968", "Reduce ping with DNS optimization"));
        tips.Add(("\uE74D", "Clear temp files and cache on storage"));

        int t = 0;
        foreach (var (icon, text) in tips.Take(5))
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            row.Children.Add(new TextBlock
            {
                Text = icon, FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(0xE9, 0xD5, 0xFF)),
                Width = 22, VerticalAlignment = VerticalAlignment.Center
            });
            row.Children.Add(new TextBlock
            {
                Text = text, Foreground = Brushes.White, FontSize = 12, VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 290, ToolTip = text
            });
            TipsList.Children.Add(row);
            AnimateIn(row, 350 + (info.Count + t) * 100);
            t++;
        }

        Tween(0, 364, 650, w =>
        {
            ComponentsHost.Width = w;
            ComponentsHost.Opacity = Math.Min(1, w / 140);
        }, null, EaseOutCubic);
    }

    private List<(string Label, string Value)> GatherHardware()
    {
        static string Reg(string path, string name)
        {
            try
            {
                using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(path);
                return key?.GetValue(name)?.ToString()?.Trim() ?? "";
            }
            catch { return ""; }
        }
        static string Or(string s) => string.IsNullOrWhiteSpace(s) ? "Unknown" : s;

        // CPU
        string cpu = Reg(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString");
        cpu = Or(cpu) + $" ({Environment.ProcessorCount} threads)";

        // GPU
        string gpu = "";
        for (int i = 0; i < 10 && gpu == ""; i++)
        {
            string d = Reg($@"SYSTEM\CurrentControlSet\Control\Class\{{4d36e968-e325-11cd-bfc1-08002be10318}}\{i:D4}", "DriverDesc");
            if (d != "" && !d.Contains("Basic", StringComparison.OrdinalIgnoreCase) && !d.Contains("Remote", StringComparison.OrdinalIgnoreCase))
                gpu = d;
        }

        // RAM
        double ramGb = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024.0 / 1024 / 1024;
        string ram = ramGb > 0 ? $"{Math.Round(ramGb)} GB" : "Unknown";

        // Storage
        string storage = "Unknown";
        try
        {
            var drives = DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady).ToList();
            if (drives.Count > 0)
            {
                double totalGb = drives.Sum(d => d.TotalSize) / 1024.0 / 1024 / 1024;
                storage = $"{Math.Round(totalGb)} GB  •  {drives.Count} drive{(drives.Count > 1 ? "s" : "")}";
            }
        }
        catch { }

        // Motherboard
        string board = (Reg(@"HARDWARE\DESCRIPTION\System\BIOS", "BaseBoardManufacturer") + " " +
                        Reg(@"HARDWARE\DESCRIPTION\System\BIOS", "BaseBoardProduct")).Trim();

        // Display
        var dpi = VisualTreeHelper.GetDpi(this);
        string display = $"{(int)(SystemParameters.PrimaryScreenWidth * dpi.DpiScaleX)} × {(int)(SystemParameters.PrimaryScreenHeight * dpi.DpiScaleY)}";

        return new List<(string, string)>
        {
            ("Processor", cpu),
            ("Graphics", Or(gpu)),
            ("Memory", ram),
            ("Storage", storage),
            ("Motherboard", Or(board)),
            ("Display", display),
            ("System", RuntimeInformation.OSDescription),
        };
    }

    // ---------- Window ----------
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            Maximize_Click(sender, e);
        }
        else if (e.ButtonState == MouseButtonState.Pressed)
        {
            try { DragMove(); } catch (InvalidOperationException) { }
        }
    }

    private bool _winAnim;
    private WindowState _prevState = WindowState.Normal;
    private Rect _normalBounds;

    private static TransformGroup NewGroup(out ScaleTransform s, out TranslateTransform t)
    {
        s = new ScaleTransform(1, 1);
        t = new TranslateTransform(0, 0);
        var g = new TransformGroup();
        g.Children.Add(s);
        g.Children.Add(t);
        return g;
    }

    private void ResetRootTransform()
    {
        RootGrid.BeginAnimation(OpacityProperty, null);
        RootGrid.Opacity = 1;
        RootGrid.RenderTransformOrigin = new Point(0.5, 0.5);
        RootGrid.RenderTransform = new ScaleTransform(1, 1);
    }

    // ---- Minimize: shrinks, slides down towards the taskbar and fades ----
    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        if (_winAnim) return;
        _winAnim = true;

        RootGrid.RenderTransformOrigin = new Point(0.5, 1);
        RootGrid.RenderTransform = NewGroup(out var s, out var t);

        var dur = TimeSpan.FromMilliseconds(260);
        var ease = new QuinticEase { EasingMode = EasingMode.EaseIn };
        s.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, 0.55, dur) { EasingFunction = ease });
        s.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 0.55, dur) { EasingFunction = ease });
        t.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, 140, dur) { EasingFunction = ease });
        var fade = new DoubleAnimation(1, 0, dur) { EasingFunction = ease };
        fade.Completed += (_, _) =>
        {
            _winAnim = false;
            WindowState = WindowState.Minimized;
        };
        RootGrid.BeginAnimation(OpacityProperty, fade);
    }

    // Smooth rise from the taskbar when the window is restored
    private void PlayRestoreAnimation()
    {
        RootGrid.RenderTransformOrigin = new Point(0.5, 1);
        RootGrid.RenderTransform = NewGroup(out var s, out var t);

        var dur = TimeSpan.FromMilliseconds(380);
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        s.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.55, 1, dur) { EasingFunction = ease });
        s.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.55, 1, dur) { EasingFunction = ease });
        t.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(140, 0, dur) { EasingFunction = ease });
        var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(260));
        fade.Completed += (_, _) => ResetRootTransform();
        RootGrid.BeginAnimation(OpacityProperty, fade);
    }

    // Animates RootGrid between two screen rectangles purely with GPU transforms (no relayout -> smooth).
    // The element's own box is `box`; it is animated from `fromRect` to `toRect` (both in screen DIPs).
    private void AnimateRect(Rect box, Rect fromRect, Rect toRect, int ms, IEasingFunction ease, double fromOpacity, double toOpacity, Action done)
    {
        _winAnim = true;
        RootGrid.RenderTransformOrigin = new Point(0, 0);
        RootGrid.RenderTransform = NewGroup(out var s, out var t);

        double sx0 = fromRect.Width / box.Width, sy0 = fromRect.Height / box.Height;
        double sx1 = toRect.Width / box.Width, sy1 = toRect.Height / box.Height;
        double x0 = fromRect.Left - box.Left, y0 = fromRect.Top - box.Top;
        double x1 = toRect.Left - box.Left, y1 = toRect.Top - box.Top;

        var dur = TimeSpan.FromMilliseconds(ms);
        s.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(sx0, sx1, dur) { EasingFunction = ease });
        s.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(sy0, sy1, dur) { EasingFunction = ease });
        t.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(x0, x1, dur) { EasingFunction = ease });
        var ty = new DoubleAnimation(y0, y1, dur) { EasingFunction = ease };
        ty.Completed += (_, _) =>
        {
            _winAnim = false;
            done();
        };
        t.BeginAnimation(TranslateTransform.YProperty, ty);
        RootGrid.BeginAnimation(OpacityProperty, new DoubleAnimation(fromOpacity, toOpacity, dur) { EasingFunction = ease });
    }

    private void Maximize_Click(object sender, RoutedEventArgs e)
    {
        if (_winAnim) return;
        var wa = SystemParameters.WorkArea;

        if (WindowState == WindowState.Normal)
        {
            // Expand: switch to maximized instantly, then grow the content from the old window rect
            var old = new Rect(Left, Top, ActualWidth, ActualHeight);
            _normalBounds = old;
            WindowState = WindowState.Maximized; // StateChanged sets Margin = 8
            UpdateLayout();
            AnimateRect(wa, old, wa, 420, new ExponentialEase { EasingMode = EasingMode.EaseOut, Exponent = 6 },
                0.6, 1, ResetRootTransform);
        }
        else
        {
            // Shrink: animate the content down to the restore rect, then switch the window state
            var target = _normalBounds.Width > 0 ? _normalBounds : RestoreBounds;
            AnimateRect(wa, wa, target, 340, new CubicEase { EasingMode = EasingMode.EaseInOut },
                1, 0.8, () =>
                {
                    RootGrid.BeginAnimation(OpacityProperty, null);
                    RootGrid.Opacity = 0;
                    WindowState = WindowState.Normal;
                    Left = target.Left; Top = target.Top; Width = target.Width; Height = target.Height;
                    UpdateLayout();
                    ResetRootTransform();
                    RootGrid.Opacity = 1;
                });
        }
    }

    // ---- Close: window shrinks slightly, lifts up and fades out ----
    private bool _closing;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        if (_closing) return;
        _closing = true;
        _winAnim = true;

        RootGrid.RenderTransformOrigin = new Point(0.5, 0.5);
        RootGrid.RenderTransform = NewGroup(out var s, out var t);

        var dur = TimeSpan.FromMilliseconds(300);
        var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
        var back = new BackEase { EasingMode = EasingMode.EaseIn, Amplitude = 0.4 };
        s.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, 0.88, dur) { EasingFunction = back });
        s.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 0.88, dur) { EasingFunction = back });
        t.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, -24, dur) { EasingFunction = ease });

        var fade = new DoubleAnimation(1, 0, dur) { EasingFunction = ease };
        fade.Completed += (_, _) => Close();
        RootGrid.BeginAnimation(OpacityProperty, fade);
    }

    private void Window_StateChanged(object? sender, EventArgs e)
    {
        bool max = WindowState == WindowState.Maximized;
        MaxButton.Content = max ? "\uE923" : "\uE922";
        if (!_winAnim) RootGrid.Margin = max ? new Thickness(8) : new Thickness(0);

        if (_prevState == WindowState.Minimized && WindowState != WindowState.Minimized)
            PlayRestoreAnimation();
        _prevState = WindowState;
    }

    // ---- Glass effect: blur behind the window ----
    private void Window_SourceInitialized(object? sender, EventArgs e)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        EnableBlur(hwnd);
    }

    private static void EnableBlur(IntPtr hwnd)
    {
        var accent = new AccentPolicy
        {
            AccentState = 3, // ACCENT_ENABLE_BLURBEHIND
            AccentFlags = 0,
            GradientColor = 0
        };
        int size = Marshal.SizeOf(accent);
        IntPtr ptr = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(accent, ptr, false);
            var data = new WindowCompositionAttributeData
            {
                Attribute = 19, // WCA_ACCENT_POLICY
                Data = ptr,
                SizeOfData = size
            };
            SetWindowCompositionAttribute(hwnd, ref data);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public int AccentState;
        public int AccentFlags;
        public int GradientColor;
        public int AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);
}
