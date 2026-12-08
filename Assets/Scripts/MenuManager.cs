using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Điều khiển các nút bấm trên màn hình Menu chính.
/// </summary>
public class MenuManager : MonoBehaviour
{
    // Chuyển sang màn chơi Level1 bằng SceneManager.LoadScene
    public void PlayGame()
    {
        Debug.Log("[CubeRunner] Nhan nut Play - Chuyen sang Level1.");
        SceneManager.LoadScene("Level1");
    }

    // Thoát ứng dụng (chỉ có tác dụng trên bản build PC/Mobile)
    public void QuitGame()
    {
        Debug.Log("[CubeRunner] Thoat tro choi.");
        Application.Quit();
    }
}
