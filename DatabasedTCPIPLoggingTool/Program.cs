using TCPIPLoggingWinAPI.Entities;
using TCPIPLoggingWinAPI.Services;

namespace TCPIPLoggingWinAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<NetworkConnection> connections = ConnectionSnapshot.Capture();

            PrintTable(connections);
            PrintSummary(connections);

            Console.ReadLine();
            //Endpoint to attach an application to call and to process the results
        }

        private static void PrintTable(IEnumerable<NetworkConnection> connections)
        {
            const string format = "{0,-5} {1,-47} {2,-47} {3,-12} {4,-17} {5,7}  {6}";

            Console.WriteLine(format, "Proto", "Local", "Remote", "State", "Direction", "PID", "Process");
            Console.WriteLine(new string('-', 150));

            foreach (var c in connections)
            {
                string remote = c.RemoteAddress.Length == 0 ? "*:*" : $"{c.RemoteAddress}:{c.RemotePort}";
                Console.WriteLine(format,
                                  c.Protocol,
                                  $"{c.LocalAddress}:{c.LocalPort}",
                                  remote,
                                  c.State,
                                  c.Direction,
                                  c.ProcessId,
                                  c.ProcessName);
            }
        }

        private static void PrintSummary(IReadOnlyCollection<NetworkConnection> connections)
        {
            Console.WriteLine();
            Console.WriteLine($"Snapshot {connections.FirstOrDefault()?.Timestamp:yyyy-MM-dd HH:mm:ss}, {connections.Count} entries:");
            foreach (var group in connections.GroupBy(c => c.Protocol))
            {
                Console.WriteLine($"  {group.Key,-5} {group.Count()}");
            }
        }
    }
}
