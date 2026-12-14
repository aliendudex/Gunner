using UnityEngine;

public class ItemEffectManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Bullet bullet;
    public int damage = 1;
    public float speed = 5;

    private void Start()
    {
        bullet.SetDamage(damage);
    }
    public void ApplyEffect(ItemData item)
    {
        switch (item.effect)
        {
            case ItemEffect.IncreaseHealth:
                playerController.IncreaseHealth((int)item.effectValue);
                break;

            case ItemEffect.IncreaseDamage:
                damage += (int)item.effectValue;
                bullet.SetDamage(damage);
                break;

            case ItemEffect.IncreaseSpeed:
                //speed += item.effectValue;
                playerController.IncreaseSpeed((int)item.effectValue);
                break;
        }

        Debug.Log("Efecto aplicado: " + item.itemName);
    }
}