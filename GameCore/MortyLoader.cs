using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace GameCore
{
    internal static class MortyLoader
    {
        public static IMorty Load(string asmPath, string className)
        {
            try
            {
                var asm = Assembly.LoadFrom(Path.GetFullPath(asmPath));
                var type = asm.GetTypes().FirstOrDefault(t => t.FullName == className);
                if (type == null)
                    throw new UserFriendlyException($"Morty type '{className}' not found in '{asmPath}'.");

                if (!typeof(IMorty).IsAssignableFrom(type))
                    throw new UserFriendlyException($"Type '{className}' does not implement IMorty.");

                return (IMorty)Activator.CreateInstance(type)!;
            }
            //catch (BadImageFormatException)
            //{
            //    throw new UserFriendlyException("Morty DLL is invalid or targets another runtime.");
            //}
            catch (Exception)
            {
                throw new UserFriendlyException("Cannot load Morty. Check DLL path, class name, and target framework.");
            }
        }
    }
}
