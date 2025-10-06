using System;
using System.Collections.Generic;

namespace ConnectFour
{
    public class AIPlayer
    {
        private Random random = new Random();
        private GameBoard board;

        public event EventHandler<GameEventArgs> AIMoveMade;

        public AIPlayer(GameBoard gameBoard)
        {
            board = gameBoard;
        }

        public void MakeMove()
        {
            int bestCol = GetBestMove();
            board.MakeMove(bestCol, GameConstants.AI);
            AIMoveMade?.Invoke(this, new GameEventArgs { Col = bestCol, Player = GameConstants.AI });
        }

        private int GetBestMove()
        {
            for (int col = 0; col < GameConstants.COLS; col++)
            {
                if (board.CanMove(col) && WouldWin(col, GameConstants.AI))
                    return col;
            }

            for (int col = 0; col < GameConstants.COLS; col++)
            {
                if (board.CanMove(col) && WouldWin(col, GameConstants.PLAYER))
                    return col;
            }

            if (board.CanMove(3) && random.Next(100) < 40)
                return 3;

            var available = new List<int>();
            for (int col = 0; col < GameConstants.COLS; col++)
            {
                if (board.CanMove(col))
                    available.Add(col);
            }
            return available[random.Next(available.Count)];
        }

        private bool WouldWin(int col, int player)
        {
            var boardCopy = board.GetBoardCopy();
            int row = -1;
            
            for (int r = GameConstants.ROWS - 1; r >= 0; r--)
            {
                if (boardCopy[r, col] == GameConstants.EMPTY)
                {
                    row = r;
                    boardCopy[r, col] = player;
                    break;
                }
            }

            if (row == -1) return false;
            return CheckWinInBoard(boardCopy, row, col, player);
        }

        private bool CheckWinInBoard(int[,] board, int row, int col, int player)
        {
            return CheckDirectionInBoard(board, row, col, player, 0, 1) ||
                   CheckDirectionInBoard(board, row, col, player, 1, 0) ||
                   CheckDirectionInBoard(board, row, col, player, 1, 1) ||
                   CheckDirectionInBoard(board, row, col, player, 1, -1);
        }

        private bool CheckDirectionInBoard(int[,] board, int row, int col, int player, int dRow, int dCol)
        {
            int count = 1;
            count += CountInDirectionInBoard(board, row, col, player, dRow, dCol);
            count += CountInDirectionInBoard(board, row, col, player, -dRow, -dCol);
            return count >= 4;
        }

        private int CountInDirectionInBoard(int[,] board, int row, int col, int player, int dRow, int dCol)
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
    }
}
