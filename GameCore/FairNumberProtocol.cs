using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace GameCore
{
    public interface IFairNumberProtocol
    {
        int GenerateFair(int n, string hmacLabel, string rickPrompt);
        void RevealAll();
    }

    internal sealed class FairNumberProtocol : IFairNumberProtocol
    {
        private readonly ConsoleUi _ui;
        private readonly KeyManager _keys;

        private readonly List<(int n, int morty, byte[] key, byte[] hmac, int rick, int result, string label)> _round
            = new();

        public FairNumberProtocol(ConsoleUi ui, KeyManager keys)
        { _ui = ui; _keys = keys; }

        public int GenerateFair(int n, string hmacLabel, string rickPrompt)
        {
            // 1) fresh 256-bit key
            var key = _keys.GenerateKey(32);

            // 2) Morty’s number in [0..n-1] (uniform, secure)
            //var morty = SecureInt(n);
            var morty = RandomNumberGenerator.GetInt32(n);

            // 3) HMAC-SHA3-256
            var hmac = HmacSha3_256(key, BitConverter.GetBytes(morty));
            _ui.Say($"{hmacLabel}={Utils.ToHex(hmac)}");

            // 4) Rick’s number
            var r = _ui.AskInt(rickPrompt, 0, n - 1);

            // 5) Result
            var result = (morty + r) % n;

            _round.Add((n, morty, key, hmac, r, result, hmacLabel));
            return result;
        }

        public void RevealAll()
        {
            foreach (var x in _round)
            {
                _ui.Say($"Morty value for {x.label}: {x.morty}");
                _ui.Say($"Key for {x.label}: {Utils.ToHex(x.key)}");
                _ui.Say($"Fair = ({x.rick} + {x.morty}) % {x.n} = {x.result}");
            }
            _round.Clear();
        }

        private static byte[] HmacSha3_256(byte[] key, byte[] msg)
        {
            var mac = new HMac(new Sha3Digest(256));
            mac.Init(new Org.BouncyCastle.Crypto.Parameters.KeyParameter(key));
            mac.BlockUpdate(msg, 0, msg.Length);
            var outp = new byte[mac.GetMacSize()];
            mac.DoFinal(outp, 0);
            return outp;
        }
    }
}
