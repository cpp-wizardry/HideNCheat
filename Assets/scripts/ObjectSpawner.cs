using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnableObject
    {
        public string objectName;
        public GameObject objectPrefab;
        public Transform spawnLocation;
    }

    public List<SpawnableObject> objectsToSpawn;

    private void Start()
    {
        SpawnObjects();
    }

    public void SpawnObjects()
    {
        foreach (var spawnData in objectsToSpawn)
        {
            if (spawnData.objectPrefab != null && spawnData.spawnLocation != null)
            {
                GameObject obj = Instantiate(spawnData.objectPrefab,
                                            spawnData.spawnLocation.position,
                                            Quaternion.identity);

                CollectibleObject collectible = obj.GetComponent<CollectibleObject>();
                if (collectible != null)
                {
                    collectible.objectName = spawnData.objectName;
                }
            }
        }
    }
}
