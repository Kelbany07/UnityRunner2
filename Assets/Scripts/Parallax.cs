using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    private float startPose, length;
    public float parallaxEffect;
    private GameObject cam;
    // Start is called before the first frame update
    void Start()
    {
        startPose = transform.position.x;
        length = this.GetComponent<SpriteRenderer>().bounds.size.x;
        cam = GameObject.FindGameObjectWithTag(tag: "MainCamera");
    }

    // Update is called once per frame
    void Update()
    {
        float distance = cam.transform.position.x* parallaxEffect;
        transform.position = new Vector3(startPose + distance , transform.position.y, transform.position.z);
<<<<<<< Updated upstream
=======
        float temp = cam.transform.position.x * (1 - parallaxEffect);
        if (temp > startPose + length)
        {
            startPose += length;
        }
>>>>>>> Stashed changes
    }
}
