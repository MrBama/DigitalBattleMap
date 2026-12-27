using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.ViewModels;

/// <summary>
/// A server in the server menu of the main window.
/// </summary>
public class ServerListItemViewModel : PropertyHandler
{
    public ServerListItemViewModel(Server server)
    {
        Server = server;
    }

    public Server Server { get; }
    public string Name => Server.Name;
    public string Address => Server.Address;
    public bool IsConnected { get => Get<bool>(); private set => Set(value); }
    public bool IsButtonEnabled { get => Get<bool>(); private set => Set(value); }
    public string ButtonText { get => Get<string>(); private set => Set(value); }

    /// <param name="currentServer">The server the connection state applies to.</param>
    public void Update(Server? currentServer, ServerConnectionState state)
    {
        var currentState = Server == currentServer ? state : ServerConnectionState.Disconnected;

        IsConnected = currentState == ServerConnectionState.Connected;
        // Wait until the connection is made or closed before allowing another action
        IsButtonEnabled = state is ServerConnectionState.Connected or ServerConnectionState.Disconnected;
        ButtonText = currentState switch
        {
            ServerConnectionState.Connecting => "Connecting…",
            ServerConnectionState.Connected => "Disconnect",
            ServerConnectionState.Disconnecting => "Disconnecting…",
            _ => "Connect"
        };
    }
}
