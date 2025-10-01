using System;

namespace GameCore
{
    internal static class Program
    {
        static int Main(string[] args)
        {
            try
            {
                var parsed = ArgParser.Parse(args);
                var morty = MortyLoader.Load(parsed.MortyAssemblyPath, parsed.MortyClassName);

                var ui = new ConsoleUi();
                var keys = new KeyManager();
                var fair = new FairNumberProtocol(ui, keys);
                var stats = new Stats();

                var game = new Game(ui, fair, stats, morty, parsed.BoxCount);
                game.Run();
                return 0;
            }
            catch (UserFriendlyException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 2;
            }
            catch
            {
                Console.Error.WriteLine("Unexpected error. Run with --help for usage and examples.");
                return 1;
            }
        }
    }
}
