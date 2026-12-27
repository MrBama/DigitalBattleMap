using System;

namespace DigitalBattleMap.DataClasses;

public class Server
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";

    /// <summary>
    /// Converts user input such as "192.168.1.20:5000" to an address that can be used to connect.
    /// </summary>
    public static bool TryParseAddress(string? input, out string address)
    {
        address = (input ?? "").Trim().TrimEnd('/');
        if (address == "")
        {
            return false;
        }

        if (!address.Contains("://"))
        {
            address = $"http://{address}";
        }

        return Uri.TryCreate(address, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
