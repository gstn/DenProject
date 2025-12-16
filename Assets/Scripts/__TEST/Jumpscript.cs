using System.Collections.Generic;
using UnityEngine;

public class Jumpscript : MonoBehaviour
{
    public float jumpHeight = 4;
    public float timeToJumpApex = 0.4f;
    Vector3 velocity;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        float gravity = -(2 * jumpHeight) / Mathf.Pow(timeToJumpApex, 2);
        velocity.y += gravity * Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Abs(gravity) * timeToJumpApex;
        }

        transform.Translate(velocity * Time.deltaTime, Space.World);

        Vector3 position = transform.position;
        if (position.y < 0)
        {
            position.y = 0;
        }
        transform.position = position;
    }
}
