using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST } 

public class BattleSystem : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform playerBattleStation;
    public Transform enemyBattleStation;

    public BattleState state;

    MonsterData playerUnit;
    MonsterData enemyUnit;

    public Text dialogueText;

    public Button attackButton;

    // Start is called before the first frame update
    void Start()
    {
        state = BattleState.START;
        //SetupBattle();
        string json =System.IO.File.ReadAllText(Application.streamingAssetsPath + "/monstruos.json");

        MonsterData md = JsonUtility.FromJson<MonsterData>(json);
        Debug.Log(md.monstruos);
        foreach (Monster item in md.monstruos)
        {
            Debug.Log(item.ataques);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetupBattle()
    {
        GameObject playerGO=Instantiate(playerPrefab, playerBattleStation);
        playerUnit=playerGO.GetComponent<MonsterData>();

        GameObject enemyGO = Instantiate(enemyPrefab, enemyBattleStation);
        enemyUnit = enemyGO.GetComponent<MonsterData>();

        
    }

    void turnOrder()
    {
        //if(playerUnit) //velocidadPlayer>velocidadEnemigo-->playerTurn
        //else -->enemy turn
    }
}
