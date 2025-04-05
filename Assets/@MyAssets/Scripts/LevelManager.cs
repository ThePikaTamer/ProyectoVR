using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Button btnNivelFuegoFatuo;
    [SerializeField] private Button btnNivelMurcielago;
    [SerializeField] private Button btnBattle1;
    [SerializeField] private Button btnNivelWyrm;
    [SerializeField] private Button btnNivelKamaitachi;
    [SerializeField] private Button btnBattle2;


    // Start is called before the first frame update
    void Start()
    {
        btnNivelFuegoFatuo.interactable = GameManager.Instance.LevelSlimeCompleted;
        btnNivelMurcielago.interactable = GameManager.Instance.LevelSlimeCompleted;
        btnBattle1.interactable = GameManager.Instance.LevelFuegoFatuoCompleted && GameManager.Instance.LevelMurcielagoCompleted;
        btnNivelKamaitachi.interactable = GameManager.Instance.Battle1Completed;
        btnNivelWyrm.interactable = GameManager.Instance.LevelKamaitachiCompleted;
        btnBattle2.interactable = GameManager.Instance.LevelWyrmCompleted;
    }

    // Update is called once per frame
    void Update()
    {
        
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

    public void LoadBattle2Game()
    {
        //SceneManager.LoadScene(5);
    }

    public void LoadKamaitachiGame()
    {
        //SceneManager.LoadScene(4);
    }
}
