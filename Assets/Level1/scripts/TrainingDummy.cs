using System.Collections;
using UnityEngine;

public class TrainingDummy : MonoBehaviour
{
    [Header("木人樁設定")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Color hitColor = Color.red; // 受擊閃爍顏色

    private float currentHealth;
    private MeshRenderer meshRenderer;
    private Color originalColor;
    private Rigidbody rb;

    void Awake()
    {
        currentHealth = maxHealth;
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();

        if (meshRenderer != null)
        {
            originalColor = meshRenderer.material.color;
        }
    }

    /// <summary>
    /// 供外部攻擊來源呼叫的受擊介面
    /// </summary>
    public void TakeDamage(float damage, Vector3 knockbackForce)
    {
        currentHealth -= damage;
        Debug.Log($"<color=orange>[受擊] {gameObject.name} 受到 {damage} 點傷害！剩餘血量: {currentHealth}</color>");

        // 受擊擊退物理效果
        if (rb != null && !rb.isKinematic)
        {
            rb.AddForce(knockbackForce, ForceMode.Impulse);
        }

        // 受擊短暫閃爍紅光
        if (meshRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashHitColor());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashHitColor()
    {
        meshRenderer.material.color = hitColor;
        yield return new WaitForSeconds(0.15f);
        meshRenderer.material.color = originalColor;
    }

    private void Die()
    {
        Debug.Log($"<color=red>[擊破] {gameObject.name} 已被摧毀！</color>");

        // 徹底銷毀自身物件
        Destroy(gameObject, 0.05f); // 0.2 秒後銷毀
    }
}