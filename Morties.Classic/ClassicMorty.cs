using GameCore;

namespace Morties.Classic
{
    public sealed class ClassicMorty : MortyBase
    {
        public override string Name => "ClassicMorty";

        public override int ChooseSecondBoxToKeep(int n, int ricksFirstChoice, int gunIndex, IFairNumberProtocol fair)
        {
            // Always generate a second fair number for "show"
            var v = fair.GenerateFair(n - 1, "HMAC2",
                $"enter your number [0,{n - 1}) for the second gen: ");

            // Map value in [0..n-2] to an actual box index ≠ Rick's
            int MapExcludingRick(int x) => x >= ricksFirstChoice ? x + 1 : x;
            // NEVER eliminate the gun box.
            if (ricksFirstChoice != gunIndex) return gunIndex;  // Rick guessed wrong → keep gun box
            return MapExcludingRick(v);
        }

        public override (double Switch, double Stay) ExactProbabilities(int n)
            => ((n - 1.0) / n, 1.0 / n);
    }
}
