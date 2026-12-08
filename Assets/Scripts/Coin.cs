using UnityEngine;

/// <summary>
/// Xử lý sự kiện khi Player chạm vào Coin (Collider2D với Is Trigger = true).
/// </summary>
public class Coin : MonoBehaviour
{
    // Tự động gọi khi có Collider2D khác đi vào vùng Trigger của Coin
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectCoin();
            }

            Destroy(gameObject);
        }
    }
}
