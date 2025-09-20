using UnityEngine;
using System.Collections.Generic;

public class ItemData
{
    public List<string> attachedConditions = new List<string>();
    public int levelIndex = 1;

    public int sceneToSpawnIn;
    public Vector2 spawnLocation;
    public string Title;
    public string Description;
    public string Location;
    public string Condition;
    public Sprite sceneVersion;
    public Sprite uiVersion;
}
