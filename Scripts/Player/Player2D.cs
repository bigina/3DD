using System;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using DG.Tweening;
using NUnit.Framework.Constraints;
using UnityEngine.UI;
public class Player2D : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    SpriteRenderer sR;

    [SerializeField] GameObject playerOb;
    Player player;
    Rigidbody rbGround;
    bool isStart2D=false;
    float spawnTime = 0;
    [Tooltip("次元切り替え後のアニメ時間")]
    [SerializeField]float spawnMaxTime;
    Vector3 scale = new Vector3(0.1f, 1, 0.1f);
    Rigidbody rb;
    public bool isSpawn=false;
    //ジャンプ、接地判定
    [Tooltip("接地判定用rayの本数")]
    [SerializeField] static int GROUNDRAYNUM = 50;
    RaycastHit[] hits;
    bool prohibitMove = false;
    bool[] isHits;
    bool isRight = true;
    Ray groundRay;
    [Tooltip("ジャンプ力")]
    [SerializeField] float jumpPower;
    [Tooltip("重力")]
    [SerializeField] float gravity;
    float jumpTime = 0;
    bool isGround;
    bool isJumpMaxTime = false;
    bool isSpaceDowned = false;
    int groundLayer = 1 << 9;
    int JihiGroundAngleNum = 0;
    //移動
    Vector2 aveGroundSpeed=Vector2.zero;
    public Vector2 initPos;
    Vector3 myPos;
    Vector3 speed;
    [Tooltip("移動速度")]
    [SerializeField] float movePower;
    
    //カメラ
    public Vector2 initFront;
    [SerializeField] GameObject dimCamOb;
   
    [SerializeField] GameObject camOb;
    //アニメーション   
    [SerializeField] Animator anim;
    //GameObject[] createdGround;

    float dimCamAngle;
    [Tooltip("カメラ距離")]
    [SerializeField] float dimCamDistance;


    //プレイヤーの真下に目印
    [SerializeField] GameObject footStarPre;
    [SerializeField] int footStarNum;
    //GameObject[] footStarOb;
    Ray footStarRay;

    [SerializeField]
    AudioManager aSource;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hits = new RaycastHit[GROUNDRAYNUM];
        isHits = new bool[GROUNDRAYNUM];
        player = playerOb.GetComponent<Player>();
        player.savepoint = transform.position;
        scale = transform.localScale;
        rb = GetComponent<Rigidbody>();
      //footStarOb=new GameObject[footStarNum];
        Cursor.lockState = CursorLockMode.Locked;
        sR=this.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //次元切り替え後のアニメ
        if (isSpawn && !isStart2D)
        {
            spawnTime += Time.deltaTime;
            if (spawnTime > spawnMaxTime)
            {
               spawnTime = 0;
                isStart2D = true;
            }    
        }
        myPos =transform.position;
        //無敵時間
        if (player.isMuteki)
        {
            player.mutekiTime += Time.deltaTime;
            if (player.mutekiTime > player.mutekiTimeMax)
            {
                player.isMuteki = false;
                player.mutekiTime = 0;
            }
        }
        Anim(0);
        //設置判定
        GroundCheck();
        // Debug.Log(isGround);
        //ジャンプ
        jump();
        //移動
        Move();
        raySkill();
        RestartButton();
        FootStar();
        
    }
    void FixedUpdate()
    {
        
        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(jumpPower * new Vector3(0,1,0),ForceMode.Impulse);
        }*/
        if (isStart2D)
        {
            if (Input.GetKey(KeyCode.Space) && isSpaceDowned)
            {
                if (jumpTime < 0.15 && isJumpMaxTime == false)
                {
                    jumpTime += Time.fixedDeltaTime;

                    rb.AddForce(new Vector2(0, jumpPower), ForceMode.Impulse);
                }
                else
                {
                    isJumpMaxTime = true;

                }
            }


            
            
            Vector3 offseted = Vector3.Project(speed, new Vector3(initFront.x, 0, initFront.y));
            Vector3 okuyuki=new Vector3(initFront.y,0,  -initFront.x);
            Vector3 depthVel = Vector3.Project(rb.linearVelocity, okuyuki);
            rb.linearVelocity = new Vector3(offseted.x, rb.linearVelocity.y, offseted.z)/* - depthVel*/;
        }
        //Debug.Log(initWKeyDir.ToString());
    }
  
    void jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            //speed.y += 4;
            isSpaceDowned = true;
            aSource.GameSound(1);
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            isSpaceDowned = false;
            if (!isGround)
            {
                isJumpMaxTime = true;
            }
            else
            {
                jumpTime = 0;
            }

        }
        if (isGround)
        {
            isJumpMaxTime = false;
        }
        else
        {


            Anim(1);
        }

        if (jumpTime > 0 && isGround == false && !Input.GetKey(KeyCode.Space))
        {

            jumpTime = 0;
        }
    }
    void Move()
    {
       
            
        
            //なにも押されてないとき
            if (Input.GetKey(KeyCode.D) == false && Input.GetKey(KeyCode.A) == false)
            {
                // anim.Play("wait01");
                
                speed = new Vector3(0, speed.y, 0);
            }
        if (!prohibitMove)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                isRight = false;
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                isRight = true;
                transform.localScale = new Vector3(-1*Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            //A
            if (Input.GetKey(KeyCode.A))
            {
                Anim(1);
              //  isRight = false;
              
             
                speed = new Vector3(-movePower * initFront.x, speed.y, -movePower * initFront.y);
            }
            //D
            if (Input.GetKey(KeyCode.D))
            {
                Anim(1);
               
                
                speed = new Vector3(movePower * initFront.x, speed.y, movePower * initFront.y);
            }
        }
            speed += new Vector3(aveGroundSpeed.x * initFront.x, 0, aveGroundSpeed.y * initFront.y);
       
        }
    void GroundCheck()
    {
        JihiGroundAngleNum = 0;
        //float aveGroundSpeedX = 0;
        aveGroundSpeed.x = 0;
        aveGroundSpeed.y = 0;
        //Vector2 groundSpeed;

        int hitGroundNum = 0;
        int KyuuSyamen = 0;
        //地面にrayを発射する処理
        for (int i = 0; i < GROUNDRAYNUM; i++)
        {
           
                groundRay = new Ray(new Vector3(transform.position.x - scale.x / 2 + ((scale.x / GROUNDRAYNUM) * i), transform.position.y + 0.1f - scale.y / 2, transform.position.z - scale.z / 2 + ((scale.z / GROUNDRAYNUM) * i)), Vector3.down);
                
                isHits[i] = Physics.Raycast(groundRay, out hits[i], 0.6f, groundLayer);

                //Debug.DrawRay(groundRay.origin, groundRay.direction * 0.6f, UnityEngine.Color.green);
                //hit[i,j]が何かに当たったら
                if (isHits[i])
                {

                    //地面に当たったら
                    if (hits[i].collider.tag == "Ground")
                    {
                        rbGround = hits[i].collider.GetComponent<Rigidbody>();
                        //地面の速度を取得し、全rayの平均を求める
                        if (rbGround != null)
                        {
                        aveGroundSpeed.x= (aveGroundSpeed.x+ rbGround.linearVelocity.x) / 2;
                        aveGroundSpeed.y = (aveGroundSpeed.y + rbGround.linearVelocity.z) / 2;
                        // aveGroundSpeedX = (aveGroundSpeedX + rbGround.linearVelocity.x) / 2;
                        }
                        //20%がじめんにあたっていたら接地していることにする
                        hitGroundNum++;
                        if (hitGroundNum > GROUNDRAYNUM / 5)
                        {
                            isGround = true;
                            break;
                        }
                        //
                        //1になるほど垂直に近い
                        if (hits[i].normal.y > 0.5)
                        {
                            //hitGroundY[i,j] = hits[i, j].normal.y;
                            JihiGroundAngleNum++;
                        }
                        else if (hits[i].normal.y < 0.3)
                        {
                            KyuuSyamen++;
                            //hitGroundY[i,j] = hits[i, j].normal.y;

                        }
                    
                        //Debug.Log(hits[i].normal);  
                    }
                
                }


        }
    
        //10%のrayの角度がよかったら
        if (JihiGroundAngleNum > GROUNDRAYNUM / 10)
        {
            //isGround = true;
        }
        else
        {
            isGround = false;


        }
   
        prohibitMove = false;
      
     //きゅうしゃめんだったらいどうを制限したい
        if ( KyuuSyamen>GROUNDRAYNUM/20)
        {
          //  prohibitMove = true;
           // speed = new Vector3(0, speed.y, 0);
        }
    }
    void FootStar()
    {
        for (int i = 0; i < footStarNum; i++)
        {

            footStarRay = new Ray(new Vector3(transform.position.x  + ((scale.x / footStarNum) * i) * initFront.x, transform.position.y + 0.1f - scale.y / 2, transform.position.z  + ((scale.z / footStarNum) * i) * initFront.y), Vector3.down);
            RaycastHit[] hits = Physics.RaycastAll(footStarRay);
            //距離が近い順にソート
            Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
            foreach (RaycastHit hit in hits)
            {
                //Debug.Log("d");
                //地面に当たったら
                if (hit.collider.CompareTag("Ground"))
                {

                    GameObject footStarOb = Instantiate(footStarPre, hit.point + new Vector3(0, 0.1f, 0), Quaternion.identity);
                    footStarOb.transform.Rotate(new Vector3(90, 0, 0));
                    break;
                }
            }
        }
    }

    void raySkill()
    {


        //3次元のとき
        if (player.isDimeNow)
        {

        }
        else
        {
            //二次元のとき          

            if (Input.GetKey(KeyCode.A))
            {
                //
                //  
                // Debug.Log("a");
            }
            else if (Input.GetKey(KeyCode.D))
            {
                //Debug.Log("d");
            }

        }
        //F押されたら
        if (Input.GetKeyUp(KeyCode.F))
        {
            aSource.GameSound(0);
            //今3次元なら
            if (player.isDimeNow == false)
            {
                
                //Instantiate(player2D, transform.position, Quaternion.identity);
        
            }
            else
            {
                isStart2D = false;

                //二次元なら
                if (!isRight)
                {
                    player.initWKeyDirXZ = -initFront;
                }
                else{
                    player.initWKeyDirXZ = initFront;
                }
                player.initWKeyDirXZ.Normalize();
                transform.Rotate(new Vector3(0, -90, 0));
                //Debug.Log(createdGround.Count + "A");
                playerOb.transform.position = myPos;
                player.isDimeNow = false;
                //player.dimCamOb.SetActive(false);
                isSpawn = false;
                playerOb.SetActive(true);
                this.gameObject.SetActive(false);
            }
        }
        //SSC.RefreshSpriteShape();
    }
    void CamCont()
    {
        dimCamOb.transform.LookAt(myPos);
        dimCamOb.transform.position = myPos + dimCamDistance*Vector3.right;

    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy" && !player.isMuteki)
        {
            Damage();
        }

    }
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy" && !player.isMuteki)
        {
            Damage();
        }

    }
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Enemy" && !player.isMuteki)
        {
            Damage();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy" && !player.isMuteki)
        {
            Damage();
        }
        if (other.gameObject.tag == "Save")
        {
            player.savepoint = other.gameObject.transform.position;
        }
        if (other.gameObject.tag == "Coin")
        {
            aSource.GameSound(8);
            player.coinNum++;
            player.forUICoinText.CoinChange(player.coinNum);
            Destroy(other.gameObject);
        }
    }
    void Cure(int n)
    {
        player.Cure(n);
        /*
        player.HP += n;
        if (player.HP > player.maxHP)
        {
            player.HP = player.maxHP;
        }*/
    }
    void Damage()
    {
        /*
        player.HP--;
        player.isMuteki = true;
        player.mutekiTime = 0;
        Debug.Log("HP:" + player.HP);

        if (player.HP <= 0)
        {
            Respawn();

        }
        player.forUI = player.HPslider.GetComponent<ForUI>();
        player.forUI.HP(player.HP);
        */
        player.Damage();
       
    }
    public void Respawn()
    {
        //player.Respawn();
        
        //player.HP = player.maxHP;
        transform.position = player.savepoint;
    
        }
    void RestartButton()
    {
        /*
        if (Input.GetKeyDown(KeyCode.R))
        {
            Respawn();
        }*/
        player.RestartButton();
    }
    void Anim(int num)
    {

        sR.sprite = sprites[num];

    }
}

