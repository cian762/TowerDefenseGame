using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    public Color hoverColor;
    Color OdrColor;
    Renderer rend;
    GameObject turret;

    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<Renderer>();
        OdrColor = rend.material.color;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseEnter()
    {
        rend.material.color = hoverColor;
    }

    private void OnMouseExit()
    {
        rend.material.color = OdrColor;
    }

    private void OnMouseDown()
    {
        if (turret)
        {

        }
        GameObject turretToBuild = BuildManager.BM.GetTurretToBuild();
        turret = Instantiate(turretToBuild, transform.position, transform.rotation);
    }
}
