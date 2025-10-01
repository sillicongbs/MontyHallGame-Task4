using System.Text;

namespace GameCore
{
    internal static class Utils
    {
        public static string ToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) sb.Append(b.ToString("X2"));
            return sb.ToString();
        }
    }

    internal sealed class UserFriendlyException : System.Exception
    {
        public UserFriendlyException(string message) : base(message) { }
    }
}
