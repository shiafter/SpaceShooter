using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShipDurability : MonoBehaviour, IDamageable
{
    [SerializeField] private ShipData planeData;

    public int durability;
    public int currentDurability;
    public SpriteRenderer sprite;

    private void Start()
    {
        var progress = ShipController.instance != null ? ShipController.instance.Progress : null;
        int upgrades = progress != null ? progress.durabilityUpgrades : 0;

        durability = planeData.GetDurability(upgrades);
        currentDurability = durability;
        DurablesDisplay.Instance.UpdateDurablesAndText(currentDurability, durability);
    }
    public void TakeDamage(int damage)
    {
        currentDurability -= damage;
        DurablesDisplay.Instance.UpdateDurablesAndText(currentDurability, durability);
        StartCoroutine(FlashRed());

        if(currentDurability <= 0)
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator FlashRed()
    {
        sprite.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        sprite.color = Color.white;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacles"))
        {
            Obstacles obstacle = collision.gameObject.GetComponent<Obstacles>();
            int obstacleDmg = obstacle.damage;
            TakeDamage(obstacleDmg);
            Destroy(collision.gameObject);
        }
    }
}
