using UnityEngine;
using System.Collections;

public class CubeSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public float spawnRate = 2f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnCube();
            yield return new WaitForSeconds(spawnRate);
        }
    }

    void SpawnCube()
    {
        int jumlah = Random.Range(1, 3);

        for (int i = 0; i < jumlah; i++)
        {
            Vector3 spawnPos = new Vector3(Random.Range(-15, 15), 1, Random.Range(-15, 15));
            GameObject newCube = Instantiate(cubePrefab, spawnPos, Quaternion.identity);

            Renderer cubeRenderer = newCube.GetComponent<Renderer>();
            if (cubeRenderer != null)
            {
                Color warnaAcak = new Color(Random.value, Random.value, Random.value);

                cubeRenderer.material.color = warnaAcak;
                cubeRenderer.material.SetColor("_BaseColor", warnaAcak);
            }

            Destroy(newCube, 10f);
        }
    }
}