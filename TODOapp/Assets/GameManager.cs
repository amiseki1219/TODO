using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject prefabToSpawn; //出現させるPrefab
   

    private int spawnCount = 0; //出現させるPrefabの数

    public void SpawnPrefabs()
    {
        if (prefabToSpawn == null || contentParent == null) return;

        Instantiate(prefabToSpawn, contentParent, false);
        
    }
}