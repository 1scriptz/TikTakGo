using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
    public class UIMainMenu : UIBaseSingleton<UIMainMenu>
    {

        [SerializeField] GameObject _overlayGraphicsXO = null;
        [SerializeField] Animator _animatorLogo = null;
        [SerializeField] string _parameterNameLogoPlay = null;
        [SerializeField] float _logoAnimationReplayDelaySec = 20;
        protected override void Awake()
        {
            base.Awake();
        }

        /// <summary>
        /// Image component of the logo
        /// </summary>
        Image _imageLogo = null;
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
            _imageLogo = _animatorLogo.gameObject.GetComponentInChildren<Image>();
            UIButtonLevelSelect.OnLevelSelectedEvent += OnLevelSelected;
            if (GameSettings.Instance.BSubscriptionActive)
            {
                FadeIn();
            }

        }

        /// <summary>
        /// Called when the player selects a level and the game starts
        /// </summary>
        /// <param name="level"></param>
        void OnLevelSelected(GameObject level)
        {
            FadeOut(Direction.Left);
            _overlayGraphicsXO.SetActive(false);
            UIMenuBackground.Instance.gameObject.SetActive(false); //disable the menu background
    }
        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (GameStateManager.CurrentState == GameState.MainMenu)
            {
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                  //  Application.Quit();
                }
                if(Time.time - _lastLogoAnimationTime > _logoAnimationReplayDelaySec)
                {
                    _lastLogoAnimationTime = Time.time;
                    _animatorLogo.SetTrigger(_parameterNameLogoPlay);
                }
            }
        }

        /// <summary>
        /// Time stamp at which the logo animation was played last
        /// </summary>
        float _lastLogoAnimationTime = -1;
        public override void FadeIn()
        {
            base.FadeIn();
            GameStateManager.Instance.currentState = GameState.MainMenu;
            _overlayGraphicsXO.gameObject.SetActive(true);
            UIMenuBackground.Instance.gameObject.SetActive(true);
            _lastLogoAnimationTime = Time.time;
            _imageLogo.enabled = false; //disable the image component, this will be enabled when the fadein animation completes and the animation is replayed

            
        }

        public void OnClickPlay()
        {
            //FadeOut(Direction.Left);
            //UILevelSelection.Instance.FadeIn();
            UILevelSelection.Instance.PopUp();
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickOptions()
        {
            //FadeOut(Direction.Left);
            //UIOptionsMenu.Instance.FadeIn();
            UIOptionsMenu.Instance.PopUp();
            EventManager.Instance.InvokeUIPressEvent();

        }


        IEnumerator EnableLogoImageNextFrame()
        {
            yield return new WaitUntil(() => { return Time.frameCount > _frameCountFadeInComplete; });
            _imageLogo.enabled = true;
        }


        /// <summary>
        /// The index of the frame in which the fade in animation was completed
        /// </summary>
        int _frameCountFadeInComplete = -1;
        /// <summary>
        /// Called from the FadeIn animation when it completes
        /// </summary>
        public override void OnFadeInComplete()
        {
            base.OnFadeInComplete();
            _frameCountFadeInComplete = Time.frameCount;
            _imageLogo.enabled = false; //disable the image component and re-enable it in the next frame when the animation actually starts
            _animatorLogo.SetTrigger(_parameterNameLogoPlay); //play the animation (this will only take effect in the next frame. annoying)
            StartCoroutine(EnableLogoImageNextFrame());
        }

        public void OnClickExit()
        {
            EventManager.Instance.InvokeUIPressEvent();
            Application.Quit();

        }

    }

}