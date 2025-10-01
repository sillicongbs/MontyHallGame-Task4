namespace GameCore
{
    internal sealed class Game
    {
        private readonly ConsoleUi _ui;
        private readonly IFairNumberProtocol _fair;
        private readonly Stats _stats;
        private readonly IMorty _morty;
        private readonly int _n;

        public Game(ConsoleUi ui, IFairNumberProtocol fair, Stats stats, IMorty morty, int n)
        { _ui = ui; _fair = fair; _stats = stats; _morty = morty; _n = n; }

        public void Run()
        {
            foreach (var line in _morty.IntroLines(_n)) _ui.Say(line);

            var again = true;
            while (again)
            {
                PlayRound();
                again = _ui.AskYesNo("Do you want to play another round (y/n)? ");
            }

            _ui.Say("Okay… uh, bye!");
            _ui.PrintStats(_stats, _morty.ExactProbabilities(_n));
        }

        private void PlayRound()
        {
            // Morty hides fairly (HMAC1 … reveal later)
            _morty.HidePortalGun(_fair, _n);
            var gunIndex = _morty.GetHiddenBox();

            var ricksFirst = _ui.AskInt($"What’s your guess [0,{_n})? ", 0, _n - 1);

            _ui.Say("Let’s pick which other box stays unopened with your choice (or pretend to).");
            var secondBox = _morty.ChooseSecondBoxToKeep(_n, ricksFirst, gunIndex, _fair);
            _ui.Say($"I’m keeping your box ({ricksFirst}) and box {secondBox}.");

            var switchFlag = _ui.AskInt("Switch (0) or stay (1)? ", 0, 1);
            var final = (switchFlag == 0) ? secondBox : ricksFirst;

            // Reveal the round’s fair numbers & keys
            _fair.RevealAll();

            _ui.Say($"The portal gun is in box {gunIndex}.");
            var win = final == gunIndex;
            _ui.Say(win ? "You WON, Rick!" : "Aww man, you lost, Rick…");

            _stats.RecordRound(switchFlag == 0, win);
        }
    }
}
