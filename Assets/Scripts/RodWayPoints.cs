using System.Collections.Generic;
using UnityEngine;

public class RoadWaypoints : MonoBehaviour
{
    private void OnDrawGizmos() 
    {

        for (int i = 0; i < transform.childCount - 1; i++)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.GetChild(i).position, transform.GetChild(i+1).position);
        }
    }
}

/*
 1 - 2 / 13_1
2 - 1 / 3
3 - 2 / 4 / 13
4 - 3 / 5
5 - 4 / 6 / 13
6 - 5 / 7 / 9_2
7 - 6 / 8
9_1 - 8 / 10
9_2 - 6 / 10
10 - 9_1 / 9_2 / 11
11 - 10 / 12
12 - 11 / 13 / 13_1
13 - 12 / 5 / 3
13_1 - 12 / 1
 */