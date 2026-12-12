using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
    public class Board : MCTSBoard
    {
        const int BoardSizeX = 9;
        const int BoardSizeY = 9;
        const int LocalGameSizeX = 3;
        const int LocalGameSizeY = 3;


        int[][] _boardValues = new int[BoardSizeX][];

        int[][] _localGameValues = new int[LocalGameSizeX][];


        Index2[] _winSlots = new Index2[3];

        public override int CheckStatus()
        {
        //    SlotState lastSlotState = _lastPlayer == 1 ? SlotState.X : SlotState.O;
            if(lastMove.x == -1) //ai is making the first move and this is the first move
            {
                return StateIdInProgress;
            }
            
            if(_bGameWin)
            {
                return _lastPlayer;
            }
            else
            {
                if (GetEmptyPositions().Count > 0)
                {
                    return StateIdInProgress;
                }
                else
                {
                    return StateIdDraw;
                }
            }
        }

        public override int[][] GetBoardValues()
        {
            return _boardValues;
        }



       

        bool[][] _localGameChildSlotsInteractability = new bool[3][];

        List<Position> _emptyPositions = new List<Position>();
        bool _bRefreshEmptyPositions = true;
        public override List<Position> GetEmptyPositions()
        {
            
            if(!_bRefreshEmptyPositions)
            {
                return _emptyPositions;
            }
            _bRefreshEmptyPositions = false;
            
            if (lastMove.x!=-1) { //ai is making the first move and this is the first move
                GameBoard.Instance.SetLocalGamesInteractability(lastMove.x, lastMove.y, _boardValues, _localGameValues
                    , _localGameChildSlotsInteractability);
            }
            _emptyPositions = new List<Position>();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if(_localGameChildSlotsInteractability[i][j]) //this local game is interactable
                    {
                        int firstLocalGameSlotRow = i * 3;
                        int firstLocalGameSlotCol = j * 3;
                        for (int k = 0; k < 3; k++)
                        {
                            for (int l = 0; l < 3; l++)
                            {
                                int rowIndex = firstLocalGameSlotRow + k;
                                int colIndex = firstLocalGameSlotCol + l;
                                if (_boardValues[rowIndex][colIndex] == 0) //empty slot
                                {
                                    _emptyPositions.Add(new Position(rowIndex, colIndex));
                                }
                            }
                        }
                    }
                }
            }

           
            return _emptyPositions;
        }

        bool _bLocalWin = false;
        bool _bGameWin = false;
        int _lastPlayer = -1;

        

        public override void PerformMove(int player, Position p)
        {
            _bRefreshEmptyPositions = true;
           // Debug.LogError("perfroming move>>" + p.x + " " + p.y);
            lastMove = new Position(p.x, p.y);
            _boardValues[p.x][p.y] = player;
            _lastPlayer = player;
           // GameBoard.Instance.MarkSlot(player == 1 ? SlotState.X : SlotState.O, p.x, p.y);
            _bLocalWin = GameBoard.Instance.BCheckForWinLocal(lastMove.x, lastMove.y, _boardValues
                , _lastPlayer, _winSlots);


           _bGameWin = false;

            if (_bLocalWin)
            {
                _localGameValues[lastMove.x / 3][lastMove.y / 3] = _lastPlayer;
                _bGameWin = GameBoard.Instance.BGameWin(lastMove.x, lastMove.y, _lastPlayer, _localGameValues, ref _winSlots);
            }
            else
            {
                int localGameStartingSlotRow = (lastMove.x / 3) * 3;
                int localGameStartingSlotCol = (lastMove.y / 3) * 3;
                int unMarkedSlotsInLocalGame = 0;
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (_boardValues[localGameStartingSlotRow + i][localGameStartingSlotCol + j] == 0)
                        {
                            unMarkedSlotsInLocalGame++;
                        }
                    }
                }
                if (unMarkedSlotsInLocalGame > 0)
                {
                    _localGameValues[lastMove.x / 3][lastMove.y / 3] = (int)LocalGameState.NotFull;
                }
                else
                {
                    _localGameValues[lastMove.x / 3][lastMove.y / 3] = (int)LocalGameState.Full;
                    
                }
            }
            //PrintBoard();
        }
        public override MCTSBoard CreateBoard()
        {
            return new Board();
        }
      /*  public override MCTSBoard CreateBoard(int[][] values)
        {
            return new Board(values);
        }*/
        public override MCTSBoard GetClone()
        {
            return new Board(this);
        }

        public Board() : base()
        {
            
            for (int i = 0; i < BoardSizeX; i++)
            {
                _boardValues[i] = new int[BoardSizeY];
            }
            for (int i = 0; i < LocalGameSizeX; i++)
            {
                _localGameValues[i] = new int[LocalGameSizeY];
            }
            for (int i = 0; i < 3; i++)
            {
                _winSlots[i] = new Index2();
                _localGameChildSlotsInteractability[i] = new bool[3];                
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGameChildSlotsInteractability[i][j] = true;
                }
            }

        }

        public override void PrintBoard()
        {
            string b = "";
            for (int i = 8; i >= 0; i--)
            {
                for (int j = 0; j < 9; j++)
                {
                    b += _boardValues[i][j] + " ";
                }
                b += "\n";
            }
            Debug.LogError(b);
            string lb = "";
            for (int i = 2; i >= 0; i--)
            {
                for (int j = 0; j < 3; j++)
                {
                    lb += _localGameValues[i][j] + " ";
                }
                lb += "\n";
            }
            Debug.LogError(lb);
            
        }
    

        GameBoard _gameBoard = null;
        public void Init(GameBoard gameBoard)
        {
            _gameBoard = gameBoard;
        }


        public Board(Board board) : base(board)
        {
            int boardLength = board.GetBoardValues().Length;
            _gameBoard = board._gameBoard;
            _bGameWin = board._bGameWin;
            _bLocalWin = board._bLocalWin;
            lastMove = board.lastMove;
            _lastPlayer = board._lastPlayer;
            _boardValues = new int[boardLength][];
            _bRefreshEmptyPositions = false;

            
            //foreach (Position p in board._emptyPositions)
            {
                _emptyPositions.AddRange(board._emptyPositions);
            }
                        

            for (int i = 0; i < boardLength; i++)
            {
                _boardValues[i] = new int[boardLength];
            }
            for (int i = 0; i < LocalGameSizeX; i++)
            {
                _localGameValues[i] = new int[LocalGameSizeY];
            }
            int[][] boardValues = board._boardValues;
            int n = boardValues.Length;
            int m = boardValues[0].Length;
            for (int i = 0; i < n; i++)
            {
                
                System.Array.Copy(boardValues[i], _boardValues[i], m);
                /*for (int j = 0; j < m; j++)
                {
                    _boardValues[i][j] = boardValues[i][j];
                }*/
            }

            int localGameSize = board._localGameValues[0].Length;
            for (int i = 0; i < LocalGameSizeX; i++)
            {
                System.Array.Copy(board._localGameValues[i], _localGameValues[i], localGameSize);
               
                /*for (int j = 0; j < LocalGameSizeY; j++)
                {
                    _localGameValues[i][j] = board._localGameValues[i][j];
                }*/
            }
            for (int i = 0; i < 3; i++)
            {
                _winSlots[i] = new Index2();
                _localGameChildSlotsInteractability[i] = new bool[3];
            }
            for (int i = 0; i < 3; i++)
            {
                System.Array.Copy(board._localGameChildSlotsInteractability[i]
                    , _localGameChildSlotsInteractability[i], 3);
                /*for (int j = 0; j < 3; j++)
                {
                    _localGameChildSlotsInteractability[i][j] = board._localGameChildSlotsInteractability[i][j];
                }*/
            }
        }
    }

}