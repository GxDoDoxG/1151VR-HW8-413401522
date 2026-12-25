using UnityEngine;

// 相機的 y 座標跟隨玩家
public class CameraController : MonoBehaviour
{
    [SerializeField] Transform player;

    void LateUpdate()
    {
        Vector3 position = transform.position;
        position.y = player.position.y;
        transform.position = position;
    }
}
