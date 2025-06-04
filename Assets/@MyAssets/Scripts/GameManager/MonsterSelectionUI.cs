using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MonsterSelectionUI : MonoBehaviour
{
    public Transform contentParent;
    public GameObject monsterSlotPrefab;
    public Button proceedButton;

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
            }
        }
        else
        {
            sel.Remove(idx);
        }

        proceedButton.interactable = sel.Count > 0;
    }
}
