using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{

    /// <summary>
    /// Class used to control the main menu background panel
    /// </summary>
    public class UIMenuBackground : UIBaseSingleton<UIMenuBackground>
    {

        protected override void Awake()
        {
            base.Awake();
            SnapToMid();
        }

        protected override void Start()
        {
            base.Start();
        }

        protected override void Update()
        {
            base.Update();
        }
    }

}