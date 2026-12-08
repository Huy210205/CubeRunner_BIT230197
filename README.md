# Cube Runner (CubeRunner_BIT230197)

Bài tập lập trình Game với Unity – Chương 1: Giới thiệu & Công cụ làm việc.

## Thông tin sinh viên
- **Họ và tên:** Nguyễn Quang Huy
- **Mã sinh viên:** BIT230197
- **Lớp:** `[Điền tên lớp của bạn]`
- **Phiên bản Unity:** Unity 6 (`6000.6.12f1`)

## Cách chơi
- Nhấn nút **PLAY** tại màn hình `Menu` để bắt đầu màn chơi `Level1`.
- **Trên PC (Windows):** Sử dụng phím `W A S D` hoặc các phím mũi tên (`↑ ↓ ← →`) để di chuyển nhân vật Player.
- **Trên Android:** Nghiêng điện thoại (cảm biến gia tốc `Input.acceleration`) để điều khiển Player di chuyển.
- **Mục tiêu:** Di chuyển Player chạm vào toàn bộ **6 đồng xu (Coin)** đang xoay quanh trục Z để tích điểm. Khi nhặt hết Coin, màn hình **YOU WIN!** sẽ hiện ra cùng nút **Back to Menu**.

## Cấu trúc dự án
```text
Assets/
├── Editor/          # Script tự động thiết lập Scene, Prefab, Build Settings
├── Prefabs/         # Prefab Coin (SpriteRenderer, CircleCollider2D IsTrigger, Rotator, Coin)
├── Scenes/          # Menu.unity và Level1.unity
├── Scripts/         # PlayerMovement.cs, Rotator.cs, Coin.cs, GameManager.cs, MenuManager.cs, CameraFollow.cs
└── Sprites/         # GroundSquare.png, WallSquare.png, PlayerSquare.png, CoinCircle.png
```

## Tính năng đã hoàn thành
### Phần A (Bắt buộc)
- Tổ chức thư mục `Scenes`, `Scripts`, `Sprites`, `Prefabs` trong `Assets`.
- 2 Scene `Menu.unity` và `Level1.unity` được thêm vào `Scenes In Build`.
- Dựng màn chơi `Level1` bằng Sprite nền, 4 tường bao có `BoxCollider2D`, `Main Camera` chế độ `Orthographic`.
- `Player` có `Rigidbody2D` (`Gravity Scale = 0`), `BoxCollider2D` và script `PlayerMovement.cs` dùng `Input.GetAxis`, `Time.deltaTime`, `[SerializeField] private float speed`.
- `Coin` Prefab với `Rotator.cs` xoay quanh trục Z bằng `transform.Rotate`.
- Chuyển scene bằng `SceneManager.LoadScene`.
- Cấu hình `Player Settings` (`Company Name`, `Product Name`, `Package Name`: `com.git.nguyenquanghuy`) và ghi log bằng `Debug.Log`.

### Phần B (Nâng cao)
- Coin biến mất khi Player chạm vào (`OnTriggerEnter2D`, `Is Trigger = true`) và cập nhật điểm số trên UI (`Score: X / 6`).
- Camera đi theo Player mượt mà (`CameraFollow.cs`).
- Điều kiện thắng khi nhặt hết Coin, hiển thị `YOU WIN!` và nút quay về `Menu`.
- Hỗ trợ điều khiển nghiêng máy (`Input.acceleration`) trên Android.

## Ảnh chụp màn hình & Logcat
> *(Sau khi chạy game và chụp ảnh, hãy lưu ảnh vào thư mục `docs/` và cập nhật lại đường dẫn bên dưới)*

- **Màn hình Menu & Level1:**
  - `![Menu](docs/menu.png)`
  - `![Level1](docs/level1.png)`
- **Logcat trên Android Studio:**
  - `![Logcat](docs/logcat.png)`
- **Đo hiệu năng bằng Unity Profiler:**
  - `![Profiler](docs/profiler.png)`
  - Nhận xét ngắn: `[Ghi nhận xét FPS / CPU / Rendering từ Profiler tại đây]`

## Video thuyết minh
- **Link video (Public / Unlisted):** `[Dán link YouTube hoặc Google Drive tại đây]`
