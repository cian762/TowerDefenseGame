using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    Transform target;
    public GameObject impactEffect;

    public void seek(Transform seektarget)
    {
        target = seektarget;
        StartCoroutine(bulletLife());
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator bulletLife()
    {
        while (target)
        {
            Vector3 dir = target.position - transform.position;
            float disTheFrame = 7f * Time.deltaTime;
            if (dir.magnitude <= disTheFrame)
            {
                HitTarget();
                yield break;
            }

            transform.Translate(dir.normalized * disTheFrame, Space.World);
            yield return null;
        }

        Destroy(gameObject);

    }

    void HitTarget()
    {
        GameObject effect = Instantiate(impactEffect, transform.position, transform.rotation);
        Destroy(effect, 1f);
        if (target)
        {
            Destroy(target.gameObject);
        }

        Destroy(gameObject);
    }

}
