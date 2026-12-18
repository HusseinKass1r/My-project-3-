using UnityEngine;
using UnityEngine.InputSystem;

public class BirdController : MonoBehaviour
{
    public float flapForce = 7f;
    public ParticleSystem flapParticles;
    public AudioSource sfxSource;
    public AudioClip flapSound;

    Rigidbody2D rb;
    Camera cam;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        // SPACE pushes the bird up; every press adds more height
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector2(0f, flapForce);
            if (flapParticles) flapParticles.Play();
            if (sfxSource && flapSound) sfxSource.PlayOneShot(flapSound);
        }

        // Keep the bird from flying off the top of the screen
        float top = cam.orthographicSize - 0.5f;
        if (transform.position.y > top)
        {
            transform.position = new Vector3(0f, top, 0f);
            if (rb.linearVelocity.y > 0f) rb.linearVelocity = Vector2.zero;
        }

        // Falling under the lower edge ends the game
        if (transform.position.y < -cam.orthographicSize)
            GameManager.Instance.GameOver();

        // Tilt the cube based on its speed
        float angle = Mathf.Clamp(rb.linearVelocity.y * 4f, -60f, 30f);
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall") || other.CompareTag("Enemy"))
            GameManager.Instance.GameOver();
        else if (other.CompareTag("ScoreZone"))
            GameManager.Instance.AddScore();
    }
}