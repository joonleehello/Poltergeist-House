using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GametoEnding : MonoBehaviour
{
    public string nextSceneName;
    private bool hasEnteredArea = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasEnteredArea = true;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void LoadEndingScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    // Update is called once per frame


    void Update()
    {
        if (hasEnteredArea && Input.GetKeyDown(KeyCode.P))
        {
            LoadEndingScene();
        }
    }
}
