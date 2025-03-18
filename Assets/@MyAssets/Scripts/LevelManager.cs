using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Button btnNivelFuegoFatuo;
    [SerializeField] private Button btnNivelMurcielago;
    [SerializeField] private Button btnBattle1;
    [SerializeField] private Button btnNivelWyrm;


    // Start is called before the first frame update
    void Start()
    {
        btnNivelFuegoFatuo.interactable = GameManager.Instance.LevelSlimeCompleted;
        btnNivelMurcielago.interactable = GameManager.Instance.LevelSlimeCompleted;
        btnBattle1.interactable = GameManager.Instance.LevelFuegoFatuoCompleted && GameManager.Instance.LevelMurcielagoCompleted;
        btnNivelWyrm.interactable = GameManager.Instance.Battle1Completed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
