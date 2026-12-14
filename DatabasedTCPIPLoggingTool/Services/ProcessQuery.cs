using System.Management;

namespace TCPIPLoggingWinAPI.Services
{
    public static class ProcessQuery
    {
        /// <summary>
        /// Returns the executable path for a single PID. Runs a full WMI query,
        /// so prefer <see cref="GetAllPaths"/> when resolving many PIDs.
        /// </summary>
        public static string GetPath(string processItem)
        {
            return int.TryParse(processItem, out int pid) && GetAllPaths().TryGetValue(pid, out string? path)
                ? path
                : "";
        }

        /// <summary>
        /// Returns the executable path of every running process, keyed by PID,
        /// using a single WMI query. Processes whose path is not accessible
        /// (e.g. protected system processes without admin rights) are omitted.
        /// </summary>
        public static Dictionary<int, string> GetAllPaths()
        {
            var paths = new Dictionary<int, string>();
            using var searcher = new ManagementObjectSearcher("SELECT ExecutablePath, ProcessId FROM Win32_Process");
            using var results = searcher.Get();
            foreach (ManagementBaseObject process in results)
            {
                using (process)
                {
                    if (process["ExecutablePath"] is string path && process["ProcessId"] is uint pid)
                    {
                        paths[(int)pid] = path;
                    }
                }
            }
            return paths;
        }
    }
}
