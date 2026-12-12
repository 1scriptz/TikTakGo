using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{

    public delegate void OnExitAnimationCompleteListener();
    public class UILevelSelection : UIBaseSingleton<UILevelSelection>
    {
        [SerializeField] Button _buttonSubscription = null;
        [SerializeField] Scrollbar _scrollBarVertical = null;
        //[SerializeField] List<GameObject> _backgrounds = null;
        protected override void Awake()
        {
            base.Awake();
        }
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
            EventManager.Instance.OnSubscriptionStateChangedEvent += OnSubscriptionStateChanged;
            UIButtonLevelSelect.OnLevelSelectedEvent += OnLevelSelected;
            _scrollBarVertical.value = 1;
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (GameStateManager.CurrentState == GameState.LevelSelect)
            {
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                    OnClickClose(false); //go back to menu
                }
            }
        }

        void OnSubscriptionStateChanged()
        {
            _buttonSubscription.gameObject.SetActive(!GameSettings.Instance.BSubscriptionActive);
        }
        
        public override void PopUp()
        {
            base.PopUp();
            GameStateManager.Instance.currentState = GameState.LevelSelect;
            _buttonSubscription.gameObject.SetActive(!GameSettings.Instance.BSubscriptionActive);

        }

        public void OnClickClose()
        {
            OnClickClose(true);
        }

        public void OnClickClose(bool playSound)
        {
            //FadeOut(Direction.Right);
            //UIMainMenu.Instance.FadeIn();
            GameStateManager.Instance.currentState = GameState.MainMenu;
            PopOut();

            if (playSound)
            {
                EventManager.Instance.InvokeUIPressEvent();
            }
        }

        public void OnClickUnlockAll()
        {
            UIEntryScreen.Instance.FadeInFromLevelSelect();
        }

        public event OnExitAnimationCompleteListener OnExitAnimationCompleteEvent;


        void ExitAnimationComplete()
        {
            if (GameStateManager.Instance.currentState != GameState.LevelSelect) //if not in level selection state (this means that entry to another screen is in progress. For example main menu))
            {
                return;
            }
            base.OnFadeOutComplete();
            if (OnExitAnimationCompleteEvent != null)
            {
                OnExitAnimationCompleteEvent.Invoke();
            }
        }
        /// <summary>
        /// Called by an event in FadeOutLeft animation 
        /// </summary>
        public override void OnFadeOutComplete()
        {
            ExitAnimationComplete();
        }

        public override void OnPopOutComplete()
        {
            ExitAnimationComplete();
        }
        /// <summary>
        /// Called when one of the level select buttons is pressed
        /// </summary>
        /// <param name="level"></param>
        void OnLevelSelected(GameObject level)
        {
            //FadeOut(Direction.Left);
            PopOut();
        }
        
    }

}