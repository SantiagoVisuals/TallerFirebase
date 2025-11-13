using UnityEngine;

public class DodgerController2 : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 4f;
    public float clampX = 3.5f;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb) _rb.isKinematic = true;
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        Vector3 pos = transform.position;
        pos.x += h * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -clampX, clampX);
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
        {
            var runner = FindObjectOfType<GameRunner>();
            if (runner != null) runner.GameOver();
        }
    }
}
