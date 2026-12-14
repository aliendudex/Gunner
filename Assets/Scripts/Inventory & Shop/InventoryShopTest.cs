using UnityEngine;
using TMPro;
using ED262C;
using System.Collections.Concurrent;
using UnityEngine.UI;
using System.Linq;

public class InventoryShopTest : MonoBehaviour
{
    [SerializeField] private ItemData[] shopItems;
    [SerializeField] private GameObject shopItemPrefab;
    [SerializeField] private Transform shopContent;
    [SerializeField] private GameObject inventoryItemPrefab;
    [SerializeField] private Transform inventoryContent;
    [SerializeField] private ItemEffectManager effectManager;

    private AVL<int> shopTree = new AVL<int>();
    private bool colocator = true;

    private SimpleArrayDictionary<int, ItemData> inventory;
    private SimpleArrayDictionary<int, ItemData> shop;

    private void Start()
    {
        inventory = new SimpleArrayDictionary<int, ItemData>();
        shop = new SimpleArrayDictionary<int, ItemData>();

        foreach (ItemData item in shopItems)
        {
            //shopTree.Insert(item.id);
            shop.Add(item.id, item);
        }

        //CheckRoll();
        RefreshShop();
        RefreshInventory();
    }


    //Version Shop

    //private void CheckRoll() 
    //{
    //    int[] shopIDs = shop.Keys();
    //    int mantis = 0;
    //    ItemData[] itemCheck = new ItemData[shop.Count];
    //    ItemData[] itemGive = new ItemData[shop.Count];
    //    SimpleArrayDictionary<int, ItemData> itemTry = new SimpleArrayDictionary<int, ItemData>();
    //    foreach (ItemData item in shop.Values())
    //    {
    //        itemCheck[mantis] = item;
    //        mantis++;
    //    }
    //    shop.Clear();
    //    QuickSortInventory(shopIDs, 0, shopIDs.Length - 1);
    //    foreach (int id in shopIDs)
    //    {
    //        ItemData item = itemCheck[id];
    //        itemGive[id] = item;
    //    }
    //    foreach (ItemData item in itemGive) 
    //    {
    //        shop.Add(item.id, item);
    //    }
    //}

    private int[] PreSelect()
    {
        //SimpleArrayList<int> shopAnalize = new SimpleArrayList<int>();

        //shopAnalize.AddRange(array);

        ISimpleList<int> shopOrder = shopTree.PreOrderList();

        QuickSortShop(shopOrder.ToArray(), 0, shopOrder.ToArray().Length);

        return shopOrder.ToArray();
    }

    private int[] PostSelect()
    {
        //SimpleArrayList<int> shopAnalize = new SimpleArrayList<int>();

        //shopAnalize.AddRange(array);

        ISimpleList<int> shopOrder = shopTree.PostOrderList();

        int[] array = shopOrder.ToArray();

        return shopOrder.ToArray();
    }

    private void QuickSortShop(int[] array, int inicio, int fin)
    {
        if (inicio >= fin)
            return;
        int pivote = Partition(array, inicio, fin);
        QuickSortShop(array, inicio, pivote - 1);
        QuickSortShop(array, pivote + 1, fin);
    }

    private int Partition(int[] array, int inicio, int fin)
    {
        int pivote = shop[array[fin]].cost;
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            if (shop[array[j]].cost <= pivote)
            {
                i++;
                (array[i], array[j]) = (array[j], array[i]);
            }
        }
        (array[i + 1], array[fin]) = (array[fin], array[i + 1]);
        return i + 1;
    }

    //Version Inventory
    private void QuickSortInventory(int[] array, int inicio, int fin)
    {
        if (inicio >= fin)
            return;
        int pivote = PartitionInventory(array, inicio, fin);
        QuickSortInventory(array, inicio, pivote - 1);
        QuickSortInventory(array, pivote + 1, fin);
    }


    private int PartitionInventory(int[] array, int inicio, int fin)
    {
        int pivote = inventory[array[fin]].cost;
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            if (inventory[array[j]].cost <= pivote)
            {
                i++;
                (array[i], array[j]) = (array[j], array[i]);
            }
        }
        (array[i + 1], array[fin]) = (array[fin], array[i + 1]);
        return i + 1;
    }

    public void ObtainItem(int id)
    {
        if (shop.TryGetValue(id, out ItemData item))
        {
            shop.Remove(id);
            shopTree.Remove(item.id);
            inventory.Add(id, item);

            Debug.Log("Obtuviste: " + item.itemName);
            effectManager.ApplyEffect(item);
            //CheckRoll();
            RefreshShop();
            RefreshInventory();
        }
    }
    private void RefreshShop()
    {
        for (int i = 0; i < shopContent.childCount; i++)
        {
            Destroy(shopContent.GetChild(i).gameObject);
        }

        int[] shopIDs = shop.Keys();

        QuickSortShop(shopIDs, 0, shopIDs.Length - 1);

        foreach (int id in shopIDs)
        {
            shopTree.Insert(id);
        }

        if (!colocator)
        {
            shopIDs = PostSelect();
        }
        //else
        //{
        //    shopIDs = PreSelect();
        //}

        foreach (int id in shopIDs)
        {
            ItemData item = shop[id];

            Debug.Log("ID: " + id +
                      " | Item: " + item.itemName +
                      " | Costo: " + item.cost);

            GameObject newItem = Instantiate(shopItemPrefab, shopContent);
            TMP_Text[] texts = newItem.GetComponentsInChildren<TMP_Text>();
            texts[0].text = item.itemName;
            texts[1].text = item.cost + " $";
            Button button = newItem.GetComponent<Button>();
            button.onClick.AddListener(() => ObtainItem(id));
        }
    }


    public void RecolocateShopBoton()
    {
        if (!colocator)
        {
            colocator = true;
        }
        else
        {
            colocator = false;
        }
        RefreshShop();
    }
    private void RefreshInventory()
    {
        for (int i = 0; i < inventoryContent.childCount; i++)
        {
            Destroy(inventoryContent.GetChild(i).gameObject);
        }

        int[] inventoryIDs = inventory.Keys();
        QuickSortInventory(inventoryIDs, 0, inventoryIDs.Length - 1);

        foreach (int id in inventoryIDs)
        {
            ItemData item = inventory[id];

            GameObject newItem = Instantiate(inventoryItemPrefab, inventoryContent);
            TMP_Text[] texts = newItem.GetComponentsInChildren<TMP_Text>();
            texts[0].text = item.itemName;
            texts[1].text = item.cost + " $";
            Button button = newItem.GetComponent<Button>();
            button.interactable = false;
        }
    }
}