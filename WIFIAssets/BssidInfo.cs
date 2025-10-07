using System;

namespace WIFIAssets;

public class BssidInfo(string bssid)
{
    public string Bssid { get; set; } = bssid;
    public int SignalPercent { get; set; }
    public int Channel { get; set; }
    public string? Authentication { get; set; }
    public string? Encryption { get; set; }
}
