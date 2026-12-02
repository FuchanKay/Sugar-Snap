using System;

namespace Scripts.Game;

public class InventoryManager()
{
    public readonly IObject[] PlayerItems =
        [
                ObjectFactory.CreateEmpty(),
                ObjectFactory.CreateEmpty(),
                ObjectFactory.CreateEmpty()
        ];
    public bool AddItem(IObject itemObj)
    {
        bool isAdded = false;
        for (int i = 0; i < PlayerItems.Length; i++)
        {
            if (PlayerItems[i].Id == ObjectIds.Empty)
            {
                PlayerItems[i] = itemObj.Clone();
                isAdded = true;
                break;
            }
        }
        return isAdded;
    }
    public IObject GetItem(int inventoryIdx)
    {
        var item = PlayerItems[inventoryIdx].Clone();
        return item;
    }
    public void EmptySlot(int inventoryIdx)
    {
        PlayerItems[inventoryIdx] = ObjectFactory.CreateEmpty();
    }

    public InventoryManager Clone()
    {
        var clone = new InventoryManager();
        foreach (var item in PlayerItems)
        {
            clone.AddItem(item);
        }
        return clone;
    }

    public bool Equals(InventoryManager inventory)
    {
        for (int i = 0; i < PlayerItems.Length; i++)
        {
            if (!PlayerItems[i].Equals(inventory.PlayerItems[i])) return false;
        }
        return true;
    }

    public override string ToString()
    {
        int inventorySize = PlayerItems.Length;
        string itemString = "";
        for (int i = 0; i < inventorySize; i++)
        {
            itemString += ObjectIdToString(PlayerItems[i].Id) + " ";
        }
        return itemString;
    }
    public static string ObjectIdToString(ObjectIds objectIds)
    {
        string idString = "";
        switch (objectIds)
        {
            case ObjectIds.Bomb:
                idString = "Bomb";
                break;
            case ObjectIds.Empty:
                idString = "Empty";
                break;
            case ObjectIds.PumpkinSeed:
                idString = "PSeed";
                break;
            case ObjectIds.VineSeed:
                idString = "VSeed";
                break;
        }
        return idString;
    }
}