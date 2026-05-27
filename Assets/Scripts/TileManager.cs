using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefabs;
    public float zSpawn = 0;
    public float tileLenght = 30; // Zadržao sam tvoj naziv 'tileLenght' da ne moraš mijenjati u drugim skriptama
    public int numberOfTiles = 5;
    private List<GameObject> activeTiles = new List<GameObject> ();

    // Start is called before the first frame update
    public Transform playerTransform;
    void Start()
    {
        for (int i = 0; i < numberOfTiles; i++)
        {
            if( i== 0)
                SpawnTile(0);
            else
                    SpawnTile(Random.Range(0, tilePrefabs.Length));
        }
    }

    // Update is called once per frame
    void Update()
    {
       if (playerTransform.position.z -35 > zSpawn - (numberOfTiles * tileLenght))
    {
        SpawnTile(Random.Range(0, tilePrefabs.Length));
        DeleteTile ();
    }
    }

    public void SpawnTile(int tileIndex)
    {
        GameObject go = Instantiate(tilePrefabs[tileIndex], transform.forward * zSpawn, transform.rotation);
        activeTiles.Add(go);
        
        zSpawn += tileLenght;
    }
    private void DeleteTile()
        {
        Destroy (activeTiles[0]);
        activeTiles.RemoveAt(0);
     }
    
}
