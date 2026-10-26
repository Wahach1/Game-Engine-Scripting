using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class AnchorProjectile : MonoBehaviour
{
    private Rigidbody rb;
    private PlayerMovement player;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(
        PlayerMovement owner,
        float speed,
        float maxDistance)
    {
        player = owner;

        rb.useGravity = false;
        rb.isKinematic = false;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        // Prevent collisions with the player
        Collider[] playerColliders =
            player.GetComponentsInChildren<Collider>();

        Collider projectileCollider = GetComponent<Collider>();

        foreach (Collider playerCollider in playerColliders)
        {
            Physics.IgnoreCollision(
                projectileCollider,
                playerCollider
            );
        }

        rb.velocity = transform.forward * speed;

        Destroy(gameObject, maxDistance / speed + 0.5f);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit || player == null)
            return;

        if (collision.transform.root == player.transform.root)
            return;

        hasHit = true;

        if (collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            transform.position = contact.point;
        }

        // Stop at the impact point
        rb.velocity = Vector3.zero;
        rb.isKinematic = true;

        // Enable omnidirectional movement
        player.ActivateAnchor(gameObject);
    }
}
