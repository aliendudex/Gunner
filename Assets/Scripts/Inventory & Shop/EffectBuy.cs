using UnityEngine;

public class EffectBuy : MonoBehaviour
{
    [SerializeField] private GameObject button;
    private int numbered;
    private string named;
    private InventoryShopTest shop;
    public EffectBuy(int number, string name, InventoryShopTest shop)
    {
        numbered = number;
        named = name;
        this.shop = shop;
    }
    private void Start()
    {
        InventoryShopTest.Test += Destroyed;
    }
    public void Effect() 
    {
        switch (named)
        {
            case "Potion":
                shop.RemoveToInventory(numbered);
                break;
            case "Shield":
                shop.RemoveToInventory(numbered);
                break;
            case "Sword":
                shop.RemoveToInventory(numbered);
                break;
        }
    }

    public void Destroyed() 
    {
        Destroy(button);
    }

    private void OnDestroy()
    {
        InventoryShopTest.Test -= Destroyed;
    }
}
