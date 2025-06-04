using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIBattleManager : MonoBehaviour
{
    //Sliders de vida
    public Slider playerHealthSlider;
    public Slider enemyHealthSlider;

    // Paneles para selección de ataques y de monstruos
    public GameObject attackPanel;
    public GameObject monsterPanel;

    public List<Button> attackButtons; // Botones para ataques
    public List<Button> monsterButtons; // Botones para la lista de monstruos

    public CombatManager combatManager;

    //nombres de los monstruos
    public TMP_Text playerMon;
    public TMP_Text rivalMon;
    public TMP_Text dialogText;

    // Actualiza los sliders con la vida actual y máxima de cada monstruo
    public void UpdateHealthSliders(int playerCurrent, int playerMax, int enemyCurrent, int enemyMax)
    {
        if (playerHealthSlider != null)
        {
            playerHealthSlider.maxValue = playerMax;
            playerHealthSlider.value = playerCurrent;
        }
        if (enemyHealthSlider != null)
        {
            enemyHealthSlider.maxValue = enemyMax;
            enemyHealthSlider.value = enemyCurrent;
        }
    }

    // Configurar los botones de ataque con los nombres correspondientes
    public void SetupAttackButtons(List<string> attackIds, AttackList attackList)
    {
        //mismo número de botones que ataques que puede tener un monstruo (3)
        for (int i = 0; i < attackButtons.Count; i++)
        {
            if (i < attackIds.Count)
            {
                Attack atk = attackList.ataques.Find(a => a.id == attackIds[i]);
                if (atk != null)
                {
                    TextMeshProUGUI txt = attackButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                    if (txt != null)
                    {
                        txt.text = atk.nombre;
                    }
                    else
                    {
                        Debug.LogWarning("No se encontró un TextMeshProUGUI en el botón " + i);
                    }

                    attackButtons[i].onClick.RemoveAllListeners();

                    string currentAttackId = atk.id;
                    attackButtons[i].onClick.AddListener(() => {
                        combatManager.ExecuteTurnWrapper(currentAttackId);
                    });

                    attackButtons[i].gameObject.SetActive(true);
                }
            }
            else
            {
                attackButtons[i].gameObject.SetActive(false);
            }
        }
    }

    // Configurar los botones para seleccionar monstruos
    public void SetupMonsterButtons(List<Monster> monsters)
    {
        for (int i = 0; i < monsterButtons.Count; i++)
        {
            if (i < monsters.Count)
            {
                Monster m = monsters[i];
                TextMeshProUGUI txt = monsterButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (txt != null)
                {
                    txt.text = m.nombre;
                }
                else
                {
                    Debug.LogWarning("No se encontró un TextMeshProUGUI en el botón de monstruo " + i);
                }

                monsterButtons[i].onClick.RemoveAllListeners();
                int index = i;
                monsterButtons[i].onClick.AddListener(() => {
                    combatManager.ChangePlayerMonster(index);
                });

                monsterButtons[i].gameObject.SetActive(true);
            }
            else
            {
                monsterButtons[i].gameObject.SetActive(false);
            }
        }
    }

    public void ShowAttackPanel(bool show)
    {
        if (attackPanel != null)
            attackPanel.SetActive(show);
    }

    public void ShowMonsterPanel(bool show)
    {
        if (monsterPanel != null)
            monsterPanel.SetActive(show);
    }
}
