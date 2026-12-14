using System.Net;
using System.Net.NetworkInformation;
using TCPIPLoggingWinAPI.WindowsAPI;

namespace TCPIPLoggingWinAPI.Services
{
    public static class TransferDirection
    {
        public const string Loopback = "Loopback Address";
        public const string Incoming = "in";
        public const string Outgoing = "out";

        /// <summary>
        /// Determines the direction of a TCP connection. Fetches the active
        /// listeners on every call; use the overload with <paramref name="listenerPorts"/>
        /// when classifying many connections.
        /// </summary>
        public static string GetDirection(MIB_TCP_STATE tcpState, int localPort, IPAddress remoteAddress)
        {
            return GetDirection(tcpState, localPort, remoteAddress, GetListenerPorts());
        }

        /// <summary>
        /// Determines the direction of a TCP connection: an established connection
        /// on a local listening port was accepted (in), everything else was initiated
        /// locally (out). Listening sockets have no peer and therefore no direction.
        /// </summary>
        public static string GetDirection(MIB_TCP_STATE tcpState, int localPort, IPAddress remoteAddress, IReadOnlySet<int> listenerPorts)
        {
            if (tcpState == MIB_TCP_STATE.Listen)
            {
                return string.Empty;
            }

            if (IPAddress.IsLoopback(remoteAddress))
            {
                return Loopback;
            }

            return tcpState == MIB_TCP_STATE.Established && listenerPorts.Contains(localPort)
                ? Incoming
                : Outgoing;
        }

        /// <summary>
        /// Returns the ports of all active local TCP listeners (IPv4 and IPv6).
        /// </summary>
        public static IReadOnlySet<int> GetListenerPorts()
        {
            return IPGlobalProperties.GetIPGlobalProperties()
                                     .GetActiveTcpListeners()
                                     .Select(endpoint => endpoint.Port)
                                     .ToHashSet();
        }
    }
}
