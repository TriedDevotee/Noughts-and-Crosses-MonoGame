using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
namespace Noughts_and_crosses_visual_representation
{
    public class AIinstance
    {
        Board board;
        GamePiece[] currentBoard;

        public AIinstance(Board b)
        {
            board = b;
            currentBoard = extractCurrentBoard();
        }

        public GamePiece[] extractCurrentBoard()
        {
            GamePiece[,] holdBoard = board.GetBoard();
            GamePiece[] pieces = new GamePiece[9];
            for (int i = 0; i < 9; i++)
            {
                pieces[i] = holdBoard[i % 3, i / 3];
            }
            return pieces;
        }

        public List<int> getFreeIndexes(GamePiece[] board)
        {
            List<int> indexes = new List<int>();
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == null)
                {
                    indexes.Add(i);
                }
            }
            return indexes;
        }

        public bool checkForWin(GamePiece[] newBoard, bool playerType)
        {
            for (int i = 0; i < 3; i++)
            {
                if (newBoard[i] != null && newBoard[i + 3] != null && newBoard[i + 6] != null)
                {
                    if (newBoard[i].getType() == newBoard[i + 3].getType() && newBoard[i].getType() == newBoard[i + 6].getType() && newBoard[i].getType() == playerType) return true;
                }
                if (newBoard[3 * i] != null && newBoard[3 * i + 1] != null && newBoard[3 * i + 2] != null)
                {
                    if (newBoard[3 * i].getType() == newBoard[3 * i + 1].getType() && newBoard[3 * i].getType() == newBoard[3 * i + 2].getType() && newBoard[3 * i].getType() == playerType) return true;
                }
            }
            if (newBoard[0] != null && newBoard[4] != null && newBoard[8] != null)
            {
                if (newBoard[0].getType() == newBoard[4].getType() && newBoard[4].getType() == newBoard[8].getType() && newBoard[4].getType() == playerType) return true;
            }
            if (newBoard[2] != null && newBoard[4] != null && newBoard[6] != null)
            {
                if (newBoard[2].getType() == newBoard[4].getType() && newBoard[4].getType() == newBoard[6].getType() && newBoard[4].getType() == playerType) return true;
            }

            return false;
        }

        public int MiniMax(GamePiece[] newBoard, bool turn)
        {

            List<int> frees = getFreeIndexes(newBoard);

            if (checkForWin(newBoard, !turn)) return turn ? 10 : -10;
            if (frees.Count == 0) { return 0; }

            int bestScore = turn ? int.MaxValue : int.MinValue;

            foreach (int index in frees)
            {
                newBoard[index] = new GamePiece(index, turn);
                int score = MiniMax(newBoard, !turn) - 1;
                newBoard[index] = null;

                if (turn)
                {
                    bestScore = Math.Min(score, bestScore);
                }
                else
                {
                    bestScore = Math.Max(score, bestScore);
                }
            }
            return bestScore;
        }
        public int GetBestMove(GamePiece[] board, bool turn)
        {
            List<int> freeSpots = getFreeIndexes(board);
            int bestMove = -1;
            int bestScore = int.MinValue;
            if (freeSpots.Count == 0)
            {
                Console.WriteLine("No free spots left! Board is full.");
                return -1;
            }
            foreach (int index in freeSpots)
            {
                board[index] = new GamePiece(index, turn);
                int score = MiniMax(board, !turn) + 1;
                //if (index % 2 == 1) score += 1;
                board[index] = null;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = index;
                }
            }
            Console.WriteLine(bestMove);
            return bestMove;
        }

    }
}