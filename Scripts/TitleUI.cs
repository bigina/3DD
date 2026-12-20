using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleUI : MonoBehaviour
{
    [SerializeField] int ID;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (ID == 1)
        {

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnStartButton()
    {
        SceneManager.LoadScene("Main");
    }
}
