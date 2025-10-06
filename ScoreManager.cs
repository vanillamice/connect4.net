using System;

namespace ConnectFour
{
    public class ScoreManager
    {
        public int PlayerScore { get; private set; }
        public int AIScore { get; private set; }
        public int Draws { get; private set; }

        public event EventHandler<ScoreChangedEventArgs> ScoreChanged;

        public void AddWin(int player)
        {
            if (player == GameConstants.PLAYER)
                PlayerScore++;
            else if (player == GameConstants.AI)
                AIScore++;
            
            RaiseScoreChanged();
        }

        public void AddDraw()
        {
            Draws++;
            RaiseScoreChanged();
        }

        public void Reset()
        {
            PlayerScore = 0;
            AIScore = 0;
            Draws = 0;
            RaiseScoreChanged();
        }

        private void RaiseScoreChanged()
        {
            ScoreChanged?.Invoke(this, new ScoreChangedEventArgs
            {
                PlayerScore = PlayerScore,
                AIScore = AIScore,
                Draws = Draws
            });
        }
    }
}
