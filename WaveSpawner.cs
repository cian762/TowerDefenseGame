using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public Text CD;


    public float Wavestime;
    float countdown = 0;
    int wavenum;


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(wave());
    }

    // Update is called once per frame
    void Update()
    {



    }


    IEnumerator wave()
    {
        while (true)
        {

            if (countdown <= 0f)
            {
                StartCoroutine(spawnWave());
                countdown = Wavestime;
                
            }

            countdown -= Time.deltaTime;
            CD.text = Mathf.Round(countdown).ToString();
            //CD.text = Mathf.Floor(countdown).ToString();

            yield return null;
        }

    }


    IEnumerator spawnWave()
    {
        wavenum++;
        for (int i= 0; i < wavenum; i++)
        {
            spawnEnemy();
            yield return new WaitForSeconds(0.5f);
        }
        
    }

    void spawnEnemy()
    {
        Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation); 
    }
}
