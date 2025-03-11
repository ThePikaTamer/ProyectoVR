using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIBattleManager : MonoBehaviour
{
    // Referencias a los sliders de vida
    public Slider playerHealthSlider;
    public Slider enemyHealthSlider;

    // Paneles para selección de ataques y de monstruos
    public GameObject attackPanel;
    public GameObject monsterPanel;

    // Botones para ataques (asumiendo que el número de botones es fijo)
    public List<Button> attackButtons;

    // Botones para la lista de monstruos (por ejemplo, al cambiar de monstruo)
    public List<Button> monsterButtons;

    // Referencia al CombatManager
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

    // Configura los botones de ataque con los nombres correspondientes
    // attackIds: lista de identificadores de los ataques del monstruo actual
    // attackList: objeto que contiene la lista de ataques cargados desde el JSON
    public void SetupAttackButtons(List<string> attackIds, AttackList attackList)
    {
        // Suponemos que hay tantos botones como máximo de ataques que puede tener un monstruo
        for (int i = 0; i < attackButtons.Count; i++)
        {
            if (i < attackIds.Count)
            {
                // Buscar el ataque correspondiente por su id
                Attack atk = attackList.ataques.Find(a => a.id == attackIds[i]);
                if (atk != null)
                {
                    // Buscar el componente TextMeshProUGUI dentro del botón
                    TextMeshProUGUI txt = attackButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                    if (txt != null)
                    {
                        txt.text = atk.nombre;
                    }
                    else
                    {
                        Debug.LogWarning("No se encontró un TextMeshProUGUI en el botón " + i);
                    }

                    // Remover listeners previos para evitar llamadas duplicadas
                    attackButtons[i].onClick.RemoveAllListeners();

                    // Es importante capturar el valor actual de atk.id en una variable local
                    string currentAttackId = atk.id;
                    attackButtons[i].onClick.AddListener(() => {
                        combatManager.ExecuteTurnWrapper(currentAttackId);
                    });

                    attackButtons[i].gameObject.SetActive(true);
                }
            }
            else
            {
                // Si no hay ataque para este botón, se oculta
                attackButtons[i].gameObject.SetActive(false);
            }
        }
    }

    // Configura los botones para seleccionar monstruos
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

                // Remueve cualquier listener previo y añade uno nuevo para cambiar al monstruo correspondiente
                monsterButtons[i].onClick.RemoveAllListeners();
                int index = i; // Capturamos el índice actual para usarlo en la lambda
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

    // Métodos para mostrar u ocultar los paneles
    public void ShowAttackPanel(bool show)
    {
        if (attackPanel != null)
            attackPanel.SetActive(show);
    }

    // Método para mostrar u ocultar el panel de cambio de monstruo
    public void ShowMonsterPanel(bool show)
    {
        if (monsterPanel != null)
            monsterPanel.SetActive(show);
    }
}
