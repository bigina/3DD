using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ForUI : MonoBehaviour
{
    [SerializeField]int UID;
    Player player;
    GameObject playerOb;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Slider slider;
    [SerializeField] HPSlider HPs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerOb = GameObject.FindWithTag("Player");
         player = playerOb.GetComponent<Player>();
      
    }

    // Update is called once per frame
    void Update()
    {
        if(UID==1){
           
            slider.value = player.HP;
        }
    }
    public void HP(int n){
        HPs.Change(n);
        //slider.value = n;
    }
    public void CoinChange(int total)
    {
        text.text= "コイン:" +total.ToString()+"/" + player.maxCoinNum.ToString();
    }
    public void CompleteCoin(){
        text.text = "ゲームクリア!\n全てのコインを収集しました！";
    }
}
