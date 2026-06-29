using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BoxAverageTracker
{
    public static class LogFileReader
    {
        private static long lastPos = 0;

        private static readonly Dictionary<string, Action<string[]>> B2OPEvents = new Dictionary<string, Action<string[]>>
        {
            { "InitB2OP;", OnInit },
            { "ShutdownGame:", OnShutdown },
            { "L;", OnLoadout },
            { "B;", OnPickup },
            { "O;", OnBoxHit }
        };

        public static event Action<string[]> InitReceived;
        public static event Action ShutdownReceived;
        public static event Action<string[]> BoxHitReceived;
        public static event Action<string[]> LoadoutReceived;
        public static event Action<string[]> PickupReceived;

        public static void Start()
        {
            Task.Run(() => WatchLogFile());
        }

        private static void WatchLogFile()
        {
            string path = GetLogFilePath();

            while (true)
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine("logfile did not exist: " + path);
                    Thread.Sleep(500);
                    continue;
                }

                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sr = new StreamReader(fs))
                {
                    if (lastPos == 0)
                    {
                        lastPos = fs.Length;
                        fs.Seek(lastPos, SeekOrigin.Begin);
                    }
                    else
                    {
                        fs.Seek(lastPos, SeekOrigin.Begin);
                    }

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        lastPos = fs.Position;
                        ParseLine(line);
                    }
                }

                Thread.Sleep(50);
            }
        }

        private static void ParseLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            line = line.TrimStart();
            int spaceIndex = line.IndexOf(' ');
            if (spaceIndex < 0)
            {
                return;
            }

            string evt = line.Substring(spaceIndex + 1);
            foreach (var registeredEvent in B2OPEvents)
            {
                if (!evt.StartsWith(registeredEvent.Key))
                {
                    continue;
                }

                string[] eventArgs = evt.Split(';');
                Console.WriteLine(string.Join(",", eventArgs));

                try
                {
                    registeredEvent.Value(eventArgs);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }

                break;
            }
        }

        private static void OnInit(string[] args)
        {
            InitReceived(args);
        }

        private static void OnShutdown(string[] args)
        {
            ShutdownReceived();
        }

        private static void OnBoxHit(string[] args)
        {
            BoxHitReceived(args);
        }

        private static void OnLoadout(string[] args)
        {
            LoadoutReceived(args);
        }

        private static void OnPickup(string[] args)
        {
            PickupReceived(args);
        }

        public static string GetPlutoniumFolder()
        {
            if (BoxTracker.BlackOpsProcess == null)
            {
                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return localAppData + "\\Plutonium";
            }

            string binaryPath = BoxTracker.BlackOpsProcess?.MainModule.FileName;
            string binaryFolder = Path.GetDirectoryName(binaryPath);
            string plutoFolder = Directory.GetParent(binaryFolder).FullName;
            return plutoFolder;
        }

        public static string GetLogFilePath()
        {
            string plutoFolder = GetPlutoniumFolder();
            return plutoFolder + "\\storage\\t6\\main\\client_zm.log";
        }
    }
}