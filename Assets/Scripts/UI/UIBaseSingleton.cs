namespace UltimateTicTacToe
{
    /// <summary>
    /// Singleton base class for all UI related classes
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class UIBaseSingleton<T> : UIBase where T : UIBase
    {
        public static T Instance { get; set; }

        protected override void Awake()
        {
            base.Awake();
            Instance = this as T;
        }

    }

}