using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damage = 1;

    void OnCollisionEnter(Collision collision)
    {
        // Check if the object has an EnemyAI component
        EnemyAI enemy = collision.gameObject.GetComponent<EnemyAI>();

        if (enemy != null)
        {
            // Apply damage to the enemy
            enemy.TakeDamage(damage);

            // Destroy the projectile after hitting the enemy
            Destroy(gameObject);
        }
    }
}