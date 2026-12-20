using UnityEngine;

public class ClearFloor : MonoBehaviour
{
    bool isClear = false;
    [SerializeField] 
    Player playerSc;
    [SerializeField]
    GameObject player2DOb;
    BoxCollider bC;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bC = this.transform.parent.GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerSc.isDimeNow)
            {
                if (player2DOb.gameObject.transform.position.y > this.transform.position.y)
                {
                    return;
                }
            }
            else
            {

                if (playerSc.gameObject.transform.position.y > this.transform.position.y)
                {
                    return;
                }
            }
            //当たり判定をなくす
            isClear = true;
            bC.enabled = false;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            //当たり判定をつける
            isClear = false;
            bC.enabled = true;
        }
    }
}
