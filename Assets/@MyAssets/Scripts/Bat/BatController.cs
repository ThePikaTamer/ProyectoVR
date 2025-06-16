using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BatController : MonoBehaviour
{
    public float speed = 3.0f;
    public Light flashlight;
    public Transform player;
    //public Transform targetZone;
    public Animator anim;

    private NavMeshAgent agent;

    public AudioClip batSource;
    private AudioSource audioSource;
    private bool hasPlayedMoveSound;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        hasPlayedMoveSound = false;
    }

    void Update()
    {
        fleeBat();

        // Cuando no se cumplen las condiciones para huir, o si el monstruo ya ha llegado a su destino:
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            anim.SetBool("IsRunning", false);
            hasPlayedMoveSound = false;
        }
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
            if (!hasPlayedMoveSound && batSource != null)
            {
                audioSource.PlayOneShot(batSource);
                hasPlayedMoveSound = true;
            }

            // Calcular dirección de huida y establecer el destino
            Vector3 fleeDirection = (transform.position - player.position).normalized;
            Vector3 fleePosition = transform.position + fleeDirection * 5f;

            anim.SetBool("IsRunning", true);
            agent.SetDestination(fleePosition);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Goal")
        {
            print("Meta");
            GameManager.Instance.playVictorySound();
            GameManager.Instance.LevelMurcielagoCompleted = true;
            GameManager.Instance.AddMonsterToBox(3);
            Invoke(nameof(returnToMain), 5f);
        }
    }

    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }

}

