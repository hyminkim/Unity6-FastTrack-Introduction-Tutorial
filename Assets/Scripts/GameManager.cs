using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Title,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    // 상태 관리+이동, 시작/플레잉/게임오버/재시작
    public static GameManager Instance;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject player;
    public GameState CurrentState { get; private set; }
    public float StagePlayTime { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        if(CurrentState == GameState.Playing) StagePlayTime += Time.deltaTime;
    }

    private void Start()
    {
        ChangeState(GameState.Title);
    }

    public void StartGame()
    {
        ScoreManager.instance.ResetScore();
        ChangeState(GameState.Playing);
    }

    public void GameOver()
    {
        ChangeState(GameState.GameOver);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ChangeState(GameState newState)
    {
        CurrentState = newState;

        switch (CurrentState)
        {
            case GameState.Title:
                Time.timeScale = 0f;
                uiManager.ShowTitle();
                SoundManager.instance.PlayBGM("Original Main Theme - Angry Birds Music");
                player.SetActive(false);
                break;

            case GameState.Playing:
                StagePlayTime = 0f;
                Time.timeScale = 1f;
                SoundManager.instance.PlayBGM("Angry Birds Rio - Angry Birds Music");
                uiManager.ShowGame();
                player.SetActive(true);
                break;

            case GameState.GameOver:
                Time.timeScale = 0f;
                uiManager.ShowGameOver(ScoreManager.instance.GetFinalScore());
                SoundManager.instance.StopMusic();
                player.SetActive(true);
                break;
        }
    }
}
