using UnityEngine;

namespace UltimateTicTacToe
{
    public class SoundManager : Singleton<SoundManager>
    {
     

        [SerializeField] AudioSource _audioSourceUI = null;
        [SerializeField] AudioSource _audioSourcePlayer = null;
        [SerializeField] AudioSource _audioSourceOpponent = null;
        


        [SerializeField] AudioClip _audioClipUIPress = null;
        [SerializeField] AudioClip _audioClipPlayerMark = null;
        [SerializeField] AudioClip _audioClipOpponentMark = null;
        [SerializeField] AudioClip _audioClipPlayerWinLocal = null;
        [SerializeField] AudioClip _audioClipOpponentWinLocal = null;
        [SerializeField] AudioClip _audioClipPlayerWin = null;
        [SerializeField] AudioClip _audioClipOpponentWin = null;
        [SerializeField] AudioClip _audioClipDraw = null;
        

        protected override void Awake()
        {
            base.Awake();
        }

        // Use this for initialization
        void Start()
        {
            GameBoard.Instance.OnSlotMarkEvent += OnSlotMarked;
            GameBoard.Instance.OnLocalGameWinEvent += OnLocalGameWin;
            GameBoard.Instance.OnGameWinEvent += OnGameWin;
            EventManager.Instance.OnSoundToggleEvent += OnSoundToggled;
            EventManager.Instance.OnUIPressEvent += OnUIPressed;
            OnSoundToggled(GameSettings.Instance.BSoundOn); //Update the audio source status on game start
        }

        // Update is called once per frame
        void Update()
        {

        }


        void OnSoundToggled(bool bSoundOn)
        {
            //AudioListener.pause = bSoundOn;
            //AudioListener.volume = bSoundOn ? 100 : 0;

            if (!bSoundOn)
            {
                _audioSourceOpponent.volume = 0;
                _audioSourceUI.volume = 0;
                _audioSourcePlayer.volume = 0;
            }
            else
            {
                _audioSourceOpponent.volume = 1;
                _audioSourceUI.volume = 1;
                _audioSourcePlayer.volume = 1;
            }

        }


        void OnUIPressed()
        {
            if (GameSettings.Instance.BSoundOn)
            {
                _audioSourceUI.clip = _audioClipUIPress;
                _audioSourceUI.Play();
            }
        }

        void OnSlotMarked(SlotMarkedEventData data)
        {
            if(data.bPlayerMark)
            {
                _audioSourcePlayer.clip = _audioClipPlayerMark;
                _audioSourcePlayer.Play();
            }
            else
            {
                _audioSourceOpponent.clip = _audioClipOpponentMark;
                _audioSourceOpponent.Play();
            }
        }

        void OnLocalGameWin(LocalGameWinEventData data)
        {
            if (data.bPlayerWin)
            {
                _audioSourcePlayer.clip = _audioClipPlayerWinLocal;
                _audioSourcePlayer.Play();
            }
            else
            {
                _audioSourceOpponent.clip = _audioClipOpponentWinLocal;
                _audioSourceOpponent.Play();
            }
        }

        void OnGameWin(GameWinEventData data)
        {
            if (data.winningSlotState == SlotState.X) //player wins
            {
                _audioSourcePlayer.clip = _audioClipPlayerWin;
                _audioSourcePlayer.Play();
            }
            else if(data.winningSlotState == SlotState.O)//opponent wins
            {
                _audioSourceOpponent.clip = _audioClipOpponentWin;
                _audioSourceOpponent.Play();
            }
            else //draw
            {
                _audioSourceOpponent.clip = _audioClipDraw;
                _audioSourceOpponent.Play();
            }
        }
    }

}