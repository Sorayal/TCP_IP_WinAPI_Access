using System.Diagnostics;
using System.Net;
using TCPIPLoggingWinAPI.Entities;
using TCPIPLoggingWinAPI.WindowsAPI;

namespace TCPIPLoggingWinAPI.Services
{
    /// <summary>
    /// Captures all current TCP and UDP endpoints (IPv4 and IPv6) and maps them
    /// to <see cref="NetworkConnection"/> objects. Process names, paths and
    /// listener ports are looked up once per snapshot, not once per row.
    /// </summary>
    public static class ConnectionSnapshot
    {
        public static List<NetworkConnection> Capture()
        {
            var timestamp = DateTime.Now;
            var names = GetProcessNames();
            var paths = ProcessQuery.GetAllPaths();
            var listenerPorts = TransferDirection.GetListenerPorts();

            NetworkConnection Create(string protocol, uint pid, IPAddress localAddress, int localPort)
            {
                int processId = (int)pid;
                return new NetworkConnection
                {
                    Protocol = protocol,
                    LocalAddress = localAddress.ToString(),
                    LocalPort = localPort,
                    ProcessId = processId,
                    ProcessName = names.GetValueOrDefault(processId, string.Empty),
                    ProcessPath = paths.GetValueOrDefault(processId, string.Empty),
                    Timestamp = timestamp
                };
            }

            NetworkConnection CreateTcp(string protocol, uint pid, IPAddress localAddress, int localPort,
                                        IPAddress remoteAddress, int remotePort, MIB_TCP_STATE state)
            {
                var connection = Create(protocol, pid, localAddress, localPort);
                connection.RemoteAddress = remoteAddress.ToString();
                connection.RemotePort = remotePort;
                connection.State = state.ToString();
                connection.Direction = TransferDirection.GetDirection(state, localPort, remoteAddress, listenerPorts);
                return connection;
            }

            var connections = new List<NetworkConnection>();

            connections.AddRange(ExtTcpTable.GetAllTCPConnections().Select(row =>
                CreateTcp("TCP", row.owningPid, row.LocalAddress, row.LocalPort, row.RemoteAddress, row.RemotePort, row.State)));

            connections.AddRange(ExtTcpTable.GetAllTCPv6Connections().Select(row =>
                CreateTcp("TCP6", row.owningPid, row.LocalAddress, row.LocalPort, row.RemoteAddress, row.RemotePort, row.State)));

            connections.AddRange(ExtUdpTable.GetAllUDPConnections().Select(row =>
                Create("UDP", row.owningPid, row.LocalAddress, row.LocalPort)));

            connections.AddRange(ExtUdpTable.GetAllUDPv6Connections().Select(row =>
                Create("UDP6", row.owningPid, row.LocalAddress, row.LocalPort)));

            return connections;
        }

        private static Dictionary<int, string> GetProcessNames()
        {
            var names = new Dictionary<int, string>();
            foreach (var process in Process.GetProcesses())
            {
                using (process)
                {
                    names[process.Id] = process.ProcessName;
                }
            }
            return names;
        }
    }
}
