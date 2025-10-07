using System;

namespace WIFIAssets;

public class WifiNetwork (string ssid, List<BssidInfo> bssids)
{
    public string SSID { get; set; } = ssid;
    public List<BssidInfo> Bssids { get; set; } = bssids ?? [];
}
