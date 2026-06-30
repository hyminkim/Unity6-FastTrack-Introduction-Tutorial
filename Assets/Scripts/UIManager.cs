using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UIManager : MonoBehaviour
{
    // 시작 화면, 게임 중 점수 화면, 게임 오버 화면
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject playingPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [Header("Background")]
    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite titleBackground;
    [SerializeField] private Sprite playingBackground;
    [SerializeField] private Sprite gameOverBackground;

    void Start()
    {
        backgroundPanel.SetActive(true);
    }

    public void ShowTitle()
    {
        titlePanel.SetActive(true);
        playingPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        backgroundImage.sprite = titleBackground;
    }

    public void ShowGame()
    {
        titlePanel.SetActive(false);
        playingPanel.SetActive(true);
        // playingpanel의 scoretext는 효율 상 scoremanaer에서 수행
        gameOverPanel.SetActive(false);

        backgroundImage.sprite = playingBackground;
    }

    public void ShowGameOver(int score)
    {
        titlePanel.SetActive(false);
        playingPanel.SetActive(false);
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Final Score : " + score;

        backgroundImage.sprite = gameOverBackground;
    }

}
