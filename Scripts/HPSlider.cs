using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
public class HPSlider : MonoBehaviour
{
    float time = 0;
    bool isSet = false;
    [SerializeField] float speed;
    [SerializeField] Slider slider;
    int damage = 0;
    float damageAnim = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (isSet)
        {
            time += Time.deltaTime;
            if (time < 2.5)
            {
                slider.value -= damageAnim;
            }
            if (time > 2.5)
            {
               
                slider.value = damage;
                damage = 0;
            }
            if (time > 6)
            {
                time = 0;
               // this.transform.DOMove(new Vector3(-speed, 0f, 0f), 0.16f).SetEase(Ease.OutCirc);
                isSet = false;
                
            }
        }*/
    }
    public void Change(int n)
    {
       // this.transform.DOMove(new Vector3(speed, 0f, 0f), 0.16f).SetEase(Ease.OutCirc);
        isSet = true;
        slider.value = n;
        damage = n;
        //damageAnim = (float)(damage / 2.5);
    }
}
