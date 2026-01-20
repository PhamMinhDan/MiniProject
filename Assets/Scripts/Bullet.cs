using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 20f;
    [SerializeField] private float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealthUnityEvent health = other.GetComponent<PlayerHealthUnityEvent>();
            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log($"Đạn trúng Player! Gây {damage} sát thương");
            }
            Destroy(gameObject);
        }
    }
}