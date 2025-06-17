using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool LevelSlimeCompleted = false;
    public bool LevelFuegoFatuoCompleted = false;
    public bool LevelMurcielagoCompleted = false;
    public bool LevelKamaitachiCompleted = false;
    public bool LevelWyrmCompleted = false;
    //
    public bool Battle1Completed = false;
    public bool Battle2Completed = false;
    //

    // Lista “caja” de todos los monstruos capturados
    public List<int> playerBox = new List<int>();

    // Lista de monstruos elegidos para el siguiente combate
    public List<int> selectedForBattle = new List<int>();

    [Header("Sprites de monstruos (igual orden que monsterList.monstruos)")]
    public List<Sprite> monsterSprites;

    //sonido victoria
    public AudioClip winSource;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
    }

    // Llamar tras superar el minijuego correspondiente
    public void AddMonsterToBox(int monIndex)
    {
        playerBox.Add(monIndex);
    }

    public void LoadLoby()
    {
        SceneManager.LoadScene(1);
    }

    public void LoadSlimeGame()
    {
        SceneManager.LoadScene(2);
    }

    public void LoadWoWGame()
    {
        SceneManager.LoadScene(3);
    }

    public void LoadImpGame()
    {
        SceneManager.LoadScene(4);
    }

    public void LoadBattle1Game()
    {
        SceneManager.LoadScene(6);
    }

    public void LoadWyrmGame()
    {
        SceneManager.LoadScene(5);
    }

    public void playVictorySound()
    {
        audioSource.PlayOneShot(winSource);
    }
}
