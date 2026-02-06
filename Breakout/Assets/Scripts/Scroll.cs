using UnityEngine;

public class Scroll : MonoBehaviour
{
    public float speed = 20f;
    public float delay = 2f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= delay)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }
    }
}
