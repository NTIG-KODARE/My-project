using System.Threading;
using Unity.Mathematics;
using UnityEngine;



public class EnemySpawner : MonoBehaviour
{
float cooldown = 2f;

float enemyTimer = 0;


    [SerializeField]
    GameObject enemyPrefab;

    // Update is called once per frame
    void Update()
    {
       
        enemyTimer += Time.deltaTime;
        if (enemyTimer > cooldown)
        {
            Instantiate(enemyPrefab, transform.position, quaternion.identity);
            enemyTimer = 0; 
        }
    }
}

