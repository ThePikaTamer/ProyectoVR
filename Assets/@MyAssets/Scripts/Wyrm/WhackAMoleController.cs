using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhackAMoleController : MonoBehaviour
{
    public static WhackAMoleController instance;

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
    }
}
