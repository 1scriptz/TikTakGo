using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace UltimateTicTacToe
{
    /// <summary>
    /// Representation of the game board that is compatible with MCTS
    /// </summary>
    public class OldBoard 
    {

        /// <summary>
        /// The values of the board slots
        /// </summary>
        int[][] boardValues;
        /// <summary>
        /// Total number of moves that have been made so far
        /// </summary>
        int totalMoves;
        

        public OldBoard()
        {
            boardValues = new int[3][];
            for (int i = 0; i < 3; i++)
            {
                boardValues[i] = new int[3];
            }
        }


        public OldBoard(int[][] values) : this()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    boardValues[i][j] = values[i][j];
                }
            }
        }

        public void PrintBoard()
        {
            int size = 3;
            string board = "";
            for (int i = 2; i >= 0; i--)
            {
                for (int j = 0; j < size; j++)
                {
                    board += (boardValues[i][j] + " ");
                }
                board += "\n";
            }
            Debug.LogError(board);
        }
        /*  public Board(int boardSize)
          {
              boardValues = new int[boardSize, boardSize];
          }*/

        public OldBoard(OldBoard board)
        {
            int boardLength = board.GetBoardValues().Length;
            this.boardValues = new int[boardLength][];
            for (int i = 0; i < boardLength; i++)
            {
                this.boardValues[i] = new int[boardLength];
            }
            int[][] boardValues = board.GetBoardValues();
            int n = boardValues.Length;
            for (int i = 0; i < n; i++)
            {
                int m = boardValues[i].Length;
                for (int j = 0; j < m; j++)
                {
                    this.boardValues[i][j] = boardValues[i][j];
                }
            }
        }

        Position lastMove = new Position(-1, -1);

        public Position GetLastMove()
        {
            return lastMove;
        }
        
        public void PerformMove(int player, Position p)
        {
            this.totalMoves++;
            lastMove = new Position(p.x, p.y);            
            boardValues[p.x][p.y] = player;
        }

        public int[][] GetBoardValues()
        {
            return boardValues;
        }

        public int CheckStatus()
        {
            int boardSize = boardValues.Length;
            int maxIndex = boardSize - 1;
            int[] diag1 = new int[boardSize];
            int[] diag2 = new int[boardSize];

            for (int i = 0; i < boardSize; i++)
            {
                int[] row = boardValues[i];
                int[] col = new int[boardSize];
                for (int j = 0; j < boardSize; j++)
                {
                    col[j] = boardValues[j][i];
                }

                int checkRowForWin = CheckForWin(row);
                if (checkRowForWin != 0)
                    return checkRowForWin;

                int checkColForWin = CheckForWin(col);
                if (checkColForWin != 0)
                    return checkColForWin;

                diag1[i] = boardValues[i][i];
                diag2[i] = boardValues[maxIndex - i][i];
            }

            int checkDia1gForWin = CheckForWin(diag1);
            if (checkDia1gForWin != 0)
                return checkDia1gForWin;

            int checkDiag2ForWin = CheckForWin(diag2);
            if (checkDiag2ForWin != 0)
                return checkDiag2ForWin;

            if (GetEmptyPositions().Count > 0)
                return MCTSBoard.StateIdInProgress;
            else
                return MCTSBoard.StateIdDraw;
        }

        private int CheckForWin(int[] row)
        {
            bool isEqual = true;
            int size = row.Length;
            int previous = row[0];
            for (int i = 0; i < size; i++)
            {
                if (previous != row[i])
                {
                    isEqual = false;
                    break;
                }
                previous = row[i];
            }
            if (isEqual)
                return previous;
            else
                return 0;
        }

        public List<Position> GetEmptyPositions()
        {
            int size = this.boardValues.Length;
            List<Position> emptyPositions = new List<Position>();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (boardValues[i][j] == 0)
                        emptyPositions.Add(new Position(i, j));
                }
            }
            return emptyPositions;
        }
    }

}