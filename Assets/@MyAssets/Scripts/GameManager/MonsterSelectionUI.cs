using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MonsterSelectionUI : MonoBehaviour
{
    public Transform contentParent;      // Panel donde instancias los slots
    public GameObject monsterSlotPrefab; // Prefab UI
    public Button proceedButton;

    // Start is called before the first frame update
    void Start()
    {
        // Vaciamos la selección anterior
        GameManager.Instance.selectedForBattle.Clear();
        proceedButton.interactable = false;

        // Por cada índice en la “caja” del jugador:
        foreach (int idx in GameManager.Instance.playerBox)
        {
            var slotGO = Instantiate(monsterSlotPrefab, contentParent);
            var slot = slotGO.GetComponent<MonsterSlot>();
            slot.Setup(idx, OnToggleSlot);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnToggleSlot(int idx, bool isOn)
    {
        var sel = GameManager.Instance.selectedForBattle;
        if (isOn)
        {
            if (sel.Count < 4)
                sel.Add(idx);
            else
            {
                Debug.Log("Solo puedes seleccionar hasta 4 monstruos.");
                // opcional: desactivar el toggle aquí
            }
        }
        else
        {
            sel.Remove(idx);
        }

        proceedButton.interactable = sel.Count > 0;
    }

    public void OnProceed()
    {
        // Ahora CombatManager verá esos índices y cargará los Monster con JsonLoader
        //SceneManager.LoadScene("BattleScene");
    }
}
