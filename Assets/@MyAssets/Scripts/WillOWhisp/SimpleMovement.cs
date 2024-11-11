using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMovement : MonoBehaviour
{
    public GameObject[] movementPoints;
    int current = 0;
    public float speed;
    float WPradius = 1;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        movimiento();
    }

    private void movimiento()
    {
        if (Vector3.Distance(movementPoints[current].transform.position, transform.position) < WPradius)
        {
            current = Random.Range(0, movementPoints.Length);
            if (current >= movementPoints.Length)
            {
                current = 0;
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, movementPoints[current].transform.position, Time.deltaTime * speed);
        transform.LookAt(movementPoints[current].transform.position);
    }
}
