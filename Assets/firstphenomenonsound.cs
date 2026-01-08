using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firstphenomenonsound : MonoBehaviour
{
    public AudioClip collisionSound1;

    private void OnCollisionEnter(Collision collision)
    {
        if (collisionSound1 != null)
        {
            AudioSource.PlayClipAtPoint(collisionSound1, transform.position, 0.5f);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
