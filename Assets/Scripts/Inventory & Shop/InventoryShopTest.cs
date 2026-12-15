using ED262C;
using System.Collections.Concurrent;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class InventoryShopTest : MonoBehaviour
{
    public struct Sentry 
    {
        public int id;
        public int costo;
    }

    [SerializeField] private ItemData[] shopItems;
    [SerializeField] private GameObject shopItemPrefab;
    [SerializeField] private Transform shopContent;
    [SerializeField] private GameObject inventoryItemPrefab;
    [SerializeField] private Transform inventoryContent;
    [SerializeField] private ItemEffectManager effectManager;

    //private AVL<int> shopTree = new AVL<int>();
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

    private int[] PreSelect(SimpleArrayDictionary<int, ItemData> master, AVL<int> shopTree)
    {
        ISimpleList<int> shopOrder = shopTree.InOrderList();

        int[] arrayed = new int[shopOrder.Count];

        for (int i = 0; i < shopOrder.Count; i++)
        {
            int check = shopOrder[i];
            for (int j = 0; j < shopOrder.Count; j++)
            {
                master.TryGetValue(j, out ItemData item);
                if (item.cost == check)
                {
                    arrayed[i] = item.id;
                    Debug.Log("Check: " + check);
                }
            }
        }

        return arrayed.ToArray();
    }

    private int[] PostSelect(ItemData[] master, AVL<int> shopTree)
    {
        ISimpleList<int> shopOrder = shopTree.InOrderReverseList();

        int[] arrayed = new int[shopOrder.Count];

        for (int i = 0; i < shopOrder.Count; i++) 
        {
            int check = shopOrder[i];
            for (int j = 0; j < shopOrder.Count; j++) 
            {
                //master.TryGetValue(j, out ItemData item);
                if (master[j].cost == check) 
                {
                    arrayed[i] = master[j].id;
                    Debug.Log("Check: " + check);
                }
            }
        }

        return arrayed.ToArray();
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
        AVL<int> shopTree = new AVL<int>();
        int[] shopIDs = shop.Keys();

        ItemData[] valueIDs = shop.Values();

        int[] shopIDS = shop.Keys();    

        for(int i = 0; i < shopIDs.Length; i++)
        {
            shopTree.Insert(valueIDs[i].cost);
        }

        if (!colocator)
        {
            QuickSortShop(shopIDS, 0, shopIDS.Length - 1);
            shopIDS = PostSelect(valueIDs, shopTree);
        } else 
        {
            //shopIDS = PreSelect(shop, shopTree);
            QuickSortShop(shopIDS, 0, shopIDS.Length - 1);
        }

        foreach (int id in shopIDS)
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
        //else
        //{
        //    shopIDs = PreSelect();
        //}
        //if (!colocator)
        //{
        //    foreach (int id in shopIDS)
        //    {
        //        ItemData item = shop[id];
        //
        //        Debug.Log("ID: " + id +
        //                  " | Item: " + item.itemName +
        //                  " | Costo: " + item.cost);
        //
        //        GameObject newItem = Instantiate(shopItemPrefab, shopContent);
        //        TMP_Text[] texts = newItem.GetComponentsInChildren<TMP_Text>();
        //        texts[0].text = item.itemName;
        //        texts[1].text = item.cost + " $";
        //        Button button = newItem.GetComponent<Button>();
        //        button.onClick.AddListener(() => ObtainItem(id));
        //    }
        //}
        //else
        //{
        //    foreach (int id in shopIDs)
        //    {
        //        ItemData item = shop[id];
        //
        //        Debug.Log("ID: " + id +
        //                  " | Item: " + item.itemName +
        //                  " | Costo: " + item.cost);
        //
        //        GameObject newItem = Instantiate(shopItemPrefab, shopContent);
        //        TMP_Text[] texts = newItem.GetComponentsInChildren<TMP_Text>();
        //        texts[0].text = item.itemName;
        //        texts[1].text = item.cost + " $";
        //        Button button = newItem.GetComponent<Button>();
        //        button.onClick.AddListener(() => ObtainItem(id));
        //    }
        //}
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