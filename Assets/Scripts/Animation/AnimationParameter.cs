using UnityEngine;
using System;

namespace UltimateTicTacToe
{

    [System.Serializable]
    public class AnimationParameter
    {
        public string parameterName;
        public AnimParameterType parameterType;
        protected int _parameterHash;
        public int NameHash
        {
            get
            {
                return _parameterHash;
            }
        }
		public static AnimationParameter None = new AnimationParameter ("None", AnimParameterType.Trigger, null);
		protected AnimatorStates _animatorStates = null;
		public AnimationParameter(string name, AnimParameterType paramType, AnimatorStates animatorStates) 
        {
           
            this.parameterName = name;
			this.parameterType = paramType;
			Init (animatorStates, _animator);
        }
		protected Action _OnSetCallback = null;

        

		Animator _animator = null;
		public AnimationParameter(string name, AnimParameterType paramType, AnimatorStates animatorStates, Animator animator)
			: this(name, paramType, animatorStates) {
			_animator = animator;
		}


		/// <summary>
		/// Init must be called if an AnimationParameter was serialized and set/created from the Unity Editor
		/// </summary>
		public void Init(AnimatorStates animatorStates, Animator animator) {
			_parameterHash = Animator.StringToHash(parameterName);
			_animatorStates = animatorStates;
			_animator = animator;
		}

		/// <summary>
		/// Sets the animtor instance on which the parameters will be set/unset
		/// </summary>
		/// <param name="animator">Animator.</param>
		public void SetAnimator(Animator animator) {
			_animator = animator;
		}
	
        public void CalculateHash()
        {
            _parameterHash = Animator.StringToHash(parameterName);
        }
        

		public virtual void Set() {
			Set (_animator);
		}

		/// <summary>
		/// Sets the paramter
		/// </summary>
		/// <param name="animator">Animator.</param>
		/// <param name="bUnsetLast">If set to <c>true</c> will reset/override the last set parameter. This way, there won't be a need to keep track and reset any previously set parameter</param>
		public virtual void Set(Animator animator)
        {
            if (parameterType == AnimParameterType.Bool)
            {
                animator.SetBool(_parameterHash, true);
            }
            else if (parameterType == AnimParameterType.Trigger)
            {
                animator.SetTrigger(_parameterHash);
            }
			if(_OnSetCallback!=null) {
				_OnSetCallback ();
			}

			if(_animatorStates!=null) {
				if (_animatorStates.lastSetParameter != null && _animatorStates.lastSetParameter!=this) {
					_animatorStates.lastSetParameter.UnSetAny (_animatorStates.lastSetAnimator);
				}
				_animatorStates.lastSetParameter = this;
				_animatorStates.lastSetAnimator = animator;

			}

		
        }

		public bool Compare(int layerIndex, int hashToCompare) {
			return Compare (_animator, layerIndex, hashToCompare);
		}
        public bool Compare(Animator animator, int layerIndex, int hashToCompare)
        {
            return animator.GetAnimatorTransitionInfo(layerIndex).nameHash == _parameterHash;
        }

		public void UnSet() {
			UnSet (_animator);
		}

        public void UnSet(Animator animator)
        {
            if (parameterType == AnimParameterType.Bool)
            {
                animator.SetBool(_parameterHash, false);
            }
            else if (parameterType == AnimParameterType.Trigger)
            {
                Debug.LogError("Cannot unset the trigger named>>" + parameterName);
            }
        }

		public void UnSetAny() {
			UnSetAny (_animator);
		}

		public void UnSetAny(Animator animator) {
			if (parameterType == AnimParameterType.Bool)
			{
				animator.SetBool(_parameterHash, false);
			}
			else if (parameterType == AnimParameterType.Trigger)
			{
				ResetTrigger (animator);
			}
		}

		public void ResetTrigger() {
			ResetTrigger (_animator);
		}

        public void ResetTrigger(Animator animator)
        {
            
            if (parameterType == AnimParameterType.Bool)
            {
                Debug.LogError("Cannot untrigger the bool named>>" + parameterName);
            }
            else if (parameterType == AnimParameterType.Trigger)
            {
                animator.ResetTrigger(_parameterHash);
            }
        }

		public bool GetBool() {
			return GetBool (_animator);
		}

        public bool GetBool(Animator animator)
        {
            if (parameterType == AnimParameterType.Bool)
            {
                return animator.GetBool(_parameterHash);
            }
            else
            {
                Debug.LogError("Parameter is not a bool to getBool");
                return false;

            }
        }

    }
}