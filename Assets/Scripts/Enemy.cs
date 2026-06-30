using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Enemy : MonoBehaviour
{
    private float speed;
    private int hp;
    private float scorepoint;
    private AudioClip dyingSFXref;
    public void Initialize(float InitialSpeed, int Hp, float scorePoint,
     AudioClip dyingSFX)
    {
        speed = InitialSpeed;
        hp = Hp;
        scorepoint = scorePoint;
        dyingSFXref = dyingSFX;
    }
    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.CurrentState != GameState.Playing) return ;

        transform.position += Vector3.down * speed * Time.deltaTime;

        if (transform.position.y < -6f) Destroy(gameObject);

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player")) Destroy(gameObject);
    }

    public void GetDamage(int damage)
    {
        hp -= damage;
        if(hp <= 0) {
            ScoreManager.instance.AddScore(scorepoint);
            SoundManager.instance.PlaySFX(dyingSFXref);
            Destroy(gameObject);
        }
    }
}
