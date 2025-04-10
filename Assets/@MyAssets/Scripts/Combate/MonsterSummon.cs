using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSummon : MonoBehaviour
{
    // Lista de prefabs en el mismo orden que tus monstruos en jsonLoader.monsterList.monstruos
    [Header("Prefabs de monstruos (ordenados igual que en MonsterList)")]
    public List<GameObject> monsterPrefabs;

    // Referencia al JsonLoader para poder encontrar el índice de cada Monster
    [Header("Referencia a JsonLoader")]
    public JsonLoader jsonLoader;

    // Ejemplo de transform vacíos en el escenario para posicionar a los monstruos
    // Si quieres más de uno (por ejemplo, posiciones para cada monstruo) amplía esta lógica
    [Header("Posiciones donde aparezcan el monstruo del jugador y del enemigo")]
    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;

    // Internamente guardaremos la relación: Monster -> GameObject instanciado
    private Dictionary<Monster, GameObject> monsterInstances = new Dictionary<Monster, GameObject>();


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Instancia un prefab según el índice del monstruo en la lista JSON,
    /// lo coloca en el spawnPoint y lo deja en idle.
    /// </summary>
    /// <param name="monster">Datos del monstruo (stats, nombre...). Debe existir en monsterList.</param>
    /// <param name="spawnPoint">Posición donde se instanciará el prefab.</param>
    /// <returns>El GameObject instanciado o null si hay algún problema.</returns>
    public GameObject SummonMonster(Monster monster, Transform spawnPoint)
    {
        if (jsonLoader == null || jsonLoader.monsterList == null)
        {
            Debug.LogError("JsonLoader o monsterList no asignados en MonsterSummon.");
            return null;
        }

        // Hallamos el índice de este monstruo en la lista principal (según el orden en monstruos.json)
        int monsterIndex = jsonLoader.monsterList.monstruos.IndexOf(monster);
        if (monsterIndex == -1)
        {
            Debug.LogError("El monstruo " + monster.nombre + " no se encuentra en monsterList.");
            return null;
        }

        if (monsterIndex < 0 || monsterIndex >= monsterPrefabs.Count)
        {
            Debug.LogError("No hay prefab configurado para el índice " + monsterIndex +
                           ". Asegúrate de que la lista monsterPrefabs coincide en tamaño/orden.");
            return null;
        }

        // Instanciamos el prefab en la posición y rotación del spawnPoint
        GameObject newMonsterGO = Instantiate(monsterPrefabs[monsterIndex], spawnPoint.position, spawnPoint.rotation);

        // Si quieres, puedes ajustar escala o rotación extra aquí si es necesario
        // newMonsterGO.transform.localScale = Vector3.one; // Ejemplo de escalado

        // Asignamos la animación de idle (si tu Animator por defecto no está ya en idle)
        Animator anim = newMonsterGO.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            // Si tienes una bool "IsAttacking", "IsDamaged", etc.,
            // quizás tengas una para "IsIdle" o, si la animación de Idle es la default, ni hace falta.
            // anim.SetBool("IsIdle", true); // Opcional, depende de cómo esté montado tu Animator
        }

        // Guardamos en el diccionario para luego poder acceder
        monsterInstances[monster] = newMonsterGO;

        return newMonsterGO;
    }

    public void DespawnMonster(Monster monster)
    {
        if (monsterInstances.ContainsKey(monster))
        {
            GameObject go = monsterInstances[monster];
            if (go != null)
            {
                // Lo destruye directamente.
                // Si prefieres que el "cadáver" permanezca, podrías desactivarlo en vez de Destroy.
                Destroy(go);
            }

            // Lo quitamos del diccionario para no duplicar
            monsterInstances.Remove(monster);
        }
    }


    /// <summary>
    /// Inicia la animación de ataque en el Animator del monstruo indicado.
    /// </summary>
    public void PlayAttackAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            // Activamos la bool "IsAttacking"
            anim.SetBool("IsAttacking", true);
        }
    }

    /// <summary>
    /// Para dejar de atacar (por ejemplo, tras completar la animación).
    /// </summary>
    public void StopAttackAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsAttacking", false);
        }
    }

    /// <summary>
    /// Activa la animación de daño en el monstruo defensor.
    /// </summary>
    public void PlayDamagedAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsDamaged", true);
        }
    }

    /// <summary>
    /// Detiene la animación de daño (una vez finaliza).
    /// </summary>
    public void StopDamagedAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsDamaged", false);
        }
    }

    /// <summary>
    /// Reproduce la animación de derrotado.
    /// </summary>
    public void PlayDefeatedAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsDeffeated", true);
        }
    }

    /// <summary>
    /// Devuelve el Animator correspondiente a un Monster.
    /// </summary>
    private Animator GetMonsterAnimator(Monster monster)
    {
        if (monsterInstances.ContainsKey(monster))
        {
            GameObject go = monsterInstances[monster];
            if (go != null)
            {
                return go.GetComponentInChildren<Animator>();
            }
        }
        return null;
    }
}
