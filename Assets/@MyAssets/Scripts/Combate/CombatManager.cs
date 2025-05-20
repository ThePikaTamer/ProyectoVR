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

    public MonsterSummon monsterSummon;

    //Para el rival
    [Header("Índices de monstruos")]
    [Tooltip("Cada número es la posición en monsterList.monstruos")]
    [SerializeField] private List<int> enemyIndices;

    void Awake()
    {
        AttackExecutor.monsterSummon = monsterSummon;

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
        /*playerMonsters = new List<Monster>();

        playerMonsters.Add(jsonLoader.monsterList.monstruos[0]);
        playerMonsters.Add(jsonLoader.monsterList.monstruos[3]);*/

        // Ahora: carga los monstruos que el jugador seleccionó
        playerMonsters = new List<Monster>();
        foreach (int idx in GameManager.Instance.selectedForBattle)
        {
            if (idx >= 0 && idx < jsonLoader.monsterList.monstruos.Count)
                playerMonsters.Add(jsonLoader.monsterList.monstruos[idx].Clone());
            else
                Debug.LogWarning($"[CombatManager] Índice de monstruo inválido: {idx}");
        }

        // Fallback si no hubiera ninguno seleccionado
        if (playerMonsters.Count == 0)
        {
            Debug.LogWarning("No hay monstruos seleccionados; usando el primero por defecto.");
            playerMonsters.Add(jsonLoader.monsterList.monstruos[0].Clone());
        }


        /*enemyMonsters = new List<Monster>();
        enemyMonsters.Add(jsonLoader.monsterList.monstruos[1]);
        enemyMonsters.Add(jsonLoader.monsterList.monstruos[2]);*/
        enemyMonsters = new List<Monster>();
        for (int i = 0; i < enemyIndices.Count; i++)
        {
            int idx = enemyIndices[i];
            if (idx >= 0 && idx < jsonLoader.monsterList.monstruos.Count)
                enemyMonsters.Add(jsonLoader.monsterList.monstruos[idx].Clone());
            else
                Debug.LogWarning($"Índice inválido: {idx}");
        }

        playerCurrent = playerMonsters[0];
        enemyCurrent = enemyMonsters[0];

        // Invocamos para que instancie el modelo 3D del monstruo jugador
        if (monsterSummon != null)
        {
            monsterSummon.SummonMonster(playerCurrent, monsterSummon.playerSpawnPoint);
            monsterSummon.SummonMonster(enemyCurrent, monsterSummon.enemySpawnPoint);
        }

        Debug.Log("Inicio del combate: " + playerCurrent.nombre + " vs " + enemyCurrent.nombre);
        StartCoroutine(dialogManager.ShowDialog("Inicio del combate: " + playerCurrent.nombre + " vs " + enemyCurrent.nombre));

        // Configura la UI con los ataques y monstruos del jugador
        if (uiBattleManager != null)
        {
            uiBattleManager.SetupAttackButtons(playerCurrent.ataques, jsonLoader.attackList);
            uiBattleManager.SetupMonsterButtons(playerMonsters);
            uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                                enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
            uiBattleManager.playerMon.text = playerCurrent.nombre;
            uiBattleManager.rivalMon.text = enemyCurrent.nombre;
        }
    }

    /// <summary>
    /// Ejecuta el turno actual.
    /// playerAttackId: id del ataque elegido por el jugador.
    /// changeMonster: si es true, el jugador cambia de monstruo en lugar de atacar.
    /// </summary>
    public IEnumerator ExecuteTurn(string playerAttackId, bool changeMonster = false)
    {
        if (playerCurrent == null || enemyCurrent == null)
        {
            Debug.Log("Combate terminado.");
            yield break;
        }

        // Si el jugador decide cambiar de monstruo, se salta su ataque y el rival ataca.
        if (changeMonster)
        {
            Debug.Log(playerCurrent.nombre + " se retira para cambiar de monstruo.");
            yield return StartCoroutine(dialogManager.ShowDialog(playerCurrent.nombre + " se retira para cambiar de monstruo."));
            Monster newMonster = GetNextAvailablePlayerMonster();
            if (newMonster != null)
            {
                playerCurrent = newMonster;
                Debug.Log("Nuevo monstruo del jugador: " + playerCurrent.nombre);
                yield return StartCoroutine(dialogManager.ShowDialog("Nuevo monstruo del jugador: " + playerCurrent.nombre));
            }
            else
            {
                Debug.Log("No hay más monstruos disponibles para el jugador.");
                yield return StartCoroutine(dialogManager.ShowDialog("No hay más monstruos disponibles para el jugador."));
            }
            yield return StartCoroutine(ExecuteEnemyAttackCoroutine());
            CheckCombatEnd();

            // Actualiza la UI después de cambiar de monstruo
            uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                                  enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
            yield break;
        }

        // Se obtiene el ataque elegido por el jugador.
        Attack playerAttack = GetAttackById(playerAttackId);
        if (playerAttack == null)
        {
            Debug.LogError("Ataque no encontrado: " + playerAttackId);
            yield break;
        }

        // El enemigo elige un ataque aleatorio
        Attack enemyAttack = GetRandomEnemyAttack();

        // Se decide el orden de ataque según la velocidad
        List<Func<IEnumerator>> turnOrder = new List<Func<IEnumerator>>();

        if (playerCurrent.velocidad > enemyCurrent.velocidad)
        {
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack, dialogManager));
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack, dialogManager));
        }
        else if (playerCurrent.velocidad < enemyCurrent.velocidad)
        {
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack, dialogManager));
            turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack, dialogManager));
        }
        else
        {
            // En caso de empate, se decide aleatoriamente
            if (rng.Next(0, 2) == 0)
            {
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack, dialogManager));
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack, dialogManager));
            }
            else
            {
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack, dialogManager));
                turnOrder.Add(() => AttackExecutor.ExecuteAttack(playerCurrent, enemyCurrent, playerAttack, dialogManager));
            }
        }

        // Se ejecuta el orden de acciones
        foreach (var action in turnOrder)
        {
            // Si alguno ha sido derrotado, se interrumpe el turno
            if (playerCurrent.IsDefeated() || enemyCurrent.IsDefeated())
                break;

            yield return StartCoroutine(action.Invoke());
        }

        // Verificamos si alguno de los monstruos ha sido derrotado y cambiamos si es necesario
        if (enemyCurrent.IsDefeated())
        {
            Debug.Log(enemyCurrent.nombre + " ha sido derrotado.");
            yield return StartCoroutine(dialogManager.ShowDialog(enemyCurrent.nombre + " ha sido derrotado."));
            
            // 1) Animación de derrotado (si la quieres reproducir aquí)
            if (monsterSummon != null)
            {
                // Reproducimos la animación
                monsterSummon.PlayDefeatedAnimation(enemyCurrent);
                // Esperamos 1.5s (o el tiempo de la animación). Ajusta según necesites.
                yield return new WaitForSeconds(1.5f);

                // Luego quitamos el GameObject de la escena
                monsterSummon.DespawnMonster(enemyCurrent);
            }

            Monster nextEnemy = GetNextAvailableEnemyMonster();
            
            if (nextEnemy != null)
            {
                enemyCurrent = nextEnemy;
                Debug.Log("El enemigo envía a " + enemyCurrent.nombre);
                yield return StartCoroutine(dialogManager.ShowDialog("El enemigo envía a " + enemyCurrent.nombre));
                uiBattleManager.rivalMon.text = enemyCurrent.nombre;

                // 3) Instanciar el nuevo en escena
                if (monsterSummon != null)
                {
                    monsterSummon.SummonMonster(enemyCurrent, monsterSummon.enemySpawnPoint);
                }
            }

            else
            {
                // No hay más monstruos enemigos => combate ganado para el jugador
                Debug.Log("Todos los monstruos del enemigo han sido derrotados.");
                yield return StartCoroutine(dialogManager.ShowDialog("¡Has ganado el combate!"));
                // Aquí podrías hacer lógica de fin de combate
            }
        }

        if (playerCurrent.IsDefeated())
        {
            Debug.Log(playerCurrent.nombre + " ha sido derrotado.");
            yield return StartCoroutine(dialogManager.ShowDialog(playerCurrent.nombre + " ha sido derrotado."));

            if (monsterSummon != null)
            {
                monsterSummon.PlayDefeatedAnimation(playerCurrent);
                yield return new WaitForSeconds(1.5f);
                monsterSummon.DespawnMonster(playerCurrent);
            }

            Monster nextPlayer = GetNextAvailablePlayerMonster();
            
            if (nextPlayer != null)
            {
                playerCurrent = nextPlayer;
                Debug.Log("El jugador envía a " + playerCurrent.nombre);
                yield return StartCoroutine(dialogManager.ShowDialog("El jugador envía a " + playerCurrent.nombre));



                // Instanciar el nuevo
                if (monsterSummon != null)
                {
                    monsterSummon.SummonMonster(playerCurrent, monsterSummon.playerSpawnPoint);
                }

                // Actualiza la UI para reflejar los ataques del nuevo monstruo
                if (uiBattleManager != null && jsonLoader != null)
                {
                    uiBattleManager.SetupAttackButtons(playerCurrent.ataques, jsonLoader.attackList);
                    uiBattleManager.UpdateHealthSliders(playerCurrent.currentHealth, playerCurrent.puntosSalud,
                                                          enemyCurrent.currentHealth, enemyCurrent.puntosSalud);
                    uiBattleManager.playerMon.text = playerCurrent.nombre;
                }
            }

            else
            {
                // No hay más monstruos para el jugador => derrota
                Debug.Log("Todos los monstruos del jugador han sido derrotados. El enemigo gana.");
                yield return StartCoroutine(dialogManager.ShowDialog("¡Has perdido el combate!"));
                // Lógica de fin de combate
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
        StartCoroutine(ExecuteTurn(attackId, false));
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

    private IEnumerator ExecuteEnemyAttackCoroutine()
    {
        Attack enemyAttack = GetRandomEnemyAttack();
        if (enemyAttack != null)
        {
            Debug.Log("El enemigo ataca con " + enemyAttack.nombre);
            yield return StartCoroutine(dialogManager.ShowDialog("El enemigo ataca con " + enemyAttack.nombre));
            yield return StartCoroutine(AttackExecutor.ExecuteAttack(enemyCurrent, playerCurrent, enemyAttack, dialogManager));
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

        if(monsterSummon!=null&&playerCurrent!=null)
        {
            monsterSummon.DespawnMonster(playerCurrent);
        }

        // Cambia al monstruo seleccionado y actualiza la UI
        playerCurrent = selectedMonster;
        
        if(monsterSummon!=null)
        {
            monsterSummon.SummonMonster(playerCurrent, monsterSummon.playerSpawnPoint);
        }
        
        Debug.Log("El jugador ha cambiado a: " + playerCurrent.nombre);
        StartCoroutine(dialogManager.ShowDialog("El jugador ha cambiado a: " + playerCurrent.nombre));
        uiBattleManager.playerMon.text = playerCurrent.nombre;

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

            Invoke(nameof(returnToMain), 6f);
        }
        else if (enemyAllDefeated)
        {
            Debug.Log("Todos los monstruos del enemigo han sido derrotados. El jugador gana.");

            GameManager.Instance.Battle1Completed = true;
            Invoke(nameof(returnToMain), 6f);
        }


        void returnToMain()
        {
            GameManager.Instance.LoadLoby();
        }
    }
}
