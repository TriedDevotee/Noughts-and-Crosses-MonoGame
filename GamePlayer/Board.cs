using System;
using Noughts_and_crosses_visual_representation;

namespace Noughts_and_crosses_visual_representation
{
    public class GamePiece
    {
        private int pieceID;
        private bool nought;

        public GamePiece(int p, bool t)
        {
            pieceID = p;
            nought = t;
        }

        public bool getType()
        {
            bool T = nought;
            return T;
        }
    }
    public class Board
    {
        private GamePiece[,] board;
        public Board()
        {
            board = new GamePiece[3, 3];
        }

        public bool IsWin()
        {
            for (int x = 0; x < 3; x++)
            {
                if (board[x, 0] != null && board[x, 1] != null && board[x, 2] != null)
                {
                    if (board[x, 0].getType() == board[x, 1].getType()
                    && board[x, 0].getType() == board[x, 2].getType()) return true;
                }
            }
            for (int y = 0; y < 3; y++)
            {
                if (board[0, y] != null && board[1, y] != null && board[2, y] != null)
                {
                    if (board[0, y].getType() == board[1, y].getType()
                    && board[0, y].getType() == board[2, y].getType()) return true;
                }
            }
            if (board[0, 0] != null && board[1, 1] != null && board[2, 2] != null)
            {
                if (board[0, 0].getType() == board[1, 1].getType()
                    && board[0, 0].getType() == board[2, 2].getType()) return true;
            }
            if (board[2, 0] != null && board[1, 1] != null && board[0, 2] != null)
            {
                if (board[0, 2].getType() == board[1, 1].getType()
                    && board[0, 2].getType() == board[2, 0].getType()) return true;
            }
            return false;
        }

        private bool IsSquareFree(int x, int y)
        {
            if (board[x, y] == null) return true;
            return false;
        }

        public bool AddPieceToBoard(bool nought, int x, int y)
        {
            if (IsSquareFree(x, y)) { board[x, y] = new GamePiece(3 * x + y, nought); return true; }
            return false;
        }

        public GamePiece[,] GetBoard()
        {
            GamePiece[,] b = board;
            return b;
        }
    }
}