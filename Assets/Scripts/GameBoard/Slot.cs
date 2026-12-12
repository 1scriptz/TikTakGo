using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
    public enum SlotState
    {
        Empty = 0,
        X = 1,
        O = 2
    }

    public delegate void OnMarkAttemptListener(Slot slot);
    /// <summary>
    /// Class representing an empty tic tac toe slot
    /// </summary>
    public class Slot : MonoBehaviour
    {
        [SerializeField] Animator _animator = null;
        [SerializeField] string _parameterNameFadeIn = "FadeIn";
        [SerializeField] string _parameterNameFadeOut = "FadeOut";
        [SerializeField] Mark _xMarkActive = null;
        [SerializeField] Mark _oMarkActive = null;
        [SerializeField] GameObject _xObjectInActive = null;
        [SerializeField] GameObject _oObjectInActive = null;
        [SerializeField] ObjectInteraction _objectInteraction = null;

        public SpriteRenderer spriteRendererActive = null;
        [SerializeField] SpriteRenderer _spriteRendererInactive = null;


        int _parameterHashFadeIn = -1;
        int _parameterHashFadeOut = -1;
        // Use this for initialization
        void Start()
        {
            _parameterHashFadeIn = Animator.StringToHash(_parameterNameFadeIn);
            _parameterHashFadeOut = Animator.StringToHash(_parameterNameFadeOut);

        }

        /// <summary>
        /// Empty, marked X or marked O
        /// </summary>
        SlotState _slotState = SlotState.Empty;

        public SlotState GetSlotState()
        {
            return _slotState;
        }

        public int RowIndex { get { return _rowIndex; } }
        public int ColumnIndex { get { return _columnIndex; } }

        /// <summary>
        /// The local game this slot belongs to
        /// </summary>
        LocalGame _localGame = null;

        public LocalGame GetLocalGame()
        {
            return _localGame;
        }
            
        /// <summary>
        /// The index of this slot in the list row-wise
        /// </summary>
        int _rowIndex = -1;
        /// <summary>
        /// The index of this slot in the list column-wise
        /// </summary>
        int _columnIndex = -1;
        /// <summary>
        /// Init function is added so that anything that needs to be immediately initialized upon creation of this object gets initialized. The start function won't be called till the next frame since if this object is created dynamically
        /// </summary>
        public void Init(int rowIndex, int colIndex, LocalGame localGame, SlotState slotState = SlotState.Empty)
        {
            _rowIndex = rowIndex;
            _columnIndex = colIndex;
            _localGame = localGame;
            _parameterHashFadeIn = Animator.StringToHash(_parameterNameFadeIn);
            _parameterHashFadeOut = Animator.StringToHash(_parameterNameFadeOut);
            _objectInteraction.OnMouseUpEvent += ProcessMouseUp;
            _slotState = slotState;
            _xMarkActive.Init();
            _oMarkActive.Init();
        }

        public static event OnMarkAttemptListener OnMarkAttemptEvent;

        /// <summary>
        /// Called by <see cref="ObjectInteraction"/> when player clicks on this slot
        /// </summary>
        void ProcessMouseUp()
        {
            if(OnMarkAttemptEvent!=null)
            {
                if (GetSlotState() != SlotState.Empty || !BInteractable) //already marked or shouldn't be interacted with
                {

                    return;
                }
                OnMarkAttemptEvent.Invoke(this); //fire the event
            }
        }

        /// <summary>
        /// Whether or not this block can be marked. When a mini/local game is won, all slots in that local game become un-interactable
        /// </summary>
        bool _bInteractable = true;

        public bool BInteractable
        {
            get
            {
                return _bInteractable;
            }
            set
            {
                spriteRendererActive.enabled = value; //enable or disable the overlay depending on whether this slot is on or not
                _spriteRendererInactive.enabled = !value;                    
                _bInteractable = value;
            }
        }

        /// <summary>
        /// Changes the X/O slot icon to a color less version.
        /// </summary>
        public void GreyOutXO()
        {
            if (_slotState == SlotState.X)
            {
                _xMarkActive.gameObject.SetActive(false);
                _xObjectInActive.SetActive(true);
            }
            else if (_slotState == SlotState.O)
            {
                _oMarkActive.gameObject.SetActive(false);
                _oObjectInActive.SetActive(true);
            }
        }

        /// <summary>
        /// play the fade in animation
        /// </summary>
        public void FadeIn()
        {           
            _animator.SetTrigger(_parameterHashFadeIn);
        }

        /// <summary>
        /// Play the fade out animation
        /// </summary>
        public void FadeOut()
        {            
            _animator.SetTrigger(_parameterHashFadeOut);
        }

        /// <summary>
        /// Marks the slot O or X
        /// </summary>
        /// <param name="x">Whether to mark with X or O</param>
        public void Mark(bool x)
        {
            if(x)
            {
                _xMarkActive.gameObject.SetActive(true);
                _xMarkActive.Grow();
                _slotState = SlotState.X;
            }
            else
            {
                _oMarkActive.gameObject.SetActive(true);
                _oMarkActive.Grow();
                _slotState = SlotState.O;
            }

        }

        public void Wobble()
        {
            if (_slotState == SlotState.X)
            {
                _xMarkActive.gameObject.SetActive(true);
                _xMarkActive.Wobble();
                
            }
            else
            {
                _oMarkActive.gameObject.SetActive(true);
                _oMarkActive.Wobble();
                
            }
        }
        // Update is called once per frame
        void Update()
        {

        }

        public static void Reset()
        {
            OnMarkAttemptEvent = null;
        }
    }

}