using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateTicTacToe
{
    public class Line : MonoBehaviour
    {
        [SerializeField] SpriteRenderer _spriteRenderer = null;
        [SerializeField] Animator _animator = null;

        [SerializeField] string _parameterNameDraw = "Draw";
        [SerializeField] string _parameterNameShrink = "Shrink";
       
        // Use this for initialization
        void Start()
        {
            Init();
           
        }


        float _defaultSizeX = -1;
        float _defaultSizeY = -1;

        /// <summary>
        /// Initializes variables related to this class. This function should be called if the gameobject is going to be 
        /// deactivated immediately after spawning (because the Start() or Awake() functions won't get called till the 
        /// gameObject in reactivated.)
        /// </summary>
        public void Init()
        {
            _defaultSizeX = _spriteRenderer.bounds.size.x;
            _defaultSizeY = _spriteRenderer.bounds.size.y;
        }

        public void SetEnds(Vector3 start, Vector3 end, float widthMultipier)
        {
            float length = (start - end).magnitude;
            float lengthMultiplier = length / _defaultSizeX;
            Vector3 lineSize = _spriteRenderer.size;
            lineSize.x = _defaultSizeX * lengthMultiplier;
            lineSize.y = _defaultSizeY * widthMultipier;
            _spriteRenderer.size = lineSize;
            //Vector3 midPosition = (start + end) / 2;
            transform.position = start; //the pivot is at left, not center
            transform.right = (end - transform.position).normalized;
            
        }
      
        IEnumerator EnableSpriteRendererNextFrame()
        {
            yield return new WaitUntil(() => { return Time.frameCount != _drawStartFrameCount; });
            _spriteRenderer.enabled = true;
        }

        int _drawStartFrameCount = -1;
        public void Draw()
        {
            
            _spriteRenderer.enabled = false;
            _drawStartFrameCount = Time.frameCount;
            StartCoroutine(EnableSpriteRendererNextFrame());
            _animator.SetTrigger(_parameterNameDraw);
        }

        public void Shrink()
        {
            _animator.SetTrigger(_parameterNameShrink);
        }
        // Update is called once per frame
        void Update()
        {
        }
    }

}