using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
   

    /// <summary>
    /// Class handling the UI in the gameplay screen
    /// </summary>
    public class UIInGameMenu : UIBaseSingleton<UIInGameMenu>
    {

       /* [SerializeField] GameObject _panelPause = null;
        [SerializeField] GameObject _panelDifficulty = null;*/

        [SerializeField] GameObject _panelExitConfirmation = null;
        [SerializeField] UIAnimationScript _uiButtonMenu = null;
        [SerializeField] UIAnimationScript _uiButtonReset = null;
        [SerializeField] UIAnimationScript _uiTurnNotificationPlayer = null;
        [SerializeField] UIAnimationScript _uiTurnNotificationAI = null;
        [SerializeField] AIThinkAnimation _aiThinkAnimation = null;
        [SerializeField] Slider _sliderDifficulty = null;
        [SerializeField] Button _buttonSoundOn = null;
        [SerializeField] Button _buttonMusicOn = null;
        [SerializeField] Button _buttonSoundOff = null;
        [SerializeField] Button _buttonMusicOff = null;
        [SerializeField] TMP_Text _textResetConfirmation = null;
        [SerializeField] Button _buttonResetConfirmationYes = null;
        [SerializeField] Button _buttonResetConfirmationNo = null;
        [SerializeField] Button _buttonResetActive = null;
        [SerializeField] Button _buttonReset = null;
        [SerializeField] Button _buttonHome = null;
        [SerializeField] Button _buttonHomeActive = null;
        [SerializeField] GameObject _homeConfirmation = null;

        protected override void Awake()
        {
            base.Awake();
        }

       
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
            UILevelSelection.Instance.OnExitAnimationCompleteEvent += Init;
            GameBoard.Instance.OnGameWinEvent += OnGameWin;
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (GameStateManager.CurrentState == GameState.GameScreen)
            {
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                    if (!UIPausePanel.Instance.BVisible) //if the menu panel is not showing
                    {
                        OnClickPause(false); //toggle it's visibility
                    }
                }
            }
        }

        /// <summary>
        /// Called when the level selection UI fades out. Time to start the game
        /// </summary>
        public void Init()
        {
            _bGameWin = false;
            _uiButtonMenu.FadeIn();
            _uiButtonReset.FadeIn();
            
            GameStateManager.Instance.currentState = GameState.GameScreen;
            _buttonSoundOff.gameObject.SetActive(!GameSettings.Instance.BSoundOn);
            _buttonSoundOn.gameObject.SetActive(GameSettings.Instance.BSoundOn);
            _buttonMusicOff.gameObject.SetActive(!GameSettings.Instance.BMusicOn);
            _buttonMusicOn.gameObject.SetActive(GameSettings.Instance.BMusicOn);
            _sliderDifficulty.value = GameSettings.Instance.Difficulty;
            
        }



        bool _bGameWin = false;
        void OnGameWin(GameWinEventData data)
        {
            _bGameWin = true;
            _uiButtonMenu.FadeOut();
            _uiButtonReset.FadeOut();
            if (_uiTurnNotificationAI.gameObject.activeSelf)
            {
                _uiTurnNotificationAI.FadeOut();
            }
            if (_uiTurnNotificationPlayer.gameObject.activeSelf)
            {
                _uiTurnNotificationPlayer.FadeOut();
            }
            EventManager.Instance.InvokeOnGameOverEvent(data.winningSlotState);
        }


        /// <summary>
        /// Sets the progress of the ai 'think' animation
        /// </summary>
        /// <param name="progress"></param>
        public void SetAIProgress(float progress)
        {
            _aiThinkAnimation.SetProgress(progress);
        }

        /// <summary>
        /// Set's the turn notification which implies whose turn it is
        /// </summary>
        /// <param name="bPlayersTurn">Whether it's player's turn or the AI's turn</param>
        public void SetTurnNotification(bool bPlayersTurn)
        {
            if(_bGameWin) //if the game has already been won
            {
                return; //return
            }
            if(bPlayersTurn)
            {
                _uiTurnNotificationPlayer.gameObject.SetActive(true);
                _uiTurnNotificationPlayer.FadeIn();
                _uiTurnNotificationAI.gameObject.SetActive(false);
                /*if (_uiTurnNotificationAI.bFadedIn) //if this UI is already faded in. (It's not when the game starts)
                {
                    _uiTurnNotificationAI.FadeOut();
                }*/
            }
            else
            {
                _uiTurnNotificationAI.gameObject.SetActive(true);
                _uiTurnNotificationAI.FadeIn();
                _uiTurnNotificationPlayer.gameObject.SetActive(false);
                /*if (_uiTurnNotificationPlayer.bFadedIn)//if this UI is already faded in. (It's not when the game starts)
                {
                    _uiTurnNotificationPlayer.FadeOut();
                }*/
            }
        }

        public void OnClickPause()
        {
            OnClickPause(true);
        }
        /// <summary>
        /// In-game menu button clicked
        /// </summary>
        public void OnClickPause(bool bPlaySound)
        {
            //_panelPause.gameObject.SetActive(true); //display pause window
            UIPausePanel.Instance.PopUp();
            UIDifficultyPanel.Instance.PopOut();
            _buttonResetConfirmationYes.gameObject.SetActive(false);
            _buttonResetConfirmationNo.gameObject.SetActive(false);
            _textResetConfirmation.gameObject.SetActive(false);
            _buttonResetActive.gameObject.SetActive(false);
            _buttonReset.gameObject.SetActive(true);
            OnClickHomeConfirmationNo();
            if (bPlaySound) {
                EventManager.Instance.InvokeUIPressEvent();
            }
        }

        public void OnClickReset()
        {
            // UIGameEnd.Instance.FadeOut(Direction.Right);
            _buttonReset.gameObject.SetActive(false);
            _buttonResetActive.gameObject.SetActive(true);
            _buttonResetConfirmationYes.gameObject.SetActive(true);
            _buttonResetConfirmationNo.gameObject.SetActive(true);
            _textResetConfirmation.gameObject.SetActive(true);
            EventManager.Instance.InvokeUIPressEvent();
            OnClickHomeConfirmationNo();

        }

        public void OnClickResetYes()
        {
            GameBoard.Instance.Reset(true);
            //_panelPause.gameObject.SetActive(false);
            UIPausePanel.Instance.PopOut();
            _buttonReset.gameObject.SetActive(true);
            _buttonResetActive.gameObject.SetActive(false);
            _buttonResetConfirmationYes.gameObject.SetActive(false);
            _buttonResetConfirmationNo.gameObject.SetActive(false);
            _textResetConfirmation.gameObject.SetActive(false);
            EventManager.Instance.InvokeUIPressEvent();
            EventManager.Instance.InvokeGameResetEvent();
        }

        public void OnClickResetNo()
        {
            _buttonReset.gameObject.SetActive(true);
            _buttonResetActive.gameObject.SetActive(false);
            _buttonResetConfirmationYes.gameObject.SetActive(false);
            _buttonResetConfirmationNo.gameObject.SetActive(false);
            _textResetConfirmation.gameObject.SetActive(false);
            EventManager.Instance.InvokeUIPressEvent();
        }


        public void OnClickDifficultyEasy()
        {
            _sliderDifficulty.value = 0;
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickDifficultyMedium()
        {
            _sliderDifficulty.value = 1;
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickDifficultyHard()
        {
            _sliderDifficulty.value = 2;
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickDifficulty()
        {
            //_panelDifficulty.gameObject.SetActive(true);
            UIDifficultyPanel.Instance.PopUp();
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnValueChangedSliderDifficulty()
        {
            GameSettings.Instance.Difficulty = (int)_sliderDifficulty.value;
            GameBoard.Instance.SetDifficulty((int)_sliderDifficulty.value);
            EventManager.Instance.InvokeUIPressEvent();

        }

        public void OnClickMusic() 
        {
            GameSettings.Instance.BMusicOn = !GameSettings.Instance.BMusicOn; //toggle music status
            _buttonMusicOff.gameObject.SetActive(!GameSettings.Instance.BMusicOn);
            _buttonMusicOn.gameObject.SetActive(GameSettings.Instance.BMusicOn);
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickSound()
        {
            GameSettings.Instance.BSoundOn = !GameSettings.Instance.BSoundOn; //toggle sound
            _buttonSoundOff.gameObject.SetActive(!GameSettings.Instance.BSoundOn);
            _buttonSoundOn.gameObject.SetActive(GameSettings.Instance.BSoundOn);
            EventManager.Instance.InvokeSoundToggleEvent(GameSettings.Instance.BSoundOn);
            EventManager.Instance.InvokeUIPressEvent();
        }

        

        

        public void OnClickHome()
        {
            _buttonHome.gameObject.SetActive(false);
            _buttonHomeActive.gameObject.SetActive(true);
            _homeConfirmation.SetActive(true);
            EventManager.Instance.InvokeUIPressEvent();
            OnClickResetNo();
        }

        public void OnClickHomeConfirmationYes()
        {
            _uiButtonMenu.FadeOut();
            _uiButtonReset.FadeOut();
            EventManager.Instance.InvokeExitToMainMenu();
            //_panelPause.gameObject.SetActive(false);
            //_panelDifficulty.gameObject.SetActive(false);
            UIDifficultyPanel.Instance.PopOut();
            UIPausePanel.Instance.PopOut();
            UIMainMenu.Instance.FadeIn();
            UIMenuBackground.Instance.FadeIn(Direction.Right);
            if (_uiTurnNotificationAI.bFadedIn && _uiTurnNotificationAI.gameObject.activeSelf)
            {
                _uiTurnNotificationAI.FadeOut();
            }
            if (_uiTurnNotificationPlayer.bFadedIn && _uiTurnNotificationPlayer.gameObject.activeSelf)
            {
                _uiTurnNotificationPlayer.FadeOut();
            }
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickHomeConfirmationNo()
        {
            _buttonHome.gameObject.SetActive(true);
            _buttonHomeActive.gameObject.SetActive(false);
            _homeConfirmation.SetActive(false);
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickClosePause()
        {
            //_panelPause.gameObject.SetActive(false);
            UIPausePanel.Instance.PopOut();
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickCloseDifficulty()
        {
            //_panelDifficulty.gameObject.SetActive(false);
            UIDifficultyPanel.Instance.PopOut();
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickExit()
        {
            _panelExitConfirmation.gameObject.SetActive(true);
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickExitConfirmationYes()
        {
            EventManager.Instance.InvokeUIPressEvent();
            Application.Quit();

        }

        public void OnClickExitConfirmationNo()
        {
            _panelExitConfirmation.gameObject.SetActive(false);
            EventManager.Instance.InvokeUIPressEvent();
        }
        public void OnClickExitConfirmationCancel()
        {
            _panelExitConfirmation.gameObject.SetActive(false);
            EventManager.Instance.InvokeUIPressEvent();

        }

    }

}