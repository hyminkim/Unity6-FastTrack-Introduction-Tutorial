using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // 주기적으로 적 생성
    [SerializeField] private EnemyData[] enemyTypes;
    [SerializeField] private float minX = -5f;
    [SerializeField] private float maxX = 5f;
    [SerializeField] private float spawnY = 6f;
    [SerializeField] private float maxSpeedRate = 2f;

    private float[] timers, Intervals; 

    // 난이도 조절 관련 변수
    private float TimeRate;
    private float spawnIntervalRate;
    private float moveSpeedRate;

    void Start()
    {
        timers = new float[enemyTypes.Length];
        Intervals = new float[enemyTypes.Length];
    }
    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.CurrentState != GameState.Playing) return ;

        if(TimeRate < maxSpeedRate) calculateRate();  

        SpawnTimerCheck();

    }

    private void SpawnTimerCheck()
    {   
        for (int i = 0; i < enemyTypes.Length; i++) 
            Intervals[i] = enemyTypes[i].spawnInterval * spawnIntervalRate;
        // 스폰인터벌을 비율만큼 빠르게 만든다

        for (int i = 0; i < enemyTypes.Length; i++)
        {
            timers[i] += Time.deltaTime;

            if (timers[i] >= Intervals[i])
            {
                SpawnEnemy(enemyTypes[i]);
                timers[i] = 0f;
            }
        }
        // 각 타이머가 인터벌 시간을 넘었는지 체크하고 스폰
    }

    void SpawnEnemy(EnemyData data)
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        GameObject obj = Instantiate(data.prefab, spawnPos, Quaternion.identity);

        if (obj.TryGetComponent<Enemy>(out var enemy))
        {   
            float moveSpeed = data.InitialSpeed * moveSpeedRate;
            enemy.Initialize(moveSpeed, data.Hp, data.scorePoint, data.dyingSFX);
        }
        // 이동속도는 비율만큼 빠르게 만들기
    }

    void calculateRate()
    {
        TimeRate = GameManager.Instance.StagePlayTime / 60f;
        spawnIntervalRate = 1f / (1f + TimeRate);
        moveSpeedRate = 1f + TimeRate;
    }
    // 각 배속 시간 계산. 기준 시간 대비 단순히 몇 배인지로만 계산

}
