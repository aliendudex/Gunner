using ED262C;
using UnityEngine;

public class BuyConfirm : MonoBehaviour
{
    private SimpleArrayDictionary<int, string> buyier;
    private InventoryShopTest shop;
    public BuyConfirm(int number, string name, InventoryShopTest shop) 
    {
        this.shop = shop;
        buyier = new SimpleArrayDictionary<int, string>();
        buyier.Add(number, name);
    }

    public void Buying_Process() 
    {
        int[] buyierID = buyier.Keys();
        string[] buyierItem = buyier.Values();
        shop.AddToInventory(buyierID[0], buyierItem[0]);
    }
}
