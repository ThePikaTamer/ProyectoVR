using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public Monster monsterData; // Datos del monstruo cargados
    public AttackLoader attackLoader; // Referencia para cargar ataques

    public void Initialize(Monster data, AttackLoader loader)
    {
        monsterData = data;
        attackLoader = loader;

        // Aquí puedes inicializar los stats visuales y mecánicas del monstruo.
        Debug.Log("Monstruo inicializado: " + monsterData.nombre);
        Debug.Log("Puntos de salud: " + monsterData.puntosSalud);

        // Ejemplo: Imprimir los ataques del monstruo
        foreach (var ataque in monsterData.ataques)
        {
            Debug.Log("Ataque: " + ataque.nombre + ", Daño: " + ataque.daño);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RecibirDaño(int cantidad)
    {
        monsterData.puntosSalud -= cantidad;
        Debug.Log($"{monsterData.nombre} recibió {cantidad} de daño. Salud restante: {monsterData.puntosSalud}");

        if (monsterData.puntosSalud <= 0)
        {
            Debug.Log($"{monsterData.nombre} ha sido derrotado.");
            // Aquí puedes añadir lógica para eliminar al monstruo de la escena
        }
    }
}
