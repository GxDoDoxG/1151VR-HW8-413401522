using System.Collections.Generic;
using UnityEngine;

// 放在玩家腳底的 Trigger Collider，只有碰到 Cloud 才算踩到地面
public class GroundCheck : MonoBehaviour
{
    readonly HashSet<Collider> clouds = new HashSet<Collider>();

    public bool IsTouchingCloud => clouds.Count > 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cloud")) clouds.Add(other);
    }

    void OnTriggerExit(Collider other)
    {
        clouds.Remove(other);
    }
}
