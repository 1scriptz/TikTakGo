using UnityEngine;

namespace UltimateTicTacToe
{
    public enum GameState
    {
        EntryScreen,
        SubscriptionPopup,
        MainMenu,
        Options,
        LevelSelect,
        GameScreen
    }

    public class GameStateManager : Singleton<GameStateManager>
    {
      
        public static GameState CurrentState
        {
            get
            {
                return Instance.currentState;
            }
            set
            {
                Instance.currentState = value;
            }
        }
        public GameState currentState = GameState.EntryScreen;

        protected override void Awake()
        {
            base.Awake();
        }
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