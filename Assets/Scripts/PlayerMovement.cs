using UnityEngine;

/// <summary>
/// Điều khiển di chuyển nhân vật Player theo 4 hướng trong không gian 2D (top-down).
/// Hỗ trợ cả bàn phím (WASD / Phím mũi tên) và cảm biến nghiêng (Accelerometer) trên Android.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private float logCooldown = 0f;

    // Gọi một lần khi đối tượng bắt đầu hoạt động trong Scene
    private void Start()
    {
        Debug.Log("[CubeRunner] Level1 bat dau - Player san sang di chuyen.");
    }

    // Gọi mỗi khung hình (frame) để đọc input và cập nhật vị trí Player
    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Hỗ trợ điều khiển nghiêng máy trên điện thoại Android nếu không có input bàn phím
        if (Mathf.Approximately(moveX, 0f) && Mathf.Approximately(moveY, 0f) && SystemInfo.supportsAccelerometer)
        {
            Vector3 accel = Input.acceleration;
            if (accel.sqrMagnitude > 0.02f)
            {
                moveX = Mathf.Clamp(accel.x * 2f, -1f, 1f);
                moveY = Mathf.Clamp(accel.y * 2f, -1f, 1f);
            }
        }

        Vector2 movement = new Vector2(moveX, moveY);

        // Chuẩn hóa vector để đi chéo không nhanh hơn đi thẳng
        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        transform.Translate(movement * speed * Time.deltaTime);

        // Ghi log định kỳ khi Player đang di chuyển (phục vụ kiểm tra trên Console / Android Logcat)
        if (movement.sqrMagnitude > 0.01f)
        {
            logCooldown -= Time.deltaTime;
            if (logCooldown <= 0f)
            {
                Debug.Log($"[CubeRunner] Player dang di chuyen - Vi tri: {transform.position}");
                logCooldown = 1f;
            }
        }
    }
}
