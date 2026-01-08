using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lastarea : MonoBehaviour
{
    public GameObject targetObject;
    public Animator targetAnimator;
    private bool hasEntered = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasEntered)
        {
            hasEntered = true;
            targetObject.SetActive(true);
            targetAnimator.SetTrigger("Comeon");
            GameManager item5 = FindObjectOfType<GameManager>();
            if (item5 != null)
            {
                item5.CollectedItem();
            }
        }
    }
    private void Start()
    {
        targetAnimator = targetObject.GetComponent<Animator>();
    }
    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {
        
    }
}
