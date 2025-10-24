using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Header是這麼用的")]
    Transform target;
    public float range = 15f;
    public float fireRate = 1f;
    float fireCountdown = 0f;

    [Header("Header")]
    public GameObject bulletPre;
    public Transform firePos;
    

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("updateTarget", 0f, 0.5f);
        StartCoroutine(rota());
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void updateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float shortestDis = Mathf.Infinity;
        GameObject nearEnemy = null;


        foreach (GameObject enemy in enemies)
        {
            float disToEmeny = Vector3.Distance(transform.position, enemy.transform.position);
            if (disToEmeny < shortestDis)
            {
                shortestDis = disToEmeny;
                nearEnemy = enemy;
            }
        }

        if (nearEnemy && shortestDis <= range)
        {
            target = nearEnemy.transform;
            StartCoroutine(rota());
        }
        else
        {
            target = null;
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position,range);
    }

    IEnumerator rota()
    {
        while (target)
        {
            Vector3 dir = target.position - transform.position;
            Quaternion lookRotation = Quaternion.LookRotation(dir);
            Vector3 rotation = Quaternion.Lerp(gameObject.transform.rotation,lookRotation,Time.deltaTime *10f).eulerAngles;
            gameObject.transform.rotation = Quaternion.Euler(0f, rotation.y, 0f);

            if (fireCountdown <= 0f)
            {
                Shoot();
                fireCountdown = 1f / fireRate;
            }

            fireCountdown -= Time.deltaTime;
            yield return null;

        }

    }



    void Shoot()
    {        
        GameObject bulletObj = Instantiate(bulletPre, firePos.position,firePos.rotation);

        Bullet bullet = bulletObj.GetComponent<Bullet>();

        if (bullet)
        {
            
            bullet.seek(target);
        }
        

    }
}
