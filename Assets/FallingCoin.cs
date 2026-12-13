using System;
using UnityEngine;

public class FallingCoin : MonoBehaviour
{
    public static event Action<int> OnCoinCollected;

    [Header("硬幣設定")]
    public string coinName = "GoldCoin";
    public int value = 1000;
    public float fallSpeed = 6f;
    public float destroyY = -5f;

    private bool collected = false;

    public void SetFallSpeed(float speed)
    {
        fallSpeed = speed;
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerController>() != null)
        {
            collected = true;
            OnCoinCollected?.Invoke(value);
            Destroy(gameObject);
        }
    }
}