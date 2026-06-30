using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Vampsurv/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName = "Enemy";
    public GameObject prefab;        // 이 종류의 적 프리팹
    public AudioClip dyingSFX;
    public float spawnInterval = 1.5f; // 소환 주기 (초)
    public float InitialSpeed = 3f;           // 이동 속도
    public int Hp = 100;
    public float scorePoint;

}
