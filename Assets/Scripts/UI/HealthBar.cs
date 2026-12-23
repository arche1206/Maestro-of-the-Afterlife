using UnityEngine;

// 적과 악보 조각 위에 붙는 작은 체력 바.
// 모양과 크기는 Assets/Resources의 HealthBar 프리팹 하나에서 바꾼다.
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform fill;

    private float height;

    public static HealthBar Create(Transform owner, float heightAboveOwner)
    {
        HealthBar prefab = Resources.Load<HealthBar>("HealthBar");
        HealthBar bar = Instantiate(prefab, owner.position, Quaternion.identity);

        // 자식으로 둬서 주인이 사라지면 같이 사라진다. 주인의 크기에는 영향받지 않는다.
        bar.transform.SetParent(owner);
        bar.height = heightAboveOwner;

        return bar;
    }

    public void SetRatio(float ratio)
    {
        fill.localScale = new Vector3(Mathf.Clamp01(ratio), 1f, 1f);
    }

    void LateUpdate()
    {
        // 트럼펫처럼 주인이 기울어져도 항상 바로 위에 똑바로 떠 있게 한다.
        transform.position = transform.parent.position + Vector3.up * height;
        transform.rotation = Quaternion.identity;
    }
}
