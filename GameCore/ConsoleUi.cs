using ConsoleTables;
using System;

namespace GameCore
{
    internal sealed class ConsoleUi
    {
        public void Say(string text) => Console.WriteLine($"Morty: {text}");

        public int AskInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"Rick: {prompt}");
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v) && v >= min && v <= max) return v;
                Console.WriteLine($"Morty: enter an integer in [{min},{max}].");
            }
        }

        public bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write($"Morty: {prompt}");
                var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s is "y" or "yes") return true;
                if (s is "n" or "no") return false;
                Console.WriteLine("Morty: type 'y' or 'n'.");
            }
        }

        public void PrintStats(Stats st, (double Switch, double Stay) exact)
        {
            Console.WriteLine("\n                  GAME STATS ");
            var t = new ConsoleTable("Game results", "Rick switched", "Rick stayed");
            t.AddRow("Rounds", st.Switched, st.Stayed)
             .AddRow("Wins", st.WinsSwitch, st.WinsStay)
             .AddRow("P (estimate)",
                 st.Switched == 0 ? "?" : (st.WinsSwitch / (double)st.Switched).ToString("0.###"),
                 st.Stayed == 0 ? "?" : (st.WinsStay / (double)st.Stayed).ToString("0.###"))
             .AddRow("P (exact)",
                 exact.Switch.ToString("0.###"),
                 exact.Stay.ToString("0.###"));
            t.Write(Format.Alternative);
        }
    }
}
