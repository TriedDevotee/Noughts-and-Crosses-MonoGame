using System;
using System.Security.Authentication.ExtendedProtection;
using Microsoft.Xna.Framework;
using Noughts_and_crosses_visual_representation;
namespace Noughts_and_crosses_visual_representation
{
    public class GamePlayer{
        public bool AIfirst, ended;
        public Board game;
        public AIinstance instance;

        public GamePlayer()
        {
            AIfirst = true;
            game = new Board();
            instance = new AIinstance(game);
            ended = game.IsWin();

        }
        public GamePiece[,] DoGameTick(bool playerTurn, int x, int y)
        {
            if (!game.IsWin())
            {

                if (playerTurn)
                {
                    game.AddPieceToBoard(true, x, y);
                }
                else
                {

                    if (AIfirst)
                    {
                        Random randint = new Random();
                        int num1 = randint.Next(0, 3);
                        int num2 = randint.Next(0, 3);
                        game.AddPieceToBoard(false, num1, num2);
                        AIfirst = false;
                    }
                    else
                    {
                        int rawMove = instance.GetBestMove(instance.extractCurrentBoard(), false);
                        if (rawMove != -1) game.AddPieceToBoard(false, rawMove % 3, rawMove / 3);
                    }
                }
                
                
            }

            return game.GetBoard();
        }
    }
}