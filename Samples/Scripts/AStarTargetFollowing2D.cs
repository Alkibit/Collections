using Alkibit.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

public class AStarTargetFollowing2D : MonoBehaviour, IOnUpdate
{
    public Target target;
    public float gridSize = 1f;
    public float speed = 1f;
    public float waitTimeBetweenPoints = 0f;
    public int minimalProximity = 0;
    public AStar.DistanceMethod distanceMethod = AStar.DistanceMethod.Chebyshev;
    public bool isCustomMoved = false;
#if ODIN_INSPECTOR
    [ShowIf("isCustomMoved")]
    [HideLabel]
#endif
    public AStar.MovementRules customMoves = AStar.MovementRules.Diagonal;

    private bool hasAlreadyInvoked = false;
    private List<Vector2> path;
    private int pointIndex;
    private Vector2 targetPositionLast;

    void Start()
    {
        path = new List<Vector2>();
        if (!isCustomMoved)
        {
            customMoves = AStar.MovementRules.Diagonal;
        }
    }

    public void OnUpdate()
    {
        if (targetPositionLast != (Vector2)target.position)
            RecalculatePath();
        MoveToPoint();

        for (int i = 0; i < path.Count - 1; i++)
        {
            Debug.DrawLine(path[i], path[i + 1], Color.yellow);
        }
        targetPositionLast = (Vector2)target.position;
    }

    void RecalculatePath()
    {
        path = AStar.FindPath(new AStar.PathfindingContext()
        {
            start = transform.position,
            end = target.position,
            gridSize = gridSize,
            distanceMethod = distanceMethod,
            movementRule = customMoves,
            minimalProximity = minimalProximity,
            debugMode = true
        });
        pointIndex = 0;
    }

    void MoveToPoint()
    {
        Vector2 currentPoint = path[pointIndex];
        if ((currentPoint - (Vector2)transform.position).magnitude < 0.1f)
        {
            if (!hasAlreadyInvoked)
            {
                Invoke(nameof(NextPoint), waitTimeBetweenPoints);
                hasAlreadyInvoked = true;
            }
            return;
        }

        transform.Translate(speed * Time.deltaTime * (currentPoint - (Vector2)transform.position).normalized);
    }

    void NextPoint()
    {
        hasAlreadyInvoked = false;
        pointIndex++;
        if(pointIndex >= path.Count) RecalculatePath();
    }
}
