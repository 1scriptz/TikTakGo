using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
    public class UISubscriptionSuccessfulPopup : UIBase//UIBaseSingleton<UISubscriptionSuccessfulPopup>
    {


       


        protected override void Awake()
        {
            base.Awake();
        }
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (GameStateManager.CurrentState == GameState.SubscriptionPopup)
            {
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                    OnClickClose(false); //go back to menu
                }
            }
        }


        GameState _prevState = GameState.EntryScreen;
        public override void PopUp()
        {
            base.PopUp();
            _prevState = GameStateManager.Instance.currentState;
            GameStateManager.Instance.currentState = GameState.SubscriptionPopup;
        }
        public void OnClickClose()
        {
            OnClickClose(true);
        }

        public void OnClickClose(bool bPlaySound)
        {
            if (bPlaySound)
            {
                EventManager.Instance.InvokeUIPressEvent(); //invoke the UI press event. Mainly, this causes UI click sound to play
            }
            PopOut();
            if (_prevState == GameState.EntryScreen)
            {
                GameStateManager.Instance.currentState = GameState.MainMenu;
                UIEntryScreen.Instance.FadeOut(Direction.Left);
                UIMainMenu.Instance.FadeIn();
            }
            //UIMainMenu.Instance.FadeIn();
        }
        
        public void OnClickOk()
        {
            OnClickClose();
        }

      
    }

}