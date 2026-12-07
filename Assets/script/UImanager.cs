using UnityEngine;

public class UImanager : MonoBehaviour
{
    public GameObject gameOver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOver.SetActive(false); //permaban
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GameOver()
    {
        gameOver.SetActive(true);
        //lai lai lai
        Time.timeScale = 0; //freeze the little gamey
    }
}
