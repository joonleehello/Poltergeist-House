using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fourtharea : MonoBehaviour
{
    public Vector3 forceDirection;
    public float forceMagnitude;
    public Rigidbody Mirror;
    public AudioClip glassbreaksound;
    private bool hascollided3 = false;
    Vector3 mirrorlocation;
    // Start is called before the first frame update
    private void Start()
    {
        mirrorlocation = GameObject.Find("FreestandMirror_a_01").transform.position;
    }



    private void PlayMusic()
    {
        StartCoroutine(PlayMusicCoroutine());
    }

    private IEnumerator PlayMusicCoroutine()
    {
        yield return new WaitForSeconds(1f);
        AudioSource.PlayClipAtPoint(glassbreaksound, mirrorlocation, 1.0f);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !hascollided3)
        {
            Mirror.isKinematic = false;
            hascollided3 = true;
            PlayMusic();
            ApplyForcetoMirror();
            GameManager item4 = FindObjectOfType<GameManager>();
            if (item4 != null)
            {
                item4.CollectedItem();
            }
        }    
            
    }
    private void ApplyForcetoMirror()
    {
        Mirror.AddForce(forceDirection * forceMagnitude, ForceMode.Impulse);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
