using System;

namespace WIFIAssets;

public class Program
{
    public static void Main(string[] args)
    {
        var nets = WifiScanner.Scan();
        Console.WriteLine($"{"SSID",-30} {"BSSID",-20} {"Signal",-8} {"Channel",-8} {"Auth",-15} {"Enc",-15}");

        foreach (var n in nets)
        {
            foreach (var b in n.Bssids)
            {
                Console.WriteLine(
                    $"{n.SSID,-30} {b.Bssid,-20} {b.SignalPercent,-8} {b.Channel,-8} {b.Authentication,-15} {b.Encryption,-15}"
                );
            }
        }
    }
}


