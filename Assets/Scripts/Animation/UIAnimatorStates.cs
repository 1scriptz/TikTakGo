using System;
using UltimateTicTacToe;
using UnityEngine;

namespace UltimateTicTacToe
{
    public class UIAnimatorStates : AnimatorStates
    {
        public override Type AnimatorStatesType
        {
            get
            {
                return GetType();
            }
        }

        public readonly AnimationParameter fadeInFromLeft;
        public readonly AnimationParameter fadeInFromRight;
        public readonly AnimationParameter fadeOutToRight;
        public readonly AnimationParameter fadeOutToLeft;
        public readonly AnimationParameter popup;
        public readonly AnimationParameter popout;
        public readonly AnimationParameter stayMid;


        public UIAnimatorStates(Animator animator) : base(animator)
        {
            fadeInFromLeft = new AnimationParameter("FadeInFromLeft", AnimParameterType.Trigger, this, animator);
            fadeInFromRight = new AnimationParameter("FadeInFromRight", AnimParameterType.Trigger, this, animator);
            fadeOutToRight = new AnimationParameter("FadeOutToRight", AnimParameterType.Trigger, this, animator);
            fadeOutToLeft = new AnimationParameter("FadeOutToLeft", AnimParameterType.Trigger, this, animator);
            popup = new AnimationParameter("PopUp", AnimParameterType.Trigger, this, animator);
            popout = new AnimationParameter("PopOut", AnimParameterType.Trigger, this, animator);
            stayMid = new AnimationParameter("StayMid", AnimParameterType.Trigger, this, animator);
        }

    }

}