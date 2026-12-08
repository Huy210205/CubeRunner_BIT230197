using UnityEngine;

/// <summary>
/// Làm vật phẩm (Coin) tự xoay liên tục quanh trục Z.
/// </summary>
public class Rotator : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 180f;

    // Xoay GameObject quanh trục Z mỗi frame theo Time.deltaTime
    private void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}
