namespace GameCore
{
    public abstract class MortyBase : IMorty
    {
        protected int HiddenBox { get; private set; }
        public abstract string Name { get; }

        public virtual System.Collections.Generic.IEnumerable<string> IntroLines(int boxCount)
        {
            yield return $"I’ll hide your portal gun in one of the {boxCount} boxes.";
        }

        public virtual void HidePortalGun(IFairNumberProtocol fair, int n)
        {
            HiddenBox = fair.GenerateFair(n, "HMAC1",
                $"enter your number [0,{n}) so you don’t claim I cheated: ");
        }

        public int GetHiddenBox() => HiddenBox;

        public abstract int ChooseSecondBoxToKeep(int n, int ricksFirstChoice, int gunIndex, IFairNumberProtocol fair);

        public abstract (double Switch, double Stay) ExactProbabilities(int n);
    }
}
