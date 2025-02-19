using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Attack
{
    public string id;
    public string nombre;
    public int poder;
    public string tipo; // "físico" o "mágico"
    public string elemento;
}

[System.Serializable]
public class AttackList
{
    public List<Attack> ataques;
}

public class AttackExecutor
{
    public static void ExecuteAttack(Monster atacante, Monster defensor, Attack attack)
    {
        Debug.Log(atacante.nombre + " usa " + attack.nombre + " en " + defensor.nombre);
        defensor.RecibirDaño(attack.poder);
    }
}