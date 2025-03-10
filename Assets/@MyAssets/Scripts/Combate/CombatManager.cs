using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CombatManager : MonoBehaviour
{
    public JsonLoader jsonLoader;
    public DialogManager dialogManager;

    // Listas de monstruos para el jugador y el rival
    public List<Monster> playerMonsters;
    public List<Monster> enemyMonsters;

    // Monstruos actualmente en combate
    private Monster playerCurrent;
    private Monster enemyCurrent;

    private System.Random rng = new System.Random();

    public UIBattleManager uiBattleManager;


    void Awake()
    {
        // Suscribirse al evento de finalización de carga
        if (jsonLoader != null)
        {
            jsonLoader.onJsonLoaded.AddListener(InitCombat);
        }
        else
        {
            Debug.LogError("Referencia a JsonLoader no asignada.");
        }
    }

    // Este método se llamará cuando los JSON se hayan cargado
    void InitCombat()
    {
        if (jsonLoader.monsterList == null)
        {
            Debug.LogError("No se han cargado los monstruos correctamente.");
            return;
        }

        // Configuración de los monstruos: ejemplo de asignación
        playerMonsters = new List<Monster>();
        enemyMonsters = new List<Monster>();

        playerMonsters.Add(jsonLoader.monsterList.monstruos[0]);
        // Puedes añadir más monstruos según necesites
        playerMonsters.Add(jsonLoader.monsterList.monstruos[3]);

        enemyMonsters.Add(jsonLoader.monsterList.monstruos[1]);
        enemyMonsters.Add(jsonLoader.monsterList.monstruos[2]);

        playerCurrent = playerMonsters[0];
        enemyCurrent = enemyMonsters[0];

        Debug.Log("Inicio del combate: " + playerCurrent.nombre + " vs " + enemyCurrent.nombre);

        // Configura la UI con los ataques y monstruos del jugador
        uiBattleManager.SetupAttackButtons(playerCurrent.ataques, jsonLoader.attackList);
        uiBattleManager.SetupMonsterButtons(playerMonsters);
        uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                            enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
    }

    /*void Start()
    { 
        
        // Para este ejemplo, se asigna el primer monstruo al jugador y el segundo al rival
        if (jsonLoader != null && jsonLoader.monsterList != null && jsonLoader.monsterList.monstruos.Count >= 2)
        {
            playerMonsters = new List<Monster>();
            enemyMonsters = new List<Monster>();

            playerMonsters.Add(jsonLoader.monsterList.monstruos[0]);
            playerMonsters.Add(jsonLoader.monsterList.monstruos[3]);
            enemyMonsters.Add(jsonLoader.monsterList.monstruos[1]);
            enemyMonsters.Add(jsonLoader.monsterList.monstruos[2]);

            playerCurrent = playerMonsters[0];
            enemyCurrent = enemyMonsters[0];

            // Llamar a actualizar la UI con los ataques disponibles para el monstruo del jugador
            uiBattleManager.SetupAttackButtons(playerCurrent.ataques, jsonLoader.attackList);
            uiBattleManager.SetupMonsterButtons(playerMonsters);
            uiBattleManager.playerMon.text = playerCurrent.nombre;
            uiBattleManager.rivalMon.text = enemyCurrent.nombre;

            Debug.Log("Inicio del combate: " + playerCurrent.nombre + " vs " + enemyCurrent.nombre);
        }
        else
        {
            Debug.LogError("No se han cargado los monstruos correctamente.");
        }
    }*/

    /// <summary>
    /// Ejecuta el turno actual.
    /// playerAttackId: id del ataque elegido por el jugador.
    /// changeMonster: si es true, el jugador cambia de monstruo en lugar de atacar.
    /// </summary>
    public void ExecuteTurn(string playerAttackId, bool changeMonster = false)
    {
        if (playerCurrent == null || enemyCurrent == null)
        {
            Debug.Log("Combate terminado.");
            return;
        }

        // Si el jugador decide cambiar de monstruo, se salta su ataque y el rival ataca.
        if (changeMonster)
        {
            Debug.Log(playerCurrent.nombre + " se retira para cambiar de monstruo.");
            Monster newMonster = GetNextAvailablePlayerMonster();
            if (newMonster != null)
            {
                playerCurrent = newMonster;
                Debug.Log("Nuevo monstruo del jugador: " + playerCurrent.nombre);
            }
            else
            {
                Debug.Log("No hay más monstruos disponibles para el jugador.");
            }
            ExecuteEnemyAttack();
            CheckCombatEnd();

            // Actualiza la UI después de cambiar de monstruo
            uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                                  enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
            return;
        }

        // Se obtiene el ataque elegido por el jugador.
        Attack playerAttack = GetAttackById(playerAttackId);
        if (playerAttack == null)
        {
            Debug.LogError("Ataque no encontrado: " + playerAttackId);
            return;
        }

        // El enemigo elige un ataque aleatorio
        Attack enemyAttack = GetRandomEnemyAttack();

        // Se decide el orden de ataque según la velocidad
        List<Action> turnOrder = new List<Action>();

        if (playerCurrent.velocidad > enemyCurrent.velocidad)
        {
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack));
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack));
        }
        else if (playerCurrent.velocidad < enemyCurrent.velocidad)
        {
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack));
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack));
        }
        else
        {
            // En caso de empate, se decide aleatoriamente
            if (rng.Next(0, 2) == 0)
            {
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack));
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack));
            }
            else
            {
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack));
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack));
            }
        }

        // Se ejecuta el orden de acciones
        foreach (var action in turnOrder)
        {
            // Si alguno ha sido derrotado, se interrumpe el turno
            if (playerCurrent.IsDefeated() || enemyCurrent.IsDefeated())
                break;

            action.Invoke();
        }

        // Verificamos si alguno de los monstruos ha sido derrotado y cambiamos si es necesario
        if (enemyCurrent.IsDefeated())
        {
            Debug.Log(enemyCurrent.nombre + " ha sido derrotado.");
            Monster nextEnemy = GetNextAvailableEnemyMonster();

            if (nextEnemy != null)
            {
                enemyCurrent = nextEnemy;
                Debug.Log("El enemigo envía a " + enemyCurrent.nombre);
                uiBattleManager.rivalMon.text = enemyCurrent.nombre;
            }
        }

        if (playerCurrent.IsDefeated())
        {
            Debug.Log(playerCurrent.nombre + " ha sido derrotado.");
            Monster nextPlayer = GetNextAvailablePlayerMonster();
            if (nextPlayer != null)
            {
                playerCurrent = nextPlayer;
                Debug.Log("El jugador envía a " + playerCurrent.nombre);

                // Actualiza la UI para reflejar los ataques del nuevo monstruo
                if (uiBattleManager != null && jsonLoader != null)
                {
                    uiBattleManager.SetupAttackButtons(playerCurrent.ataques, jsonLoader.attackList);
                    uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                                          enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
                    uiBattleManager.playerMon.text = playerCurrent.nombre;
                }
            }
        }

        CheckCombatEnd();

        // Actualizar sliders después de ejecutar el turno
        if (uiBattleManager != null)
        {
            uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                                  enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
        }
    }

    public void ExecuteTurnWrapper(string attackId)
    {
        // Llama a ExecuteTurn con el ataque seleccionado y false para no cambiar de monstruo
        ExecuteTurn(attackId, false);
    }

    private Attack GetAttackById(string attackId)
    {
        foreach (var atk in jsonLoader.attackList.ataques)
        {
            if (atk.id == attackId)
                return atk;
        }
        return null;
    }

    private Attack GetRandomEnemyAttack()
    {
        if (enemyCurrent == null || enemyCurrent.ataques.Count == 0)
            return null;
        int randomIndex = rng.Next(enemyCurrent.ataques.Count);
        string attackId = enemyCurrent.ataques[randomIndex];
        return GetAttackById(attackId);
    }

    private void ExecuteEnemyAttack()
    {
        Attack enemyAttack = GetRandomEnemyAttack();
        if (enemyAttack != null)
        {
            Debug.Log("El enemigo ataca con " + enemyAttack.nombre);
            AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack);
        }
    }

    public void ChangePlayerMonster(int index)
    {
        // Comprueba que el índice sea válido
        if (index < 0 || index >= playerMonsters.Count)
        {
            Debug.Log("Índice de monstruo no válido.");
            return;
        }

        Monster selectedMonster = playerMonsters[index];

        // Si el monstruo está derrotado o ya es el actual, lo notifica y no cambia
        if (selectedMonster.IsDefeated())
        {
            Debug.Log("El monstruo " + selectedMonster.nombre + " está derrotado y no puede ser seleccionado.");
            return;
        }
        if (selectedMonster == playerCurrent)
        {
            Debug.Log("Ya estás usando a " + selectedMonster.nombre);
            return;
        }

        // Cambia al monstruo seleccionado y actualiza la UI
        playerCurrent = selectedMonster;
        Debug.Log("El jugador ha cambiado a: " + playerCurrent.nombre);

        // Actualiza el slider de vida (suponiendo que enemyCurrent sigue igual)
        if (uiBattleManager != null)
        {
            uiBattleManager.UpdateHealthSliders(
                playerCurrent.currentHealth, playerCurrent.puntosSalud,
                enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
        }

        // Actualiza los botones de ataque para que muestren los movimientos del nuevo monstruo
        if (uiBattleManager != null && jsonLoader != null)
        {
            uiBattleManager.SetupAttackButtons(playerCurrent.ataques, jsonLoader.attackList);
        }

        // Oculta el panel de cambio de monstruo
        if (uiBattleManager != null)
        {
            uiBattleManager.ShowMonsterPanel(false);
        }
    }

    private Monster GetNextAvailablePlayerMonster()
    {
        foreach (var m in playerMonsters)
        {
            if (!m.IsDefeated() && m != playerCurrent)
                return m;
        }
        return null;
    }

    private Monster GetNextAvailableEnemyMonster()
    {
        foreach (var m in enemyMonsters)
        {
            if (!m.IsDefeated() && m != enemyCurrent)
                return m;
        }
        return null;
    }

    private void CheckCombatEnd()
    {
        bool playerAllDefeated = true;
        foreach (var m in playerMonsters)
        {
            if (!m.IsDefeated())
            {
                playerAllDefeated = false;
                break;
            }
        }

        bool enemyAllDefeated = true;
        foreach (var m in enemyMonsters)
        {
            if (!m.IsDefeated())
            {
                enemyAllDefeated = false;
                break;
            }
        }

        if (playerAllDefeated)
        {
            Debug.Log("Todos los monstruos del jugador han sido derrotados. El enemigo gana.");
        }
        else if (enemyAllDefeated)
        {
            Debug.Log("Todos los monstruos del enemigo han sido derrotados. El jugador gana.");
        }
    }
}
