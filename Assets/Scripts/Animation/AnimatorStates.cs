using UnityEngine;

namespace UltimateTicTacToe
{
	public abstract class AnimatorStates  {

		public AnimationParameter lastSetParameter = null;
		public Animator lastSetAnimator = null;
		public abstract System.Type AnimatorStatesType { get;}
		public AnimatorStates(Animator animator = null) {
			
		}

	}
}
