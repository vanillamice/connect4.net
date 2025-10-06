using System;

namespace ConnectFour
{
    public class GameBoard
    {
        private int[,] board;
        
        public event EventHandler<GameEventArgs> MoveMade;
        public event EventHandler<GameOverEventArgs> GameOver;

        public GameBoard()
        {
            board = new int[GameConstants.ROWS, GameConstants.COLS];
        }

        public int GetCell(int row, int col)
        {
            return board[row, col];
        }

        public bool MakeMove(int col, int player)
        {
            for (int row = GameConstants.ROWS - 1; row >= 0; row--)
            {
                if (board[row, col] == GameConstants.EMPTY)
                {
                    board[row, col] = player;
                    MoveMade?.Invoke(this, new GameEventArgs { Row = row, Col = col, Player = player });
                    CheckGameOver(row, col, player);
                    return true;
                }
            }
            return false;
        }

        public bool CanMove(int col)
        {
            return board[0, col] == GameConstants.EMPTY;
        }

        private void CheckGameOver(int row, int col, int player)
        {
            if (CheckWin(row, col, player))
            {
                GameOver?.Invoke(this, new GameOverEventArgs { Winner = player, IsDraw = false });
                return;
            }

            if (IsBoardFull())
            {
                GameOver?.Invoke(this, new GameOverEventArgs { Winner = GameConstants.EMPTY, IsDraw = true });
            }
        }

        private bool CheckWin(int row, int col, int player)
        {
            return CheckDirection(row, col, player, 0, 1) ||
                   CheckDirection(row, col, player, 1, 0) ||
                   CheckDirection(row, col, player, 1, 1) ||
                   CheckDirection(row, col, player, 1, -1);
        }

        private bool CheckDirection(int row, int col, int player, int dRow, int dCol)
        {
            int count = 1;
            count += CountInDirection(row, col, player, dRow, dCol);
            count += CountInDirection(row, col, player, -dRow, -dCol);
            return count >= 4;
        }

        private int CountInDirection(int row, int col, int player, int dRow, int dCol)
        {
            int count = 0;
            int r = row + dRow;
            int c = col + dCol;
            
            while (r >= 0 && r < GameConstants.ROWS && c >= 0 && c < GameConstants.COLS && board[r, c] == player)
            {
                count++;
                r += dRow;
                c += dCol;
            }
            return count;
        }

        private bool IsBoardFull()
        {
            for (int col = 0; col < GameConstants.COLS; col++)
            {
                if (board[0, col] == GameConstants.EMPTY)
                    return false;
            }
            return true;
        }

        public void Reset()
        {
            board = new int[GameConstants.ROWS, GameConstants.COLS];
        }

        public int[,] GetBoardCopy()
        {
            return (int[,])board.Clone();
        }
    }
}
