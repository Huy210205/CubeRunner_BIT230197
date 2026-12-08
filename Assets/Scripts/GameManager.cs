using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý điểm số, số lượng Coin còn lại và màn hình chiến thắng trong Level1.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject winPanel;

    private int score = 0;
    private int totalCoins = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Đếm tổng số Coin trong màn chơi và khởi tạo UI ban đầu
    private void Start()
    {
        totalCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
        score = 0;

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        UpdateScoreUI();
        Debug.Log($"[CubeRunner] Bat dau man choi voi {totalCoins} Coin.");
    }

    // Cộng điểm khi Player nhặt được 1 Coin và kiểm tra điều kiện thắng
    public void CollectCoin()
    {
        score++;
        UpdateScoreUI();
        Debug.Log($"[CubeRunner] Da nhat Coin! Diem hien tai: {score}/{totalCoins}");

        if (score >= totalCoins && totalCoins > 0)
        {
            ShowWinScreen();
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score} / {totalCoins}";
        }
    }

    private void ShowWinScreen()
    {
        Debug.Log("[CubeRunner] Chien thang! Da nhat het tat ca Coin.");
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    // Quay về Scene Menu khi nhấn nút Back to Menu
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
