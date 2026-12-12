
namespace UltimateTicTacToe
{
    /// <summary>
    /// Position with x and y indices
    /// </summary>
    public struct Position
    {

        public int x, y;

        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Set(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

}