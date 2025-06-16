using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class fuegoFatuoCatchSystem : MonoBehaviour
{
    NavMeshAgent agent;
    NavigationScript move;
    public Transform tip;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        move = GetComponent<NavigationScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Player")
        {
            this.transform.parent = other.transform;
            this.transform.position = tip.position;
            this.transform.rotation = tip.rotation;
            agent.enabled = false;
            move.enabled = false;

            GameManager.Instance.playVictorySound();
            GameManager.Instance.LevelFuegoFatuoCompleted = true;
            GameManager.Instance.AddMonsterToBox(1);
            Invoke(nameof(returnToMain), 5f);
        }
    }

    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }
}
