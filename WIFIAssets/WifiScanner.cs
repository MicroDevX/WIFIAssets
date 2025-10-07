using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace WIFIAssets;

public static partial class WifiScanner
{
    private static string output = "";
    public static List<WifiNetwork> Scan()
    {
        var psi = new ProcessStartInfo
        {
            FileName = "netsh",
            Arguments = "wlan show networks mode=bssid",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var p = Process.Start(psi);
        if (p is not null)
        {
            output = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
        }

        var networks = new List<WifiNetwork>();
       

        var ssidRegex = SSIDRegex();
        var bssidRegex = BSSIDRegex();
        var signalRegex = SignalRegex();
        var channelRegex = ChannelRegex();
        var authRegex = AuthRegex();
        var encRegex = EncRegex();

        var lines = output.Split(["\r\n", "\n"], StringSplitOptions.None);
        BssidInfo? currentBssid = null;

        WifiNetwork? current = null;
        foreach (var line in lines)
        {
            var mSsid = ssidRegex.Match(line);
            if (mSsid.Success)
            {
                current = new(mSsid.Groups[1].Value.Trim(), []);
                networks.Add(current);
                currentBssid = null;
                continue;
            }

            if (current == null) continue;

            var mBssid = bssidRegex.Match(line);
            if (mBssid.Success)
            {
                currentBssid = new(mBssid.Groups[1].Value.Trim());
                current.Bssids.Add(currentBssid);
                continue;
            }

            if (currentBssid != null)
            {
                var mSig = signalRegex.Match(line);
                if (mSig.Success) { currentBssid.SignalPercent = int.Parse(mSig.Groups[1].Value); continue; }

                var mCh = channelRegex.Match(line);
                if (mCh.Success) { currentBssid.Channel = int.Parse(mCh.Groups[1].Value); continue; }

                var mAuth = authRegex.Match(line);
                if (mAuth.Success) { currentBssid.Authentication = mAuth.Groups[1].Value.Trim(); continue; }

                var mEnc = encRegex.Match(line);
                if (mEnc.Success) { currentBssid.Encryption = mEnc.Groups[1].Value.Trim(); continue; }
            }
        }

        return networks;
    }
    #region Regexes
    [GeneratedRegex(@"^SSID\s+\d+\s+:\s+(.*)$", RegexOptions.Multiline)]
    private static partial Regex SSIDRegex();
    [GeneratedRegex(@"^\s*BSSID\s+\d+\s+:\s+([0-9A-Fa-f:]+)$", RegexOptions.Multiline)]
    private static partial Regex BSSIDRegex();
    [GeneratedRegex(@"^\s*Signal\s+:\s+(\d+)%$", RegexOptions.Multiline)]
    private static partial Regex SignalRegex();
    [GeneratedRegex(@"^\s*Channel\s+:\s+(\d+)$", RegexOptions.Multiline)]
    private static partial Regex ChannelRegex();
    [GeneratedRegex(@"^\s*Authentication\s+:\s+(.*)$", RegexOptions.Multiline)]
    private static partial Regex AuthRegex();
    [GeneratedRegex(@"^\s*Encryption\s+:\s+(.*)$", RegexOptions.Multiline)]
    private static partial Regex EncRegex();
    #endregion
}
