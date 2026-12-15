using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RoadWaypoint : MonoBehaviour
{
    public List<RoadWaypoint> nextWayPoints = new List<RoadWaypoint>();

    private void OnDrawGizmos()
    {
        if (nextWayPoints == null) return;
        Gizmos.color = Color.cyan;

        for (int i = 0; i < nextWayPoints.Count; i++)
        {
            if (nextWayPoints[i] == null) continue;
            Gizmos.DrawLine(transform.position, nextWayPoints[i].transform.position);
        }
    }

    public RoadWaypoint GetNextRandomWaypoint()
    {
        int index = Random.Range(0, nextWayPoints.Count);
        return nextWayPoints[index];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
