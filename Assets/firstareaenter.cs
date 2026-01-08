using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firstareaenter : MonoBehaviour
{
    public GameObject[] targetObjects1;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (GameObject obj in targetObjects1)
            {
                Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
                if (objRigidbody != null)
                {
                    objRigidbody.isKinematic = false;
                }
            }
            GameManager item1 = FindObjectOfType<GameManager>();
            if (item1 != null)
            {
                item1.CollectedItem();
            }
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
