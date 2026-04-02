using System.Text;
using System.Text.RegularExpressions;

namespace ERI
{
    internal static class DynamicConfig
    {
        public static string User { get; set; }
        public static string Pass { get; set; }
        public static int Port { get { return port; } set { } }
        public static string Firma { get; set; }
        public static string Path { get; set; }

        private static int port;

        public static void DynamicConfigurationGo(string[] args)
        {
            Console.WriteLine("Services running in interactive mode.");
            Console.WriteLine();

            if (args.Count() != 0)
            {
                string param = args.ToList().Find(p => p.Contains("User="));
                if (param != string.Empty)
                    User = param.Remove(0, 6);

                param = args.ToList().Find(p => p.Contains("Pass="));
                if (param != string.Empty)
                    Pass = param.Remove(0, 6);

                param = args.ToList().Find(p => p.Contains("Port:"));
                if (param != string.Empty)
                    if (!int.TryParse(param.Remove(0, 6), out port))
                        throw new Exception("Invalid port parameter");

                param = args.ToList().Find(p => p.Contains("Firma="));
                if (param != string.Empty)
                    Firma = param.Remove(0, 7);

                param = args.ToList().Find(p => p.Contains("Path="));
                if (param != string.Empty)
                    Path = param.Remove(0, 6);
            }

            if (User == null)
            {
                Console.WriteLine("User:");
                User = Console.ReadLine();
            }

            if (Pass == null)
            {
                Console.Write("Enter password: ");
                ConsoleKeyInfo key;

                do
                {
                    key = Console.ReadKey(true);

                    // Backspace Should Not Work
                    if (key.Key != ConsoleKey.Backspace)
                    {
                        Pass += key.KeyChar;
                        if (key.Key != ConsoleKey.Enter)
                            Console.Write("");
                    }
                    else
                    {
                        Console.Write("\b");
                    }
                }
                // Stops Receving Keys Once Enter is Pressed
                while (key.Key != ConsoleKey.Enter);
                Pass = Pass.Replace("\r", null);
                Console.WriteLine();
            }
            else if (Pass == "?")
                Pass = null;
            else if (IsBase64String(Pass))
            {
                Pass = ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(Pass)).Remove(0, 1);
            }

            if (Port == 0)
            {
                bool goOn = true;
                do
                {
                    Console.WriteLine("Port:");
                    string p = Console.ReadLine();
                    if (int.TryParse(p, out port))
                        goOn = false;
                    else
                        Console.WriteLine("Port invalid");
                } while (goOn);
                Console.WriteLine();
            }

            if (Firma == null)
            {
                Console.WriteLine("Firma:");
                Firma = Console.ReadLine();
            }

            if (Path == null)
            {
                Console.WriteLine("Path:");
                Path = Console.ReadLine();
            }
        }

        public static bool IsBase64String(this string s)
        {
            s = s.Trim();
            return (s.Length % 4 == 0) && Regex.IsMatch(s, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);

        }
    }
}
