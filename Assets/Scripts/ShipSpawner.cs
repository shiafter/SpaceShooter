using UnityEngine;

/// <summary>
/// Đặt ở GameScene: sinh starship đã chọn theo level tàu hiện tại và truyền chỉ số nâng cấp cho ShipController.
/// Nhớ xóa tàu đặt sẵn trong scene (nếu có) để không bị trùng.
/// </summary>
public class ShipSpawner : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [Tooltip("Chỉ dùng khi chạy thẳng GameScene (không qua HomeScene) để test")]
    [SerializeField] private ShipData fallbackShip;

    private void Awake()
    {
        PlayerDataManager pdm = PlayerDataManager.instance;

        ShipData data = pdm != null ? pdm.SelectedShip : fallbackShip;
        ShipsaveData progress = pdm != null ? pdm.Progress : new ShipsaveData();

        if (data == null)
        {
            Debug.LogWarning("ShipSpawner: no ship to spawn");
            return;
        }

        GameObject prefab = data.GetPrefab(progress.shipLevel);
        if (prefab == null)
        {
            Debug.LogWarning("ShipSpawner: missing prefab for ship level " + progress.shipLevel);
            return;
        }

        Vector3 pos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        GameObject ship = Instantiate(prefab, pos, Quaternion.identity);

        ShipController controller = ship.GetComponent<ShipController>();
        if (controller != null) controller.Setup(data, progress);
    }
}