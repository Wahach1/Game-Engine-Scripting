using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 5f;
    public int maxHealth = 40;

    private int currentHealth;
    private Transform player;

    private float debugTimer = 0f;

    void Start()
    {
        currentHealth = maxHealth;

        Debug.Log("Enemy AI is running!");

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            Debug.Log("Player successfully detected!");
            Debug.Log("Distance to player: " +
                Vector3.Distance(transform.position, player.position));
        }
        else
        {
            Debug.LogError("Player not found!");
        }
    }

    void Update()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();

            transform.position +=
                direction * moveSpeed * Time.deltaTime;

            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Enemy has been defeated!");

        GameManager.Instance.EndGame();

        Destroy(gameObject);
    }
}