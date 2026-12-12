using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{

    public delegate void OnSlotMarkedListener(SlotMarkedEventData data);
    public delegate void OnLocalGameWinListener(LocalGameWinEventData data);
    public delegate void OnGameWinListener(GameWinEventData data);
    /// <summary>
    /// Class containing data structures used in various GameBoard related events
    /// </summary>
    
    public struct SlotMarkedEventData
    {
        /// <summary>
        /// The slot that was marked
        /// </summary>
        public Slot slot;
        /// <summary>
        /// Whether it was the player or the opponent that marked this slot
        /// </summary>
        public bool bPlayerMark;

        public SlotMarkedEventData(Slot slot, bool bPlayerMark)
        {
            this.slot = slot;
            this.bPlayerMark = bPlayerMark;
        }
    }

    public struct LocalGameWinEventData
    {
        /// <summary>
        /// Whether it's player that has won the local game
        /// </summary>
        public bool bPlayerWin;
        public LocalGameWinEventData(bool bPlayerWin)
        {
            this.bPlayerWin = bPlayerWin;
        }
    }

    public struct GameWinEventData
    {
        public SlotState winningSlotState;
        public GameWinEventData(SlotState winningSlotState)
        {
            this.winningSlotState = winningSlotState;
        }
    }
    

}