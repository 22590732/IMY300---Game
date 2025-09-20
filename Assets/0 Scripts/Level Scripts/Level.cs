using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum LevelState
{
    Locked,
    Unlocked,
    Current,
    Completed
}

public class Level
{
    public List<ItemData> items;
    private Transform itemParent;
    private GameObject itemPrefab;

    public int levelIndex;
    public LevelState state = LevelState.Locked;
    public List<string> objectives = new List<string>();

    public Level()
    {
        items = new List<ItemData>();
        itemParent = LevelManager.Instance.itemParent;
        itemPrefab = LevelManager.Instance.itemPrefab;
    }

    public void SpawnItemsForScene(int sceneIndex)
    {
        foreach (var item in items)
        {
            if (item.sceneToSpawnIn == sceneIndex)
            {
                GameObject spawnedItem = Object.Instantiate(itemPrefab, item.spawnLocation, Quaternion.identity, itemParent);
                SpriteRenderer sr = spawnedItem.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = item.sceneVersion;
                }
            }
        }
    }

    public void AddItem(ItemData item)
    {
        if (item != null && !items.Contains(item))
        {
            items.Add(item);
        }
    }

    public void RemoveItem(ItemData item)
    {
        if (item != null && items.Contains(item))
        {
            items.Remove(item);
        }
    }

    public void SetState(LevelState newState)
    {
        state = newState;
    }
}