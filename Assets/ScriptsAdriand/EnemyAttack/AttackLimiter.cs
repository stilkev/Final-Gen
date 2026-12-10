using System.Collections.Generic;
using UnityEngine;

// Regla anti-frustración: solo los enemigos más cercanos al jugador pueden atacar a la vez.
// Los demás esperan rodeando al jugador (ver EnemyChase.GetTarget).
public static class AttackLimiter
{
    public static int MaxAttackers = 3;

    static readonly List<Transform> enemies = new List<Transform>();

    // Limpiamos la lista al entrar en Play (por si el Domain Reload está desactivado).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetList() => enemies.Clear();

    public static void Register(Transform enemy)
    {
        if (!enemies.Contains(enemy)) enemies.Add(enemy);
    }

    public static void Unregister(Transform enemy) => enemies.Remove(enemy);

    // Puede atacar si hay menos de MaxAttackers enemigos más cerca del jugador que él.
    public static bool CanAttack(Transform enemy, Vector3 playerPosition)
    {
        float myDistance = (enemy.position - playerPosition).sqrMagnitude;
        int closer = 0;

        foreach (Transform other in enemies)
        {
            if (other == null || other == enemy) continue;
            if ((other.position - playerPosition).sqrMagnitude < myDistance)
            {
                closer++;
                if (closer >= MaxAttackers) return false;
            }
        }
        return true;
    }
}
