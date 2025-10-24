using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 10f;
    Transform target;
    int wavepointIndex = 0;




    // Start is called before the first frame update
    void Start()
    {
        target = Waypoints.points[0];
        StartCoroutine(attck());
    }

    // Update is called once per frame
    void Update()
    {

        


    }

    IEnumerator attck()
    {
        while (true) 
        {
            Vector3 dir = target.position - transform.position;
            transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);

            if (Vector3.Distance(transform.position, target.position) <= 0.2f)
            {
                getNextWayPoint();
            }

            yield return null;
        }
        
    }


    void getNextWayPoint()
    {
        if (wavepointIndex>=Waypoints.points.Length-1)
        {
            Destroy(gameObject);
            return;
        }

        wavepointIndex++;
        target = Waypoints.points[wavepointIndex];
        StartCoroutine(attck());
    }
}
