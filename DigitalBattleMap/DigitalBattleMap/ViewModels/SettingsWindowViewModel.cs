using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Utilities;
using DigitalBattleMap.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

public class SettingsWindowViewModel : ViewModelBase
{
    private Settings _settings;
    private IWindowService _windowService;

    public SettingsWindowViewModel(Settings settings, IWindowService windowService)
    {
        _settings = settings;
        _windowService = windowService;

        foreach (var screenPosition in ScreenWrapper.GetScreenPositions())
        {
            MonitorPositions.Add(screenPosition);
        }

        foreach (var server in _settings.Servers)
        {
            Servers.Add(new ServerSettingViewModel(server, _settings.Save));
        }
    }

    protected override void InitializeCommands()
    {
        CheckForUpdatesCommand = new RelayCommand(p => CheckForUpdates());
        DownloadMonsterTokensCommand = new RelayCommand(p => DownloadMonsterTokens());
        WebExtensionsCommand = new RelayCommand(p => ManageWebExtensions());
        AddServerCommand = new RelayCommand(p => AddServer(), p => Server.TryParseAddress(NewServerAddress, out _));
        RemoveServerCommand = new RelayCommand(p => RemoveServer((ServerSettingViewModel)p));
        ImportCommand = new RelayCommand(p => Import());
        ExportCommand = new RelayCommand(p => Export());
    }

    public ObservableCollection<ScreenPosition> MonitorPositions { get; private set; } = new();
    public ObservableCollection<BackgroundColor> BackgroundColors { get; private set; } = new() { BackgroundColor.Black, BackgroundColor.White };
    public ObservableCollection<ServerSettingViewModel> Servers { get; private set; } = new();
    public string NewServerName { get => Get<string>(); set => Set(value); }
    public string NewServerAddress { get => Get<string>(); set => Set(value); }
    public bool MonsterTokensDownloaded { get; set; }

    public ICommand CheckForUpdatesCommand { get; set; }
    public ICommand DownloadMonsterTokensCommand { get; set; }
    public ICommand WebExtensionsCommand { get; set; }
    public ICommand AddServerCommand { get; set; }
    public ICommand RemoveServerCommand { get; set; }
    public ICommand ImportCommand { get; set; }
    public ICommand ExportCommand { get; set; }

    public string ApplicationVersion => ApplicationUpdater.ApplicationVersion;
    public AppTheme Theme { get => _settings.Theme; set => Save(() => _settings.Theme = value); }
    public int DefaultGridSize { get => _settings.DefaultGridSize; set => Save(() => _settings.DefaultGridSize = Math.Clamp(value, Constants.MinGridSize, Constants.MaxGridSize)); }
    public ScreenPosition SelectedMonitorPosition { get => _settings.MonitorPosition; set => Save(() => _settings.MonitorPosition = value ?? _settings.MonitorPosition); }
    public BackgroundColor SelectedBackgroundColor { get => _settings.DefaultBackgroundColor; set => Save(() => _settings.DefaultBackgroundColor = value); }
    public bool ShowMapWindow { get => _settings.ShowMapWindow; set => Save(() => _settings.ShowMapWindow = value); }
    public bool HideDungeonMasterFeatures { get => _settings.HideDungeonMasterFeatures; set => Save(() => _settings.HideDungeonMasterFeatures = value); }
    public bool ShowOnlyStatblock { get => _settings.ShowOnlyStatblock; set => Save(() => _settings.ShowOnlyStatblock = value); }
    public bool IsAutoSaveEnabled { get => _settings.IsAutoSaveEnabled; set => Save(() => _settings.IsAutoSaveEnabled = value); }
    public bool IsAutoUpdateEnabled { get => _settings.IsAutoUpdateEnabled; set => Save(() => _settings.IsAutoUpdateEnabled = value); }

    // Every change is applied and saved immediately
    private void Save(Action change, [CallerMemberName] string propertyName = "")
    {
        change();
        _settings.Save();
        NotifyPropertyChange(propertyName);
    }

    private void CheckForUpdates()
    {
        var applicationUpdater = new ApplicationUpdater(_windowService, _settings);
        applicationUpdater.CheckForUpdates();
    }

    private void DownloadMonsterTokens()
    {
        var downloadWindowViewModel = new DownloadWindowViewModel(_windowService);
        downloadWindowViewModel.StartDownload();
        _windowService.ShowWindowDialog<DownloadWindow>(downloadWindowViewModel);
        MonsterTokensDownloaded = true;
    }

    private void ManageWebExtensions()
    {
        var webExtensionsViewModel = new WebExtensionsViewModel(_settings.WebExtensionVersions, _windowService);
        _windowService.ShowWindowDialog<WebExtensionsWindow>(webExtensionsViewModel);
        if(webExtensionsViewModel.InstalledOrUpdatedExtension)
        {
            _settings.Save();
        }
    }

    private void AddServer()
    {
        if (!Server.TryParseAddress(NewServerAddress, out var address))
        {
            return;
        }

        var name = string.IsNullOrWhiteSpace(NewServerName) ? address : NewServerName.Trim();
        var server = new Server { Name = name, Address = address };
        _settings.Servers.Add(server);
        _settings.Save();
        Servers.Add(new ServerSettingViewModel(server, _settings.Save));

        NewServerName = "";
        NewServerAddress = "";
    }

    private void RemoveServer(ServerSettingViewModel server)
    {
        var confirmed = false;
        var confirmationWindowViewModel = new ConfirmationWindowViewModel
        {
            Content = $"Are you sure you want to remove {server.Name}?",
            LeftButtonAction = () => { confirmed = true; }
        };
        _windowService.ShowWindowDialog<ConfirmationWindow>(confirmationWindowViewModel);

        if (confirmed)
        {
            _settings.Servers.Remove(server.Server);
            _settings.Save();
            Servers.Remove(server);
        }
    }

    private void Import()
    {
        if (_windowService.ShowOpenFilesDialog(out List<string> paths, "(*.campaign, *.tokengroup, *.token)|*.campaign;*.tokengroup;*.token"))
        {
            foreach (var path in paths)
            {
                ImportExport.Import(path, _settings);
            }
        }
    }

    private void Export()
    {
        var exportViewModel = new ExportWindowViewModel(_windowService, _settings);
        _windowService.ShowWindowDialog<ExportWindow>(exportViewModel);
    }
}
