using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/** TODO
 * 
**/

/** BEFORE PUBLISHING
* Update the links in the entry screen (privacy policy etc..)
* Revert all unnecessary changes using the git client
* Remove Sandbox mode from Adjust
* 
* **/

namespace UltimateTicTacToe
{


    public class GameBoard : Singleton<GameBoard>
    {

        [Tooltip("The center position of the board")]
        /// <summary>
        /// The center position of the board
        /// </summary>    
        [SerializeField] Transform _spawnCenter = null;
        [Tooltip("Spacing between individual blocks in a mini-game")]
        /// <summary>
        /// Spacing between individual blocks in a mini-game
        /// </summary>
        [SerializeField] float _blockSpacing = .025f;
        [Tooltip("Spacing between mini-games")]
        /// <summary>
        /// Spacing between mini-games
        /// </summary>
        [SerializeField] float _gameSpacing = .05f;
        [Tooltip("The scale multiplier of a block/slot")]
        /// <summary>
        /// The scale multiplier of a block/slot
        /// </summary>
        [SerializeField] float _blockScale = .2f;
        /// <summary>
        /// The scale of the big block that appears when a local game has been won
        /// </summary>
        [SerializeField] float _bigBlockScale = 1;
        [SerializeField] float _lineWidthMultiplier = 1;
        [SerializeField] GameObject _prefabBlock = null;
        [SerializeField] GameObject _prefabXBig = null;
        [SerializeField] GameObject _prefabOBig = null;
        [SerializeField] GameObject _prefabLineOSmall = null;
        [SerializeField] GameObject _prefabLineXSmall = null;
        [SerializeField] GameObject _prefabLineInactiveSmall = null;
        [SerializeField] GameObject _prefabLineOBig = null;
        [SerializeField] GameObject _prefabLineXBig = null;
        [Tooltip("The duration of a slot mark animation (X/O)")]
        /// <summary>
        /// The duration of a slot mark animation (X/O)
        /// </summary>
        [SerializeField] float _markAnimationDuration = .5f;
        /// <summary>
        /// The duration of the animation that plays when 3 slots in a line are marked
        /// </summary>
        [SerializeField] float _lineAnimationDuration = .25f;
        

        const int rowCount = 9;


        protected override void Awake()
        {
            base.Awake();
        }

        public bool _bPlayerPlaysFirst = true;

        int[][] _localGameStates = new int[3][];
        int[][] _slotsArray = new int[9][];

        
        // Use this for initialization
        void Start()
        {
            //Debug.LogError(Screen.width + "x" + Screen.height);
            UILevelSelection.Instance.OnExitAnimationCompleteEvent += Init;
            EventManager.Instance.OnExitToMainMenuEvent += OnExitToMenu;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGames[i, j] = new LocalGame(i, j);
                }
            }
            for (int i = 0; i < 9; i++)
            {
                _slotsArray[i] = new int[9];
            }
            for (int i = 0; i < 3; i++)
            {
                _localGameStates[i] = new int[3];
                _winSlotIndices[i] = new Index2();
                _localGameChildSlotsInteractability[i] = new bool[3];
                _wonLocalGameIndices[i] = new Index2();
            }
        }


        MonteCarloTreeSearch _mcts = null;
        Board _mctsBoard = null;
        public void Init()
        {
            _mcts = new MonteCarloTreeSearch();
            _mcts.SetIterations(_aiIterationsForDifficulty[GameSettings.Instance.Difficulty]);
            _mcts.OnAIProcessFinishedEvent += OnAIProcessFinished;
            _mctsBoard = new Board();      
            _mctsBoard.Init(this);
            SpawnBlocks();
            Slot.OnMarkAttemptEvent += OnSlotMarkAttempt;
            EventManager.Instance.InvokeGameBoardInitedEvent();
            if (!_bPlayerPlaysFirst)
            {
                //_mctsBoard.PerformMove(MCTSBoard.StateIdP1, new Position(slot.RowIndex, slot.ColumnIndex)); //let the ai make the next move
                _mctsBoard = (Board)_mcts.FindNextMove(_mctsBoard, MCTSBoard.StateIdP2);               
                Slot aiPlaySlot = _listSlots[_mctsBoard.lastMove.x, _mctsBoard.lastMove.y];
                //aiPlaySlot.Mark(false);
                //_lastSlotState = _lastSlotState == SlotState.X ? SlotState.O : SlotState.X;
                OnSlotMarkAttempt(aiPlaySlot);
                UIInGameMenu.Instance.SetTurnNotification(false); //show the turn notification
            }
            else
            {
                UIInGameMenu.Instance.SetTurnNotification(true); //show the turn notification
            }
            
        }

        /// <summary>
        /// List of all empty slots
        /// </summary>
        Slot[,] _listSlots = new Slot[9, 9];
        
        /// <summary>
        /// The local games
        /// </summary>
        LocalGame[,] _localGames = new LocalGame[3, 3];

        /// <summary>
        /// The reference aspect ratio at which the parameters like _blockSpacing, _gameSpacing, _blockScale etc. were set in the editor
        /// </summary>
        const float _defaultAspectRatio = 9f / 20;

        /// <summary>
        /// The frame in which SpawnBlocks() was called
        /// </summary>
        int _spawnFrameCount = -1;


        /// <summary>
        /// The line that connects the big local game Os
        /// </summary>
        Line _lineBigO = null;
        /// <summary>
        /// The line that connects the big local game Xs
        /// </summary>
        Line _lineBigX = null;
        /// <summary>
        /// Spawns all the game blocks on the board
        /// </summary>
        void SpawnBlocks()
        {
            _spawnFrameCount = Time.frameCount;
            float currentAspectRatio = (float)Screen.width / Screen.height; //current aspect ratio of the screen
            float aspectRatioAdjustment = currentAspectRatio / _defaultAspectRatio; //if the current aspect ratio is different than the aspect ratio at which the metrics like spacing, size etc. were set, this adjustment factor will be used to adjust the size metrics of the blocks so that they fit inside the screen

            float blockScaleAdjusted = _blockScale * aspectRatioAdjustment; //adjust this value for the current aspect ratio
            float blockSpacingAdjusted = _blockSpacing * aspectRatioAdjustment; //adjust this value according to the current aspect ratio
            float gameSpacingAdjusted = _gameSpacing * aspectRatioAdjustment; //adjust this value according to the current aspect ratio

            float blockPhysicalSizeX = _prefabBlock.GetComponentInChildren<SpriteRenderer>().bounds.size.x * blockScaleAdjusted;

            float bigBlockPhysicalSizeXDefault = _prefabXBig.GetComponentInChildren<SpriteRenderer>().bounds.size.x; //the default size of the big X/O blocks
            float bigBlockPhysicalSizeX = blockPhysicalSizeX * 3; //adjusted size of the big block
            float bigBlockSizeMultiplier = bigBlockPhysicalSizeX / bigBlockPhysicalSizeXDefault * _bigBlockScale; //multiplier that should be applied to the default big block size to get the adjusted big block size

            float leftSpacing = 3 * blockSpacingAdjusted + gameSpacingAdjusted + blockPhysicalSizeX * 4;
            float left = _spawnCenter.position.x - leftSpacing;
            float bot = _spawnCenter.position.y - leftSpacing; //width and height are the same
            Vector3 leftBot = new Vector3(left, bot, 0);
            Vector3 position = Vector3.zero;
            float xPos = left;
            float yPos = bot;
            Vector3 blockScale = Vector3.one * blockScaleAdjusted;

            _lineBigO = Instantiate(_prefabLineOBig).GetComponent<Line>();
            _lineBigX = Instantiate(_prefabLineXBig).GetComponent<Line>();
            _lineBigO.Init();
            _lineBigX.Init();
            _lineBigX.gameObject.SetActive(false);
            _lineBigO.gameObject.SetActive(false);
            
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < rowCount; j++)
                {
                    int gameSpacingMultX = j / 3; //the column indexof the mini-game group this block is a part of
                    int gameSpacingMultY = i / 3; //the row index of the mini-game group this block is a part of


                    xPos = leftBot.x + j * (blockPhysicalSizeX + blockSpacingAdjusted) + gameSpacingMultX * gameSpacingAdjusted; //x-coordinate of this block
                    yPos = leftBot.y + i * (blockPhysicalSizeX + blockSpacingAdjusted) + gameSpacingMultY * gameSpacingAdjusted; //y-coordinate of this block
                    position = new Vector3(xPos, yPos);
                    GameObject block = Instantiate(_prefabBlock);
                    block.name = "block(" + i + ", " + j + ")";
                    block.transform.position = position;
                    block.transform.localScale = blockScale;
                    Slot slot = block.GetComponent<Slot>();
                    slot.spriteRendererActive.enabled = false; //disabling the sprite renderee till next frame because the unity animator won't start animating till the next frame (this will result in all blocks appearing in their default full sized state for a frame which looks bad)
                    StartCoroutine(EnableSlotSpriteRendererNextFrame(slot)); //enable the sprite renderer in the next frame once the animation has started playing
                    int localGameRowIndex = i / 3; //row index of the local game this slot should belong to
                    int localGameColumnIndex = j / 3; //column index of the local game this slot should belong to                    
                    slot.Init(i, j, _localGames[localGameRowIndex, localGameColumnIndex]); //init needs to be called because the Start() function wont be called till the next frame
                    _localGames[localGameRowIndex, localGameColumnIndex].AddChildSlot(slot);
                    slot.FadeIn(); //play the fade in animation. This won't start till the next frame
                    _listSlots[i, j] = slot;
                    
                }

            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    GameObject bigX = Instantiate(_prefabXBig);
                    GameObject bigO = Instantiate(_prefabOBig);
                    Line lineO = Instantiate(_prefabLineOSmall).GetComponent<Line>(); //the green line that connects '3 in a row' Os  within a local game
                    Line lineX = Instantiate(_prefabLineXSmall).GetComponent<Line>(); //the red line that connects '3 in a row' Xs  within a local game
                    Line lineInactive = Instantiate(_prefabLineInactiveSmall).GetComponent<Line>(); //the inactive line object
                    lineO.gameObject.SetActive(false);
                    lineX.gameObject.SetActive(false);
                    lineInactive.gameObject.SetActive(false);
                    lineX.Init();
                    lineO.Init();
                    lineInactive.Init();
                    bigX.transform.localScale = Vector3.one * bigBlockSizeMultiplier;
                    bigO.transform.localScale = Vector3.one * bigBlockSizeMultiplier;
                    bigX.SetActive(false);
                    bigO.SetActive(false);
                    _localGames[i, j].SetGraphics(bigX, bigO, lineX, lineO, lineInactive);
                }
            }
        }

        [Tooltip("Array storing the number of ai iterations for every difficulty. Default values are 5000(easy), 10,000(medium) and 15,000(hard)")]
        /// <summary>
        /// Array storing the number of ai iterations for every difficulty. Default values are 5000(easy), 10,000(medium) and 15,000(hard)
        /// </summary>
        [SerializeField] int[] _aiIterationsForDifficulty = new int[] { 1000, 2000, 10000 };
        /// <summary>
        /// Percentage chance that the AI will in the slot calculated by the algorithm
        /// </summary>
        [SerializeField] int[] _aiAccuracyPercentages = new int[] { 50, 95, 100 };
        /// <summary>
        /// Sets the difficulty of the AI
        /// </summary>
        /// <param name="difficulty"></param>
        public void SetDifficulty(int difficulty)
        {
            if (_mcts != null)
            {
                _mcts.SetIterations(_aiIterationsForDifficulty[difficulty]);
            }
        }

        /// <summary>
        /// Resets the board
        /// </summary>
        /// <param name="bInit">Whether or not to call Init() after resetting</param>
        public void Reset(bool bInit)
        {
            StopCoroutines();
            _lastSlotState = SlotState.O;
            _bAIPlay = false;
            _bAIProcessing = false;
            Slot.Reset();
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    Destroy(_listSlots[i, j].gameObject);
                }
            }

            //_localGames = new LocalGame[3, 3];
            _slotsArray = new int[9][];
            _localGameStates = new int[3][];
            _winSlotIndices = new Index2[3];
            _localGameChildSlotsInteractability = new bool[3][];

            Destroy(_lineBigX.gameObject);
            Destroy(_lineBigO.gameObject);

            
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGames[i, j].Destroy();
                    _localGames[i, j] = new LocalGame(i, j);
                }
            }
            for (int i = 0; i < 9; i++)
            {
                _slotsArray[i] = new int[9];
            }
            for (int i = 0; i < 3; i++)
            {
                _localGameStates[i] = new int[3];
                _winSlotIndices[i] = new Index2();
                _localGameChildSlotsInteractability[i] = new bool[3];
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGameChildSlotsInteractability[i][j] = true;
                }
            }

            if (bInit)
            {
                Init();
            }
            
        }



        /// <summary>
        /// The slot type of the player who made the last move. Usually the first player is X
        /// </summary>
        SlotState _lastSlotState = SlotState.O;

        public void MarkSlot(SlotState state, int row, int col)
        {
            _listSlots[row, col].Mark(state == SlotState.X);
        }

        /// <summary>
        /// It's AI's turn to make a move
        /// </summary>
        bool _bAIPlay = false;
        /// <summary>
        /// Whether or not the ai is 'thinking' about the next move
        /// </summary>
        bool _bAIProcessing = false;
        /// <summary>
        /// The index of the frame in which the player made the move. Used to determine the frame in which AI should make a move. 
        /// (If AI makes a move in the same frame, there will be a delay before the graphics related to the player's move are updated.)
        /// </summary>
        int _playerPlayFrameCount = -1;
        


        /// <summary>
        /// The time stamp at which the last move was made
        /// </summary>
        float _lastPlayTime = -1;

        /// <summary>
        /// The time stamp at which the last line draw animation started
        /// </summary>
        float _lastLineDrawTime = -1;

        /// <summary>
        /// The time stamp at which the last big mark animation started
        /// </summary>
        float _lastBigMarkDrawTime = -1;


        /// <summary>
        /// If the slot animation duration has elapsed or not
        /// </summary>
        bool _BMarkAnimationInProgress
        {
            get
            {
                return (Time.time - _lastPlayTime) <= (_markAnimationDuration);
            }
        }

        /// <summary>
        /// If the 3 in a row animation duration has elapsed or not
        /// </summary>
        public bool _BBigMarkAnimationInProgress
        {
            get
            {
                return (Time.time - _lastBigMarkDrawTime) <= (_markAnimationDuration);
            }
        }

        bool _BLineAnimationInProgress
        {
            get
            {
                return (Time.time - _lastLineDrawTime) <= (_lineAnimationDuration); 
            }
        }

        /// <summary>
        /// Play on the given slot
        /// </summary>
        /// <param name="slot">The slot to play/mark in</param>
        /// <param name="bPlayerMark">Whether this is the player's move or not</param>
        void PlaySlot(Slot slot, bool bPlayerMark)
        {
            
            if((_bAIPlay || _bAIProcessing || _bPlayInProgress) && bPlayerMark) //if it's AI's turn and it's the player who requested this move. Or if the animations related to the previous play are in progress
            {
                return; 
            }
            if(OnSlotMarkEvent!=null)
            {
                SlotMarkedEventData data = new SlotMarkedEventData(slot, bPlayerMark);
                OnSlotMarkEvent.Invoke(data);
            }
            StartCoroutine(PlaySlotCoroutine(slot));
        }





        /// <summary>
        /// This flag will be true when a move is made and the related coroutine is in progress
        /// </summary>
        bool _bPlayInProgress = false;

        public event OnSlotMarkedListener OnSlotMarkEvent;
        public event OnLocalGameWinListener OnLocalGameWinEvent;
        public event OnGameWinListener OnGameWinEvent;

        /// <summary>
        /// List of empty positions on the board after the last move by the player
        /// </summary>
        List<Position> _prevEmptyPositions = new List<Position>();
        /// <summary>
        /// Plays in the given slot, waits for the slot mark animation to complete and then does the rest of steps
        /// </summary>
        /// <param name="slot"></param>
        /// <returns></returns>
        IEnumerator PlaySlotCoroutine(Slot slot)
        {
            _bPlayInProgress = true;
            _lastPlayTime = Time.time;
            if (_lastSlotState == SlotState.O)
            {
                slot.Mark(true); //mark the slot X
                _lastSlotState = SlotState.X;
            }
            else
            {
                slot.Mark(false); //mark the slot O
                _lastSlotState = SlotState.O;
            }
            yield return new WaitUntil(() => (!_BMarkAnimationInProgress)); //wait for the mark animation to complete. Then continue
            Slot[] winSlots = _winSlots;

            if (BCheckForWinLocal(slot, _lastSlotState, winSlots))
            {
                for (int i = 0; i < winSlots.Length; i++)
                {
                    winSlots[i].Wobble();
                }
                _lastLineDrawTime = Time.time;
                slot.GetLocalGame().DrawLine(_lastSlotState == SlotState.X, winSlots[0].transform.position
                  , winSlots[2].transform.position, _lineWidthMultiplier); //draw the connecting line
                if (OnLocalGameWinEvent != null) {
                    OnLocalGameWinEvent.Invoke(new LocalGameWinEventData(_lastSlotState == SlotState.X));
                }
                yield return new WaitUntil(() => (!_BLineAnimationInProgress)); //wait for the line animation to complete

                _lastBigMarkDrawTime = Time.time;
                slot.GetLocalGame().State
                    = _lastSlotState == SlotState.X ? LocalGameState.X : LocalGameState.O; //set the local game state
                yield return new WaitUntil(() => (!_BBigMarkAnimationInProgress));
                _bPlayInProgress = false;

                if (BGameWin(slot, _lastSlotState, ref _wonLocalGameIndices))
                {
                    float timeAtCoroutineStart = Time.time;
                    yield return new WaitUntil(() => (Time.time - timeAtCoroutineStart > _markAnimationDuration)); //wait for the big X/O mark animation, then continue
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            _localGames[i, j].SetChildSlotsState(false);
                            _localGames[i, j].GreyOutAll();
                        }
                    }

                    LocalGame start = _localGames[_wonLocalGameIndices[0].rowIndex, _wonLocalGameIndices[0].columnIndex]; //the local game where the connector line starts
                    LocalGame end = _localGames[_wonLocalGameIndices[2].rowIndex, _wonLocalGameIndices[2].columnIndex];// the local game where the connector line ends
                    if (_lastSlotState == SlotState.O)
                    {
                        _lineBigO.SetEnds(start.CenterSlot.transform.position, end.CenterSlot.transform.position, _lineWidthMultiplier);
                        _lineBigO.gameObject.SetActive(true);
                        _lineBigO.Draw();

                    }
                    else
                    {
                        _lineBigX.SetEnds(start.CenterSlot.transform.position, end.CenterSlot.transform.position, _lineWidthMultiplier);
                        _lineBigX.gameObject.SetActive(true);
                        _lineBigX.Draw();
                    }
                    if (OnGameWinEvent != null)
                    {
                        OnGameWinEvent.Invoke(new GameWinEventData(_lastSlotState));
                    }

                    for(int i=0; i<_wonLocalGameIndices.Length;i++)
                    {
                        _localGames[_wonLocalGameIndices[i].rowIndex, _wonLocalGameIndices[i].columnIndex].Wobble();
                    }
                    yield break; //game has been won. end execution
                    //return null;
                }

            }
            else
            {
                
                if (slot.GetLocalGame().BFull()) //the local game this slot is in, is now full
                {
                    slot.GetLocalGame().State = LocalGameState.Full;

                }
            }
            int fullLocalGameCount = 0;
            for (int i = 0; i < 3; i++) //check how many local games are won/full. If all are either won or full, this means it's a draw since no game hasn't been won yet
            {
                for (int j = 0; j < 3; j++)
                {
                    if (_localGames[i, j].State != LocalGameState.NotFull) //slot has been won/is full
                    {
                        fullLocalGameCount++;
                    }
                }
            }
            SetLocalGamesInteractability(slot);
            if (fullLocalGameCount == 9) //all of the 9 local games are filled
            {
                
                if (OnGameWinEvent != null)
                {
                    OnGameWinEvent.Invoke(new GameWinEventData(SlotState.Empty)); //it's a draw
                }
            }
            else
            {
                bool playerMoved = false;
                if (_bPlayerPlaysFirst && _lastSlotState == SlotState.X)
                {
                    playerMoved = true;
                }
                else if (!_bPlayerPlaysFirst && _lastSlotState == SlotState.O)
                {
                    playerMoved = true;
                }

                if (playerMoved) //player made the move
                {
                    _mctsBoard.PerformMove(MCTSBoard.StateIdP1, new Position(slot.RowIndex, slot.ColumnIndex)); //let the ai make the next move
                    _bAIPlay = true;
                    _playerPlayFrameCount = Time.frameCount;
                    UIInGameMenu.Instance.SetTurnNotification(false);
                    //UIThinkPanel.Instance.SetState(true);

                }
            }

            _bPlayInProgress = false;

        }

        /// <summary>
        /// Called when player tries to mark a slot
        /// </summary>
        /// <param name="slot">The slot that the player tapped on</param>
        void OnSlotMarkAttempt(Slot slot)
        {
            PlaySlot(slot, true);
        }


        public void SetLocalGamesInteractability(int lastMarkedRow, int lastMarkedCol
            , int[][] slotStates, int[][] localGameStates, bool[][] localGameChildSlotsInteractability)
        {
            int equivalentLocalGameRowIndex = lastMarkedRow % 3; //the row index of the local game this slot belongs to
            int equivalentLocalGameColumnIndex = lastMarkedCol % 3; //the column index of the local game this slot belongs to

            //LocalGame localGame = _localGames[equivalentLocalGameRowIndex, equivalentLocalGameColumnIndex];
            int localGameState = localGameStates[equivalentLocalGameRowIndex][equivalentLocalGameColumnIndex];


            if (localGameState == (int)LocalGameState.Full || localGameState == (int)LocalGameState.O
                || localGameState == (int)LocalGameState.X) //this local game has already been claimed or is fully marked. Because of this, the player can now play in any of the local games
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++) //make all the local games interactable
                    {
                        int localGameStateIJ = localGameStates[i][j];
                        if (localGameStateIJ == (int)LocalGameState.NotFull) //if this local game hasn't been claimed and is not full
                        {
                            localGameChildSlotsInteractability[i][j] = true; //make its childs nodes interactable
                        }
                        else
                        {
                            localGameChildSlotsInteractability[i][j] = false;
                        }
                    }
                }
            }
            else //the corresponding local game is playable. Disable all other local games
            {
                localGameChildSlotsInteractability[equivalentLocalGameRowIndex][equivalentLocalGameColumnIndex] = true; //make this local game active
                for (int i = 0; i < 3; i++) //disables all other child slots except the one equivalent to the last marked slot
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (i!= equivalentLocalGameRowIndex || j!= equivalentLocalGameColumnIndex) //if this local game is not the one corresponding to the marked slot
                        {
                            localGameChildSlotsInteractability[i][j] = false; //disable the child slots
                        }
                    }
                }
            }
        }


        bool[][] _localGameChildSlotsInteractability = new bool[3][];
        /// <summary>
        /// Makes local games interactable or not depending on the last slot that was marked. 
        /// When a slot is marked, the play should be made in the local game that indices equivalent to the slot that was marked
        /// Unless, that equivalent slot is full or already claimed by another player. In this case, all local games become available to play in
        /// </summary>
        /// <param name="lastMarkedSlot">The slot that was marked last</param>
        void SetLocalGamesInteractability(Slot lastMarkedSlot)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGameChildSlotsInteractability[i][j] = _localGames[i, j].GetInteractabilityState();
                }
            }
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    _slotsArray[i][j] = (int)_listSlots[i, j].GetSlotState();
                }
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGameStates[i][j] = (int)_localGames[i, j].State;
                }
            }
            SetLocalGamesInteractability(lastMarkedSlot.RowIndex, lastMarkedSlot.ColumnIndex, _slotsArray
                , _localGameStates, _localGameChildSlotsInteractability);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGames[i, j].SetChildSlotsState(_localGameChildSlotsInteractability[i][j]);
                }
            }
        }



        public bool BGameWin(int lastPlayRowIndex, int lastPlayColIndex, int lastSlotState, int[][] localGameStates
            , ref Index2[] wonLocalGameIndices)
        {
            int localRowIndex = lastPlayRowIndex / 3;
            int localColumnIndex = lastPlayColIndex / 3;

            

            int horizontalCount = 0;
            for (int i = 0; i < 3; i++) //horizontally check the state of local games in the row
            {
                if (localGameStates[localRowIndex][i] == lastSlotState) //this local game has the same local game state as the last ont
                {
                    wonLocalGameIndices[i].Set(localRowIndex, i);
                    horizontalCount++;
                }
            }

            if (horizontalCount == 3) //3 in a row has been won by the same player
            {
                return true;
            }

            int verticalCount = 0;
            for (int i = 0; i < 3; i++) //vertically check all local games in the column
            {
                if (localGameStates[i][localColumnIndex] == lastSlotState) // this locla game has the same local state as the last one
                {
                    wonLocalGameIndices[i].Set(i, localColumnIndex);
                    verticalCount++;
                }
            }

            if (verticalCount == 3) //3 local games in this column has been won by the same player
            {
                return true;
            }

            int diagonalCount = 0;
            if (localRowIndex == localColumnIndex) //the local game is in a right upward diagonal (.-')
            {
                for (int i = 0; i < 3; i++) //check the local games in the right upward diagonal (.-')
                {
                    if (localGameStates[i][i]== lastSlotState)
                    {
                        wonLocalGameIndices[i].Set(i, i);
                        diagonalCount++;
                    }
                }
            }

            if (diagonalCount == 3)
            {
                return true;
            }

            diagonalCount = 0;
            if (localRowIndex + localColumnIndex == 2)//this local game is in the left upward diagonal (`-.)
            {
                for (int i = 0; i < 3; i++) //check local games in the left upward diagonal 
                {
                    if (localGameStates[2 - i][i] == lastSlotState)
                    {
                        wonLocalGameIndices[i].Set(2 - i, i);
                        diagonalCount++;
                    }
                }
            }

            if (diagonalCount == 3)
            {
                return true;
            }

            return false;
        }


        Index2[] _wonLocalGameIndices = new Index2[3];
        /// <summary>
        /// Check for a game win condition
        /// </summary>
        /// <param name="slot">The slot that was marked last</param>
        /// <param name="lastSlotState">The last slot state</param>
        public bool BGameWin(Slot slot, SlotState lastSlotState, ref Index2[] wonLocalGameIndices)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGameStates[i][j] = (int)_localGames[i, j].State;
                }
            }
            return BGameWin(slot.RowIndex, slot.ColumnIndex, (int)lastSlotState, _localGameStates, ref wonLocalGameIndices);

        }

       

        /// <summary>
        /// Enable the sprite renderer of the given slot object next frame
        /// </summary>
        /// <param name="slot"></param>
        /// <returns></returns>
        IEnumerator EnableSlotSpriteRendererNextFrame(Slot slot)
        {

            yield return new WaitUntil(() => (Time.frameCount > _spawnFrameCount)); //wait till the next frame
            slot.spriteRendererActive.enabled = true;
        }

        void StopCoroutines()
        {
            if (_crAIMove != null)
            {
                StopCoroutine(_crAIMove);
            }
        }

        void OnExitToMenu()
        {
            StopCoroutines();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGames[i, j].FadeOut();
                }
            }
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < rowCount; j++)
                {
                    _listSlots[j, i].FadeOut(); //play the fadeout animation                    
                }
            }
            
            if (_lineBigO.gameObject.activeSelf) {
                _lineBigO.Shrink();
            }
            if (_lineBigX.gameObject.activeSelf)
            {
                _lineBigX.Shrink();
            }
            StartCoroutine(WaitAndDestroySlotObjects()); //destroy the slot objects once the fadeout animation is over
        }

        /// <summary>
        /// Destroys the slot objects after 1 second
        /// </summary>
        IEnumerator WaitAndDestroySlotObjects()
        {
            yield return new WaitForSeconds(1);
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _localGames[i, j].Destroy(); //destroy the local game big X/Os
                }
            }
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < rowCount; j++)
                {
                    Destroy(_listSlots[j, i].gameObject); //destroy this slot gameObject                    
                }
            }
            Destroy(_lineBigO.gameObject);
            Destroy(_lineBigX.gameObject);
            Reset(false);
        }

        /// <summary>
        /// The AI move coroutine
        /// </summary>
        IEnumerator _crAIMove = null;
        // Update is called once per frame
        void Update()
        {
            if (_bAIPlay && Time.frameCount != _playerPlayFrameCount
                && !_BMarkAnimationInProgress && !_BLineAnimationInProgress && !_BBigMarkAnimationInProgress)
            {
                _prevEmptyPositions.Clear();
                List<Position> positions = _mctsBoard.GetEmptyPositions();
                foreach (Position pos in positions)
                {
                    _prevEmptyPositions.Add(pos);
                }
                
                _bAIPlay = false;
                _bAIProcessing = true;
                _crAIMove = _mcts.FindNextMove(_mctsBoard, MCTSBoard.StateIdP2);
                StartCoroutine(_crAIMove);
                
                //UIThinkPanel.Instance.SetState(false);
            }
            if(_bAIProcessing)
            {               
                UIInGameMenu.Instance.SetAIProgress(_mcts.Progress);
            }
        }


        bool BPlayInRandom()
        {
            int mult = 100;
            float random = Random.Range(0, 100 * mult);
            if(random > _aiAccuracyPercentages[GameSettings.Instance.Difficulty] * mult)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Called when AI has finished 'thinking'
        /// </summary>
        /// <param name="board">The new board state</param>
        void OnAIProcessFinished(MCTSBoard board)
        {
            _mctsBoard = (Board)board;
            Slot aiPlaySlot = _listSlots[_mctsBoard.lastMove.x, _mctsBoard.lastMove.y];
            if(BPlayInRandom()) //if a random slot is to be played depending on the accuracy level
            {
                
                int randomIndex = Random.Range(0, _prevEmptyPositions.Count);
                Position randomPosition = _prevEmptyPositions[randomIndex]; // pick a random position
                aiPlaySlot = _listSlots[randomPosition.x, randomPosition.y];
            }
            PlaySlot(aiPlaySlot, false);
            _bAIProcessing = false;
            UIInGameMenu.Instance.SetAIProgress(1);
            UIInGameMenu.Instance.SetTurnNotification(true);
        }

        private void LateUpdate()
        {
            
        }

        /// <summary>
        /// Returns the row index of the first slot in the local/mini game the given slot is located in
        /// </summary>
        /// <param name="slot">The slot of which the first row index is needed</param>    
        int GetLocalGameFirstSlotRowIndex(Slot slot)
        {
            return (slot.RowIndex / 3) * 3;
        }

        int GetLocalGameFirstSlotRowIndex(int slotRow)
        {
            return (slotRow / 3) * 3;
        }
        /// <summary>
        /// Returns the column index of the first slot in the local/mini game the given slot is located in
        /// </summary>
        /// <param name="slot">The slot of which the first row index is needed</param>    
        int GetLocalGameFirstSlotColumnIndex(Slot slot)
        {
            return (slot.ColumnIndex / 3) * 3;
        }

        int GetLocalGameFirstSlotColumnIndex(int slotCol)
        {
            return (slotCol / 3) * 3;
        }


        /// <summary>
        /// Checks if the last move that was made resulted in a victory condition in a mini/local game
        /// </summary>
        /// <param name="lastMarkedRowIndex">The row index of the last marked slot</param>
        /// <param name="lastMarkedColIndex">The column index of the last marked slot</param>
        /// <param name="slots">The slot state values. Every location in the array is the state of that slot</param>
        /// <param name="lastSlotState">The state of the last marked slot. (X or O)</param>
        /// <param name="winSlots">The slots in a line which caused the win. This array is used as an output by the function</param>
        /// <returns></returns>
        public bool BCheckForWinLocal(int lastMarkedRowIndex, int lastMarkedColIndex, int[][] slots, int lastSlotState
            , Index2[] winSlots)
        {
            
            int slotRow = lastMarkedRowIndex;
            int slotColumn = lastMarkedColIndex;

            int localGameRowStart = GetLocalGameFirstSlotRowIndex(lastMarkedRowIndex);
            int localGameColumnStart = GetLocalGameFirstSlotColumnIndex(lastMarkedColIndex);


            int markedCountHorizontal = 0; //number of slots in a row that is marked the same as lastSlotState

            for (int i = 0; i < 3; i++) //check all 3 slots in this row, starting from the left most one
            {
                int checkSlotRow = slotRow;
                int checkSlotCol = i + localGameColumnStart;
                int checkSlotState = slots[checkSlotRow][checkSlotCol]; //a slot in the row
                if (checkSlotState == lastSlotState) //this slot has the same marking as the last player's mark/slot-state
                {
                    winSlots[i].Set(checkSlotRow, checkSlotCol);// checkSlot;
                    markedCountHorizontal++;
                }
            }
            if (markedCountHorizontal == 3) //3 in a row is of the same slot type as the last marked slot
            {
                return true; //it's a win
            }

            int markedCountVertical = 0; //numbe rof slots in a column that is marked the same as lastSlotState
            for (int i = 0; i < 3; i++)
            {
                int checkSlotRow = i + localGameRowStart;
                int checkSlotCol = slotColumn;
                int checkSlotState = slots[checkSlotRow][checkSlotCol]; // a slot in the column
                if (checkSlotState == lastSlotState)//this slot has the same marking as the last player's mark/slot-state
                {
                    winSlots[i].Set(checkSlotRow, checkSlotCol);// checkSlot;
                    markedCountVertical++;
                }
            }
            if (markedCountVertical == 3) //3 in a column is of the same slot type as the last marked slot
            {
                return true; //win
            }

            int markedDiagonalCount = 0;
            if (slotRow % 3 == slotColumn % 3) //the marked slot is located in a right-upward diagonal (.-') of one of the mini games 
            {
                for (int i = 0; i < 3; i++)
                {
                    int checkSlotRow = i + localGameRowStart;
                    int checkSlotCol = i + localGameColumnStart;
                    int checkSlotState = slots[checkSlotRow][checkSlotCol]; //a slot in the diagonal
                    if (checkSlotState == lastSlotState) //this slot has the same marking as the last player's mark/slot-state
                    {
                        winSlots[i].Set(checkSlotRow, checkSlotCol);// checkSlot;
                        markedDiagonalCount++;
                    }
                }

                if (markedDiagonalCount == 3) //3 slots in a horizontal line has the same slot state
                {
                    return true;
                }
            }

            markedDiagonalCount = 0;
            if ((slotRow % 3 + slotColumn % 3 == 2)) //the marked slot is located in a left upward diagonal (`-.) of one of the mini games 
            {
                for (int i = 0; i < 3; i++)
                {                    
                    int checkSlotRow = i + localGameRowStart;
                    int checkSlotCol = localGameColumnStart + 2 - i;
                    int checkSlotState = slots[checkSlotRow][checkSlotCol]; //a slot in the diagonal
                    if (checkSlotState == lastSlotState)//this slot has the same marking as the last player's mark/slot-state
                    {
                        winSlots[i].Set(checkSlotRow, checkSlotCol);
                        markedDiagonalCount++;
                    }
                }
            }
            if (markedDiagonalCount == 3) //3 slots in a horizontal line has the same slot state
            {
                return true;
            }
            return false; //horizontal, vertical and diagonal check failed. Win condition not met
            
        }



        Index2[] _winSlotIndices = new Index2[3];
        Slot[] _winSlots = new Slot[3];
        /// <summary>
        /// Checks if the last move that was made resulted in a victory condition in a mini/local game
        /// </summary>
        /// <param name="lastMarkedSlot">The slot that was marked in the last move</param>
        /// <param name="lastMarkedSlot">The slot that was marked in the last move</param>
        /// <param name="winSlots">The 3 slots which caused the win. This will be used as an output by the function</param>
        /// <returns>True if the move resulted in a victory</returns>
        public bool BCheckForWinLocal(Slot lastMarkedSlot, SlotState lastSlotState, Slot[] winSlots)
        {

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    _slotsArray[i][j] = (int)_listSlots[i, j].GetSlotState();
                }
            }
            bool bLocalWin = BCheckForWinLocal(lastMarkedSlot.RowIndex, lastMarkedSlot.ColumnIndex, _slotsArray, (int)lastSlotState
                , _winSlotIndices);
            if (bLocalWin)
            {
                for (int i = 0; i < winSlots.Length; i++)
                {
                    winSlots[i] = _listSlots[_winSlotIndices[i].rowIndex, _winSlotIndices[i].columnIndex];
                }
            }
            return bLocalWin;
            
        }

        private void OnDestroy()
        {
            
        }
    }

}