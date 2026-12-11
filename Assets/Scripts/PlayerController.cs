using System;
using UnityEngine;

/// <summary>
/// 角色控制器：
/// 1. 角色沿著地面左右移動：跟著滑鼠 / 觸控的水平位置，或用 ← → / A D 鍵控制
/// 2. 位置限制在 minX ~ maxX（畫面範圍）內
/// 3. 角色身上的 Trigger Collider 碰到金幣時，發出 Caught 事件並銷毀該金幣
/// 需要：Rigidbody(Kinematic) + Collider(IsTrigger)
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    /// <summary>接住金幣時發出的事件，參數為被接住的金幣。</summary>
    public static event Action<CoinItem> Caught;

    [Header("移動範圍（世界座標 X）")]
    public float minX = -9f;
    public float maxX = 9f;
    public float planeZ = 0f;

    [Header("移動")]
    public float moveSpeed = 16f;       // 追上目標位置的速度
    public float keyboardSpeed = 12f;   // 鍵盤移動目標位置的速度

    [Header("視覺")]
    public float maxLean = 12f;         // 移動時身體傾斜的角度

    Camera cam;
    float targetX;
    float lean;
    Vector2 lastPointer;
    bool hasPointer;

    void Start()
    {
        cam = Camera.main;
        targetX = transform.position.x;
    }

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.IsOver) return;

        float axis = PointerInput.HorizontalAxis();
        if (axis != 0f)
        {
            targetX += axis * keyboardSpeed * Time.deltaTime;
        }
        else if (cam != null && PointerInput.TryGetPosition(out Vector2 p))
        {
            // 只有指標真的移動過才採用，避免滑鼠靜止時蓋掉鍵盤輸入
            if (!hasPointer || (p - lastPointer).sqrMagnitude > 1f)
                targetX = PointerToWorldX(p);
            lastPointer = p;
            hasPointer = true;
        }
        targetX = Mathf.Clamp(targetX, minX, maxX);

        float oldX = transform.position.x;
        float newX = Mathf.MoveTowards(oldX, targetX, moveSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // 依移動速度讓身體微微傾斜，看起來比較生動
        float vx = (newX - oldX) / Mathf.Max(Time.deltaTime, 0.0001f);
        float wantLean = Mathf.Clamp(-vx * 0.8f, -maxLean, maxLean);
        lean = Mathf.Lerp(lean, wantLean, 12f * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, lean);
    }

    float PointerToWorldX(Vector2 screenPos)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        Plane plane = new Plane(Vector3.back, new Vector3(0f, 0f, planeZ));
        if (plane.Raycast(ray, out float dist))
            return ray.GetPoint(dist).x;
        return targetX;
    }

    void OnTriggerEnter(Collider other)
    {
        CoinItem coin = other.GetComponentInParent<CoinItem>();
        if (coin == null || coin.collected) return;

        coin.collected = true;
        Caught?.Invoke(coin);
        Destroy(coin.gameObject);
    }
}
