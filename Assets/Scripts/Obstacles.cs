using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Obstacles : MonoBehaviour, IDamageable
{
    private Rigidbody2D rb;
    [SerializeField] private GameObject explodeFx;

    public int health;
    private int currentHealth;

    public int damage;
    public int value;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        currentHealth = health;
        float pushX = Random.Range(-1f, 1f);
        float pushY = Random.Range(0, -1f);
        rb.velocity = new Vector2(pushX, pushY);

    }
    private void Update()
    {
        float moveY = 0.5f * Time.deltaTime;
        transform.position += new Vector3(0, -moveY);

        if(transform.position.y < -5)
        {
            Destroy(gameObject);
        }
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            GameObject explode = Instantiate(explodeFx, transform.position, Quaternion.identity);
            Destroy(gameObject);
            GameController.instance.AddObstacle();
            CoinManagement.instance.AddCoin(value);
        }
    }
}
