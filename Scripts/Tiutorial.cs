using UnityEngine;
using UnityEngine.UI;

public class Tiutorial : MonoBehaviour
{
    [SerializeField] ID id;
    [SerializeField] Toggle toggle;
    enum ID
    {
        W,
        S,
        A,
        D,
        Mouse,
        F
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (id == ID.W)
        {
            if (true)
            {
                toggle.isOn = true;
            }
            }
    }
}
