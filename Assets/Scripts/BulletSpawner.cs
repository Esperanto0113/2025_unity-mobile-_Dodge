using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject BulletPrefab;
    public float spwanMin = 0.5f;
    public float spwanMax = 3f;

    Transform target;
    float spawnrate;
    float Afterspwan;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Afterspwan = 0f;
        spawnrate = Random.Range(spwanMin, spwanMax);
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        Afterspwan += Time.deltaTime;

        if (Afterspwan >= spawnrate)
        {
            Afterspwan = 0f;

            GameObject bullet = Instantiate(BulletPrefab, transform.position, transform.rotation);
            bullet.transform.LookAt(target);

            spawnrate = Random.Range(spwanMin, spwanMax);
        }
        
    }
}
