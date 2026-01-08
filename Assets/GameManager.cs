using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Transform Playerloc;
    public AudioClip three,five;
    public Text scoreText,scoreText1,scoreText2;
    private int collectedItems = 0;
    public static int Score = 0;
    public GameObject Ending;



    public void CollectedItem()
    {
        collectedItems++;
        AddScore(1);
        ShowScoreMessage();
    }

      
  
    
    private void AddScore(int amount)
    {
        Score += amount;
    }


    private void ShowScoreMessage()
    {      
        StartCoroutine(ShowMessageCoroutine());
    }

    private IEnumerator ShowMessageCoroutine()
    {

        yield return new WaitForSeconds(1f);
        if (Score == 3)
        {
            scoreText1.text = "Someone is in the house.";
            AudioSource.PlayClipAtPoint(three, Playerloc.position, 0.8f);
        }
        if (Score == 5)
        {
            yield return new WaitForSeconds(3f);
            scoreText2.text = "It sounds like something broken....." +
                "               find and press P.";
            Ending.SetActive(true);
            AudioSource.PlayClipAtPoint(five, Playerloc.position, 0.8f);
        }
        scoreText.text = "A Player has found " + Score.ToString() + "/5 Poltergeist.";
        yield return new WaitForSeconds(3f);
        scoreText.text = "";
        scoreText1.text = "";
    }


     void Start()
     {
        
     }

   
    
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        if (Application.platform == RuntimePlatform.WindowsPlayer)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Application.Quit();
            }
        }
    }
}
