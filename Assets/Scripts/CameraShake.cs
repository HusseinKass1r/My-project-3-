using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 origin;
    float timeLeft, strength;

    void Start() { origin = transform.localPosition; }

    public void Shake(float duration, float amount)
    {
        timeLeft = duration;
        strength = amount;
    }

    void Update()
    {
        if (timeLeft > 0f)
        {
            timeLeft -= Time.unscaledDeltaTime;
            transform.localPosition = origin + (Vector3)(Random.insideUnitCircle * strength);
        }
        else transform.localPosition = origin;
    }
}
