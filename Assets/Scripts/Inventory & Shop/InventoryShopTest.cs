using UnityEngine;
using TMPro;
using ED262C;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;

public class InventoryShopTest : MonoBehaviour
{
    private SimpleArrayDictionary<int, string> inventory;
    private SimpleArrayDictionary<int, string> shop;
    [SerializeField] private TMP_Text shopText;
    [SerializeField] private TMP_Text inventoryText;

    [SerializeField] private GameObject buttonBuy;
    [SerializeField] private GameObject buttonUse;

    [SerializeField] private Transform canvasTransform1;
    [SerializeField] private Transform canvasTransform2;

    [SerializeField] private float adder1;
    [SerializeField] private float adder2;

    public static event Action Test;
    private void Start()
    {
        inventory = new SimpleArrayDictionary<int, string>();
        shop = new SimpleArrayDictionary<int, string>();

        adder1 = 0;
        adder2 = 0;

        // Items de la Shop
        shop.Add(101, "Potion");
        shop.Add(102, "Sword");
        shop.Add(103, "Shield");

        // Items que tiene el jugador
        inventory.Add(101, "Potion");
        inventory.Add(103, "Shield");

        Debug.Log("=== SHOP ===");
        shopText.text = "=== SHOP ===\n";

        int[] shopIDs = shop.Keys();
        string[] shopItems = shop.Values();

        for (int i = 0; i < shop.Count; i++)
        {
            Debug.Log("ID: " + shopIDs[i] + " | Item: " + shopItems[i]);
            shopText.text += "ID: " + shopIDs[i] + " | " + shopItems[i] + "\n";

            Vector3 ubicated = new Vector3(canvasTransform1.position.x, canvasTransform1.position.y - adder1, canvasTransform1.position.z);

            GameObject buttoner = Instantiate(buttonBuy, canvasTransform1);
            
            Text btnText = buttoner.GetComponentInChildren<Text>();
            
            BuyConfirm btnBuy = buttoner.GetComponentInChildren<BuyConfirm>();
            
            buttoner.GetComponent<Button>().onClick.AddListener(btnBuy.Buying_Process);
            
            btnBuy = new BuyConfirm(shopIDs[i], shopItems[i], this);

            adder1 += 80;

            //btnText.text = shopItems[i];
        }

        Debug.Log("=== INVENTARIO ===");
        inventoryText.text = "=== INVENTARIO ===\n";

        int[] inventoryIDs = inventory.Keys();
        string[] inventoryItems = inventory.Values();

        for (int i = 0; i < inventory.Count; i++)
        {
            Debug.Log("ID: " + inventoryIDs[i] + " | Item: " + inventoryItems[i]);
            inventoryText.text += "ID: " + inventoryIDs[i] + " | " + inventoryItems[i] + "\n";

            Vector3 ubicated = new Vector3(canvasTransform2.position.x, canvasTransform2.position.y - adder2, canvasTransform2.position.z);

            GameObject buttoner = Instantiate(buttonUse,canvasTransform2);

            Text btnText = buttoner.GetComponentInChildren<Text>();
            
            EffectBuy btnBuy = buttoner.GetComponentInChildren<EffectBuy>();
            
            buttoner.GetComponent<Button>().onClick.AddListener(btnBuy.Effect);
            
            btnBuy = new EffectBuy(inventoryIDs[i],inventoryItems[i],this);

            adder2 += 80;
            
            //btnText.text = inventoryItems[i];
        }

        Debug.Log("=== BUSCAR ITEM ===");

        int itemID = 102;

        if (shop.TryGetValue(itemID, out string item))
        {
            Debug.Log("El ID " + itemID + " corresponde a: " + item);
        }
    }

    public void AddToInventory(int addInt, string addString) 
    {
        inventory.Add(addInt, addString);
        RepurpuseInventory();
    }

    public void RemoveToInventory(int addInt)
    {
        inventory.Remove(addInt);
        RepurpuseInventory();
    }
    public void RepurpuseInventory() 
    {
        adder2 = 0;
        int[] inventoryIDs = inventory.Keys();
        string[] inventoryItems = inventory.Values();

        for (int i = 0; i < inventory.Count; i++)
        {
            Debug.Log("ID: " + inventoryIDs[i] + " | Item: " + inventoryItems[i]);
            inventoryText.ClearMesh();
            inventoryText.text += "ID: " + inventoryIDs[i] + " | " + inventoryItems[i] + "\n";

            Vector3 ubicated = new Vector3(canvasTransform2.position.x, canvasTransform2.position.y - adder2, canvasTransform2.position.z);

            GameObject buttoner = Instantiate(buttonUse,canvasTransform2);

            Text btnText = buttoner.GetComponentInChildren<Text>();

            EffectBuy btnBuy = buttoner.GetComponentInChildren<EffectBuy>();

            buttoner.GetComponent<Button>().onClick.AddListener(btnBuy.Effect);

            btnBuy = new EffectBuy(inventoryIDs[i], inventoryItems[i], this);

            adder2 += 80;

            //btnText.text = inventoryItems[i];
        }
    }
}