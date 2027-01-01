using DigitalBattleMap.Common;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Utilities;
using DigitalBattleMap.Views;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Timers;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Application = System.Windows.Application;
using ArrowDirection = DigitalBattleMap.DataClasses.ArrowDirection;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace DigitalBattleMap.ViewModels;

public class MainWindowViewModel : ViewModelBase, IMapSize
{
    private IWindowService _windowService;
    private MapWindowViewModel _mapWindowViewModel;
    private Settings _settings;
    private ConnectionManager _connectionManager;
    private ApplicationUpdater _applicationUpdater;
    private Size<double> _canvasSize;
    private Action _multiMoveAction;
    private MonsterTokens _monsterTokens = new();
    private Timer _autoSaveTimer;
    private Timer _pingTimer;
    private MouseCanvasViewModel _pingMouseCanvas = new();
    private int _lastSelectedTool = TabIndex.Tokens;
    private ServerConnectionState _serverConnectionState;
    private Server? _currentServer;
    private Server? _nextServer;

    public MainWindowViewModel(IWindowService windowService)
    {
        _windowService = windowService;
        Initialize();
        OpenMapWindow();
        _applicationUpdater!.CheckForUpdatesInBackground();
    }

    public MainWindowViewModel()
    {
        // This is required to render MainWindow in editor
        IO.Initialize(new Directory(), new File(), new ZipFile());
        CampaignController = new();
        TokenLibrary = new();
        BackgroundController = new();
        FogController = new();
        DrawingController = new();
        TokenController = new();
        Ruler = new(this);
        InitializeProperties();
    }

    public event EventHandler OnGridSizeChanged;
    public event EventHandler<CanvasSizeChangedEventArgs> OnCanvasSizeChanged;

    public int SelectedTabIndex { get => Get<int>(); set => Set(value, SelectedTabChanged); }
    public int SelectedMapTabIndex { get => Get<int>(); set => SetWhenChanged(value, SelectedTabMapChanged); }

    /// <summary>
    /// The page selected in the bar at the top of the window, this follows from the selected tab and map tab.
    /// </summary>
    public MainView SelectedView { get => GetSelectedView(); set => SetSelectedView(value); }

    /// <summary>
    /// The TabIndex of the tool selected in the tool bar on the left, or -1 when the map is not shown.
    /// </summary>
    public int SelectedTool { get => SelectedView == MainView.Map ? SelectedTabIndex : -1; set => SetSelectedTool(value); }
    public int DrawingCanvasZIndex { get => Get<int>(); set => Set(value); }
    public int MultiMoveCount { get => Get<int>(); set => Set(value); }
    public double PingPositionX { get => Get<double>(); set => Set(value); }
    public double PingPositionY { get => Get<double>(); set => Set(value); }
    public double PingSize { get => Get<double>(); set => Set(value); }
    public bool IsShowMapLocked { get => Get<bool>(); set => Set(value, IsShowMapLockedChanged); }
    public bool IsServerConnected { get => Get<bool>(); set => Set(value); }
    public bool IsMultiMove { get => Get<bool>(); set => Set(value); }
    public bool IsCropActive { get => Get<bool>(); set => Set(value); }
    public bool IsPingVisible { get => Get<bool>(); set => Set(value); }
    public string ServerConnectionStatus { get => Get<string>(); set => Set(value); }
    public string ControlHintTitle { get => Get<string>(); set => Set(value); }
    public List<ServerListItemViewModel> Servers { get => Get<List<ServerListItemViewModel>>(); set => Set(value); }
    public List<InfoBlock> ControlHints { get => Get<List<InfoBlock>>(); set => Set(value); }
    public Visibility DrawingCanvasVisibility { get => Get<Visibility>(); set => Set(value); }
    public Visibility FogCanvasVisibility { get => Get<Visibility>(); set => Set(value); }
    public Visibility MouseInputCanvasVisibility { get => Get<Visibility>(); set => Set(value); }
    public Visibility TokenVisibility { get => Get<Visibility>(); set => Set(value); }
    public CommandHistory<ZoomAndMoveCommand> ZoomAndMoveHistory { get; set; } = new(30);
    public MouseCanvasViewModel MouseCanvas { get => Get<MouseCanvasViewModel>(); set => Set(value); }

    public CampaignControllerViewModel CampaignController { get; set; }
    public SelectTokenWindowViewModel TokenLibrary { get; set; }
    public BackgroundControllerViewModel BackgroundController { get; set; }
    public FogControllerViewModel FogController { get; set; }
    public DrawingControllerViewModel DrawingController { get; set; }
    public TokenControllerViewModel TokenController { get; set; }
    public MapOverviewViewModel MapOverview { get; set; }
    public RulerViewModel Ruler { get; set; }

    int IMapSize.Width => Constants.MapSize.Width;
    int IMapSize.Height => Constants.MapSize.Height;
    int IMapSize.GridSize => BackgroundController.GridSize;
    double IMapSize.CanvasWidth => _canvasSize.Width;
    double IMapSize.CanvasHeight => _canvasSize.Height;
    double IMapSize.CanvasGridSize => CalculateCanvasGridSize();
    int? IMapSize.BackgroundWidth => BackgroundController.FullBackgroundWidth;
    int? IMapSize.BackgroundHeight => BackgroundController.FullBackgroundHeight;
    Point<int>? IMapSize.BackgroundOffset => BackgroundController.BackgroundOffset;

    public ICommand ShowMapCommand { get; set; }
    public ICommand WindowClosingCommand { get; set; }
    public ICommand CanvasSizeOnStartupCommand { get; set; }
    public ICommand CanvasSizeChangedCommand { get; set; }
    public ICommand ClearAllCommand { get; set; }
    public ICommand SettingsCommand { get; set; }
    public ICommand MoveMapArrowCommand { get; set; }
    public ICommand SaveMapCommand { get; set; }
    public ICommand OpenMapCommand { get; set; }
    public ICommand ServerConnectionCommand { get; set; }
    public ICommand MapZoomInCommand { get; set; }
    public ICommand MapZoomOutCommand { get; set; }
    public ICommand MapCropCommand { get; set; }
    public ICommand MapRevertZoomAndMoveCommand { get; set; }
    public ICommand KeyDownCommand { get; set; }
    public ICommand KeyUpCommand { get; set; }

    public void Initialize()
    {
        InitializeProperties();
        _settings = Settings.Load();
        _settings.OnSettingChanged += SettingChanged;
        _monsterTokens.ReloadTokens();
        _connectionManager = new ConnectionManager();
        _connectionManager.OnConnected += ConnectionManagerConnected;
        _connectionManager.OnDisconnect += ConnectionManagerDisconnected;
        _connectionManager.OnPing += PingFromClient;
        ReloadServers();
        _applicationUpdater = new ApplicationUpdater(_windowService, _settings);
        _autoSaveTimer = new Timer(Constants.AutoSaveIntervalInMs);
        _autoSaveTimer.Elapsed += AutoSaveMap;
        _pingTimer = new Timer(Constants.PingDurationInMs);
        _pingTimer.Elapsed += PingEnding;
        _pingMouseCanvas.OnLeftButtonUp += MouseUp;
        _pingMouseCanvas.OnFixRatioRectangleAreaSelected += (_, rectangle) => OnZoomAndEnhance(this, new ZoomAndEnhanceEventArgs { rectangle = rectangle });

        Ruler = new RulerViewModel(this);
        Ruler.MouseCanvas.OnFixRatioRectangleAreaSelected += (_, rectangle) => OnZoomAndEnhance(this, new ZoomAndEnhanceEventArgs { rectangle = rectangle });

        MapOverview = new MapOverviewViewModel(this);
        MapOverview.OnZoomAndEnhance += OnZoomAndEnhance;

        CampaignController = new CampaignControllerViewModel(_windowService, _connectionManager, _monsterTokens, _settings);

        TokenLibraryEditor tokenLibraryEditor = new(_windowService, _monsterTokens, _settings);
        TokenLibrary = new SelectTokenWindowViewModel(tokenLibraryEditor.GetTokens(), tokenLibraryEditor.Groups)
        {
            LibraryEditor = tokenLibraryEditor,
            IsLibrary = true
        };
        tokenLibraryEditor.OnTokenEdited += (_, e) => TokenLibrary.UpdateEditedToken(e);

        BackgroundController = new BackgroundControllerViewModel(_windowService, this, _settings);
        BackgroundController.OnGridSizeChanged += OnBackgroundGridSizeChanged;
        BackgroundController.OnZoomAndEnhance += OnZoomAndEnhance;
        BackgroundController.OnBackgroundUpdated += OnBackgroundUpdated;

        FogController = new FogControllerViewModel(_windowService, this, _settings);
        FogController.OnZoomAndEnhance += OnZoomAndEnhance;
        FogController.OnFogShapeUpdated += FogShapesUpdated;
        FogController.OnControlUpdated += ControlUpdated;

        TokenController = new TokenControllerViewModel(_windowService, _connectionManager, this, tokenLibraryEditor, CampaignController, _settings);
        TokenController.OnZoomAndEnhance += OnZoomAndEnhance;
        TokenController.OnTokenBitmapUpdated += TokenBitmapUpdated;
        TokenController.OnToggleFog += ToggleFog;

        DrawingController = new DrawingControllerViewModel(this, TokenController);
        DrawingController.OnZoomAndEnhance += OnZoomAndEnhance;
        DrawingController.OnDrawingShapesUpdated += DrawingShapesUpdated;

        SelectedTabIndex = TabIndex.Tokens;

        if (_settings.IsAutoSaveEnabled)
            _autoSaveTimer.Start();
    }

    private void InitializeProperties()
    {
        RegisterPropertyChangedWatcher(nameof(SelectedView), new List<string> { nameof(SelectedTabIndex), nameof(SelectedMapTabIndex) });
        RegisterPropertyChangedWatcher(nameof(SelectedTool), new List<string> { nameof(SelectedTabIndex), nameof(SelectedMapTabIndex) });

        DrawingCanvasVisibility = Visibility.Hidden;
        MouseInputCanvasVisibility = Visibility.Visible;
        TokenVisibility = Visibility.Hidden;
        Servers = new();
        UpdateServerStatus();
    }

    protected override void InitializeCommands()
    {
        ShowMapCommand = new RelayCommand(p => ShowMapToPlayers());
        WindowClosingCommand = new RelayCommand(p => WindowClosing());
        CanvasSizeOnStartupCommand = new RelayCommand(p => SetCanvasSize((double)p));
        CanvasSizeChangedCommand = new RelayCommand(p => CanvasSizeChanged((SizeChangedEventArgs)p));
        ClearAllCommand = new RelayCommand(p => ClearMap());
        SettingsCommand = new RelayCommand(p => OpenSettings());
        MoveMapArrowCommand = new RelayCommand(p => MoveMap((ArrowDirection)p));
        SaveMapCommand = new RelayCommand(p => SaveMap());
        OpenMapCommand = new RelayCommand(p => OpenMap());
        ServerConnectionCommand = new RelayCommand(p => ToggleServerConnection(((ServerListItemViewModel)p).Server));
        MapZoomInCommand = new RelayCommand(p => ZoomIn());
        MapZoomOutCommand = new RelayCommand(p => ZoomOut());
        MapCropCommand = new RelayCommand(p => SetCropMode());
        MapRevertZoomAndMoveCommand = new RelayCommand(p => RevertZoomAndMove());
        KeyDownCommand = new RelayCommand(p => KeyDown((KeyEventArgs)p));
        KeyUpCommand = new RelayCommand(p => KeyUp((KeyEventArgs)p));
    }

    public void UpdateSuccessful()
    {
        _windowService.ShowMessageBox("Update successful!");

        if (IO.Directory.Exists(Constants.UpdateDirectoryPath))
        {
            IO.Directory.Delete(Constants.UpdateDirectoryPath, true);
        }
    }

    private void OnBackgroundGridSizeChanged(object? sender, GridSizeChangedEventArgs e)
    {
        OnGridSizeChanged?.Invoke(this, new EventArgs());
        UpdateMap(DrawLayer.GridAndStrokes);
    }

    private void OnZoomAndEnhance(object? sender, ZoomAndEnhanceEventArgs e)
    {
        var selectedArea = e.rectangle;

        // Move to the Middle of the selected area (in steps of Gridsize)
        // find center of screen and selection
        var middleOfScreenX = _canvasSize.Width / 2.0;
        var middleOfScreenY = _canvasSize.Height / 2.0;
        var middleOfSelectionX = selectedArea.X + (selectedArea.Width / 2.0);
        var middleOfSelectionY = selectedArea.Y + (selectedArea.Height / 2.0);

        // find number of positive or negative steps need to reach the center of selection
        var stepsX = (int)Math.Round((middleOfSelectionX - middleOfScreenX) / CalculateCanvasGridSize());
        var stepsY = (int)Math.Round((middleOfSelectionY - middleOfScreenY) / CalculateCanvasGridSize());

        PauseBitmapCreation(true);
        ZoomAndMoveHistory.PauseEnqueueing = true;
        MoveMap(stepsX, stepsY);

        // Zoom to new grid size
        var ratio = _canvasSize.Width / selectedArea.Width;
        var oldGridSize = BackgroundController.GridSize;
        var newGridSize = (int)Math.Round((double)BackgroundController.GridSize * ratio, 0);
        newGridSize = Math.Min(newGridSize, Constants.MaxGridSize);

        PauseBitmapCreation(false);
        ZoomToGridSize(newGridSize);

        // Save the move and zoom for history
        ZoomAndMoveHistory.PauseEnqueueing = false;
        ZoomAndMoveHistory.Enqueue(new ZoomAndMoveCommand(new Point<int>(stepsX, stepsY), oldGridSize));

        // Reset mouse canvas
        MouseCanvas.ResetSelection();
        MapOverview.MouseCanvas.ResetSelection();
        SelectedMapTabIndex = TabMapIndex.Map;
        UpdateIsCropActive();
    }

    private void ControlUpdated(object? sender, ControlInfoEventArgs e)
    {
        if (SelectedTabIndex == TabIndex.Fog)
        {
            ShowControlHints(e.controlName, e.infoBlocks);
        }
    }

    private void ToggleFog(object? sender, ToggleFogEventArgs e)
    {
        FogController.ToggleFog(e);
        UpdateMap(DrawLayer.Fog);
    }

    private void OnBackgroundUpdated(object? sender, EventArgs e)
    {
        UpdateMap(DrawLayer.Background);
    }

    private void FogShapesUpdated(object? sender, EventArgs e)
    {
        UpdateMap(DrawLayer.Fog);
    }

    private void DrawingShapesUpdated(object? sender, EventArgs e)
    {
        UpdateMap(DrawLayer.GridAndStrokes);
    }

    private void TokenBitmapUpdated(object? sender, EventArgs e)
    {
        UpdateMap(DrawLayer.Tokens);
    }

    public void OpenMapWindow()
    {
        _mapWindowViewModel = new MapWindowViewModel();
        _windowService.ShowWindow<MapWindow>(_mapWindowViewModel);
        _mapWindowViewModel.ChangeWindowPosition(_settings.MonitorPosition.X);

        if(_settings.DefaultBackgroundColor == BackgroundColor.Black)
        {
            _mapWindowViewModel.BackgroundBitmapSource = BackgroundController.GetBackgroundBitmap().ToBitmapImage();
        }

        if (!_settings.ShowMapWindow)
        {
            _windowService.HideWindow(_mapWindowViewModel);
        }
    }

    private void ShowMapToPlayers()
    {
        UpdatePauseStatus();
        ShowMap();
    }

    private void ShowMap(DrawLayer drawing = 0)
    {
        switch (drawing)
        {
            case DrawLayer.All:
                var backgroundBitmapAll = BackgroundController.GetBackgroundBitmap();
                var gridAndTokenBitmapAll = CreateGridAndDrawingBitmap();
                _mapWindowViewModel.BackgroundBitmapSource = backgroundBitmapAll.ToBitmapImage();
                _mapWindowViewModel.FogBitmapSource = FogController.GetFogBitmap().ToBitmapImage();
                _mapWindowViewModel.GridBitmapSource = gridAndTokenBitmapAll.ToBitmapImage();
                _mapWindowViewModel.TokenBitmapSource = TokenController.VisibleTokensBitmapSource;

                var backgroundAndFogBitmapAll = GetMergedBackgroundAndFogBitmap(backgroundBitmapAll);
                _connectionManager.SendMapUpdate(new MapUpdate { Layer = DrawLayer.Background, Bitmap = new Bitmap(backgroundAndFogBitmapAll) });
                _connectionManager.SendMapUpdate(new MapUpdate { Layer = DrawLayer.GridAndStrokes, Bitmap = new Bitmap(gridAndTokenBitmapAll) });
                _connectionManager.SendMapUpdate(new MapUpdate { Layer = DrawLayer.Tokens, Bitmap = new Bitmap(TokenController.GetTokenBitmap()) });
                break;
            case DrawLayer.Background: case DrawLayer.Fog:
                var backgroundBitmap = BackgroundController.GetBackgroundBitmap();
                var backgroundAndFogBitmap = GetMergedBackgroundAndFogBitmap(backgroundBitmap);
                _mapWindowViewModel.BackgroundBitmapSource = backgroundBitmap.ToBitmapImage();
                _mapWindowViewModel.FogBitmapSource = FogController.GetFogBitmap().ToBitmapImage();
                _connectionManager.SendMapUpdate(new MapUpdate { Layer = DrawLayer.Background, Bitmap = new Bitmap(backgroundAndFogBitmap) });
                break;
            case DrawLayer.GridAndStrokes:
                var gridAndTokenBitmap = CreateGridAndDrawingBitmap();
                _mapWindowViewModel.GridBitmapSource = gridAndTokenBitmap.ToBitmapImage();
                _connectionManager.SendMapUpdate(new MapUpdate { Layer = DrawLayer.GridAndStrokes, Bitmap = new Bitmap(gridAndTokenBitmap) });
                break;
            case DrawLayer.Tokens:
                _mapWindowViewModel.TokenBitmapSource = TokenController.VisibleTokensBitmapSource;
                _connectionManager.SendMapUpdate(new MapUpdate { Layer = DrawLayer.Tokens, Bitmap = new Bitmap(TokenController.GetTokenBitmap()) });
                break;
        }
    }

    private Bitmap GetMergedBackgroundAndFogBitmap(Bitmap backgroundBitmap)
    {
        return BitmapTools.MergeBitmaps(backgroundBitmap, FogController.GetFogBitmap());
    }

    private Bitmap CreateGridAndDrawingBitmap()
    {
        return BitmapTools.MergeBitmaps(BackgroundController.GetGridBitmap(), DrawingController.GetDrawingBitmap());
    }

    private void WindowClosing()
    {
        _connectionManager.Disconnect();
        _windowService.CloseAllWindows();
    }

    private void SetCanvasSize(double width)
    {
        var sizeChangedEventArgs = new CanvasSizeChangedEventArgs
        {
            OldSize = _canvasSize
        };

        // It's enough to only use the width, since everything is done in a 16:9 ratio
        _canvasSize = new Size<double>
        {
            Width = width,
            Height = width / 16 * 9
        };

        sizeChangedEventArgs.NewSize = _canvasSize;
        OnCanvasSizeChanged?.Invoke(this, sizeChangedEventArgs);
    }

    private void CanvasSizeChanged(SizeChangedEventArgs eventArgs)
    {
        SetCanvasSize(eventArgs.NewSize.Width);
    }

    private void ClearMap()
    {
        var confirmed = false;
        var confirmationWindowViewModel = new ConfirmationWindowViewModel
        {
            Content = "Are you sure you want to clear everything?",
            LeftButtonAction = () => { confirmed = true; }
        };
        _windowService.ShowWindowDialog<ConfirmationWindow>(confirmationWindowViewModel);

        if (confirmed)
        {
            BackgroundController.ClearBackground();
            DrawingController.ClearDrawings();
            TokenController.ClearTokens();
            FogController.ClearFog();

            SelectedTabMapChanged();
            _connectionManager.ClearMap();
            ZoomAndMoveHistory.Clear();
        }
    }

    private void OpenSettings()
    {
        var settingsWindowViewModel = new SettingsWindowViewModel(_settings, _windowService);
        _windowService.ShowWindowDialog<SettingsWindow>(settingsWindowViewModel);

        if (settingsWindowViewModel.MonsterTokensDownloaded)
        {
            _monsterTokens.ReloadTokens();
        }

        if (SelectedView == MainView.Tokens)
        {
            TokenLibrary.Refresh();    
        }
    }

    private MainView GetSelectedView()
    {
        if (SelectedMapTabIndex == TabMapIndex.Overview)
        {
            return MainView.Overview;
        }

        return SelectedTabIndex switch
        {
            TabIndex.Campaign => MainView.Campaign,
            TabIndex.TokenLibrary => MainView.Tokens,
            TabIndex.Background => MainView.Background,
            _ => MainView.Map
        };
    }

    private void SetSelectedView(MainView view)
    {
        if (view == MainView.Tokens)
        {
            TokenLibrary.Refresh();
        }

        SelectedTabIndex = view switch
        {
            MainView.Campaign => TabIndex.Campaign,
            MainView.Tokens => TabIndex.TokenLibrary,
            MainView.Background => TabIndex.Background,
            _ => _lastSelectedTool
        };
        SelectedMapTabIndex = view == MainView.Overview ? TabMapIndex.Overview : TabMapIndex.Map;
    }

    private void SetSelectedTool(int tabIndex)
    {
        SelectedTabIndex = tabIndex;
        SelectedMapTabIndex = TabMapIndex.Map;
    }

    private void SelectedTabChanged()
    {
        Ruler.Clear();

        if (SelectedTabIndex is not (TabIndex.Campaign or TabIndex.TokenLibrary or TabIndex.Background))
        {
            _lastSelectedTool = SelectedTabIndex;
        }

        switch (SelectedTabIndex)
        {
            case TabIndex.Campaign:
                MouseInputCanvasVisibility = Visibility.Visible;
                FogCanvasVisibility = Visibility.Visible;
                DrawingCanvasVisibility = Visibility.Visible;
                TokenVisibility = Visibility.Visible;

                MouseCanvas = CampaignController.MouseCanvas;
                ShowControlHints("Campaign", new List<InfoBlock>());
                DrawingCanvasZIndex = 0;
                break;
            case TabIndex.TokenLibrary:
                ShowControlHints("Tokens", new List<InfoBlock>());
                break;
            case TabIndex.Background:
                MouseInputCanvasVisibility = Visibility.Visible;
                FogCanvasVisibility = Visibility.Visible;
                DrawingCanvasVisibility = Visibility.Hidden;
                TokenVisibility = Visibility.Hidden;

                MouseCanvas = BackgroundController.MouseCanvas;
                ShowControlHints("Background", new List<InfoBlock>());
                DrawingCanvasZIndex = 1;
                break;
            case TabIndex.Fog:
                MouseInputCanvasVisibility = Visibility.Visible;
                FogCanvasVisibility = Visibility.Visible;
                DrawingCanvasVisibility = Visibility.Visible;
                TokenVisibility = Visibility.Hidden;

                MouseCanvas = FogController.MouseCanvas;
                FogController.ActiveFogShape.UpdateControls();
                DrawingCanvasZIndex = 1;
                break;
            case TabIndex.Drawing:
                MouseInputCanvasVisibility = Visibility.Visible;
                FogCanvasVisibility = Visibility.Hidden;
                DrawingCanvasVisibility = Visibility.Visible;
                TokenVisibility = Visibility.Visible;

                MouseCanvas = DrawingController.MouseCanvas;
                ShowDrawingHints();
                DrawingCanvasZIndex = 1;
                break;
            case TabIndex.Tokens:
                DrawingCanvasVisibility = Visibility.Visible;
                FogCanvasVisibility = Visibility.Visible;
                MouseInputCanvasVisibility = Visibility.Visible;
                TokenVisibility = Visibility.Visible;

                MouseCanvas = TokenController.MouseCanvas;
                ShowTokenHints();
                DrawingCanvasZIndex = 0;
                break;
            case TabIndex.Ping:
            case TabIndex.Ruler:
                DrawingCanvasVisibility = Visibility.Visible;
                FogCanvasVisibility = Visibility.Visible;
                MouseInputCanvasVisibility = Visibility.Visible;
                TokenVisibility = Visibility.Visible;
                DrawingCanvasZIndex = 0;

                if (SelectedTabIndex == TabIndex.Ping)
                {
                    MouseCanvas = _pingMouseCanvas;
                    ShowControlHints("Ping", new List<InfoBlock> { new(ControlType.LMB, "Ping the table and the players") });
                }
                else
                {
                    MouseCanvas = Ruler.MouseCanvas;
                    ShowControlHints("Ruler", new List<InfoBlock> { new(ControlType.LMB, "Hold and drag to measure") });
                }
                break;
        }

        ShowOverviewHints();
        UpdateIsCropActive();
    }

    public Size<int> GetSize()
    {
        return Constants.MapSize;
    }

    public Size<double> GetCanvasSize()
    {
        return _canvasSize;
    }

    private void MoveMap(ArrowDirection arrowDirection)
    {
        if (!IsMultiMove)
        {
            MoveMap(arrowDirection, 1);
        }
        else
        {
            MultiMoveCount++;
            _multiMoveAction = () =>
            {
                MoveMap(arrowDirection, MultiMoveCount);
            };
        }
    }

    private void MoveMap(ArrowDirection arrowDirection, int steps)
    {
        Ruler.Clear();
        PauseBitmapCreation(true);
        ZoomAndMoveHistory.Enqueue(new ZoomAndMoveCommand(arrowDirection, steps));
        BackgroundController.Move(arrowDirection, steps);
        FogController.Move(arrowDirection, steps);
        DrawingController.Move(arrowDirection, steps);
        TokenController.Move(arrowDirection, steps);
        PauseBitmapCreation(false);
    }

    private void MoveMap(int stepsX, int stepsY)
    {
        if(stepsX != 0)
        {
            var directionX = stepsX > 0 ? ArrowDirection.Right : ArrowDirection.Left;
            MoveMap(directionX, Math.Abs(stepsX));
        }

        if(stepsY != 0)
        {
            var directionY = stepsY > 0 ? ArrowDirection.Down : ArrowDirection.Up;
            MoveMap(directionY, Math.Abs(stepsY));
        }
    }

    private void SaveMap()
    {
        if (_windowService.ShowSaveFileDialog(out string path, filter: "(*.dbm)|*.dbm"))
        {
            var saveFile = new SaveFile();
            saveFile.CanvasSize = GetCanvasSize();
            BackgroundController.AddToSaveFile(saveFile);
            DrawingController.AddToSaveFile(saveFile);
            TokenController.AddToSaveFile(saveFile);
            FogController.AddToSaveFile(saveFile);
            saveFile.Save(path);
        }
    }

    private void AutoSaveMap(object? sender, ElapsedEventArgs e)
    {
        _autoSaveTimer.Stop();
        var saveFile = new SaveFile();
        saveFile.CanvasSize = GetCanvasSize();
        BackgroundController.AddToSaveFile(saveFile);
        DrawingController.AddToSaveFile(saveFile);
        TokenController.AddToSaveFile(saveFile);
        FogController.AddToSaveFile(saveFile);
        saveFile.AutoSave();
        _autoSaveTimer.Start();
    }

    private void OpenMap()
    {
        if (_windowService.ShowOpenFileDialog(out string path, "(*.dbm)|*.dbm"))
        {
            OpenMap(path);
        }
    }

    private void OpenMap(string path)
    {
        var currentIsShowMapLocked = IsShowMapLocked;
        IsShowMapLocked = false;

        var saveFile = SaveFile.Open(path);
        BackgroundController.OpenSaveFile(saveFile);
        DrawingController.OpenSaveFile(saveFile);
        TokenController.OpenSaveFile(saveFile);
        FogController.OpenSaveFile(saveFile);

        DrawingController.OpenObjectLinks(saveFile.ObjectLinks);
        TokenController.OpenObjectLinks(saveFile.ObjectLinks);

        SelectedTabIndex = TabIndex.Tokens;
        SelectedMapTabIndex = 0;
        ZoomAndMoveHistory.Clear();

        IsShowMapLocked = currentIsShowMapLocked;
    }

    private void ZoomIn()
    {
        if (!IsMultiMove)
        {
            Zoom(BackgroundController.ZoomSize);
        }
        else
        {
            MultiMoveCount++;
            _multiMoveAction = () =>
            {
                Zoom(BackgroundController.ZoomSize * MultiMoveCount);
            };
        }
    }

    private void ZoomOut()
    {
        if (!IsMultiMove)
        {
            Zoom(-BackgroundController.ZoomSize);
        }
        else
        {
            MultiMoveCount++;
            _multiMoveAction = () =>
            {
                Zoom(-BackgroundController.ZoomSize * MultiMoveCount);
            };
        }
    }

    private void SetCropMode()
    {
        var mouseCanvas = GetVisibleMouseCanvas();
        if (mouseCanvas.GetMode() != MouseCanvasMode.FixedRatioRectangleSelection)
        {
            mouseCanvas.SetMode(MouseCanvasMode.FixedRatioRectangleSelection);
        }
        else
        {
            mouseCanvas.ResetSelection();
        }

        UpdateIsCropActive();
    }

    private MouseCanvasViewModel GetVisibleMouseCanvas()
    {
        return SelectedMapTabIndex == TabMapIndex.Overview ? MapOverview.MouseCanvas : MouseCanvas;
    }

    private void UpdateIsCropActive()
    {
        IsCropActive = GetVisibleMouseCanvas().GetMode() == MouseCanvasMode.FixedRatioRectangleSelection;
    }

    private void RevertZoomAndMove()
    {
        if (ZoomAndMoveHistory.TryDequeuePreviousCommand(out var previousCommand))
        {
            ZoomAndMoveHistory.PauseEnqueueing = true;
            PauseBitmapCreation(true);

            if (previousCommand.GridSize != null)
            {
                ZoomToGridSize((int)previousCommand.GridSize);
            }

            if (previousCommand.Steps != null)
            {
                MoveMap(-previousCommand.Steps.X, -previousCommand.Steps.Y);
            }

            ZoomAndMoveHistory.PauseEnqueueing = false;
            PauseBitmapCreation(false);
        }
    }

    private void ZoomToGridSize(int newGridSize)
    {
        var gridSizeChange = newGridSize - BackgroundController.GridSize;
        Zoom(gridSizeChange);
    }

    private void Zoom(int gridSizeChange)
    {
        Ruler.Clear();
        var oldGridSize = BackgroundController.GridSize;
        ZoomAndMoveHistory.Enqueue(new ZoomAndMoveCommand(oldGridSize));

        var currentIsShowMapLocked = IsShowMapLocked;
        IsShowMapLocked = false;
        BackgroundController.UpdateGridSize(gridSizeChange);

        var zoomFactor = (double)BackgroundController.GridSize / (double)oldGridSize;
        BackgroundController.Zoom(zoomFactor);
        FogController.Zoom(zoomFactor);
        DrawingController.Zoom(zoomFactor);
        TokenController.Zoom(zoomFactor);

        IsShowMapLocked = currentIsShowMapLocked;
    }

    private void UpdateMap(DrawLayer layer)
    {
        if (IsShowMapLocked)
        {
            ShowMap(layer);
        }
    }

    private void ToggleServerConnection(Server server)
    {
        if (_serverConnectionState == ServerConnectionState.Disconnected)
        {
            ConnectToServer(server);
        }
        else if (_serverConnectionState == ServerConnectionState.Connected)
        {
            // When another server is selected, connect to it as soon as the current one is disconnected
            _nextServer = server == _currentServer ? null : server;
            DisconnectFromServer();
        }
    }

    private void ConnectToServer(Server server)
    {
        SetServerConnectionState(server, ServerConnectionState.Connecting);
        _connectionManager.Connect(server.Address);
    }

    private void DisconnectFromServer()
    {
        SetServerConnectionState(_currentServer, ServerConnectionState.Disconnecting);
        _connectionManager.Disconnect();
    }

    private void SetServerConnectionState(Server? server, ServerConnectionState state)
    {
        _currentServer = server;
        _serverConnectionState = state;
        UpdateServerStatus();
    }

    private void UpdateServerStatus()
    {
        IsServerConnected = _serverConnectionState == ServerConnectionState.Connected;
        ServerConnectionStatus = _serverConnectionState switch
        {
            ServerConnectionState.Connecting => "Connecting…",
            ServerConnectionState.Connected => _currentServer!.Name,
            ServerConnectionState.Disconnecting => "Disconnecting…",
            _ => "Not connected"
        };

        foreach (var server in Servers)
        {
            server.Update(_currentServer, _serverConnectionState);
        }
    }

    private void ReloadServers()
    {
        Servers = _settings.Servers.Select(s => new ServerListItemViewModel(s)).ToList();
        UpdateServerStatus();
        DisconnectFromRemovedServer();
    }

    private void DisconnectFromRemovedServer()
    {
        // A removed server is no longer in the menu, so it would be impossible to disconnect from it
        if (_serverConnectionState == ServerConnectionState.Connected && !_settings.Servers.Contains(_currentServer!))
        {
            DisconnectFromServer();
        }
    }

    // The connection manager raises its events on a background thread
    private void ConnectionManagerDisconnected(object? sender, DisconnectedEventArgs e)
    {
        Application.Current?.Dispatcher.BeginInvoke(() => ServerDisconnected(e.IsConnectionLost));
    }

    private void ConnectionManagerConnected(object? sender, EventArgs e)
    {
        Application.Current?.Dispatcher.BeginInvoke(ServerConnected);
    }

    private void ServerDisconnected(bool isConnectionLost)
    {
        SetServerConnectionState(null, ServerConnectionState.Disconnected);

        var nextServer = _nextServer;
        _nextServer = null;
        if (nextServer != null)
        {
            if (_settings.Servers.Contains(nextServer))
            {
                ConnectToServer(nextServer);
            }
        }
        else if (isConnectionLost)
        {
            var confirmationWindowViewModel = new ConfirmationWindowViewModel
            {
                Content = "Connection with the server was lost!",
                IsLeftButtonVisible = false,
                IsRightButtonVisible = false,
                IsMiddleButtonVisible = true
            };
            _windowService.ShowWindowDialog<ConfirmationWindow>(confirmationWindowViewModel);
        }
    }

    private void ServerConnected()
    {
        SetServerConnectionState(_currentServer, ServerConnectionState.Connected);
        _connectionManager.SendMessage(new PauseMessage() { IsPaused = _mapWindowViewModel.IsPaused });
        DisconnectFromRemovedServer();
    }

    private void UpdatePauseStatus()
    {
        var paused = !IsShowMapLocked && TokenController.IsAnyTokenControlledByPlayer();
        if (paused != _mapWindowViewModel.IsPaused)
        {
            _mapWindowViewModel.IsPaused = paused;
            _connectionManager.SendMessage(new PauseMessage() { IsPaused = paused });
        }
    }

    private void IsShowMapLockedChanged()
    {
        _connectionManager?.UpdatePlayerControlAllowed(IsShowMapLocked);
        UpdatePauseStatus();
        UpdateMap(DrawLayer.All);
    }

    private void KeyDown(KeyEventArgs keyEventArgs)
    {
        // Handle keys for this viewmodel
        if (keyEventArgs.Key == Key.LeftShift && !IsMultiMove)
        {
            IsMultiMove = true;
            MultiMoveCount = 0;
        }

        if (SelectedView == MainView.Map && keyEventArgs.OriginalSource is not TextBoxBase)
        {
            HandleToolKey(keyEventArgs.Key);
        }

        // Propagate to other controllers
        switch (SelectedTabIndex)
        {
            case TabIndex.Background:
                BackgroundController.KeyDown(keyEventArgs);
                break;
            case TabIndex.Fog:
                FogController.KeyDown(keyEventArgs);
                break;
            case TabIndex.Drawing:
                DrawingController.KeyDown(keyEventArgs);
                break;
            case TabIndex.Tokens:
                TokenController.KeyDown(keyEventArgs);
                break;
            default:
                break;
        }
    }

    private void KeyUp(KeyEventArgs keyEventArgs)
    {
        // Handle keys for this viewmodel
        if (keyEventArgs.Key == Key.LeftShift && IsMultiMove)
        {
            IsMultiMove = false;
            if (_multiMoveAction != null)
            {
                _multiMoveAction();
                _multiMoveAction = null;
            }
        }

        if (keyEventArgs.Key == Key.P)
        {
            MouseCanvas = GetMouseCanvasOfSelectedTab();
            UpdateIsCropActive();
        }

        // Propagate to other controllers
        BackgroundController.KeyUp(keyEventArgs);
        FogController.KeyUp(keyEventArgs);
        DrawingController.KeyUp(keyEventArgs);
        TokenController.KeyUp(keyEventArgs);
    }

    private void HandleToolKey(Key key)
    {
        switch (key)
        {
            case Key.P:
                // Ping as long as the key is held
                MouseCanvas = _pingMouseCanvas;
                break;
            case Key.V when Keyboard.Modifiers == ModifierKeys.None:
                SelectedTool = TabIndex.Tokens;
                break;
            case Key.M when Keyboard.Modifiers == ModifierKeys.None:
                SelectedTool = TabIndex.Ruler;
                break;
            case Key.D when Keyboard.Modifiers == ModifierKeys.None:
                SelectedTool = TabIndex.Drawing;
                break;
            case Key.F when Keyboard.Modifiers == ModifierKeys.None:
                SelectedTool = TabIndex.Fog;
                break;
        }
    }

    private MouseCanvasViewModel GetMouseCanvasOfSelectedTab()
    {
        return SelectedTabIndex switch
        {
            TabIndex.Campaign => CampaignController.MouseCanvas,
            TabIndex.Background => BackgroundController.MouseCanvas,
            TabIndex.Fog => FogController.MouseCanvas,
            TabIndex.Drawing => DrawingController.MouseCanvas,
            TabIndex.Ping => _pingMouseCanvas,
            TabIndex.Ruler => Ruler.MouseCanvas,
            _ => TokenController.MouseCanvas
        };
    }

    private void SettingChanged(object? sender, SettingChangedEventArgs e)
    {
        if (e.SettingName == nameof(Settings.MonitorPosition))
        {
            _mapWindowViewModel.ChangeWindowPosition(_settings.MonitorPosition.X);
        }
        else if (e.SettingName == nameof(Settings.ShowMapWindow))
        {
            if (_settings.ShowMapWindow)
            {
                _windowService.ShowWindow(_mapWindowViewModel);
            }
            else
            {
                _windowService.HideWindow(_mapWindowViewModel);
            }
        }
        else if (e.SettingName == nameof(Settings.Theme))
        {
            ThemeManager.Apply(_settings.Theme);
        }
        else if (e.SettingName == nameof(Settings.Servers))
        {
            ReloadServers();
        }
        else if (e.SettingName == nameof(Settings.IsAutoSaveEnabled))
        {
            if (_settings.IsAutoSaveEnabled)
            {
                if(!_autoSaveTimer.Enabled)
                    _autoSaveTimer.Start();
            }
            else
            {
                _autoSaveTimer.Stop();
            }
        }
    }

    private double CalculateCanvasGridSize()
    {
        var gridSize = (double)BackgroundController.GridSize;
        return gridSize.Map(0.0, Constants.MapSize.Width, 0.0, _canvasSize.Width);
    }

    private void SelectedTabMapChanged()
    {
        switch (SelectedMapTabIndex)
        {
            case TabMapIndex.Map:
                // Not sure if this is smart
                // Rediscorvers the selected tab and sets the Control text depending on the tab.
                SelectedTabChanged(); 
                MapOverview.ClearMap();
                break;
            case TabMapIndex.Overview:
                GenerateMapOverview();
                break;
        }

        ShowOverviewHints();
        UpdateIsCropActive();
    }
     
    private void GenerateMapOverview() 
    { 
        var zoomFactor = BackgroundController.GetZoomFactor();
        var containsBackgroundOverview = false;

        var overviewBitmaps = new List<OverviewBitmap>();
        if (BackgroundController.GetOverviewBitmap(out var backgroundOverview))
        {
            containsBackgroundOverview = true;
            overviewBitmaps.Add(backgroundOverview);
        }
        if (FogController.GetOverviewBitmap(zoomFactor, out var fogOverview))
        {
            overviewBitmaps.Add(fogOverview);
        }
        if (DrawingController.GetOverviewBitmap(zoomFactor, out var drawingOverview))
        {
            overviewBitmaps.Add(drawingOverview);
        }
        if (TokenController.GetOverviewBitmap(zoomFactor, out var tokenOverview))
        {
            overviewBitmaps.Add(tokenOverview);
        }

        MapOverview.CreateOverview(overviewBitmaps, zoomFactor, containsBackgroundOverview, BackgroundController.IsGridShown);
    }

    private void PauseBitmapCreation(bool paused)
    {
        if(paused)
        {
            BackgroundController.PauseBitmapCreation();
            FogController.PauseBitmapCreation();
            DrawingController.PauseBitmapCreation();
            TokenController.PauseBitmapCreation();
        }
        else
        {
            BackgroundController.ResumeBitmapCreation();
            DrawingController.ResumeBitmapCreation();
            TokenController.ResumeBitmapCreation();
            FogController.ResumeBitmapCreation(); // For a move action causes and addition render to the server so placed as last so this is not noticed.
        }
    }

    private void ShowControlHints(string title, List<InfoBlock> hints)
    {
        ControlHintTitle = title;
        ControlHints = hints;
    }

    private void ShowOverviewHints()
    {
        if (SelectedMapTabIndex == TabMapIndex.Overview)
        {
            ShowControlHints("Overview", new List<InfoBlock>
            {
                new(ControlType.LMB, "Hold and drag to move"),
                new(ControlType.Scroll, "Zoom")
            });
        }
    }

    private void ShowDrawingHints()
    {
        ShowControlHints("Draw", new List<InfoBlock>
        {
            new(ControlType.LMB, "Hold and draw"),
            new(ControlType.RMB, "Move the selected shape"),
            new(ControlType.Shift, ControlType.RMB, "Rotate it"),
            new(ControlType.Ctrl, "Hold to show its area")
        });
    }

    private void ShowTokenHints()
    {
        ShowControlHints("Select", new List<InfoBlock>
        {
            new(ControlType.LMB, "Select, or drag a box"),
            new(ControlType.Shift, ControlType.LMB, "Add to selection"),
            new(ControlType.RMB, "Hold to preview, release to move"),
            new(ControlType.Esc, "Cancel move"),
            new(ControlType.Alt, ControlType.RMB, "Toggle fog")
        });
    }

    private void MouseUp(object? sender, MouseButtonDataEventArgs e)
    {
        _pingTimer.Stop();
        PingSize = ((double)Constants.PingSize).Map(0, Constants.MapSize.Width, 0, _canvasSize.Width);
        PingPositionX = e.Position.X - (PingSize / 2);
        PingPositionY = e.Position.Y - (PingSize / 2);
        IsPingVisible = true;

        var mousePosX = e.Position.X.Map(0, _canvasSize.Width, 0, Constants.MapSize.Width);
        var mousePosY = e.Position.Y.Map(0, _canvasSize.Height, 0, Constants.MapSize.Height);

        _mapWindowViewModel.EnablePing(mousePosX, mousePosY);
        _connectionManager.SendMessage(new EnablePingMessage() { X = mousePosX, Y = mousePosY });

        _pingTimer.Start();
    }

    private void PingEnding(object? sender, ElapsedEventArgs e)
    {
        _pingTimer.Stop();
        IsPingVisible = false;
        _mapWindowViewModel.DisablePing();
        _connectionManager.SendMessage(new DisablePingMessage());
    }

    private void PingFromClient(object? sender, PingEventArgs e)
    {
        _pingTimer.Stop();
        PingSize = ((double)Constants.PingSize).Map(0, Constants.MapSize.Width, 0, _canvasSize.Width);
        var canvasMousePosX = e.X.Map(0, Constants.MapSize.Width, 0, _canvasSize.Width);
        var canvasMousePosY = e.Y.Map(0, Constants.MapSize.Height, 0, _canvasSize.Height);

        PingPositionX = canvasMousePosX - (PingSize / 2);
        PingPositionY = canvasMousePosY - (PingSize / 2);
        IsPingVisible = true;

        _mapWindowViewModel.EnablePing(e.X, e.Y);
        _connectionManager.SendMessage(new EnablePingMessage() { X = e.X, Y = e.Y });

        _pingTimer.Start();
    }
}
