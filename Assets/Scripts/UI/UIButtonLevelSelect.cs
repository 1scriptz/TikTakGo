using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
    public delegate void OnLevelSelectedListener(GameObject level);
    /// <summary>
    /// Script that is used on level/theme selection buttons
    /// </summary>
    public class UIButtonLevelSelect : MonoBehaviour
    {
        [Tooltip("Whether or not this level requires subscription to be unlocked")]
        /// <summary>
        /// Whether or not this level requires subscription to be unlocked
        /// </summary>
        [SerializeField] bool _bRequiresSubscription = true;


        [Tooltip("The level/background object")]
        /// <summary>
        /// The level/background object
        /// </summary>
        [SerializeField] GameObject _level = null;
        /// <summary>
        /// Images that need to be shown if the level is locked
        /// </summary>
        [SerializeField] Image[] _imagesLock = null;

        /// <summary>
        /// This event will be fired whenever a level selection button is clicked
        /// </summary>
        public static event OnLevelSelectedListener OnLevelSelectedEvent;
        // Use this for initialization
        void Start()
        {
            if(!_bRequiresSubscription || GameSettings.Instance.BSubscriptionActive) //if doesn't require subscription or if subscription is active
            {
                foreach(Image image in _imagesLock)
                {
                    image.gameObject.SetActive(false); //hide the lock images
                }
            }
            OnLevelSelectedEvent += OnLevelSelected; //register for the event      
            EventManager.Instance.OnSubscriptionStateChangedEvent += OnSubscriptionStateChanged;

        }

        /// <summary>
        /// Called when any of the level selection buttons is pressed
        /// </summary>
        /// <param name="level">The level that was selected</param>
        void OnLevelSelected(GameObject level)
        {
            if(level!=_level) //if this is not the level that was picked
            {
                _level.SetActive(false); //disable this button's level
            }
        }

        // Update is called once per frame
        void Update()
        {

        }

        void OnSubscriptionStateChanged()
        {

            if(_bRequiresSubscription) //if this level needs subscription to be clickable
            {
                foreach(Image image in _imagesLock)
                {
                    image.gameObject.SetActive(!GameSettings.Instance.BSubscriptionActive); //update the visibility of the lock images
                }
            }
        }

        public void OnClick()
        {
            
            if (!_bRequiresSubscription || GameSettings.Instance.BSubscriptionActive)//if the button doesn require subscription or the user has purchased the subscription
            {
                EventManager.Instance.InvokeUIPressEvent();
                _level.SetActive(true);
                if (OnLevelSelectedEvent != null)
                {
                    OnLevelSelectedEvent.Invoke(_level); //fire the level selection event
                }
            }

        }

        private void OnDestroy()
        {
            OnLevelSelectedEvent = null;
        }
    }

}