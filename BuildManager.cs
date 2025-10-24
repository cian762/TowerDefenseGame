using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager BM;
    public GameObject standardTurretPre;


    GameObject turretToBuild;

    private void Awake()
    {
        if (!BM)
        {
            BM = this;
        }
        
    }    



    // Start is called before the first frame update
    void Start()
    {
        turretToBuild = standardTurretPre;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject GetTurretToBuild()
    {
        return turretToBuild;
    }
}
