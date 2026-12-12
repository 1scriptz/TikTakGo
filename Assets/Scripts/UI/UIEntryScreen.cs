
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
    /// <summary>
    /// The startup screen
    /// </summary>
    public class UIEntryScreen : UIBaseSingleton<UIEntryScreen>
    {


        [SerializeField] string _linkPrivacyPolicy = null;
        [SerializeField] string _linkTermsAndConditions = null;
        [SerializeField] string _requestUrl = "";
        /// <summary>
        /// Wait this many seconds to fetch the web entry index data and then fade in
        /// </summary>
        [SerializeField] float _fadeInMaxWaitTimeSec = 0.8f;
        [SerializeField] float _CloseButtonWaitTimeSec = 25.0f;
        [SerializeField] Button _CloseButtonObject;
        [SerializeField] List<GameObject> _listContainers = null;
        



        float _awakeTime = -1;
        protected override void Awake()
        {
            base.Awake();
            _awakeTime = Time.time;
            StartCoroutine(FetchUrl());
        }
        // Use this for initialization
        protected override void Start()
        {
            base.Start();
            if (!GameSettings.Instance.BSubscriptionActive)
            {
                FadeIn();
            }
        }


        IEnumerator FetchUrl()
        {
            if (string.IsNullOrEmpty(_requestUrl))
            {
                yield break;
            }

            using (UnityWebRequest request = UnityWebRequest.Get(_requestUrl))
            {
                request.timeout = 3;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success || request.downloadHandler == null)
                {
                    yield break;
                }

                string[] responses = request.downloadHandler.text.Split(new char[] { ':' });
                if (responses.Length > 1)
                {
                    string resp = responses[1].Replace("}", "").Replace("\"", "").Trim();
                    if (int.TryParse(resp, out int val))
                    {
                        GameSettings.Instance.EntryIndex = val;
                    }
                }
            }
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (GameStateManager.CurrentState == GameState.EntryScreen)
            {
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                    OnClickClose(false); //go back to menu
                }
            }
        }


        public override void FadeIn()
        {
            StartCoroutine(WaitAndFadeIn());
        }


        IEnumerator WaitAndFadeIn()
        {
            yield return new WaitForSecondsRealtime(_fadeInMaxWaitTimeSec);
            base.FadeIn();
            GameStateManager.Instance.currentState = GameState.EntryScreen;
            SetActiveContainer(GameSettings.Instance.EntryIndex);
        }

        public bool BFromLevelSelect
        {
            get
            {
                return _bFromLevelSelect;
            }
        }
        bool _bFromLevelSelect = false;
        public void FadeInFromLevelSelect()
        {
            base.FadeIn();
            GameStateManager.Instance.currentState = GameState.EntryScreen;
            _bFromLevelSelect = true;
            SetActiveContainer(GameSettings.Instance.EntryIndex);
        }

        public void OnClickClose()
        {
            OnClickClose(true);
        }

        void OnClickClose(bool playSound)
        {
            if(_bFromLevelSelect)
            {
                _bFromLevelSelect = false;
                OnClickCloseToLevelSelect();
                return;
            }
            FadeOut(Direction.Left);
            UIMainMenu.Instance.FadeIn();
            if (playSound)
            {
                EventManager.Instance.InvokeUIPressEvent();
            }
        }


        

        public void OnClickCloseToLevelSelect()
        {
            FadeOut(Direction.Left);
            GameStateManager.Instance.currentState = GameState.LevelSelect;
            EventManager.Instance.InvokeUIPressEvent();
        }

        public void OnClickPrivacyPolicy()
        {
            EventManager.Instance.InvokeUIPressEvent();
            Application.OpenURL(_linkPrivacyPolicy);
            
        }

        public void OnClickTermsOfService()
        {
            EventManager.Instance.InvokeUIPressEvent();
            Application.OpenURL(_linkTermsAndConditions);
           
        }

        public void OnClickTrial()
        {
            EventManager.Instance.InvokeUIPressEvent();
            
        }



        public void SetActiveContainer(int index)
        {
            if(index >= 0 && index < _listContainers.Count)
            {
                _listContainers[index].SetActive(true); //make the container for the index active
                for(int i=0; i<_listContainers.Count; i++)
                {
                    if(i!=index)
                    {
                        _listContainers[i].SetActive(false); //disable other containers
                    }
                }
            }
            else
            {
                _listContainers[0].SetActive(true);
                Debug.LogError("invalid index >>" + index + ". List size is >>" + _listContainers.Count);
            }
        }
    }

}