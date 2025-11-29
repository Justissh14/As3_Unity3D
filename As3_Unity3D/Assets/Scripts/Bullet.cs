using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime;
    [SerializeField] private float damage;

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit!" + other.name);
        Destroy(gameObject);
        if (other.CompareTag("Ai"))
        {
            Destroy(other.gameObject);
            //AiTakeDamage(damage);
        }
    }
}

