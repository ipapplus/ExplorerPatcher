using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Win32;

namespace ExplorerPatcherArabic;

public sealed partial class MainWindow : Window
{
    private readonly NavigationView _nav = new();
    private readonly StackPanel _content = new() { Spacing = 8, Padding = new Thickness(24, 8, 24, 24) };
    private readonly TextBlock _status = new() { FontSize = 12 };
    private bool _loading;

    public MainWindow()
    {
        InitializeComponent();
        Title = "ExplorerPatcher";
        ExtendsContentIntoTitleBar = true;

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var titleBar = new Grid { Height = 48, Padding = new Thickness(16, 0, 16, 0) };
        titleBar.Children.Add(new TextBlock
        {
            Text = "إعدادات ExplorerPatcher",
            FontSize = 13,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        });
        SetTitleBar(titleBar);
        root.Children.Add(titleBar);

        _nav.PaneDisplayMode = NavigationViewPaneDisplayMode.Left;
        _nav.IsSettingsVisible = false;
        _nav.IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed;
        _nav.OpenPaneLength = 260;
        _nav.PaneHeader = new StackPanel
        {
            Padding = new Thickness(16, 8, 16, 16),
            Spacing = 2,
            Children =
            {
                new TextBlock { Text = "ExplorerPatcher", FontSize = 18, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold },
                new TextBlock { Text = "واجهة عربية", FontSize = 12, Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"] }
            }
        };
        foreach (var cat in SettingsCatalog.Categories)
            _nav.MenuItems.Add(new NavigationViewItem { Content = cat, Tag = cat });
        _nav.SelectionChanged += (_, e) =>
        {
            if (e.SelectedItem is NavigationViewItem item && item.Tag is string cat)
                ShowCategory(cat);
        };
        _nav.Content = new ScrollViewer { Content = _content };
        Grid.SetRow(_nav, 1);
        root.Children.Add(_nav);

        var footer = new Grid { Padding = new Thickness(24, 8, 24, 16), ColumnSpacing = 12 };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _status.VerticalAlignment = VerticalAlignment.Center;
        _status.Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"];
        footer.Children.Add(_status);
        var restart = new Button { Content = "إعادة تشغيل مستكشف الملفات" };
        restart.Click += (_, _) => RestartExplorer();
        Grid.SetColumn(restart, 1);
        footer.Children.Add(restart);
        Grid.SetRow(footer, 2);
        root.Children.Add(footer);

        RootGrid.Children.Add(root);
        _nav.SelectedItem = _nav.MenuItems[0];
        ShowCategory(SettingsCatalog.Categories[0]);
    }

    private void ShowCategory(string category)
    {
        _loading = true;
        _content.Children.Clear();
        _content.Children.Add(new TextBlock
        {
            Text = category,
            FontSize = 28,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 8)
        });

        if (category == "حول")
        {
            _content.Children.Add(Card("ExplorerPatcher",
                "واجهة إعدادات عربية باتجاه من اليمين إلى اليسار، مبنية بـ WinUI 3. محرك التعديل نفسه هو ExplorerPatcher الأصلي، والإعدادات تُحفظ في الريجستري مباشرة.", null));
            _content.Children.Add(Card("التعريب والواجهة", "أحمد", null));
            _content.Children.Add(LinkCard("مستودع الواجهة العربية", "github.com/ipapplus/ExplorerPatcher", "https://github.com/ipapplus/ExplorerPatcher"));
            _content.Children.Add(LinkCard("المشروع الأصلي", "github.com/valinet/ExplorerPatcher", "https://github.com/valinet/ExplorerPatcher"));
            _content.Children.Add(Card("الإصدار", "1.0.0", null));
            _loading = false;
            return;
        }

        foreach (var setting in SettingsCatalog.All.Where(s => s.Category == category))
            _content.Children.Add(SettingCard(setting));
        _loading = false;
    }

    private Border Card(string title, string description, FrameworkElement? control)
    {
        var grid = new Grid { ColumnSpacing = 16 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var texts = new StackPanel { Spacing = 2 };
        texts.Children.Add(new TextBlock { Text = title, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        if (!string.IsNullOrEmpty(description))
            texts.Children.Add(new TextBlock
            {
                Text = description,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 12,
                Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
            });
        grid.Children.Add(texts);
        if (control != null)
        {
            control.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(control, 1);
            grid.Children.Add(control);
        }
        return new Border
        {
            Background = (Brush)Application.Current.Resources["CardBackgroundFillColorDefaultBrush"],
            BorderBrush = (Brush)Application.Current.Resources["CardStrokeColorDefaultBrush"],
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(16, 12, 16, 12),
            Child = grid
        };
    }

    private Border LinkCard(string title, string description, string url)
    {
        var button = new Button { Content = "فتح" };
        button.Click += async (_, _) => await Windows.System.Launcher.LaunchUriAsync(new Uri(url));
        return Card(title, description, button);
    }

    private Border SettingCard(Setting setting)
    {
        var current = ReadValue(setting);
        FrameworkElement control;
        if (setting.Choices is { Length: > 0 } choices)
        {
            var combo = new ComboBox { MinWidth = 220 };
            foreach (var choice in choices)
                combo.Items.Add(choice.Label);
            var index = Array.FindIndex(choices, c => c.Value == current);
            combo.SelectedIndex = index >= 0 ? index : 0;
            combo.SelectionChanged += (_, _) =>
            {
                if (_loading || combo.SelectedIndex < 0) return;
                WriteValue(setting, choices[combo.SelectedIndex].Value);
            };
            control = combo;
        }
        else
        {
            var toggle = new ToggleSwitch
            {
                IsOn = setting.InvertToggle ? current == 0 : current != 0,
                OnContent = "مفعّل",
                OffContent = "معطّل"
            };
            toggle.Toggled += (_, _) =>
            {
                if (_loading) return;
                var value = toggle.IsOn ? 1 : 0;
                if (setting.InvertToggle) value = 1 - value;
                WriteValue(setting, value);
            };
            control = toggle;
        }
        return Card(setting.Title, setting.Description, control);
    }

    private static int ReadValue(Setting setting)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(setting.KeyPath);
            return key?.GetValue(setting.ValueName) is int value ? value : setting.DefaultValue;
        }
        catch
        {
            return setting.DefaultValue;
        }
    }

    private void WriteValue(Setting setting, int value)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(setting.KeyPath, true);
            key.SetValue(setting.ValueName, value, RegistryValueKind.DWord);
            _status.Text = "تم حفظ «" + setting.Title + "». بعض الإعدادات تحتاج إعادة تشغيل مستكشف الملفات.";
        }
        catch (Exception ex)
        {
            _status.Text = "تعذر حفظ «" + setting.Title + "»: " + ex.Message;
        }
    }

    private void RestartExplorer()
    {
        try
        {
            foreach (var process in Process.GetProcessesByName("explorer"))
                process.Kill();
            Process.Start(new ProcessStartInfo("explorer.exe") { UseShellExecute = true });
            _status.Text = "أعيد تشغيل مستكشف الملفات.";
        }
        catch (Exception ex)
        {
            _status.Text = "تعذرت إعادة تشغيل مستكشف الملفات: " + ex.Message;
        }
    }
}
