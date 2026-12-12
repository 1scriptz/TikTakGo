/** Implementation of Monte Carlo Search Algorithm (MCTS)
 * References: https://medium.com/swlh/tic-tac-toe-at-the-monte-carlo-a5e0394c7bc2
 *             https://en.wikipedia.org/wiki/Monte_Carlo_tree_search
 *             
 * **/


using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace UltimateTicTacToe
{
    public delegate void OnAIProcessFinishedListener(MCTSBoard resultBoard);
    public class MonteCarloTreeSearch
    {

        

        const int WinScore = 10;


        /// <summary>
        /// The opponent against whom the solution is to be found
        /// </summary>
        private int _opponent = 1;

        public MonteCarloTreeSearch()
        {

        }

        public void SetIterations(int iterations)
        {
            _maxIterations = iterations;
        }

        /// <summary>
        /// The maximum number of tree search iterations. Higher the value, more accurate the result. But also takes more time
        /// </summary>
        int _maxIterations = 5000;//10000;// Hard;


        /// <summary>
        /// The number of iterations that have been made so far
        /// </summary>
        int _currentIterationCount = 0;


        public float Progress
        {
            get
            {
                return (float)_currentIterationCount / _maxIterations;
            }
        }

        /// <summary>
        /// How long should the search run?
        /// </summary>
        long runDurationMillis = 1;//3200;

        MCTSBoard _resultBoard = null;
        public MCTSBoard GetResultBoard()
        {
            return _resultBoard;
        }

        public event OnAIProcessFinishedListener OnAIProcessFinishedEvent;
        /// <summary>
        /// The timer for tracking the solution search duration
        /// </summary>
        Stopwatch _timer = new Stopwatch();
        public IEnumerator FindNextMove(MCTSBoard board, int playerNo)
        {
            _timer.Reset(); //set the timer to zero
            _timer.Start();//start the timer
            Tree tree = new Tree(board);
            _opponent = 3 - playerNo; //'toggle the playerNo to get the opponent. player numbers are given as 1 and 2. So subtracting them from 3 would effective toggle the value between 1 and 2
            Node rootNode = tree.GetRoot();
            rootNode.GetState().SetBoard(board); //set the current state of the board as the starting state for the search
            rootNode.GetState().SetPlayerNo(_opponent); //the opponent was the one who played on this board
            _currentIterationCount = 0;
            int iterationCountTemp = 0;
            while (true)//(_timer.ElapsedMilliseconds < runDurationMillis) //while it's not timeout yet
            {
                
                _currentIterationCount++;
                iterationCountTemp++;
                if (_currentIterationCount > _maxIterations )
                {                    
                    break;
                }
               // UnityEngine.Debug.LogError("count>>" + _currentIterationCount + " frame>>" + UnityEngine.Time.frameCount);
                Node promisingNode = SelectPromisingNode(rootNode); //select the most promising child node
                if (promisingNode.GetState().GetBoard().CheckStatus() == MCTSBoard.StateIdInProgress) //if the state doesn't represent a win/lose state
                    ExpandNode(promisingNode);//expand and find the child nodes of this node
                Node nodeToExplore = promisingNode;
                if (promisingNode.GetChildArray().Count > 0) //if this node had children
                {
                    nodeToExplore = promisingNode.GetRandomChildNode(); //get a random child node
                }
                int playoutResult = SimulateRandomPlayout(nodeToExplore); //randomly expand the selected node. playoutResult is the index of the player who won
                BackPropogation(nodeToExplore, playoutResult);
                if (_timer.ElapsedMilliseconds > 20 && iterationCountTemp > 20) {
                    _timer.Reset(); //set the timer to zero
                    _timer.Start();
                    iterationCountTemp = 0;
                    yield return 0;
                }

            }
            Node winnerNode = rootNode.GetChildWithMaxScore(); //select the child node with the highest score as the winnder node
            tree.SetRoot(winnerNode); //set the winner node as the new starting node of the tree
            _resultBoard =  winnerNode.GetState().GetBoard(); //return the board state of the winning node
            if(OnAIProcessFinishedEvent!=null)
            {
                OnAIProcessFinishedEvent.Invoke(_resultBoard);
            }
        }

        /// <summary>
        /// Performs the back propagation phase of MCTS
        /// </summary>
        /// <param name="nodeToExplore">The explored node</param>
        /// <param name="playerNo">The player who won the state at the end of the last random simulation</param>
        private void BackPropogation(Node nodeToExplore, int playerNo)
        {
            Node tempNode = nodeToExplore;
            int count = 0;
            while (tempNode != null) //while there is a parent node
            {
               /* count++;
                if (count > whileLoopLimit)
                {
                    UnityEngine.Debug.LogError("Loop limit reached");
                    break;
                }*/
                tempNode.GetState().IncrementVisit(); //increment the visit count by one
                if (tempNode.GetState().GetPlayerNo() == playerNo) //if the player who is going to play on this board is the player who won the end state
                    tempNode.GetState().AddScore(WinScore); //add win score to the state
                tempNode = tempNode.GetParent(); //move to the previous node

            }
        }

        /// <summary>
        /// Selects the child node with best UCT score
        /// </summary>
        /// <param name="rootNode">The node whose promising child node is to be found</param>
        /// <returns></returns>
        private Node SelectPromisingNode(Node rootNode)
        {
            Node node = rootNode;
            int count = 0;
            while (node.GetChildArray().Count != 0) //till  a leaf node is reached
            {
               /* count++;
                if (count > whileLoopLimit)
                {
                    UnityEngine.Debug.LogError("Loop limit reached");
                    break;
                }*/
                node = UCT.FindBestNodeWithUCT(node); //find the best child node

            }
            return node;
        }

        /// <summary>
        /// Creates all the possible child states for the give node
        /// </summary>
        /// <param name="node">The node whose child nodes are to be created</param>
        private void ExpandNode(Node node)
        {
            List<State> possibleStates = node.GetState().GetAllPossibleStates(); //get all the possible states that can arise from this state
            int possibleStatesCount = possibleStates.Count;
            for (int i = 0; i < possibleStatesCount; i++)
            {
                State state = possibleStates[i];
                Node newNode = new Node(state);
                newNode.SetParent(node);
                newNode.GetState().SetPlayerNo(node.GetState().GetOpponent());
                node.GetChildArray().Add(newNode);
            }
        }


        /// <summary>
        /// Randomly select and expand nodes until a win/lose node is reached
        /// </summary>
        /// <param name="node">The node to start from</param>
        /// <returns>Returns the index of the player who won the end state</returns>
        private int SimulateRandomPlayout(Node node)
        {
            Node tempNode = new Node(node); //create a new node
            State tempState = tempNode.GetState();
            int boardStatus = tempState.GetBoard().CheckStatus();

            if (boardStatus == _opponent) //if this node was won by the opponent
            {
                tempNode.GetParent().GetState().SetWinScore(int.MinValue); //set the winscore as min value to prevent future selection of the parent node
                return boardStatus;
            }
            int count = 0;
            while (boardStatus == MCTSBoard.StateIdInProgress) //while a win/loe state hasn't been reached
            {
               /* count++;
                if (count > whileLoopLimit)
                {
                    UnityEngine.Debug.LogError("Loop limit reached" + tempState.GetBoard().GetEmptyPositions().Count);
                    break;
                }*/
                tempState.TogglePlayer(); //toggle the player number
                tempState.RandomPlay(); //select a random child state and play the move corresponding to it on the board
                boardStatus = tempState.GetBoard().CheckStatus(); //update the board status
               
            }

            return boardStatus;
        }
    }

}