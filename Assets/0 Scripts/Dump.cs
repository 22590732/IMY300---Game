using UnityEngine;

public class Dump : MonoBehaviour
{
    // Okay let's start thinkning of how to structure this

    // Item has:
    // - SpriteRenderer for the image
    // - Scene index to determine where it spawns
    // - Spawn location within the scene

    // Level has:
    // - List of items
    // - List of picked up items

    // LevelManager has:
    // - List of levels
    // - Item prefab for instantiation
    // - Transform parent for item instantiation
    // - Method to initialize levels and items
    // - Method to load a level and spawn items in the scene
}
