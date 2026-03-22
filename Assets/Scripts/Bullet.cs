using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            GameManager gm = Object.FindAnyObjectByType<GameManager>();

            if (gm != null)
            {
                gm.AddScore();
            }

            Destroy(collision.gameObject);
        }
        Destroy(gameObject);
    }
}