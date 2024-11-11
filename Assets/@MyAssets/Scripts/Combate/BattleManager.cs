using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public List<MonsterController> enemigos; // Lista de monstruos en combate
    public MonsterController jugador;        // El jugador (puede ser otro personaje con stats)
    private int turnoActual;
    private bool esTurnoDelJugador;

    private CombatSystem combatSystem;

    
    // Start is called before the first frame update
    void Start()
    {
        combatSystem = GetComponent<CombatSystem>();

        // Inicia el combate
        turnoActual = 0;
        esTurnoDelJugador = true; // El jugador comienza
        EmpezarTurno();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void EmpezarTurno()
    {
        if (esTurnoDelJugador)
        {
            Debug.Log("Turno del jugador");
            // Aquí puedes mostrar el menú de acciones
        }
        else
        {
            Debug.Log("Turno de los enemigos");
            StartCoroutine(EjecutarTurnoEnemigos());
        }
    }

    public void EjecutarAccionJugador(Attack ataque, MonsterController objetivo)
    {
        // Calcular daño considerando debilidades
        int daño = combatSystem.CalcularDaño(jugador.monsterData, objetivo.monsterData, ataque);
        objetivo.RecibirDaño(daño);

        TerminarTurno();
    }

    IEnumerator EjecutarTurnoEnemigos()
    {
        foreach (var enemigo in enemigos)
        {
            // Aquí elige una acción para el enemigo, usando un ataque al azar como ejemplo
            if (enemigo.monsterData.ataques.Count > 0)
            {
                Attack ataque = enemigo.monsterData.ataques[Random.Range(0, enemigo.monsterData.ataques.Count)];
                int daño = combatSystem.CalcularDaño(enemigo.monsterData, jugador.monsterData, ataque);
                jugador.RecibirDaño(daño);

                yield return new WaitForSeconds(1); // Pausa entre ataques
            }
        }
        TerminarTurno();
    }

    
    void TerminarTurno()
    {
        esTurnoDelJugador = !esTurnoDelJugador;
        EmpezarTurno();
    }
}
