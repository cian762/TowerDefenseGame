using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    bool doMoveMent = true;

    public float panSpeedf;
    public float panBorderThickNess = 1f;
    public float scrollSpeed = 5f;
    public float maxY;
    public float minY;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            doMoveMent = !doMoveMent;
        }

        if (!doMoveMent)
            return;

        if (Input.GetKey("w") )
        {
            transform.Translate(Vector3.forward * panSpeedf * Time.deltaTime, Space.World);
        }
         if (Input.GetKey("s") )
        {
            transform.Translate(Vector3.back * panSpeedf * Time.deltaTime, Space.World);
        }
        if (Input.GetKey("d") )
        {
            transform.Translate(Vector3.right * panSpeedf * Time.deltaTime, Space.World);
        }
        if (Input.GetKey("a") )
        {
           // || Input.mousePosition.x <= Screen.width - panBorderThickNess
            transform.Translate(Vector3.left * panSpeedf * Time.deltaTime, Space.World);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");        
        
        Vector3 pos = transform.position;
        pos.y -= scroll * 1000 * scrollSpeed * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
        


    }

}
