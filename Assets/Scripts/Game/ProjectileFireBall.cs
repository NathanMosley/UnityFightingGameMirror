using UnityEngine;

public class ProjectileFireBall : MonoBehaviour
{

    float speed = 24.5f;

    void Update()
    {

            transform.position += transform.right * Time.deltaTime * speed;

        if (transform.position.x > 26.75)
        {
            GameObject.Destroy(gameObject);
        }
        if (transform.position.x < -18.75)
        {
            GameObject.Destroy(gameObject);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("nWall") ||
        collision.CompareTag("nGround") ||
        collision.CompareTag("Platform") ||
        collision.CompareTag("Player"))
        {
            GameObject.Destroy(gameObject);
        }


    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("working");
        if (collision.CompareTag("nWall") ||
            collision.CompareTag("nGround") ||
            collision.CompareTag("Platform") ||
            collision.CompareTag("Player"))
        {
            GameObject.Destroy(gameObject);
        }


    }
}
