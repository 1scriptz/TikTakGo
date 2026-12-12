
namespace UltimateTicTacToe
{
    /// <summary>
    /// A collection of nodes and their connections
    /// </summary>
    public class Tree
    {

        Node root;
        public Tree(MCTSBoard boardInstance)
        {
            root = new Node(boardInstance);
        }

        public Tree(Node root)
        {
            this.root = root;
        }

        public Node GetRoot()
        {
            return root;
        }

        public void SetRoot(Node root)
        {
            this.root = root;
        }

        public void AddChild(Node parent, Node child)
        {
            parent.GetChildArray().Add(child);
        }
    }

}