using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateTicTacToe
{
    /// <summary>
    /// Controls the X and O marks
    /// </summary>
    public class Mark : MonoBehaviour
    {

        /// <summary>
        /// The name of the grow animation parameter
        /// </summary>
        [SerializeField] string _parameterNameGrow = "Grow";
        [SerializeField] string _parameterNameShrink = "Shrink";
        [SerializeField] string _parameterNameWobble = "Wobble";

        [SerializeField] Animator _animator = null;

        /// <summary>
        /// The hash equivalent of the grow parameter's string name. Using int hashes gives a slight performance boost. Not really necessary in a small game like this
        /// </summary>
        int _parameterHashGrow = -1;
        /// <summary>
        /// The hash equivalent of the shrink parameter's string name. Using int hashes gives a slight performance boost. Not really necessary in a small game like this
        /// </summary>
        int _parameterHashShrink = -1;
        /// <summary>
        /// The hash equivalent of the wobble parameter's string name. Using int hashes gives a slight performance boost. Not really necessary in a small game like this
        /// </summary>
        int _parameterHashWobble = -1;
        

        // Use this for initialization
        void Start()
        {

        }

        public void Init()
        {
            _parameterHashGrow = Animator.StringToHash(_parameterNameGrow);
            _parameterHashShrink = Animator.StringToHash(_parameterNameShrink);
            _parameterHashWobble = Animator.StringToHash(_parameterNameWobble);

        }


        public void Grow()
        {
            _animator.SetTrigger(_parameterHashGrow);
        }

      
        public void Shrink()
        {
            _animator.SetTrigger(_parameterHashShrink);
        }

        public void Wobble()
        {
            _animator.SetTrigger(_parameterNameWobble);
        }

        // Update is called once per frame
        void Update()
        {

        }
    }

}