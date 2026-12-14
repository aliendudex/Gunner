
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 3f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

<<<<<<< Updated upstream

    public void SetDirection(Vector2 direction)
    {
        Debug.Log("execute moving");
=======
    public void SetDamage(int newDamage)
    {
        damage = newDamage;
    }

    public void SetDirection(Vector2 direction)
    {
>>>>>>> Stashed changes
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
<<<<<<< Updated upstream
        EnemyAI enemy = other.GetComponent<EnemyAI>();

        if (enemy != null)
        {
            enemy.Ender(damage);
=======
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        BossHealth boss = other.GetComponent<BossHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
        if (boss != null)
        {
            boss.TakeDamage(damage);
>>>>>>> Stashed changes
            Destroy(gameObject);
        }
    }
}
