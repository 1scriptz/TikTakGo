using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
    public class AIThinkAnimation : MonoBehaviour
    {
        [SerializeField] Animator _animator = null;
        [Tooltip("The name of the time parameter used in the animator")]
        /// <summary>
        /// The name of the time parameter used in the animator
        /// </summary>
        [SerializeField] string _nameTimeParameter = null;

        int _parameterHashTime = -1;
        // Use this for initialization
        void Start()
        {
            _parameterHashTime = Animator.StringToHash(_nameTimeParameter);
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void SetProgress(float progress)
        {
            _animator.SetFloat(_parameterHashTime, progress);
        }
    }

}