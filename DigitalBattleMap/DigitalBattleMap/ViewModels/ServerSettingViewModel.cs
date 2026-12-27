using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using System;

namespace DigitalBattleMap.ViewModels;

/// <summary>
/// A server that can be edited in the settings window.
/// </summary>
public class ServerSettingViewModel : PropertyHandler
{
    private readonly Action _save;

    public ServerSettingViewModel(Server server, Action save)
    {
        Server = server;
        _save = save;
    }

    public Server Server { get; }

    public string Name
    {
        get => Server.Name;
        set
        {
            Server.Name = string.IsNullOrWhiteSpace(value) ? Server.Address : value.Trim();
            _save();
            NotifyPropertyChange();
        }
    }

    public string Address
    {
        get => Server.Address;
        set
        {
            // An invalid address is reverted to the previous one
            if (Server.TryParseAddress(value, out var address))
            {
                Server.Address = address;
                _save();
            }
            NotifyPropertyChange();
        }
    }
}
