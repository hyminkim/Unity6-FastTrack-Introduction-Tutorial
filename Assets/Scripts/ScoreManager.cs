using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [SerializeField] private TextMeshProUGUI scoreText;
    private float score;

    void Awake() 
    {
        if(instance == null)
        {
            instance = this;
        }
        else 
        {
            Destroy(gameObject);
            return ;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return ;
        
        score += Time.deltaTime * 1f;
        scoreText.text = "Score : " + Mathf.FloorToInt(score);
    }

    public int GetFinalScore()
    {
        return Mathf.FloorToInt(score);
    }

    public void ResetScore()
    {
        score = 0f;
        scoreText.text = "Score : 0";
    }
    
    public void AddScore(float addValue)
    {
        score += addValue;
    }
}
