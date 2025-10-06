using System;

namespace ConnectFour
{
    public class GameEventArgs : EventArgs
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public int Player { get; set; }
    }

    public class GameOverEventArgs : EventArgs
    {
        public int Winner { get; set; }
        public bool IsDraw { get; set; }
    }

    public class ScoreChangedEventArgs : EventArgs
    {
        public int PlayerScore { get; set; }
        public int AIScore { get; set; }
        public int Draws { get; set; }
    }
}
