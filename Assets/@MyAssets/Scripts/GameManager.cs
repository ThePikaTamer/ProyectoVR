using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool LevelSlimeCompleted = false;
    public bool LevelFuegoFatuoCompleted = false;
    public bool LevelMurcielagoCompleted = false;
    public bool LevelKamaitachiCompleted = false;
    public bool LevelWyrmCompleted = false;
    //
    public bool Battle1Completed = false;
    public bool Battle2Completed = false;

    private void Awake()
    {
        // Patrón Singleton: si no existe GameManager, este pasa a ser el principal.
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Si ya existe otro, destruimos este para evitar duplicados
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void LoadLoby()
    {
        SceneManager.LoadScene(6);//0
    }

    public void LoadSlimeGame()
    {
        SceneManager.LoadScene(1);
    }

    public void LoadWoWGame()
    {
        SceneManager.LoadScene(2);
    }

    public void LoadImpGame()
    {
        SceneManager.LoadScene(3);
    }

    public void LoadBattle1Game()
    {
        SceneManager.LoadScene(5);
    }

    public void LoadWyrmGame()
    {
        SceneManager.LoadScene(4);
    }
}
