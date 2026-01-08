using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class secondareaenter : MonoBehaviour
{
    public GameObject door;
    public Animator doorAnimator;
    public AudioClip closesound;
    public AudioClip opensound;
    private bool hascollided1 = false;
    Vector3 doorlocation;
    // Start is called before the first frame update

   

    private void Start()
    {
        doorAnimator = door.GetComponent<Animator>();
        doorlocation = GameObject.Find("SlidingDoor_a_01 (7)").transform.position;

    }


    private void PlayMusic()
    {
        StartCoroutine(PlayMusicCoroutine());
    }

    private IEnumerator PlayMusicCoroutine()
    {
        yield return new WaitForSeconds(0.8f);
        AudioSource.PlayClipAtPoint(closesound, doorlocation, 0.7f);
        yield return new WaitForSeconds(4.7f);
        AudioSource.PlayClipAtPoint(opensound, doorlocation, 0.7f);
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hascollided1)
        {
                doorAnimator.SetTrigger("doorstart");
                hascollided1 = true;
                PlayMusic();

            
            


            GameManager item2 = FindObjectOfType<GameManager>();
            if (item2 != null)
            {
                item2.CollectedItem();
            }
        }
    }
   

    // Update is called once per frame
    void Update()
    {
        
    }
}
