using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UltimateTicTacToe
{
    public class Node
    { 

        /// <summary>
        /// The state of this node
        /// </summary>
        State state;
        /// <summary>
        /// The parent of this node
        /// </summary>
        Node parent;
        /// <summary>
        /// All the child nodes of this node
        /// </summary>
        List<Node> childArray;

        public static int count = 0;

        ~Node()
        {
            count--;
        }

        public Node(MCTSBoard boardInstance)
        {
            state = new State(boardInstance, false);
            childArray = new List<Node>(80);
            count++;
        }

        public Node(State state)
        {
            this.state = state;
            childArray = new List<Node>(80);
            count++;
        }

        public Node(State state, Node parent, List<Node> childArray)
        {
            this.state = state;
            this.parent = parent;
            this.childArray = childArray;
            count++;
        }

        public Node(Node node)
        {
            this.childArray = new List<Node>(80);
            this.state = new State(node.GetState());
            if (node.GetParent() != null)
                this.parent = node.GetParent();
            List<Node> childArray = node.GetChildArray();
            for (int i = 0; i < childArray.Count; i++)
            {
                this.childArray.Add(new Node(childArray[i]));
            }
            count++;
        }

        public State GetState()
        {
            return state;
        }

        public void SetState(State state)
        {
            this.state = state;
        }

        public Node GetParent()
        {
            return parent;
        }

        public void SetParent(Node parent)
        {
            this.parent = parent;
        }

        public List<Node> GetChildArray()
        {
            return childArray;
        }

        public void SetChildArray(List<Node> childArray)
        {
            this.childArray = childArray;
        }


        public Node GetRandomChildNode()
        {
            int noOfPossibleMoves = this.childArray.Count;
            int selectRandom = Random.Range(0, noOfPossibleMoves);// (int)(Math.random() * ((noOfPossibleMoves - 1) + 1));
            return this.childArray[selectRandom];
        }

        public Node GetChildWithMaxScore()
        {
            Node max = childArray[0];
            int childArrayCount = childArray.Count;
            for (int i = 0; i < childArrayCount; i++)
            {
                Node n = childArray[i];
                if (n.GetState().GetWinScore() > max.GetState().GetWinScore())
                {
                    max = n;
                }
            }
            return max;
        }
    }

}