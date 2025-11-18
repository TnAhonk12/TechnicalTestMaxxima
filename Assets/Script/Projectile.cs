using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 5f;
    public float damage = 25f;
    public GameObject owner; 

    float timer;

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= lifetime) gameObject.SetActive(false); 
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == owner) return; 
        // cek tag Vehicle
        if (other.CompareTag("Vehicle"))
        {
            var h = other.GetComponent<Health>();
            if (h != null)
            {
                h.TakeDamage(damage, owner);
            }
            // efek hit bisa ditambahkan di sini
        }

        // Hentikan projectile (atau disable kalau pakai pooling)
        Destroy(gameObject);
    }
}
