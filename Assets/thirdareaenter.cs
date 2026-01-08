using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class thirdareaenter : MonoBehaviour
{
    private bool hascollided2 = false;
    public Vector3 forceDirection;
    public float forceMagnitude;
    public Rigidbody[] books;
    public AudioClip FallSound;
    
    
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hascollided2)
        {
            hascollided2 = true;
            ApplyForceToBooks();
            PlayMusic();


            GameManager item3 = FindObjectOfType<GameManager>();
            if (item3 != null)
            {
                item3.CollectedItem();
            }
        }
    }

    private void PlayMusic()
    {
        StartCoroutine(PlayMusicCoroutine());
    }

    private IEnumerator PlayMusicCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        AudioSource.PlayClipAtPoint(FallSound,transform.position,0.8f);
    }

    private void ApplyForceToBooks()
    {
        foreach (Rigidbody book in books)
        {
            book.isKinematic = false;

            book.AddForce(forceDirection * forceMagnitude, ForceMode.Impulse);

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
