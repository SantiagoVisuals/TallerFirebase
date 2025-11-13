using UnityEngine;

public class SpawnerRunner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject hazardPrefab;

    [Header("Frecuencia")]
    [SerializeField] private float rate = 0.9f;
    [SerializeField] private float minRate = 0.35f;
    [SerializeField] private float rampFactor = 0.92f;

    [Header("Rango horizontal")]
    [SerializeField] private float xRange = 3.5f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnOne), 0.5f, rate);
        StartCoroutine(Ramp());
    }

    private System.Collections.IEnumerator Ramp()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            rate = Mathf.Max(minRate, rate * rampFactor);
            CancelInvoke(nameof(SpawnOne));
            InvokeRepeating(nameof(SpawnOne), rate, rate);
        }
    }

    private void SpawnOne()
    {
        var pos = new Vector3(Random.Range(-xRange, xRange), 6f, 0f);
        Instantiate(hazardPrefab, pos, Quaternion.identity);
    }
}
