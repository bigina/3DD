using UnityEngine;
using DG.Tweening;
public class Bee : MonoBehaviour
{
    [SerializeField]
    GameObject playerOb;
    [SerializeField]
    GameObject player2DOb;
    Rigidbody playerRb;
    
        Transform playerTr;
    Rigidbody player2DRb;
  
        Transform player2DTr;
    Vector3 playerPos;
    Rigidbody rb;
    Vector3 direction;
    Vector3 firstPosition;
    Vector3 stopPosition;
    Vector3 bottomPosition;
    Vector3 goalPosition;
    [Tooltip("回転するときの速度(半径的な)")]
    [SerializeField] float initSpeed = 5f;//回転するときの速度
    [Tooltip("回転速度")]
    [SerializeField] float rotateSpeed = 90f; // 1秒あたりの回転速度（度）
    [Tooltip("プレイヤーに向かう速度")]
    [SerializeField] float moveToPlayerSpeed = 7f; // プレイヤーに向かう速度
    [Tooltip("この距離までプレイヤーが近づいたら反応")]
    [SerializeField] float distanceToPlayer = 2f; // プレイヤーに近づく距離
    [Tooltip("攻撃前後の停止時間")]
    [SerializeField] float stopTime = 1f;//攻撃前後停止時間
    [Tooltip("戻るときの速度")]
    [SerializeField] float returnSpeed = 3;//戻ってくるときの速さ
    
    float stateTime = 0f;
    
    float speTime = 0;
    float rotTime = 0;
    float speed;
    bool isMovingToPlayer = false;
    public enum BeeState
    {
        Rotate,    // 回転
        Stop,     // プレイヤーを追尾
        Attack,    // 直線突進攻撃
        Stop2,//攻撃後停止
        End     // 元の位置に戻る
    }
    BeeState currentState = BeeState.Rotate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // playerOb = GameObject.FindWithTag("Player");
        playerRb = playerOb.GetComponent<Rigidbody>();
        playerTr = playerOb.GetComponent<Transform>();
      //  player2DOb = GameObject.FindWithTag("Player2D");
        player2DRb = player2DOb.GetComponent<Rigidbody>();
        player2DTr = player2DOb.GetComponent<Transform>();
        moveToPlayerSpeed = 30 / moveToPlayerSpeed;
        speed = initSpeed;
        rb = GetComponent<Rigidbody>();
        Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
        direction = randomDirection.normalized;
        firstPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerOb.activeInHierarchy)
        { 
        playerPos = playerTr.position;
        }
        else
        {
            playerPos = player2DTr.position;
        }
        speTime += Time.deltaTime;
        rotTime += Time.deltaTime;
        stateTime += Time.deltaTime;
        //状態によって行動を変える
        switch (currentState)
        {
            case BeeState.Rotate:
                MoveNormal();
                if (Vector3.Distance(transform.position, playerPos) < distanceToPlayer)
                {

                    stateTime = 0;
                    currentState = BeeState.Stop;
                }
                break;
            case BeeState.Stop:

                Stop();

                if (stateTime > stopTime)
                {
                    stopPosition = transform.position;
                    bottomPosition = playerPos;
                    goalPosition = stopPosition + new Vector3(((playerPos.x - stopPosition.x) * 2f), 0, ((playerPos.z - stopPosition.z) * 2f));
                    stateTime = 0;
                    currentState = BeeState.Attack;
                }
                break;
            case BeeState.Attack:
                if (!isMovingToPlayer)
                {
                    MoveToPlayer();
                }
                isMovingToPlayer = true;

                break;
            case BeeState.Stop2:
                Stop();

                if (stateTime > stopTime)
                {
                    
                    stateTime = 0;
                    currentState = BeeState.End;
                }
                break;
            case BeeState.End:
                End();
                isMovingToPlayer = false;
                if (Vector3.Distance(transform.position, firstPosition) < 0.2f)
                {
                    currentState = BeeState.Rotate;
                }
                break;
        }



    }
    //通常の回転移動
    void MoveNormal()
    {
        if (speTime > 1.4f)
        {
            speTime = 0;
            speed = initSpeed;
        }
        rb.MovePosition(transform.position + direction * speed * Time.deltaTime);
        speed -= 0.01f;
        direction.x = Mathf.Cos(Mathf.Deg2Rad*rotateSpeed * rotTime);
        direction.z = Mathf.Sin(Mathf.Deg2Rad * rotateSpeed * rotTime);
        if (rotateSpeed * rotTime>360)
        {
            rotTime = 0;
        }
        this.gameObject.transform.Rotate(new Vector3(0, -rotateSpeed, 0) *Time.deltaTime);
        direction.Normalize();

    }
    //攻撃
    void MoveToPlayer()
    {
        //シークエンス
        var sequence = DOTween.Sequence();
        //プレイヤーに
        sequence.Append(this.transform.DOMoveX(bottomPosition.x , moveToPlayerSpeed));
        sequence.Join(this.transform.DOMoveY(bottomPosition.y , moveToPlayerSpeed)).SetEase(Ease.OutQuint);
        sequence.Join(this.transform.DOMoveZ(bottomPosition.z , moveToPlayerSpeed));
        //空に戻る
        sequence.Append(this.transform.DOMoveX(goalPosition.x , moveToPlayerSpeed));
        sequence.Join(this.transform.DOMoveY(goalPosition.y , moveToPlayerSpeed).SetEase(Ease.OutQuint));
        sequence.Join(this.transform.DOMoveZ(goalPosition.z, moveToPlayerSpeed));


        
        sequence.Play();
       
   
        stateTime = 0;
                currentState = BeeState.Stop2;
           

    }
    //攻撃後停止
    void Stop()
    {
        rb.MovePosition(transform.position);
    }
    //戻る
    void End()
    {
        Vector3 directionToFirst = (firstPosition - transform.position).normalized;
        rb.MovePosition(transform.position + directionToFirst * returnSpeed * Time.deltaTime);
        if (directionToFirst != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(directionToFirst), 10f * Time.deltaTime);
        }
    }
}
