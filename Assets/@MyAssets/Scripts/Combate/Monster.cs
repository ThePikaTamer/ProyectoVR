using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Monster
{
    public string nombre;
    public int puntosSalud;
    public int ataque;
    public int magia;
    public int defensa;
    public int resistencia;
    public int velocidad;
    public List<string> elemento;
    public List<string> ataques;

    [HideInInspector]
    public int currentHealth;

    public void Initialize()
    {
        currentHealth = puntosSalud;
    }

    public bool IsDefeated()
    {
        return currentHealth <= 0;
    }

    public void RecibirDaño(int daño)
    {
        currentHealth -= daño;
        if (currentHealth < 0) currentHealth = 0;
        Debug.Log(nombre + " recibe " + daño + " de daño. Salud actual: " + currentHealth);
    }

    /// <summary>
    /// Crea una copia independiente de este Monster,
    /// con sus propias listas y currentHealth reinicializado.
    /// </summary>
    public Monster Clone()
    {
        Monster copia = new Monster();
        copia.nombre = this.nombre;
        copia.puntosSalud = this.puntosSalud;
        copia.ataque = this.ataque;
        copia.magia = this.magia;
        copia.defensa = this.defensa;
        copia.resistencia = this.resistencia;
        copia.velocidad = this.velocidad;
        // Clonamos las listas para que no compartan referencias
        copia.elemento = new List<string>(this.elemento);
        copia.ataques = new List<string>(this.ataques);
        // Inicializamos la vida
        copia.Initialize();
        return copia;
    }
}



[System.Serializable]
public class MonsterList
{
    public List<Monster> monstruos;
}
