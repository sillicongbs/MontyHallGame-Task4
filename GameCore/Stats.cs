namespace GameCore
{
    internal sealed class Stats
    {
        public int Rounds { get; private set; }
        public int Switched { get; private set; }
        public int Stayed => Rounds - Switched;
        public int WinsSwitch { get; private set; }
        public int WinsStay { get; private set; }

        public void RecordRound(bool switched, bool win)
        {
            Rounds++;
            if (switched) { Switched++; if (win) WinsSwitch++; }
            else { if (win) WinsStay++; }
        }
    }
}
