using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    public int maxHealth = 200;
    public float moveSpeed = 2f;
    public int contactDamage = 20;
    public float hitCooldown = 1.2f;

    int currentHealth;
    float nextHitTime;
    Transform player;

    void Start()
    {
        currentHealth = maxHealth;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(target);
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Time.time >= nextHitTime)
        {
            nextHitTime = Time.time + hitCooldown;
            other.SendMessage("TakeDamage", contactDamage, SendMessageOptions.DontRequireReceiver);
        }
    }
}