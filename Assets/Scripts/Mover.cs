using UnityEngine;

public class Mover : MonoBehaviour
{
    public float speed = 3f;
    public float bobAmount = 0f;   // > 0 makes it float up and down (enemies)
    public float bobSpeed = 2f;
    public float spinSpeed = 0f;   // visual spin (enemies)

    float startY;

    void Start() { startY = transform.position.y; }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        transform.position += Vector3.left * speed * Time.deltaTime;

        if (bobAmount > 0f)
        {
            Vector3 p = transform.position;
            p.y = startY + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            transform.position = p;
        }

        if (spinSpeed != 0f) transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

        if (transform.position.x < -15f) Destroy(gameObject);
    }
}