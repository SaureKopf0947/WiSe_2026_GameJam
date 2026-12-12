using UnityEngine;

public class Pfeil : MonoBehaviour
{
    public float arrowSpeed = 0f;
    public float lifeTime = 0f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    void Update()
    {
        transform.Translate(Vector3.forward * (arrowSpeed * Time.deltaTime)); 
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
