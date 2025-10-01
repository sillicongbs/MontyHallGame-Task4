using GameCore;

namespace Morties.Lazy
{
    public sealed class LazyMorty : MortyBase
    {
        public override string Name => "LazyMorty";

        public override int ChooseSecondBoxToKeep(int n, int ricksFirstChoice, int gunIndex, IFairNumberProtocol fair)
        {
            // No RNG. Always keep Rick’s box + the lowest-index other box,
            // but NEVER remove the gun box.
            //if (ricksFirstChoice != gunIndex) return gunIndex; // ensure gun box stays

            //// Rick guessed right → pick the lowest index ≠ Rick’s
            //for (int i = 0; i < n; i++)
            //    if (i != ricksFirstChoice) return i;

            //return (ricksFirstChoice + 1) % n; // fallback
            if (ricksFirstChoice != gunIndex) return gunIndex;  // guessed wrong → keep gun
               return (ricksFirstChoice == 0) ? 1 : 0;             // guessed right → lowest other
        }

        public override (double Switch, double Stay) ExactProbabilities(int n)
            => ((n - 1.0) / n, 1.0 / n);
    }
}
