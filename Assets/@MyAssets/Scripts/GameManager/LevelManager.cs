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

    public int battleLevelCurrent;

    // Start is called before the first frame update
    void Start()
    {
        btnNivelFuegoFatuo.interactable = GameManager.Instance.LevelSlimeCompleted;
        btnNivelMurcielago.interactable = GameManager.Instance.LevelSlimeCompleted;
        btnBattle1.interactable = GameManager.Instance.LevelFuegoFatuoCompleted && GameManager.Instance.LevelMurcielagoCompleted;
        //btnNivelKamaitachi.interactable = GameManager.Instance.Battle1Completed;
        btnNivelWyrm.interactable = GameManager.Instance.Battle1Completed;
        btnBattle2.interactable = GameManager.Instance.LevelWyrmCompleted;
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

    public void LoadKamaitachiGame()
    {
        //SceneManager.LoadScene(4);
    }

    public void LoadWyrmGame()
    {
        SceneManager.LoadScene(5);
    }

    /*public void LoadBattle1Game()
    {
        SceneManager.LoadScene(5);
    }
    public void LoadBattle2Game()
    {
        SceneManager.LoadScene(6);
    }*/

    public void SetBattleLevel(int level)
    {
        battleLevelCurrent = level;
    }
    public void LoadBattleGame()
    {
        switch (battleLevelCurrent)
        {
            case 1:
                SceneManager.LoadScene(6);
                break;

            case 2:
                SceneManager.LoadScene(7);
                break;

            default:
                break;
        }
    }


}
