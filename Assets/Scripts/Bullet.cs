using UnityEngine;

public class Bullet : MonoBehaviour
{
    float speed = 8f;
    Rigidbody blrigidbody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blrigidbody = GetComponent<Rigidbody>();
        blrigidbody.linearVelocity = transform.forward * speed;

        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController pController = other.GetComponent<PlayerController>();
            
            if (pController != null)
            {
                pController.Die();
            }
        }
    }
}
