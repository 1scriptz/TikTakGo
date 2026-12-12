
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
    /// <summary>
    /// Holds the list of gameobject that the ObjectInteraction script should ignore
    /// </summary>
    public class ObjectInteractionIgnoreList : Singleton<ObjectInteractionIgnoreList>
    {
        protected override void Awake()
        {
            base.Awake();
        }

        /// <summary>
        /// Objects will be dynamically added and removed from this list at runtime. When a UI fadesIn, it adds itself into this list and removes when fades out
        /// </summary>
        public List<GameObject> ignoreList;
        // Use this for initialization
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }

}