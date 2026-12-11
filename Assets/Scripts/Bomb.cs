using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Time & range")]
    [SerializeField] private float fuseTime = 2.0f;
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private int damage = 50;
    public LayerMask damageableLayers;

    [Header("recoil & effect")]
    [SerializeField] private float explosionForce = 6f;
    [SerializeField] private GameObject explosionVfxPrefab;
    [SerializeField] private AudioClip explosionSound;

    private float _timer;
    private bool _exploded;

    private void Update()
    {

        if (_exploded) return;
        _timer += Time.deltaTime;

        if (_timer >= fuseTime) Explode();

    }

    private void Explode()
    {

        _exploded = true;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, damageableLayers);
        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent<Entity>(out var damagable))
            {
                damagable.TakeDamage(damage);
            }

            if (hit.attachedRigidbody != null)
            {
                Vector2 pushDir = (hit.transform.position - transform.position).normalized;
                hit.attachedRigidbody.AddForce(pushDir * explosionForce, ForceMode2D.Impulse);

            }
        }

       if (explosionSound != null)
       {
           AudioSource.PlayClipAtPoint(explosionSound, transform.position);
       }          

        Destroy(gameObject);

        
    }

    private void ObDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
