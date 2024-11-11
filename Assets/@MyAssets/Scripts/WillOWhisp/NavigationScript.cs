using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavigationScript : MonoBehaviour
{
    //public Transform player;
    public Transform[] points;
    
    private NavMeshAgent agent;

    private Transform targetPoint;
    public float pointTolerance = 1.0f; // Tolerancia para considerar que ha llegado al waypoint
    int current = 0;

    //private bool going;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        getRandomPoint();
    }

    // Update is called once per frame
    void Update()
    {
        if(targetPoint!=null)
        {
            agent.destination = targetPoint.position;

            if(Vector3.Distance(transform.position, targetPoint.position)<=pointTolerance)
            {
                getRandomPoint();
            }
        }
    }

    void getRandomPoint()
    {
        if (points.Length > 0)
        {
            current = Random.Range(0, points.Length);
            targetPoint = points[current];
        }
        else
        {
            Debug.LogWarning("No hay puntos asignados.");
        }
    }
}

//sugrerencias por ChatGPT