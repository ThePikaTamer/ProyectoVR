using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BatController : MonoBehaviour
{
    /*private NavMeshAgent agent;

    public GameObject player;

    public float EnemyDistanceRun = 4.0f;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);

        Debug.Log("Distance: " + distance);

        if(distance<EnemyDistanceRun)
        {
            Vector3 dirToPlayer = transform.position - player.transform.position;

            Vector3 newPos = transform.position + dirToPlayer;

            agent.SetDestination(newPos);
        }
    }*/
    public float speed = 3.0f;
    public Light flashlight; // Asigna aquí el Spot Light de la linterna
    public Transform player; // Objeto del jugador para calcular la dirección de la linterna
    //public Transform targetZone; //EyeTarget

    private NavMeshAgent agent; 

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        fleeBat();
    }

    void fleeBat()
    {
        // Calcular la dirección hacia el personaje
        Vector3 directionToCharacter = (transform.position - flashlight.transform.position).normalized;
        float angle = Vector3.Angle(flashlight.transform.forward, directionToCharacter);
        float distance = Vector3.Distance(transform.position, flashlight.transform.position);

        // Verificar si el personaje está dentro del ángulo y rango de la luz
        if (distance < flashlight.range && angle < flashlight.spotAngle / 2)
        {
            // Calcular dirección de huida y establecer el destino
            Vector3 fleeDirection = (transform.position - player.position).normalized;
            Vector3 fleePosition = transform.position + fleeDirection * 5f;
            agent.SetDestination(fleePosition);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Goal")
        {
            print("Meta");
            GameManager.Instance.LevelMurcielagoCompleted = true;
            Invoke(nameof(returnToMain), 5f);
        }
    }

    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }



    /* //no va
     // Calcular dirección y distancia entre la linterna y la zona de detección
        Vector3 directionToTarget = (targetZone.position - flashlight.transform.position).normalized;
        float angle = Vector3.Angle(flashlight.transform.forward, directionToTarget);
        float distance = Vector3.Distance(targetZone.position, flashlight.transform.position);

        // Comprobar si la zona de detección está dentro del ángulo y rango de la linterna
        if (distance < flashlight.range && angle < flashlight.spotAngle / 2)
        {
            // Verificar si el rayo impacta en la zona de detección
            Ray ray = new Ray(flashlight.transform.position, directionToTarget);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.transform == targetZone)
            {
                // Calcular la dirección de huida y establecer el destino
                Vector3 fleeDirection = (transform.position - player.position).normalized;
                Vector3 fleePosition = transform.position + fleeDirection * 5f;
                agent.SetDestination(fleePosition);
            }
        }
     */
}


//chat gpt ...


/*
 public float speed = 3.0f;
    public Light flashlight; // Asigna aquí el Spot Light de la linterna
    public Transform player; // Objeto del jugador para calcular la dirección de la linterna

    private NavMeshAgent agent;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        // Calcular la dirección hacia el personaje
        Vector3 directionToCharacter = (transform.position - flashlight.transform.position).normalized;
        float angle = Vector3.Angle(flashlight.transform.forward, directionToCharacter);
        float distance = Vector3.Distance(transform.position, flashlight.transform.position);

        // Verificar si el personaje está dentro del ángulo y rango de la luz
        if (distance < flashlight.range && angle < flashlight.spotAngle / 2)
        {
            // Calcular dirección de huida y establecer el destino
            Vector3 fleeDirection = (transform.position - player.position).normalized;
            Vector3 fleePosition = transform.position + fleeDirection * 5f;
            agent.SetDestination(fleePosition);
        }
    }
 */