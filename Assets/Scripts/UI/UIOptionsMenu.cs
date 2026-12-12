using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
    public class UIOptionsMenu : UIBaseSingleton<UIOptionsMenu>
    {


        [SerializeField] Button _buttonSoundOn = null;
        [SerializeField] Button _buttonSoundOff = null;
        [SerializeField] Button _buttonMusicOn = null;
        [SerializeField] Button _buttonMusicOff = null;
        [SerializeField] Button _buttonRemoveAds = null;
        [SerializeField] Button _buttonRemoveAdsInactive = null;
        [SerializeField] GameObject _messageSubscriptionActive = null;

       


        protected override void Awake()
        {
            base.Awake();
        }
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
            EventManager.Instance.OnSubscriptionStateChangedEvent += OnSubscriptionStateChanged;
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (GameStateManager.CurrentState == GameState.Options)
            {
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                    OnClickClose(false); //go back to menu
                }
            }
        }

        void OnSubscriptionStateChanged()
        {
            _buttonRemoveAds.gameObject.SetActive(!GameSettings.Instance.BSubscriptionActive);
            //_buttonRemoveAdsInactive.gameObject.SetActive(GameSettings.Instance.BSubscriptionActive);
            _messageSubscriptionActive.gameObject.SetActive(GameSettings.Instance.BSubscriptionActive);
        }

        public override void PopUp()
        {
            base.PopUp();
            GameStateManager.Instance.currentState = GameState.Options;
            _buttonSoundOff.gameObject.SetActive(!GameSettings.Instance.BSoundOn);
            _buttonSoundOn.gameObject.SetActive(GameSettings.Instance.BSoundOn);
            _buttonMusicOff.gameObject.SetActive(!GameSettings.Instance.BMusicOn);
            _buttonMusicOn.gameObject.SetActive(GameSettings.Instance.BMusicOn);            
            _buttonRemoveAds.gameObject.SetActive(!GameSettings.Instance.BSubscriptionActive);
            //_buttonRemoveAdsInactive.gameObject.SetActive(GameSettings.Instance.BSubscriptionActive);
            _messageSubscriptionActive.gameObject.SetActive(GameSettings.Instance.BSubscriptionActive);

        }

        public void OnClickClose()
        {
            OnClickClose(true);
        }

        public void OnClickClose(bool bPlaySound)
        {
            if (bPlaySound)
            {
                EventManager.Instance.InvokeUIPressEvent();
            }
            PopOut();
            GameStateManager.Instance.currentState = GameState.MainMenu;
            //UIMainMenu.Instance.FadeIn();
        }


        public void OnClickMusic()
        {
            EventManager.Instance.InvokeUIPressEvent();
            GameSettings.Instance.BMusicOn = !GameSettings.Instance.BMusicOn; //toggle music status
            _buttonMusicOff.gameObject.SetActive(!GameSettings.Instance.BMusicOn);
            _buttonMusicOn.gameObject.SetActive(GameSettings.Instance.BMusicOn);
        }

        public void OnClickSound()
        {

            GameSettings.Instance.BSoundOn = !GameSettings.Instance.BSoundOn; //toggle sound
            _buttonSoundOff.gameObject.SetActive(!GameSettings.Instance.BSoundOn);
            _buttonSoundOn.gameObject.SetActive(GameSettings.Instance.BSoundOn);
            EventManager.Instance.InvokeSoundToggleEvent(GameSettings.Instance.BSoundOn);
            EventManager.Instance.InvokeUIPressEvent();
        }


        /// <summary>
        /// Generic function for all buttons that can be used to purchase something
        /// </summary>
        /// <param name="purchasableItem"></param>
        public void OnClickPurchaseItemButton(PurchasableItem purchasableItem)
        {
          //  PurchaseHelper.Instance.BuyProductID(purchasableItem.productId);
        }

        public void OnClickRemoveAds()
        {
            EventManager.Instance.InvokeUIPressEvent();
        }
                

        public void OnClickOptOut()
        {
            EventManager.Instance.InvokeUIPressEvent();
            AdjustManager.Instance.OptOut();
        }

        public void OnClickRestorePurchases()
        {
            EventManager.Instance.InvokeUIPressEvent();
        }
    }

}