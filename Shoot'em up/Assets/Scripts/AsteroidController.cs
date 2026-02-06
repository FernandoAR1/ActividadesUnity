using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    [SerializeField] float minSpeedY;   // caída vertical
    [SerializeField] float maxSpeedY;

    [SerializeField] float minSpeedX; // movemento lateral
    [SerializeField] float maxSpeedX;

    [SerializeField] GameObject explosionPrefab;

    int vidas=10;

    Rigidbody2D rb;

    const float DESTROY_Y = -7f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Velocidade aleatoria en X e Y
        float speedY = Random.Range(minSpeedY, maxSpeedY);
        float speedX = Random.Range(minSpeedX, maxSpeedX);

        rb.linearVelocity = new Vector2(speedX, -speedY);
    }

    void Update()
    {
        if (transform.position.y < DESTROY_Y)
        {
            Destroy(gameObject);
        }
    }

    /*private void OnCollisionEnter2D(Collision2D other)
    {
        if ( other.gameObject.CompareTag("Player"))
        {
            Explode();
        }
    }*/

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("shoot"))
        {
            vidas--;
            if (vidas <= 0)
            {
                Explode();
            }
        }
    }

    void Explode()
    {
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
        GameManager.GetInstance().añadirPuntos(100);
    }
}