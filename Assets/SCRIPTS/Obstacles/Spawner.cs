using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject SpawnObject;
    [SerializeField] private int NumberofObjectstoSpawn;
    [SerializeField] private float spawntime = 7f;
    [SerializeField]private List<GameObject> ObjectsSpawned;

    private int objectsspawned = 0;
    private void Start()
    {
        for(int i = 0; i < NumberofObjectstoSpawn; i++)
        {
            GameObject spawnobjects = Instantiate(SpawnObject, transform);
            spawnobjects.SetActive(false);
            ObjectsSpawned.Add(spawnobjects);
        }

        StartCoroutine(StartFalling());
    }


    IEnumerator StartFalling()
    {
        spawntime = Random.Range(4, 10);
        foreach (GameObject obj in ObjectsSpawned)
        {
            obj.SetActive(true);
            objectsspawned++;

            yield return new WaitForSeconds(spawntime);
            obj.SetActive(false);
            obj.transform.localPosition = Vector2.zero;
        }
        StartCoroutine(StartFalling());
    }
}
