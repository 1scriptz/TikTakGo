using UnityEngine;

namespace UltimateTicTacToe
{

    public enum UIState
    {
        /// <summary>
        /// UI is invisible and outside of the screen to the left
        /// </summary>
        stayingOutLeft,
        /// <summary>
        /// UI is invisible and outside of the screen to the right
        /// </summary>
        stayingOutRight,
        /// <summary>
        /// UI is in focus and is in the middle of the screen
        /// </summary>
        stayingMid
        
    }

    /// <summary>
    /// Base class for all main UI panels
    /// </summary>
    public class UIBase : MonoBehaviour
    {

        [SerializeField] protected Animator _animator = null;
        [SerializeField] UIBase _previousUI = null;


        [SerializeField] string _parameterNameFadeInFromLeft = "FadeInFromLeft";
        [SerializeField] string _parameterNameFadeInFromRight = "FadeInFromRight";
        [SerializeField] string _parameterNameFadeOutToRight = "FadeOutToRight";
        [SerializeField] string _parameterNameFadeOutToLeft = "FadeOutToLeft";
        [SerializeField] string _parameterNamePopup = "PopUp";
        [SerializeField] string _parameterNamePopout = "PopOut";
        [SerializeField] string _parameterNameStayMid = "StayMid";

        
        protected bool BActive { get; set; }

        
      
        protected virtual void Awake()
        {
            BActive = false;
        }

        // Use this for initialization
        protected virtual void Start()
        {
            
            
        }

        // Update is called once per frame
        protected virtual void Update()
        {
            if (BActive)
            {
                if (Input.GetKeyDown(KeyCode.Backspace))
                {
                    OnBackPressed();
                }
            }
        }


        /// <summary>
        /// Called by an event in FadeOutLeft animation 
        /// </summary>
        public virtual void OnFadeOutComplete()
        {           

        }

        public virtual void OnFadeInComplete()
        {

        }
        /// <summary>
        /// Called by an event in the PopOut animation
        /// </summary>
        public virtual void OnPopOutComplete()
        {

        }

        protected virtual void OnBackPressed()
        {
            
            FadeOut(Direction.Right);
            _previousUI.FadeIn();
            
        }


        protected UIState _uiState = UIState.stayingOutRight;
        /// <summary>
        /// Should this UI be ignored in <see cref="ObjectInteraction"/>'s click block when it fades out and not when it fades in.
        /// </summary>
        [SerializeField] protected bool _bIgnoreOnFadeOut = false;


        public virtual void FadeIn(Direction direction)
        {

            _bVisible = true;
            if (_bIgnoreOnFadeOut)
            {
                ObjectInteractionIgnoreList.Instance.ignoreList.Remove(_animator.gameObject); //don't ignore after fading in
            }
            if (direction == Direction.Right)
            {
                _uiState = UIState.stayingMid;
                _animator.SetTrigger(_parameterNameFadeInFromLeft);
            }
            else
            {
                _uiState = UIState.stayingMid;
                //_stateMachine.SetState(_behaviourStates.stayingMid);
                _animator.SetTrigger(_parameterNameFadeInFromRight);
            }
            BActive = true;
        }

        public virtual void FadeIn()
        {

            _bVisible = true;
            if (_uiState == UIState.stayingOutLeft)
            {
                FadeIn(Direction.Right);
            }
            else
            {
                FadeIn(Direction.Left);
            }
            
        }

        public virtual void FadeOut(Direction direction)
        {
            _bVisible = false;
            if (_bIgnoreOnFadeOut)
            {
                ObjectInteractionIgnoreList.Instance.ignoreList.Add(_animator.gameObject);
            }
            if (direction == Direction.Left)
            {
                _uiState = UIState.stayingOutLeft;

                _animator.SetTrigger(_parameterNameFadeOutToLeft);
            }
            else if(direction == Direction.Right) 
            {
                _uiState = UIState.stayingOutRight;

                _animator.SetTrigger(_parameterNameFadeOutToRight);
            }
            else
            {
                Debug.LogError("Invalid direction");
            }
            BActive = false;
        }


        /// <summary>
        /// Whether or not this UI is visible
        /// </summary>
        bool _bVisible = false;

        public bool BVisible
        {
            get
            {
                return _bVisible;
            }
        }
        /// <summary>
        /// Play the pop-up animation and show the UI
        /// </summary>
        public virtual void PopUp()
        {
            _bVisible = true;
            _animator.SetTrigger(_parameterNamePopup);
        }

        /// <summary>
        /// Play the pop-out animation and hide the UI
        /// </summary>
        public virtual void PopOut()
        {
            _bVisible = false;
            _animator.SetTrigger(_parameterNamePopout);
        }
        
        public virtual void SnapToMid()
        {
            _bVisible = true;
            _uiState = UIState.stayingMid;
            _animator.SetTrigger(_parameterNameStayMid);
        }



    }

}