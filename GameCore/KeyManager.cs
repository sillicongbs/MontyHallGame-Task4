using System.Security.Cryptography;

namespace GameCore
{
    internal sealed class KeyManager
    {
        public byte[] GenerateKey(int sizeBytes)
        {
            var k = new byte[sizeBytes];
            RandomNumberGenerator.Fill(k);
            return k;
        }
    }
}
