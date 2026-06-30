using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    // 입력 처리, 이동, 충돌 감지
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxHp = 100;
    private int currentHp;
    float hpRate;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private GameObject bulletPrefab;
    void Start()
    {
        ResetHp();
    }
    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.CurrentState != GameState.Playing) return ;
        
        // 이동 로직
        moveDuetoInput();
        ClampPositionToScreen();

        //총알 생성
        SpawnBullet();

        //Hp 처리
        HandleHp();

        if (currentHp <= 0) GameManager.Instance.GameOver();
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(GameManager.Instance.CurrentState != GameState.Playing) return ;

        if(collision.CompareTag("Enemy")) DealHp(-20);
    }

    void SpawnBullet()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
            Instantiate(bulletPrefab,transform.position,quaternion.identity);
    }

    void HandleHp()
    {
        hpRate = (float)currentHp / (float)maxHp;
        hpSlider.value = Mathf.Lerp(hpSlider.value, hpRate, Time.deltaTime * 5f);
    }

    public void ResetHp()
    {
        currentHp = maxHp;
        hpSlider.value = (float)currentHp / (float)maxHp;
    }

    public void DealHp(int deltaHp)
    {
        currentHp += deltaHp;
    }

    void ClampPositionToScreen()
    {
        Camera cam = Camera.main;
        Vector3 min = cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        // 스프라이트 크기의 절반만큼 margin (SpriteRenderer가 있을 경우)
        Vector2 half = Vector2.zero;
        if (TryGetComponent<SpriteRenderer>(out var sr))
            half = sr.bounds.extents;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, min.x + half.x, max.x - half.x);
        pos.y = Mathf.Clamp(pos.y, min.y + half.y, max.y - half.y);
        transform.position = pos;
    }

    void moveDuetoInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 velocity = new Vector3(h, v, 0) * speed;
        transform.position += velocity * Time.deltaTime;
    }
}