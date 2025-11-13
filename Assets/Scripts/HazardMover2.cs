using UnityEngine;

public class HazardMover2 : MonoBehaviour
{
    public float fallSpeed = 4f;

    private void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        if (transform.position.y < -6.5f) Destroy(gameObject);
    }
}
