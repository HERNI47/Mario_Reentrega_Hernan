using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;      // Prefab del enemigo ***
    public GameObject enemyPrefabIzq;   // Prefab del enemigoizq
    public Transform spawnLeft;         // Punto de spawn izquierda 
    public Transform spawnRight;        // Punto de spawn derecha
    public float spawnInterval = 5f;    // Tiempo entre apariciones ***
    public float spawnIntervalIzq = 3f;    // Tiempo entre apariciones
    public int contIzq = 0;
    public int contDer = 0;
    public int MaxIzq = 8;
    public int MaxDer = 8;

    void Start()
    {

        StartCoroutine(spawnEnemyIzq(spawnIntervalIzq, enemyPrefabIzq));//
        StartCoroutine(spawnEnemyDer(spawnInterval, enemyPrefab));//
    }

    private IEnumerator spawnEnemyIzq(float interval, GameObject enemy)//***
    {
        while (contIzq < MaxIzq)
        {
            yield return new WaitForSeconds(interval);
            GameObject newEnemy = Instantiate(enemy, spawnRight.transform.position, spawnRight.transform.rotation);
            //StartCoroutine(spawnEnemyIzq(interval, enemy)); esto me daba error
            contIzq++;
        }

    }

    private IEnumerator spawnEnemyDer(float interval, GameObject enemy)
    {
        while (contDer < MaxDer)
        {
            yield return new WaitForSeconds(interval);
            GameObject newEnemy = Instantiate(enemy, spawnLeft.transform.position, spawnLeft.transform.rotation);// le dices la pos y la rot por la que empieza
            //StartCoroutine(spawnEnemyDer(interval, enemy)); ==
            contDer++;
        }

    }

}