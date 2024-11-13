using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WhackAMoleController : MonoBehaviour
{
    public Transform playerVR;

    public Transform[] positions; // Puntos posibles de aparición
    public GameObject wyrm; // El objeto del topo

    public Slider healthBar; // Barra de vida

    public float timeToMove = 5.0f; // Tiempo de espera entre movimientos (X)
    public float stayVisibleTime = 2.0f; // Tiempo de visibilidad (Y)
    public float animationDuration = 0.5f; // Duración de la animación de subida/bajada
    public float height = 1.0f; // altura en la que sube

    private Coroutine moveCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        // Inicializar la vida y la barra de salud
        healthBar.value = wyrm.GetComponent<WyrmHealth>().currentHealth;

        // Iniciar la primera posición del topo
        //moveMole();

        // Comenzar la rutina de movimiento periódico
        moveCoroutine = StartCoroutine(MoveMolePeriodically());
    }

    // Update is called once per frame
    void Update()
    {
        //healthBar.value = wyrm.GetComponent<WyrmHealth>().currentHealth;
    }

    public void moveMole()
    {
        // Cambiar a una posición aleatoria
        /*int randomIndex = Random.Range(0, positions.Length);
        wyrm.transform.position = positions[randomIndex].position;*/
        StartCoroutine(MoveWyrm());
    }


    IEnumerator MoveMolePeriodically()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeToMove);
            //moveMole();
            StartCoroutine(MoveWyrm());
        }
    }


    private IEnumerator MoveWyrm()
    {
        // Elegir una posición aleatoria y mover el wyrm
        int randomIndex = Random.Range(0, positions.Length);
        wyrm.transform.position = positions[randomIndex].position;
        wyrm.transform.LookAt(new Vector3(playerVR.position.x, wyrm.transform.position.y, playerVR.position.z));

        // Guardar la posición actual del wyrm como punto de inicio
        Vector3 originalPos = wyrm.transform.position;
        Vector3 targetPos = originalPos + Vector3.up * height; // Ajusta la altura de la subida

        // Animación de subida (aparición)
        yield return StartCoroutine(MoveVertically(wyrm, originalPos, targetPos, animationDuration));

        // Mantener visible por un tiempo Y
        yield return new WaitForSeconds(stayVisibleTime);

        // Animación de bajada (desaparición)
        yield return StartCoroutine(MoveVertically(wyrm, targetPos, originalPos, animationDuration));
    }

    private IEnumerator MoveVertically(GameObject obj, Vector3 startPos, Vector3 endPos, float duration)
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            obj.transform.position = Vector3.Lerp(startPos, endPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        obj.transform.position = endPos;
    }


    public void OnDamageReceived()
    {
        // Detener el movimiento actual si está en curso
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        // Activar la animación de respuesta y reiniciar el ciclo de movimiento
        StartCoroutine(MoveWyrm());
        moveCoroutine = StartCoroutine(MoveMolePeriodically());
    }

    public void winCondition()
    {
        //script para parar el juego
    }

    /*public static WhackAMoleController instance;

    private void Awake()
    {
        if(instance==null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    //Spawn points
    public Transform spawnPoints;
    public List<Vector3> spawnPointList = new List<Vector3>();

    //wyrm
    public GameObject wyrmPrefab;
    public List<GameObject> molesInScene = new List<GameObject>();

    public Transform playerVR;

    int score;


    // Start is called before the first frame update
    void Start()
    {
        StartFunction();
    }

    void StartFunction()
    {
        score = 0;
        foreach(Transform item in spawnPoints)
        {
            spawnPointList.Add(item.localPosition);
        }

        InvokeRepeating("GetMole", 1f, 3f);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
    void GetMole()
    {
        if(spawnPointList.Count>0)
        {
            Vector3 randomPosition = spawnPointList[Random.Range(0, spawnPointList.Count)];
            spawnPointList.Remove(randomPosition);

            GameObject currentMole = Instantiate(wyrmPrefab, randomPosition, Quaternion.identity, transform);
            currentMole.transform.LookAt(new Vector3(playerVR.position.x, currentMole.transform.position.y, playerVR.position.z));
            currentMole.SetActive(true);
            molesInScene.Add(currentMole);
        }

        else
        {
            Debug.Log("Reach Max moles");
        }
    }

    public void DestroyMole(GameObject _mole)
    {
        spawnPointList.Add(_mole.transform.localPosition);
        molesInScene.Remove(_mole);
        Destroy(_mole);
        score++;
    }*/
}

//sugerencias por chat GPT