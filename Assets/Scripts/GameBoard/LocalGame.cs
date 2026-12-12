using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
    /// <summary>
    /// The state of a local game
    /// </summary>
    public enum LocalGameState
    {
        /// <summary>
        /// All of the slots have been marked, but no-one won
        /// </summary>
        Full = -1,
        /// <summary>
        /// No-one has won this mini-game and there are still empty slots
        /// </summary>
        NotFull = 0,
        /// <summary>
        /// X won the slot
        /// </summary>
        X = 1,
        /// <summary>
        /// O won the slot
        /// </summary>
        O = 2
    }
    /// <summary>
    /// Class that represents a mini/local game
    /// </summary>
    public class LocalGame 
    {

        /// <summary>
        /// The slots in the minigame
        /// </summary>
        Slot[,] _slots = new Slot[3, 3];

        public Slot[,] ChildSlots { get { return _slots; } }

        LocalGameState _state = LocalGameState.NotFull;
        public LocalGameState State
        {
            get
            {
                return _state;
            }
            set
            {
                if( value == LocalGameState.X)
                {
                    SetLocalGameWin(true);
                    SetChildSlotsState(false); //de-colorize the smaller Xs and Os
                }
                else if(value == LocalGameState.O)
                {
                    SetLocalGameWin(false);
                    SetChildSlotsState(false); //de-colorize the smaller Xs and Os
                }
                else if(value == LocalGameState.Full)
                {
                    SetChildSlotsState(false); //de-colorize the smaller Xs and Os
                }
                
                _state = value;
            }
        }


       

        int _rowIndex = -1;
        int _colIndex = -1;

        public int RowIndex { get { return _rowIndex; } }
        public int ColumnIndex { get { return _colIndex; } }

        public LocalGame(int rowIndex, int columnIndex)
        {
            _rowIndex = rowIndex;
            _colIndex = columnIndex;
        }

        /// <summary>
        /// The slot that is at the center of this local game
        /// </summary>
        Slot _centerSlot = null;

        public Slot CenterSlot { get { return _centerSlot; } }

        /// <summary>
        /// Add a slot as the child of this local game
        /// </summary>
        public void AddChildSlot(Slot slot)
        {
            int relativeChildRowIndex = slot.RowIndex % 3;
            int relativeChildColumnIndex = slot.ColumnIndex % 3;
            _slots[relativeChildRowIndex, relativeChildColumnIndex] = slot;
            if(slot.RowIndex % 3 == 1 && slot.ColumnIndex % 3 == 1)
            {
                _centerSlot = slot;
            }
        }


        

        GameObject _bigX = null;
        GameObject _bigO = null;



        /// <summary>
        /// Big X icon's AnimationScript
        /// </summary>
        Mark _bigXMark = null;

        /// <summary>
        /// Reference to big O icon's AnimationScript
        /// </summary>
        Mark _bigOMark = null;

        Line _lineX = null;
        Line _lineO = null;
        Line _lineInactive = null;
        /// <summary>
        /// Adds the different graphic assets related to a local game. Eg: Big X/O icons, connector lines...
        /// </summary>
        /// <param name="bigX">The X icon</param>
        /// <param name="bigO">The O icon</param>
        public void SetGraphics(GameObject bigX, GameObject bigO, Line lineX, Line lineO, Line lineInactive)
        {
            _bigX = bigX;
            _bigO = bigO;
            _bigX.transform.position = _centerSlot.transform.position;
            _bigO.transform.position = _centerSlot.transform.position;
            _bigXMark = _bigX.GetComponentInChildren<Mark>(); //get the UIAnimationScript in the child sprite object
            _bigOMark = _bigO.GetComponentInChildren<Mark>(); //get the UIAnimationScript in the child sprite object
            _bigXMark.Init(); //initialize the script since it's gameObject is going to be deactivated
            _bigOMark.Init(); //initialize the script since it's gameObject is going to be deactivated            
            _lineX = lineX;
            _lineO = lineO;
            _lineInactive = lineInactive;
        }

        /// <summary>
        /// Whether or not this slots in this local game is interactable. Once the local game is won/all the slots are marked it becomes non-interactable. Interactability also changes depending on the last play
        /// </summary>
        bool _bInteractable = true;

        public bool GetInteractabilityState()
        {
            return _bInteractable;
        }
        /// <summary>
        /// Makes the child slots interactable/non-interactable
        /// </summary>
        /// <param name="bInteractable">Whether or not the child slots should be interactable</param>
        public void SetChildSlotsState(bool bInteractable)
        {
            _bInteractable = bInteractable;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _slots[i, j].BInteractable = bInteractable;
                }
            }
        }
        

        /// <summary>
        /// Greys out all the graphics icons in this local game
        /// </summary>
        public void GreyOutAll()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _slots[i, j].GreyOutXO();                    
                }
            }
            if(_lineO.gameObject.activeSelf || _lineX.gameObject.activeSelf) //if an X or O's line is active in this local game
            {
                _lineO.gameObject.SetActive(false); //disable this line if it was active
                _lineX.gameObject.SetActive(false); //disable this line if it was active
                _lineInactive.gameObject.SetActive(true); //draw the inactive line in the place of the other line
            }
        }

        /// <summary>
        /// Draws the connector line
        /// </summary>
        /// <param name="bXLine">Whether to draw the X's connector line or O's connector line</param>
        public void DrawLine(bool bXLine, Vector3 start, Vector3 end, float lineWidthMultiplier)
        {
            if(bXLine)
            {
                _lineX.SetEnds(start, end, lineWidthMultiplier);
                _lineX.gameObject.SetActive(true);
                _lineX.Draw();
            }
            else
            {
                _lineO.SetEnds(start, end, lineWidthMultiplier);
                _lineO.gameObject.SetActive(true);
                _lineO.Draw();
            }
            _lineInactive.SetEnds(start, end, lineWidthMultiplier);
        }

        /// <summary>
        /// Enables the big X or O icon at the center of this local game
        /// </summary>        
        /// <param name="bXWin">If true, the X icon will be activated/deactivated, otherwise  the O icon</param>
        public void SetLocalGameWin(bool bXWin)
        {
            if(bXWin)
            {
                _bigX.gameObject.SetActive(true);
                _bigXMark.Grow();
            }
            else
            {
                _bigO.gameObject.SetActive(true);
                _bigOMark.Grow();
            }
            GreyOutAll();
        }


        public void Wobble()
        {
            if (_state == LocalGameState.X)
            {
                _bigX.gameObject.SetActive(true);
                _bigXMark.Wobble();
            }
            else
            {
                _bigO.gameObject.SetActive(true);
                _bigOMark.Wobble();
            }
        }

        /// <summary>
        /// Destroys the big X/O icons
        /// </summary>
        public void Destroy()
        {
            Object.Destroy(_bigOMark.gameObject);
            Object.Destroy(_bigXMark.gameObject);
            Object.Destroy(_lineInactive.gameObject);
            Object.Destroy(_lineO.gameObject);
            Object.Destroy(_lineX.gameObject);
            
        }

        /// <summary>
        /// Fades out the big X/O icon that is on this local game
        /// </summary>
        public void FadeOut()
        {
            
            if(_state == LocalGameState.X)
            {
                
                _bigXMark.Shrink();
                
               // UnityEditor.EditorApplication.isPaused = true;
            }
            else if(_state == LocalGameState.O)
            {
                
                _bigOMark.Shrink();
                
               // UnityEditor.EditorApplication.isPaused = true;
            }
            _lineInactive.Shrink();
        }

        /// <summary>
        /// Whether or not this local game is full
        /// </summary>
        /// <returns></returns>
        public bool BFull()
        {
            int markedCount = 0; //number of marked slots
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if(_slots[i,j].GetSlotState() != SlotState.Empty)
                    {
                        markedCount++;
                    }
                }
            }

            if(markedCount == 9) //all 9 slots are marked
            {
                return true;
            }
            else
            {
                return false;
            }
        }
      
    }

}