using System;
using System.Collections.Generic;
using UnityEngine;

namespace Alkibit.Collections
{
    /// <summary>
    /// The A* pathfinding algorithm
    /// </summary>
    public static class AStar
    {

        public class PathNotFoundException : Exception
        {
            public PathNotFoundException(PathfindingContext context) { throw new Exception($"A* path finding algorithm could not find a valid route from {context.start} to {context.end}"); }
        }

        public class PathTooLongException : Exception
        {
            public PathTooLongException(PathfindingContext context) { throw new Exception($"A* path finding algorithm took more than {context.maxIterations} steps to find route from {context.start} to {context.end}"); }
        }
        /// <summary>
        /// A class used as a Node in AStar pathfinding
        /// </summary>
        public class Node
        {
            /// <summary>
            /// The position of the node globally
            /// </summary>
            public Vector2 position;
            /// <summary>
            /// The general cost of getting to the node from the start
            /// </summary>
            public float gCost = 0;
            /// <summary>
            /// The heuristic cost estimate of getting from end to the node
            /// </summary>
            public float hCost = 0;
            /// <summary>
            /// The final cost, a summ of G cost and H cost
            /// </summary>
            public float fCost { get { return gCost + hCost; } }
            /// <summary>
            /// The parent of the node or from which node it has been explored/opened
            /// </summary>
            public Node parent;
            public Node(Vector2 position, float gCost = 0f, float hCost = 0f, Node parent = null)
            {
                this.position = position;
                this.gCost = gCost;
                this.hCost = hCost;
                this.parent = parent;
            }
        }

        /// <summary>
        /// The enum to switch between all DistanceMethods
        /// </summary>
        public enum DistanceMethod
        {
            /// <summary>
            /// A distance method for four directional movement - straight lines only
            /// </summary>
            Manhattan,
            /// <summary>
            /// A distance method for eight directional movement - straight lines and diagonals
            /// </summary>
            Chebyshev,
            /// <summary>
            /// A distance method for 360 degree movement
            /// </summary>
            Euclidean
        }

        /// <summary>
        /// All the distance methods in AStar
        /// </summary>
        public static class DistanceMethods
        {
            /// <summary>
            /// A distance method for four directional movement - straight lines only
            /// </summary>
            public static float Manhattan(Vector2 a, Vector2 b)
            {
                return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
            }
            /// <summary>
            /// A distance method for eight directional movement - straight lines and diagonals
            /// </summary>
            public static float Chebyshev(Vector2 a, Vector2 b)
            {
                return 1.41f * Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
            }
            /// <summary>
            /// A distance method for 360 degree movement
            /// </summary>
            public static float Euclidean(Vector2 a, Vector2 b)
            {
                return Mathf.Sqrt(Mathf.Pow(a.x - b.x, 2) + Mathf.Pow(a.y - b.y, 2));
            }
        }
        /// <summary>
        /// All the ways AStar algorithm is going to allow the pathfinding routes
        /// </summary>
        [Serializable]
        public class MovementRules
        {
            /// <summary>
            /// One of the rules or the direction to move for MovementRules
            /// </summary>
            [Serializable]
            public class Rule
            {
                /// <summary>
                /// The direction of the difference to move from a node
                /// </summary>
                public Vector2 direction;
                /// <summary>
                /// The cost of moving that way
                /// </summary>
                public float cost;
                public Rule(Vector2 direction, float cost)
                {
                    this.direction = direction;
                    this.cost = cost;
                }
            }
            /// <summary>
            /// The rules of MovementRules
            /// </summary>
            public Rule[] moves;

            public MovementRules(Rule[] moves)
            {
                this.moves = moves;
            }
            /// <summary>
            /// The movement ruleset for four basic directions(left,right,up and down)
            /// </summary>
            public static MovementRules Straight = new
            (
                new Rule[]
                {
                    new(Vector2.right,1f),
                    new(Vector2.left,1f),
                    new(Vector2.up,1f),
                    new(Vector2.down,1f),
                }
            );
            /// <summary>
            /// The movement ruleset for eight basic directions(left,right,up,down and all the diagonals)
            /// </summary>
            public static MovementRules Diagonal = new
            (
                new Rule[]
                {
                    new(Vector2.right,1f),
                    new(Vector2.left,1f),
                    new(Vector2.up,1f),
                    new(Vector2.down,1f),
                    new(Vector2.up + Vector2.right,1.41f),
                    new(Vector2.up + Vector2.left,1.41f),
                    new(Vector2.down + Vector2.right,1.41f),
                    new(Vector2.down + Vector2.left,1.41f),
                }
            );
        }
        /// <summary>
        /// The input for FindPath(), also acting as context internally
        /// </summary>
        public class PathfindingContext
        {
            /// <summary>
            /// The start point
            /// </summary>
            public Vector2 start = Vector2.zero;
            /// <summary>
            /// The end point
            /// </summary>
            public Vector2 end = Vector2.zero;

            /// <summary>
            /// The LayerMask used in determining the obstacles
            /// </summary>
            public LayerMask mask = (LayerMask)~0;
            /// <summary>
            /// The DistanceMethod to use
            /// </summary>
            public DistanceMethod distanceMethod = DistanceMethod.Chebyshev;
            /// <summary>
            /// The gridSize of the nodes, that are going to be used
            /// </summary>
            public float gridSize = 1.0f;
            /// <summary>
            /// The movement ruleset to use
            /// </summary>
            public MovementRules movementRule = MovementRules.Diagonal;

            /// <summary>
            /// Maximum iterations of the search and exploring.
            /// </summary>
            /// <remarks>
            /// Helps avoiding deadloops
            ///</remarks>
            public int maxIterations = 1024;
            /// <summary>
            /// The clanky debug mode for showing what happens internally using Gizmos
            /// </summary>
            public bool debugMode = false;
            /// <summary>
            /// The minimum proximity pathfinding should search
            /// </summary>
            public int minimalProximity = 0;

            /// <summary>
            /// Open nodes, that are candidates to be explored
            /// </summary>
            public List<Node> openNodes = new();
            /// <summary>
            /// The explored nodes by the algorithm
            /// </summary>
            public List<Node> exploredNodes = new();
        }

        /// <summary>
        /// The main pathfinding function
        /// </summary>
        /// <param name="context">The context of the search</param>
        /// <returns>A list of waypoints to go to starting with startpoint(including) and ending with endpoint(including)</returns>
        /// <exception cref="PathTooLongException">The algorithm reached maximum depth of searching</exception>
        /// <exception cref="PathNotFoundException">The end is impossible to reach from start</exception>
        public static List<Vector2> FindPath(PathfindingContext context)
        {
            context.start = RoundToGrid(context.start,context.gridSize);
            context.end = RoundToGrid(context.end, context.gridSize);

            context.exploredNodes.Add(new Node(context.start, 0, GetDistance(context.start, context.end,context)));
            CheckNeighbours(context.exploredNodes[0], context);

            int i = 0;

            while (context.openNodes.Count > 0)
            {
                if (context.debugMode)
                {
                    foreach (Node node in context.openNodes)
                    {
                        if (node.parent != null)
                        {
                            Debug.DrawLine(node.position, node.parent.position, Color.green);
                        }
                    }
                    foreach (Node node in context.exploredNodes)
                    {
                        if (node.parent != null)
                        {
                            Debug.DrawLine(node.position, node.parent.position, Color.blue);
                        }
                    }
                }

                foreach (Node node in context.exploredNodes)
                    if (GetDistance(node.position,context.end, context) <= 0)
                    {
                        List<Vector2> nodes = GetTree(node);
                        return nodes;
                    }

                Node nextNode = ChooseNextNode(context);
                context.exploredNodes.Add(nextNode);
                context.openNodes.Remove(nextNode);
                CheckNeighbours(nextNode, context);
                i++;

                if(i > context.maxIterations)
                {
                    throw new PathTooLongException(context);
                }
            }
            foreach (Node node in context.exploredNodes)
                if (GetDistance(node.position, context.end, context) <= (context.minimalProximity + 1) * context.gridSize)
                {
                    List<Vector2> nodes = GetTree(node);
                    return nodes;
                }
            throw new PathNotFoundException(context);
        }

        private static Vector2 RoundToGrid(Vector2 pos, float gridSize)
        {
            return (Vector2)Vector2Int.RoundToInt(pos * gridSize) / gridSize;
        }

        private static Node ChooseNextNode(PathfindingContext context)
        {
            float lowestCost = Mathf.Infinity;
            int lowestIndex = 0;
            for (int i = 0; i < context.openNodes.Count; i++)
            {
                Node node = context.openNodes[i];
                if (node.fCost < lowestCost)
                {
                    lowestCost = node.fCost;
                    lowestIndex = i;
                }
            }
            return context.openNodes[lowestIndex];
        }

        private static List<Vector2> GetTree(Node node)
        {
            if (node.parent == null)
            {
                List<Vector2> listik = new();
                listik.Add(node.position);
                return listik;
            }
            List<Vector2> list = GetTree(node.parent);
            list.Add(node.position);
            return list;

        }

        private static void CheckNeighbours(Node node, PathfindingContext context)
        {
            foreach (MovementRules.Rule move in context.movementRule.moves)
            {
                CheckMove(move);
            }

            void CheckMove(MovementRules.Rule move)
            {
                Vector2 neighbourPosition = node.position + move.direction;

                if (IsWall(neighbourPosition, context.mask)) return;
                foreach (Node nd in context.exploredNodes) if (nd.position == neighbourPosition) return;
                foreach (Node nd in context.openNodes)
                {
                    if (nd.position == neighbourPosition)
                    {
                        if (nd.gCost > node.gCost + move.cost) nd.gCost = node.gCost + move.cost;
                        return;
                    }
                }
                context.openNodes.Add(new Node(neighbourPosition, node.gCost + move.cost, GetDistance(neighbourPosition, context.end, context), node));
            }

            bool IsWall(Vector2 position, LayerMask mask)
            {
                foreach (RaycastHit2D hit in Physics2D.CircleCastAll(position, 0.5f * context.gridSize, Vector2.zero, 0.5f * context.gridSize, mask))
                {
                    return true;
                }
                return false;
            }
        }

        static float GetDistance(Vector2 a, Vector2 b, PathfindingContext context)
        {
            float output = 0;
            switch (context.distanceMethod)
            {
                default: throw new Exception("Unknown distance calculation method");
                case DistanceMethod.Chebyshev:
                    output = DistanceMethods.Chebyshev(a, b); break;
                case DistanceMethod.Manhattan:
                    output = DistanceMethods.Manhattan(a, b); break;
                case DistanceMethod.Euclidean:
                    output = DistanceMethods.Euclidean(a, b); break;
            }
            return output;
        }
    }
}
