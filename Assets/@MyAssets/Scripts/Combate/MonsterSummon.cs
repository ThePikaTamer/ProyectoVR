using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSummon : MonoBehaviour
{
    // Lista de prefabs en el mismo orden que tus monstruos en jsonLoader.monsterList.monstruos
    public List<GameObject> monsterPrefabs;

    public JsonLoader jsonLoader;

    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;

    //relación: Monster -> GameObject instanciado
    private Dictionary<Monster, GameObject> monsterInstances = new Dictionary<Monster, GameObject>();

    public GameObject SummonMonster(Monster monster, Transform spawnPoint)
    {
        if (jsonLoader == null || jsonLoader.monsterList == null)
        {
            Debug.LogError("JsonLoader o monsterList no asignados en MonsterSummon.");
            return null;
        }

        int monsterIndex = jsonLoader.monsterList.monstruos
            .FindIndex(m => m.nombre == monster.nombre);

        if (monsterIndex == -1)
        {
            Debug.LogError($"El monstruo {monster.nombre} no se encuentra en monsterList.");
            return null;
        }

        if (monsterIndex < 0 || monsterIndex >= monsterPrefabs.Count)
        {
            Debug.LogError($"No hay prefab configurado para el índice {monsterIndex}.");
            return null;
        }

        // Instanciamos el prefab en la posición y rotación del spawnPoint
        GameObject newMonsterGO = Instantiate(
            monsterPrefabs[monsterIndex],
            spawnPoint.position,
            spawnPoint.rotation
        );

        Animator anim = newMonsterGO.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            // anim.SetBool("IsIdle", true);
        }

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
                Destroy(go);
            }

            monsterInstances.Remove(monster);
        }
    }


    public void PlayAttackAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            // Activamos la bool "IsAttacking"
            anim.SetBool("IsAttacking", true);
            Debug.Log(monster.nombre+" está atacando (Anim).");
        }
    }

    public void StopAttackAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsAttacking", false);
            Debug.Log(monster.nombre + " detiene (Anim) atacking");
        }
    }

    public void PlayDamagedAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsDamaged", true);
            Debug.Log(monster.nombre + " está herido (Anim).");
        }
    }

    public void StopDamagedAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsDamaged", false);
            Debug.Log(monster.nombre + " detiene (Anim) damaged");
        }
    }

    public void PlayDefeatedAnimation(Monster monster)
    {
        Animator anim = GetMonsterAnimator(monster);
        if (anim != null)
        {
            anim.SetBool("IsDeffeated", true);
        }
    }

    public Animator GetMonsterAnimator(Monster monster)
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
