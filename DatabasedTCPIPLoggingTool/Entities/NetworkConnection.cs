namespace TCPIPLoggingWinAPI.Entities;

public class NetworkConnection
{
    public string Protocol { get; set; } = string.Empty; // TCP, TCP6, UDP or UDP6
    public string LocalAddress { get; set; } = string.Empty;
    public int LocalPort { get; set; }
    public string RemoteAddress { get; set; } = string.Empty; // empty for UDP
    public int RemotePort { get; set; } // 0 for UDP
    public string State { get; set; } = string.Empty; // empty for UDP
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessPath { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty; // in / out / loopback, empty for UDP
    public DateTime Timestamp { get; set; }
}
