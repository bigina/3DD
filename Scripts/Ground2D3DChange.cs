using UnityEngine;

public class Ground2D3DChange : MonoBehaviour
{
    [SerializeField] bool enabled2D;
    Color color = new Color();
    [SerializeField] Player player;
    BoxCollider col;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col=GetComponent<BoxCollider>();
        if (enabled2D)
        {
            color = new Color(255,0,0,1);
  
        }
        else
        {
            color = new Color(0, 0, 255, 1);
        }
        GetComponent<Renderer>().material.color = color;
    }

    // Update is called once per frame
    void Update()
    {
        if (player.isDimeNow)
        {
            //2次元の時
            if (enabled2D)
            {
                color.a = 1;
                col.enabled = true;
                //this.gameObject.SetActive(true);
            }
            else
            {
                color.a = 0.5f;
                col.enabled = false;
               // col.SetActive(false);
            }
        }
        else
        {
            //3次元の時
            if (enabled2D)
            {
                color.a = 0.5f;
                col.enabled = false;
            }
            else
            {
                color.a = 1;
                col.enabled = true;
            }
        }
        GetComponent<Renderer>().material.color = color;
    }
}
