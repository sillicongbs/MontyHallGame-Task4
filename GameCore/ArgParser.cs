using System;
using System.IO;
using System.Linq;

namespace GameCore
{
    internal sealed class ArgParser
    {
        public int BoxCount { get; }
        public string MortyAssemblyPath { get; }
        public string MortyClassName { get; }

        private ArgParser(int n, string asm, string cls)
        { BoxCount = n; MortyAssemblyPath = asm; MortyClassName = cls; }

        public static ArgParser Parse(string[] args)
        {
            if (args.Length == 1 && (args[0] == "--help" || args[0] == "-h"))
                throw new UserFriendlyException(Usage());

            if (args.Length != 3)
                throw new UserFriendlyException("Wrong number of arguments.\n" + Usage());

            if (!int.TryParse(args[0], out var n) || n < 3)
                throw new UserFriendlyException(
                    "Invalid box count. Provide an integer ≥ 3.\n" +
                    "Example:\n  dotnet run --project GameCore -- 3 ./Morties.Classic.dll Morties.Classic.ClassicMorty");

            var asm = args[1];
            if (!File.Exists(asm))
                throw new UserFriendlyException($"Morty assembly not found: {asm}");

            var cls = args[2];
            if (string.IsNullOrWhiteSpace(cls) || !cls.Contains('.'))
                throw new UserFriendlyException("Morty class must be fully qualified, e.g., Morties.Classic.ClassicMorty");

            return new ArgParser(n, asm, cls);
        }

        private static string Usage() =>
            //"Usage:\n" +
            //"  dotnet run --project GameCore -- <BOXES> <MORTY_DLL> <MORTY_CLASS>\n\n" +
            //"Examples:\n" +
            //"  dotnet run --project GameCore -- 3 ./Morties.Classic/bin/Release/net9.0/Morties.Classic.dll Morties.Classic.ClassicMorty\n" +
            //"  dotnet run --project GameCore -- 3 ./Morties.Lazy/bin/Release/net9.0/Morties.Lazy.dll Morties.Lazy.LazyMorty";
            "Usage:\n" +
            "  dotnet run --project GameCore/GameCore.csproj -- <BOXES>=int>=3 <MORTY_DLL> <MORTY_CLASS>\n" +
            "Example:\n" +
            "  dotnet run --project GameCore/GameCore.csproj -- 3 Morties.Classic/bin/Release/net9.0/Morties.Classic.dll Morties.Classic.ClassicMorty";
    }
}
