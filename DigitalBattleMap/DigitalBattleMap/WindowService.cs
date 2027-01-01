using DigitalBattleMap.Interfaces;
using DigitalBattleMap.ViewModels;
using DigitalBattleMap.Views;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace DigitalBattleMap;

public class WindowService : IWindowService
{
    private Dictionary<object, Window> _windows = new();

    public void ShowWindow<T>(object dataContext) where T : Window, new()
    {
        var window = new T
        {
            DataContext = dataContext
        };
        _windows[dataContext] = window;
        window.Closed += (_, _) => _windows.Remove(dataContext);
        window.Show();
    }

    public void ShowWindow(object dataContext)
    {
        if (_windows.ContainsKey(dataContext))
        {
            _windows[dataContext].Show();
        }
    }

    public void HideWindow(object dataContext)
    {
        if (_windows.ContainsKey(dataContext))
        {
            _windows[dataContext].Hide();
        }
    }

    public bool ActivateWindow(object dataContext)
    {
        if (!_windows.TryGetValue(dataContext, out Window? window))
        {
            return false;
        }

        if (window.WindowState == WindowState.Minimized)
        {
            window.WindowState = WindowState.Normal;
        }
        window.Activate();
        return true;
    }

    public void CloseWindow(object dataContext)
    {
        if (_windows.TryGetValue(dataContext, out Window? window))
        {
            window.Close();
        }
    }

    public void ShowWindowDialog<T>(object dataContext) where T : Window, new()
    {
        var window = new T
        {
            DataContext = dataContext
        };
        window.ShowDialog();
    }

    public void ShowMessageBox(string content)
    {
        var confirmationWindowViewModel = new ConfirmationWindowViewModel
        {
            Content = content,
            IsLeftButtonVisible = false,
            IsRightButtonVisible = false,
            IsMiddleButtonVisible = true
        };
        ShowWindowDialog<ConfirmationWindow>(confirmationWindowViewModel);
    }

    public bool ShowOpenFileDialog(out string path, string filter)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = filter
        };

        var result = dialog.ShowDialog();
        if (result.HasValue && result.Value)
        {
            path = dialog.FileName;
            return true;
        }
        else
        {
            path = default;
            return false;
        }
    }

    public bool ShowOpenFilesDialog(out List<string> paths, string filter)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = filter,
            Multiselect = true
        };

        var result = dialog.ShowDialog();
        if (result.HasValue && result.Value)
        {
            paths = dialog.FileNames.ToList();
            return true;
        }
        else
        {
            paths = default;
            return false;
        }
    }

    public bool ShowSaveFileDialog(out string path, string defaultFileName, string filter)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = filter,
            FileName = defaultFileName
        };

        var result = dialog.ShowDialog();
        if (result.HasValue && result.Value)
        {
            path = dialog.FileName;
            return true;
        }
        else
        {
            path = default;
            return false;
        }
    }

    public void CloseAllWindows()
    {
        foreach (var window in _windows.Values.ToList())
        {
            window.Close();
        }
    }
}
