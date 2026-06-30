using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private int damage;

    void Update()
    {   
        transform.position += Vector3.up * speed * Time.deltaTime;
        if (transform.position.y > +6f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy")) 
        {
            if(collision.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.GetDamage(damage);
                Destroy(gameObject);
            }
        }
    }

}
