using System.Collections.Generic;

namespace GameCore
{
    public interface IMorty
    {
        string Name { get; }

        IEnumerable<string> IntroLines(int boxCount);

        // Morty hides using the fair protocol.
        void HidePortalGun(IFairNumberProtocol fair, int n);

        // Game reads the hidden index.
        int GetHiddenBox();

        // Decide which other box stays unopened with Rick’s box.
        int ChooseSecondBoxToKeep(int n, int ricksFirstChoice, int gunIndex, IFairNumberProtocol fair);

        // Exact probabilities for this Morty.
        (double Switch, double Stay) ExactProbabilities(int n);
    }
}
