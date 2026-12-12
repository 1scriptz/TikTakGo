using TMPro;
using UnityEngine;

namespace UltimateTicTacToe
{
    /// <summary>
    /// The UI that show up when the game is won/drawn
    /// </summary>
    public class UIGameEnd : UIBaseSingleton<UIGameEnd>
    {

        [SerializeField] UIAnimationScript _animationWinMessage = null;
        [SerializeField] UIAnimationScript _animationLossMessage = null;
        [SerializeField] UIAnimationScript _animationDrawMessage = null;
        [SerializeField] UIAnimationScript _animationHomeButton = null;
        [SerializeField] UIAnimationScript _animationReplayButton = null;



        protected override void Awake()
        {
            base.Awake();
        }
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
            GameBoard.Instance.OnGameWinEvent += OnGameWin;
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
        }


        /// <summary>
        /// Override fade in and don't call the base function. This UIs behaviour will be different from other panels
        /// </summary>
        public override void FadeIn()
        {
            //gameObject.SetActive(true);
            _animationReplayButton.FadeIn();
            _animationHomeButton.FadeIn();
        }

        /// <summary>
        /// Override fade out and don't call the base function. This UIs behaviour will be different from other panels
        /// </summary>
        public override void FadeOut(Direction direction)
        {
            //gameObject.SetActive(false);
            if(_animationDrawMessage.gameObject.activeSelf)
            {
                _animationDrawMessage.FadeOut();
            }
            if(_animationLossMessage.gameObject.activeSelf)
            {
                _animationLossMessage.FadeOut();
            }
            if(_animationWinMessage.gameObject.activeSelf)
            {
                _animationWinMessage.FadeOut();
            }
            _animationReplayButton.FadeOut();
            _animationHomeButton.FadeOut();
        }

        public void OnClickReset()
        {
            UIInGameMenu.Instance.Init();
            GameBoard.Instance.Reset(true);            
            FadeOut(Direction.Right);
            EventManager.Instance.InvokeUIPressEvent();

        }

        public void OnClickHome()
        {
            FadeOut(Direction.Right);            
            EventManager.Instance.InvokeExitToMainMenu();   
            UIMainMenu.Instance.FadeIn();
            UIMenuBackground.Instance.FadeIn(Direction.Right);
            EventManager.Instance.InvokeUIPressEvent();
        }

        /// <summary>
        /// Called when a player wins the game/the game draws
        /// </summary>
        /// <param name="data"></param>
        void OnGameWin(GameWinEventData data)
        {
            FadeIn();
            if(data.winningSlotState == SlotState.Empty)
            {
                _animationDrawMessage.gameObject.SetActive(true);
                _animationDrawMessage.FadeIn();// SetTrigger(_parameterNameShow);
                _animationWinMessage.gameObject.SetActive(false);
                _animationLossMessage.gameObject.SetActive(false);
            }
            else
            {
                if(data.winningSlotState == SlotState.X)
                {
                    _animationWinMessage.gameObject.SetActive(true);
                    _animationWinMessage.FadeIn();
                    _animationDrawMessage.gameObject.SetActive(false);
                    _animationLossMessage.gameObject.SetActive(false);
                }
                else
                {
                    _animationLossMessage.gameObject.SetActive(true);
                    _animationLossMessage.FadeIn();
                    _animationWinMessage.gameObject.SetActive(false);
                    _animationDrawMessage.gameObject.SetActive(false);

                }
                //_textEndMessage.text = data.winningSlotState.ToString() + " " + "wins!";
            }
        }
    }

}