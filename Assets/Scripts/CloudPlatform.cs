using UnityEngine;

// 單向平台：玩家的腳低於雲頂時忽略碰撞，可以從下方穿過
public class CloudPlatform : MonoBehaviour
{
    const float Tolerance = 0.05f;

    Collider cloud;
    Collider body;
    Collider foot;

    void Start()
    {
        cloud = GetComponent<Collider>();
        GameObject player = GameObject.FindWithTag("Player");
        body = player.GetComponent<Collider>();
        foot = player.GetComponentInChildren<GroundCheck>().GetComponent<Collider>();
        UpdateCollision();
    }

    void FixedUpdate()
    {
        UpdateCollision();
    }

    void UpdateCollision()
    {
        float feet = body.bounds.min.y;
        bool passing = Physics.GetIgnoreCollision(cloud, body);

        // 腳超過雲頂才變成實心；變實心後要整個低於雲底才能再穿過，避免落太快時穿過去
        bool below = passing
            ? feet < cloud.bounds.max.y - Tolerance
            : feet < cloud.bounds.min.y;
        if (below == passing) return;

        Physics.IgnoreCollision(cloud, body, below);
        Physics.IgnoreCollision(cloud, foot, below);
    }
}
