using UnityEngine;

public class Coin : MonoBehaviour
{
    Transform tr;
    [SerializeField] float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tr=GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        tr.Rotate(new Vector3(0,speed,0)*Time.deltaTime);
    }
}
