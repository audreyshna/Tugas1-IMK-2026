using UnityEngine;

public class Shooting : MonoBehaviour
{
    public GameObject muzzleFlash; 
    public Transform firePoint;  
    public float range = 100f;
    public LineRenderer lineRenderer;

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.transform.position = firePoint.position;
            muzzleFlash.transform.rotation = firePoint.rotation;
            muzzleFlash.GetComponent<ParticleSystem>().Play();
        }

        RaycastHit hit;
        Vector3 rayOrigin = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(rayOrigin, Camera.main.transform.forward, out hit, range))
        {
            Debug.Log("Kena: " + hit.collider.name);

            if (hit.collider.CompareTag("Target"))
            {
                Destroy(hit.collider.gameObject);
                if (GameManager.instance != null)
                {
                    GameManager.instance.AddScore(10);
                }
            }

            StartCoroutine(RenderLaser(firePoint.position, hit.point));
        }
        else
        {
            StartCoroutine(RenderLaser(firePoint.position, rayOrigin + (Camera.main.transform.forward * range)));
        }
    }

    System.Collections.IEnumerator RenderLaser(Vector3 start, Vector3 end)
    {
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        yield return new WaitForSeconds(0.05f);
        lineRenderer.enabled = false;
    }
}