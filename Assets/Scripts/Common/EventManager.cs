using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{

    public delegate void OnExitToMainMenu();
    public delegate void OnGameOverListener(SlotState slotState);
    public delegate void OnSoundToggle(bool bSoundOn);
    public delegate void OnUIPress();
    public delegate void OnGameResetListener();
    public delegate void OnSubscriptionStateChangedListener();
    /// <summary>
    /// GameBoard is reset/initialized for another game
    /// </summary>
    public delegate void OnGameBoardInitListener();

    /// <summary>
    /// A class that defines common events that will be invoked from multiple classes
    /// </summary>
    public class EventManager : Singleton<EventManager>
    {
        protected override void Awake()
        {
            base.Awake();
        }

        // Use this for initialization
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public event OnExitToMainMenu OnExitToMainMenuEvent;
        public event OnSoundToggle OnSoundToggleEvent;
        public event OnGameOverListener OnGameOverEvent;
        public event OnSubscriptionStateChangedListener OnSubscriptionStateChangedEvent;
        public event OnGameBoardInitListener OnGameBoardInitedEvent;
        /// <summary>
        /// This will be fired when the game is reset by clicking the reset button in the pause menu
        /// </summary>
        public event OnGameResetListener OnGameResetEvent;
        /// <summary>
        /// Event for whenever a UI element is pressed. Common use is for playing sound effect when a ui button is pressed
        /// </summary>
        public event OnUIPress OnUIPressEvent;

        public void InvokeSoundToggleEvent(bool bSoundOn)
        {
            if(OnSoundToggleEvent!=null)
            {
                OnSoundToggleEvent.Invoke(bSoundOn);
            }
        }

        public void InvokeUIPressEvent()
        {
            if(OnUIPressEvent!=null)
            {
                OnUIPressEvent.Invoke();
            }
        }

        public void InvokeExitToMainMenu()
        {
            if(OnExitToMainMenuEvent!=null)
            {
                OnExitToMainMenuEvent.Invoke();
            }
        }

        public void InvokeOnGameOverEvent(SlotState slotState)
        {
            if(OnGameOverEvent!=null)
            {
                OnGameOverEvent.Invoke(slotState);
            }
        }

        public void InvokeGameResetEvent()
        {
            if(OnGameResetEvent!=null)
            {
                OnGameResetEvent.Invoke();
            }
        }

        public void InvokeSubscriptionStateChangedEvent()
        {
            if(OnSubscriptionStateChangedEvent!=null)
            {
                OnSubscriptionStateChangedEvent.Invoke();
            }
        }

        public void InvokeGameBoardInitedEvent()
        {
            if(OnGameBoardInitedEvent!=null)
            {
                OnGameBoardInitedEvent.Invoke();
            }
        }
    }

}