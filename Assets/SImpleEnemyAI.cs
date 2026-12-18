using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SimpleEnemyAI : MonoBehaviour
{
    public int hp = 50;
    public int attackDamage = 15;
    public float attackRange = 2.2f;
    public float attackCooldown = 1.2f;
    public AudioClip deathSfx;

    NavMeshAgent agent;
    Transform player;
    float nextAttackTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player) return;
        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            player.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
        }
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0)
        {
            if (deathSfx) AudioSource.PlayClipAtPoint(deathSfx, transform.position);
            Destroy(gameObject);
        }
    }
}