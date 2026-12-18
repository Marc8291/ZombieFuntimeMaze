using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    public int hp = 50;
    public float blastRadius = 6f;
    public int blastDamage = 75;
    public GameObject explosionEffectPrefab;
    public AudioClip explosionSfx;
    bool exploded;

    public void TakeDamage(int amount)
    {
        if (exploded) return;
        hp -= amount;
        if (hp <= 0) Explode();
    }

    void Explode()
    {
        exploded = true;

        if (explosionEffectPrefab)
        {
            GameObject fx = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 2.5f);
        }
        if (explosionSfx) AudioSource.PlayClipAtPoint(explosionSfx, transform.position);

        Collider[] hits = Physics.OverlapSphere(transform.position, blastRadius);
        foreach (Collider col in hits)
        {
            if (col.gameObject == gameObject) continue;
            col.SendMessage("TakeDamage", blastDamage, SendMessageOptions.DontRequireReceiver);
        }

        Destroy(gameObject);
    }
}