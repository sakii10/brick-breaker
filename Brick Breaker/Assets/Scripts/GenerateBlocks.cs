using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateBlocks : MonoBehaviour
{
    public HitBlock blockPrefab;
    private float xPos;
    private float zPos; 

    void Start()
    {
        xPos = -3f;
        zPos = 3.5f;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                var prefab = Instantiate(blockPrefab, new Vector3(xPos, 0.25f, zPos), Quaternion.identity, transform);
                prefab.health = 1;
                xPos += 1.5f;
            }
            zPos -= 1f;
            xPos = -3f;
        }
    }
}
