
using System.Collections.Generic;
using UltimateTicTacToe;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UltimateTicTacToe
{

    /// <summary>
    /// A class that filters OnMouseUp unity event by checking if there is an object in front of this gameobject. Could be a UI object or a normal gameObject
    /// </summary>
    public class ObjectInteraction : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        , IPointerClickHandler, IPointerUpHandler, IPointerDownHandler

    {

        //[SerializeField]
        //private List<GameObject> m_relatedUIPanels = null;


        /*  public void AddRelatedObject(GameObject relatedObject)
          {
              m_relatedUIPanels.Add(relatedObject);
          }
          */
        List<GameObject> _ignoreList = null;
        void Start()
        {
            _ignoreList = ObjectInteractionIgnoreList.Instance.ignoreList;
        }


        public void OnPointerUp(PointerEventData eventData)
        {


        }


        public void OnPointerDown(PointerEventData eventData)
        {

        }


        private void OnMouseDown()
        {

        }




        public delegate void OnMouseUpListener();
        public event OnMouseUpListener OnMouseUpEvent;

        private void OnMouseUp()
        {
            // Debug.LogError("mouseUp");
            PointerEventData l_ped = new PointerEventData(EventSystem.current);
            l_ped.position = Input.mousePosition;

            bool l_brelatedUIHit = false;
            Transform l_transform;

            GameObject l_raycastHitGameObject = ((CustomStandaloneInputModule)EventSystem.current.currentInputModule)
                .PointerEventDataLeft().pointerEnter;//.GetPointerEventData(0, out pointerData, true);

            // GameObject l_raycastHitGameObject = pointerData.pointerEnter;


            if (l_raycastHitGameObject != null)
            {


                for (int i = 0; i < _ignoreList.Count; i++)
                {
                    GameObject l_g = _ignoreList[i];

                    if (l_raycastHitGameObject == l_g)
                    {
                        l_brelatedUIHit = true;
                    }
                    else
                    {
                        l_transform = l_raycastHitGameObject.transform.parent;//l_r.gameObject.transform.parent;
                        int l_count = 0;
                        while (l_transform != null && l_count < 1000)
                        {
                            l_count++;

                            if (l_transform.gameObject == l_g)
                            {
                                l_brelatedUIHit = true;
                                break;
                            }
                            else
                            {
                                l_transform = l_transform.parent;
                            }

                        }

                    }
                }
            }

            if (!l_brelatedUIHit && l_raycastHitGameObject != null)
            {
                return;
            }

            if (OnMouseUpEvent != null)
            {
                OnMouseUpEvent.Invoke();
            }



        }

        /// <summary>
        /// Checks the related user interface hit.
        /// </summary>
        /// <returns><c>true</c>, if related user interface hit was checked, <c>false</c> otherwise.</returns>
        /// <param name="o_isHitListEmpty">O is hit list empty.</param>
        public bool CheckRelatedUIHit(out bool o_isHitListEmpty)
        {
            o_isHitListEmpty = true;
            PointerEventData l_ped = new PointerEventData(EventSystem.current);

            l_ped.position = Input.mousePosition;
            //List<RaycastResult> l_hits = new List<RaycastResult> ();
            //EventSystem.current.RaycastAll (l_ped, l_hits);


            bool l_brelatedUIHit = false;
            Transform l_transform;
            //foreach (RaycastResult l_r in l_hits) {
            GameObject l_raycastHitGameObject = ((CustomStandaloneInputModule)EventSystem.current.currentInputModule).PointerEventDataLeft().pointerEnter;

            if (l_raycastHitGameObject != null && l_raycastHitGameObject.activeInHierarchy)
            {
                //if (l_hits.Count > 0) {
                //RaycastResult l_r = l_ped.pointerCurrentRaycast; //l_hits [0];

                foreach (GameObject l_g in _ignoreList)
                {
                    //	if (l_r.gameObject.name == l_g.name) {
                    if (l_raycastHitGameObject == l_g)
                    {
                        l_brelatedUIHit = true;
                    }
                    else
                    {
                        l_transform = l_raycastHitGameObject.transform.parent;//l_r.gameObject.transform.parent;
                        int l_count = 0;
                        while (l_transform != null && l_count < 1000)
                        {
                            l_count++;

                            if (l_transform.gameObject == l_g)
                            {
                                l_brelatedUIHit = true;
                                break;
                            }
                            else
                            {
                                l_transform = l_transform.parent;
                            }

                        }


                    }
                }
                if (!l_brelatedUIHit)
                {
                    Debug.LogError("obj>>" + l_raycastHitGameObject.name);
                }
            }
            o_isHitListEmpty = l_raycastHitGameObject == null ? true : false;//l_hits.Count==0?true:false;                          
            return l_brelatedUIHit;
        }

        /// <summary>
        /// Raises the pointer enter event.
        /// </summary>
        /// <param name="a_eventData">A event data.</param>
        public void OnPointerEnter(PointerEventData a_eventData)
        {

        }

        /// <summary>
        /// Raises the pointer exit event.
        /// </summary>
        /// <param name="a_eventData">A event data.</param>
        public void OnPointerExit(PointerEventData a_eventData)
        {


        }

        /// <summary>
        /// Raises the pointer click event.
        /// </summary>
        /// <param name="a_eventData">A event data.</param>
        public void OnPointerClick(PointerEventData a_eventData)
        {

        }

        /// <summary>
        /// Raises the mouse over event.
        /// </summary>
        void OnMouseOver()
        {

        }

        /// <summary>
        /// Raises the mouse exit event.
        /// </summary>
        void OnMouseExit()
        {

        }


    }
}