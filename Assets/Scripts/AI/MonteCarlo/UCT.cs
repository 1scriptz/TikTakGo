using System;
using System.Collections.Generic;
using System.Linq;

namespace UltimateTicTacToe
{
    /// <summary>
    /// Helper class for calcuating UCT (Upper Confidence Bound 1 applied to trees) values
    /// </summary>
    public class UCT
    {

        /// <summary>
        /// Calculates the UCT value for a node
        /// </summary>
        /// <param name="totalVisit">The numbder of times the node was visited</param>
        /// <param name="nodeWinScore">The cumulative win score of the node</param>
        /// <param name="nodeVisit">Number of times the node was visited</param>
        public static double UCTValue(int totalVisit, double nodeWinScore, int nodeVisit)
        {
            if (nodeVisit == 0)
            {
                return int.MaxValue;
            }
            return (nodeWinScore / nodeVisit) + 1.41 * Math.Sqrt(Math.Log(totalVisit) / nodeVisit);
        }

        /// <summary>
        /// Finds the child with the highest UCT value for the given node
        /// </summary>
        /// <param name="node">The node whose best child is to be found</param>
        /// <returns>The child of the given node which has the highest UCT value</returns>
        public static Node FindBestNodeWithUCT(Node node)
        {
            int parentVisit = node.GetState().GetVisitCount();
            List<Node> childArray = node.GetChildArray();

            Node bestNode = childArray[0];

            for (int i = 1; i < childArray.Count; i++)
            {
                Node checkNode = childArray[i];
                if( UCTValue(parentVisit, checkNode.GetState().GetWinScore(), checkNode.GetState().GetVisitCount())
                    > UCTValue(parentVisit, bestNode.GetState().GetWinScore(), bestNode.GetState().GetVisitCount()) )
                {
                    bestNode = checkNode;
                }
            }
            /* return node.GetChildArray().Aggregate((n1, n2) => UCTValue(parentVisit, n1.GetState().GetWinScore()
                 , n1.GetState().GetVisitCount())
             >= UCTValue(parentVisit, n2.GetState().GetWinScore(), n2.GetState().GetVisitCount()) ? n1 : n2); //from the list, return the node with the highest uct value
             */
            return bestNode;
        }
    }

}