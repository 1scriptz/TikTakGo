
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
    public class State
    {

        /// <summary>
        /// The board this state represents
        /// </summary>
        private MCTSBoard _board;
        /// <summary>
        /// The index of the player who played last on this board
        /// </summary>
        private int _playerNo;
        /// <summary>
        /// Number of times this state was visited during the tree search
        /// </summary>
        private int visitCount;
        /// <summary>
        /// The cumulative win score of this node
        /// </summary>
        private double winScore;

        public State(MCTSBoard boardInstance, bool bCloneBoardInstance)
        {
            if (bCloneBoardInstance)
            {
                _board = boardInstance.GetClone();
            }
            else
            {
                _board = boardInstance.CreateBoard();
            }
        }

        

        public State(State state)
        {
            _board = state.GetBoard().GetClone(); //clone the state's board
            _playerNo = state.GetPlayerNo();
            this.visitCount = state.GetVisitCount();
            this.winScore = state.GetWinScore();
        }

        public int GetPlayerNo()
        {
            return _playerNo;
        }

        public void SetPlayerNo(int playerNo)
        {
            _playerNo = playerNo;
        }
        public void PlayerNo(int playerNo)
        {
            _playerNo = playerNo;
        }
        public int GetOpponent()
        {
            return 3 - _playerNo;
        }


        public void TogglePlayer()
        {
            _playerNo = 3 - _playerNo;
        }
        public int GetVisitCount()
        {
            return visitCount;
        }

        public void SetVisitCount(int visitCount)
        {
            this.visitCount = visitCount;
        }

        public double GetWinScore()
        {
            return winScore;
        }

        public void SetWinScore(double winScore)
        {
            this.winScore = winScore;
        }


        public MCTSBoard GetBoard()
        {
            return _board;
        }

        public void SetBoard(MCTSBoard board)
        {
            _board = board;
        }

        /// <summary>
        /// Returns all the immediate possible states that can be reached from this state
        /// </summary>
        /// <returns></returns>
        public List<State> GetAllPossibleStates()
        {
            List<State> possibleStates = new List<State>();
            List<Position> availablePositions = _board.GetEmptyPositions(); //get all the empty positions
            
            int availablePositionsCount = availablePositions.Count;
            Position p;
            for (int i = 0; i < availablePositionsCount; i++)
            {
                p = availablePositions[i];
                State newState = new State(_board, true);
                newState.SetPlayerNo(3 - _playerNo); //set the opponent as the player
                newState.GetBoard().PerformMove(newState.GetPlayerNo(), p); //Mark the board at this position as the opponent
                possibleStates.Add(newState); //add this state to the list
            }
          
            return possibleStates;
        }

        public void IncrementVisit()
        {
            this.visitCount++;
        }

        public void AddScore(double score)
        {
            if (this.winScore != int.MinValue)
                this.winScore += score;
        }


        /// <summary>
        /// Mark a random empty position on the board
        /// </summary>
        public void RandomPlay()
        {
            List<Position> availablePositions = _board.GetEmptyPositions();
           /* if(availablePositions.UsedSlotCount <= 0 )
            {
                Debug.LogError("avail >>" + availablePositions.UsedSlotCount + " last>" + _board.lastMove.x + " " + _board.lastMove.y);
                _board.PrintBoard();
            }*/
            int totalPossibilities = availablePositions.Count;
            int selectRandom = Random.Range(0
                , availablePositions.Count);
            _board.PerformMove(_playerNo, availablePositions[selectRandom]);
            
            
          
        }



    }

}