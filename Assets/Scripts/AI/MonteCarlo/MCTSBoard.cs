using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
   
    public abstract class MCTSBoard
    {
        public const int StateIdInProgress = -1;
        public const int StateIdDraw = 0;
        public const int StateIdP1 = 1;
        public const int StateIdP2 = 2;

        public Position lastMove = new Position(-1, -1);


        public abstract void PerformMove(int player, Position p);
        public abstract int[][] GetBoardValues();
        public abstract int CheckStatus();
        public abstract List<Position> GetEmptyPositions();
        public abstract MCTSBoard GetClone();
        public abstract void PrintBoard();


        public abstract MCTSBoard CreateBoard();
       // public abstract MCTSBoard CreateBoard(int[][] values);

        public MCTSBoard()
        {
        }
        public MCTSBoard(MCTSBoard board) { }
        public MCTSBoard(int[][] boardValues) : this()
        {
        }
        

    }

   
}