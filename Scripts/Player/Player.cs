using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Drawing;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.UI;
using static UnityEngine.Color;
public class Player : MonoBehaviour
{
    
    public int maxCoinNum;
    [SerializeField]
    AudioManager aSource;
    [SerializeField]
    Animator charaAnim;

    public bool[] enableSkill;
    /*
     * 1 2D hijump
     * 2 2D Dash
     * 3 
     * 
     * */
    //無敵時間
    [Tooltip("無敵時間の長さ")]
    public float mutekiTimeMax = 1f;
    public float mutekiTime = 0;
    public bool isMuteki = false;
    //UI
    public ForUI forUI;
    public GameObject CoinText;
    public ForUI forUICoinText;
    public Slider HPslider;

    [Tooltip("体力")]
    public int HP = 3;
    [Tooltip("最大体力")]
    public int maxHP = 3;
    public Vector3 savepoint;
    public int coinNum = 0;


    //ジャンプ、接地判定
    [Tooltip("ジャンプ強さ")]
    [SerializeField] float jumpPower;
    [Tooltip("重力強さ")]
    [SerializeField] float gravity;
    float jumpTime = 0;
    bool isGround;
    bool isJumpMaxTime = false;
    bool isSpaceDowned = false;
    int groundLayer = 1 << 9;
    //次元切り替え
    SpriteShapeController SSC;
    [Header("事前設定")]
    [SerializeField] GameObject createPre;
    Spline spline;
    Vector3 screenTopPos;
    [SerializeField] GameObject raySignPre;
    //
    [SerializeField] GameObject player2DOb;
    Player2D player2D;
    public bool isDimeNow = false;
    [SerializeField] GameObject ground2D;
    Vector2 frontAngleCam;
    //
    [SerializeField] float distOfSign;
    [SerializeField] int GROUNDRAYNUM = 20;
    RaycastHit[,] hits;
    bool[,] isHits;
    Ray groundRay;
    Rigidbody rbGround;
    float[,] hitGroundY;
    Vector3 scale = new Vector3(0.1f, 1, 0.1f);
    Ray ray, rayInvert;


    public GameObject createGro;
    //移動
    Vector2 aveGroundSpeed = Vector2.zero;
    Rigidbody rb;
    Vector3 speed;
    [Tooltip("移動速度")]
    [SerializeField] float movePower;
    bool isMoveNow;
    public GameObject playerOb;
    //GameObject[] createdGround;
    [SerializeField] Vector3 myPos;

    // 頂点を格納するリスト
    public List<Vector2> ground2DPoints = new List<Vector2>();


    //Vector3[,,] groPos=new Vector3[2,10000,10];
    List<GameObject> createdGround;
    //カメラ
    [Tooltip("カメラ移動速度")]
    [SerializeField] float camSpeed;

    Vector2 camAngle = new Vector2(0, 0);
    public Vector2 initWKeyDirXZ = new Vector2(0, 1);//front
    public Vector2 initWKeyDirXZ2 = new Vector2(0, 1);//right
                                                      //アニメーション
    [SerializeField] Animator anim;
    [Header("事前設定")]
    string animID;
    [Tooltip("3次元用カメラ")]
    public GameObject camOb;
    [Tooltip("2次元用カメラ")]
    public GameObject dimCamOb;
    //マント
    [SerializeField] Transform[,] bones = new Transform[7, 6];
    //被弾アニメ
    [SerializeField]
    SkinnedMeshRenderer[] smr;
    UnityEngine.Color[] skinColor;
    [SerializeField] ForUI ClearUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       hitGroundY = new float[GROUNDRAYNUM, GROUNDRAYNUM];
        hits = new RaycastHit[GROUNDRAYNUM, GROUNDRAYNUM];
        isHits = new bool[GROUNDRAYNUM, GROUNDRAYNUM];
        forUICoinText = CoinText.GetComponent<ForUI>();
        player2DOb.SetActive(false);
        player2D = player2DOb.GetComponent<Player2D>();
        savepoint = transform.position;
        scale = transform.localScale;
        playerOb = this.gameObject;
        rb=playerOb.GetComponent<Rigidbody>();
        //SSC = createPre.GetComponent<SpriteShapeController>();
        //SSC = GetComponent<SpriteShapeController>();
       //spline = SSC.spline;
        Cursor.lockState = CursorLockMode.Locked;
        skinColor = new UnityEngine.Color[3];
        skinColor[0] = smr[0].material.color;
        skinColor[1] = smr[1].material.color;
        skinColor[2] = smr[2].material.color;
    }

    // Update is called once per frame
    void Update()
    {
        myPos = playerOb.transform.position;
         //無敵時間
        if(isMuteki){
            //Debug.Log("mutekiTime");
            mutekiTime += Time.deltaTime;
            //アニメーション
            for (int i = 0; i < 3; i++)
            {
                skinColor[i] = new UnityEngine.Color(skinColor[i].r, skinColor[i].g, skinColor[i].b,(float)( 0.5+0.5* Mathf.Sin(4*mutekiTime)));
                smr[i].material.color = skinColor[i];
            }
                
                if(mutekiTime > mutekiTimeMax){
                isMuteki = false;
                mutekiTime = 0;
                for (int i = 0; i < 3; i++)
                {
                    skinColor[i] = new UnityEngine.Color(skinColor[i].r, skinColor[i].g, skinColor[i].b, 1);
                    smr[i].material.color = skinColor[i];
                }
            }
        }

        //設置判定
        GroundCheck();
       // Debug.Log(isGround);
        //ジャンプ
        jump();
        //移動
        Move();
        //カメラ操作
       CamCont();
        //次元切り替え
        raySkill();
        RestartButton();
       // MantAnim();
    }
    void FixedUpdate()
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
        
        
        rb.linearVelocity = new Vector3(speed.x, rb.linearVelocity.y + speed.y, speed.z);
        //Debug.Log(initWKeyDir.ToString());
    }
    void MantAnim()
    {

        for (int i = 0; i < 7; i++)
        {
        for(int j=0; j < 6; j++)
            {
                bones[i,j].rotation = Quaternion.identity;
            }
        }
    }
    void jump(){
        if (Input.GetKeyDown(KeyCode.Space) && isGround )
            {
                //speed.y += 4;
                isSpaceDowned = true;
            aSource.GameSound(2);
            // anim.SetBool("Jump", true);

        }
        if (Input.GetKeyUp(KeyCode.Space) )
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
           // anim.SetBool("Jump", false);
        }
        if (isGround)
        {
           
            isJumpMaxTime = false;
            if (!Input.GetKey(KeyCode.Space))
            {
                //anim.SetBool("Jump", false);
            }
        }

        if (jumpTime > 0 && isGround == false && !Input.GetKey(KeyCode.Space))
        {
            
            jumpTime = 0;
        }
    }
    void CamCont()
    {
        //マウス移動速度取得
        float mx = Input.GetAxis("Mouse X");
        float my = Input.GetAxis("Mouse Y");
        //Debug.Log(camAngle);   
        // 
        if (Mathf.Abs(mx) > 0.001f)
        {
            
            //camOb.transform.RotateAround(myPos, Vector3.up, 5*mx);
            camAngle.x += mx / camSpeed;
                if(camAngle.x > Mathf.PI ){
                camAngle.x -=  2*Mathf.PI;
                }else if(camAngle.x < -Mathf.PI){
                camAngle.x +=  2*Mathf.PI;
                }
        }
        if (Mathf.Abs(my) > 0.001f)
        {
            
            //camOb.transform.RotateAround(myPos, transform.right, my);
            camAngle.y += my / camSpeed;
            if(camAngle.y > Mathf.PI )
            {
                camAngle.y = Mathf.PI ;
            }
            else if (camAngle.y < 0 )
            {
                camAngle.y =0;
            }
        }
        camOb.transform.position = new Vector3(camSpeed * (float)Mathf.Sin(camAngle.x) + myPos.x, camSpeed * (float)Mathf.Cos(camAngle.y) + myPos.y + camSpeed, camSpeed * (float)Mathf.Cos(camAngle.x) + myPos.z);
        //camOb.transform.rotation = Quaternion.Euler(30, (float)Math.Atan2(-myPos.z + camOb.transform.position.z, -myPos.x+ camOb.transform.position.x), 0);
  
        camOb.transform.LookAt(myPos);
        
        float playerYRotation = (camAngle.x * Mathf.Rad2Deg) + 180f;

        
        transform.rotation = Quaternion.Euler(0, playerYRotation, 0);
        player2D.transform.rotation = Quaternion.Euler(0, playerYRotation, 0);

    }
    //移動
    void Move()
    {
        
         if (isMoveNow == false)
        {
            //キーが押されたら
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || isMoveNow == false)
            {
                charaAnim.SetBool("Walking", true);
                //初期方向を設定
                  initWKeyDirXZ =new Vector2(camOb.transform.forward.x, camOb.transform.forward.z);
            initWKeyDirXZ2 =new Vector2(camOb.transform.right.x, camOb.transform.right.z);
                    initWKeyDirXZ.Normalize();
                            initWKeyDirXZ2.Normalize();
              
                isMoveNow = true;
             
                
            }
        }
        //なにも押されてないとき
        if (Input.GetKey(KeyCode.W) == false && Input.GetKey(KeyCode.D) == false && Input.GetKey(KeyCode.A) == false && Input.GetKey(KeyCode.S) == false)
        {
            //anim.SetFloat("Speed", 0f);
            charaAnim.SetBool("Walking", false);
            isMoveNow = false;
            speed = new Vector3(0, speed.y, 0);
        }
        if (Input.GetKey(KeyCode.W))
        {
            charaAnim.SetBool("Walking", true);
            initWKeyDirXZ =new Vector2(camOb.transform.forward.x, camOb.transform.forward.z);
            initWKeyDirXZ2 =new Vector2(camOb.transform.right.x, camOb.transform.right.z);
           //initWKeyDirXZ = new Vector2((float)Mathf.Sin(camOb.transform.localRotation.eulerAngles.y * Mathf.Deg2Rad), (float)Mathf.Cos(camOb.transform.localRotation.eulerAngles.y * Mathf.Deg2Rad));
        initWKeyDirXZ.Normalize();
                initWKeyDirXZ2.Normalize();
        speed = new Vector3(movePower * initWKeyDirXZ.x, speed.y, movePower * initWKeyDirXZ.y);
         //WA
            if (Input.GetKey(KeyCode.A))
            {

                speed = new Vector3(movePower * (initWKeyDirXZ.x - initWKeyDirXZ2.x) / 2, speed.y, movePower * (initWKeyDirXZ.y - initWKeyDirXZ2.y) / 2);
            }
            //WD
            if (Input.GetKey(KeyCode.D))
            {

                speed = new Vector3(movePower * (initWKeyDirXZ.x + initWKeyDirXZ2.x) / 2, speed.y, movePower * (initWKeyDirXZ2.y + initWKeyDirXZ.y) / 2);
            }
          //  anim.SetFloat("Speed", 1f);
        }
        //AだけどWじゃない
        if (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.W))
        {
            charaAnim.SetBool("Walking", true);
            initWKeyDirXZ =new Vector2(camOb.transform.right.x, camOb.transform.right.z);
            initWKeyDirXZ.Normalize();
           speed = new Vector3(-movePower * initWKeyDirXZ.x, speed.y, -movePower *  initWKeyDirXZ.y);
           // anim.SetFloat("Speed", 1f);
        }   
        
        //DだけどWじゃない
        if (Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.W))
        {
            charaAnim.SetBool("Walking", true);
            initWKeyDirXZ =new Vector2(camOb.transform.right.x, camOb.transform.right.z);
            initWKeyDirXZ.Normalize();
            speed = new Vector3(movePower *   initWKeyDirXZ.x, speed.y, movePower *  initWKeyDirXZ.y);
          //  anim.SetFloat("Speed", 1f);
        }
        //Sが押されたら
         if (Input.GetKey(KeyCode.S))
        {
            charaAnim.SetBool("Walking", true);
            initWKeyDirXZ =new Vector2(camOb.transform.forward.x, camOb.transform.forward.z);
            initWKeyDirXZ2 =new Vector2(camOb.transform.right.x, camOb.transform.right.z);
            initWKeyDirXZ.Normalize();
            initWKeyDirXZ2.Normalize();
            speed = new Vector3(-movePower * initWKeyDirXZ.x, speed.y, -movePower * initWKeyDirXZ.y);
            //SA
           if (Input.GetKey(KeyCode.A))
            {
        speed = new Vector3(-movePower * (initWKeyDirXZ.x + initWKeyDirXZ2.x) / 2, speed.y, -movePower * (initWKeyDirXZ2.y + initWKeyDirXZ.y) / 2);
                
            }
            //SD
            if (Input.GetKey(KeyCode.D))
            {

                speed = new Vector3(-movePower * (initWKeyDirXZ.x - initWKeyDirXZ2.x) / 2, speed.y, -movePower * (initWKeyDirXZ.y - initWKeyDirXZ2.y) / 2);
            }
           // anim.SetFloat("Speed", -1f);
        }
        speed += new Vector3(aveGroundSpeed.x,0,aveGroundSpeed.y);
    }
    //次元切り替え
    void raySkill()
    {

        
       
        //3次元のとき
        if(isDimeNow){
          
        }
        else{
            //二次元のとき          

            if(Input.GetKey(KeyCode.A)){
                //
                //  
                // Debug.Log("a");
            }else if(Input.GetKey(KeyCode.D)){
                //Debug.Log("d");
            }
          
        }
        //F押されたら
        if (Input.GetKeyDown(KeyCode.F))
        {
            
        }
        if (Input.GetKey(KeyCode.F))
        {
            frontAngleCam = new Vector2(Camera.main.transform.forward.x, Camera.main.transform.forward.z);

            screenTopPos =camOb.GetComponent<Camera>().ScreenToWorldPoint(new Vector3(Screen.width / 2f, Screen.height, 0));
            drawSign();
        }
            if (Input.GetKeyUp(KeyCode.F))
        {
            aSource.GameSound(3);
            //今3次元なら
            if (isDimeNow == false)
            {
               
                //Instantiate(player2D, transform.position, Quaternion.identity);
                
                player2DOb.transform.position = myPos;

                //dimCamOb.SetActive(true);
             
              

                player2D.initFront = frontAngleCam.normalized;
                player2DOb.transform.Rotate(new Vector3(0,90,0));
                player2D.initPos = new Vector2(myPos.x,myPos.z);
                isDimeNow = true;
                player2D.isSpawn = true;
                player2DOb.SetActive(true);
                this.gameObject.SetActive(false);
            }
            else
            {
                //二次元なら
            
            }
        }
        //SSC.RefreshSpriteShape();
    }
    //どこの平面を切るかサイン
    void drawSign()
    {
        //Debug.Log("a");
        //合計で何回当たったか
        int sumOfNumOfHitGround = 0;
        //rayの数分ループ
        for (int i = 0; i < 1000; i+=50)
        {
           
            float phisicI = (i - 500) * distOfSign;
            //ray = new Ray(new Vector3(myPos.x + phisicI * initWKeyDirXZ.x, myPos.y + 50, myPos.z + phisicI * initWKeyDirXZ.y), new Vector3(0, -20, 0));
            ray = new Ray(new Vector3(myPos.x + phisicI * frontAngleCam.x, myPos.y + 50, myPos.z + phisicI * frontAngleCam.y), new Vector3(0, -20, 0));
            //rayInvert = new Ray(new Vector3(myPos.x + (phisicI * initWKeyDirXZ.x), myPos.y - 50, myPos.z + (phisicI * initWKeyDirXZ.y)), new Vector3(0, 20, 0));
            rayInvert = new Ray(new Vector3(myPos.x + (phisicI * frontAngleCam.x), myPos.y - 50, myPos.z + (phisicI * frontAngleCam.y)), new Vector3(0, 20, 0));
            RaycastHit[] hits = Physics.RaycastAll(ray);
            //距離が近い順にソート
            Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
            RaycastHit[] hitsInvert = Physics.RaycastAll(rayInvert);
            Array.Sort(hitsInvert, (x, y) => x.distance.CompareTo(y.distance));
            //地面に当たった位置を格納するリスト
            //List<Vector2> groPos = new List<Vector2>();
            //一本で何回当たるか
            //int numOfHitGround = 0;
            //rayと当たったものを順番に見ていく
            foreach (RaycastHit hit in hits)
            {
                //Debug.Log("d");
                //地面に当たったら
                if (hit.collider.CompareTag("Ground"))
                {
                    
                    GameObject signOb=Instantiate(raySignPre,hit.point+new Vector3(0,0.1f,0),Quaternion.identity);
                    signOb.transform.Rotate(new Vector3(90,0,0));
                }
            }
            foreach (RaycastHit hit in hitsInvert)
            {
                //Debug.Log("d");
                //地面に当たったら
                if (hit.collider.CompareTag("Ground"))
                {

                    GameObject signOb = Instantiate(raySignPre, hit.point + new Vector3(0, -0.1f, 0), Quaternion.identity);
                    signOb.transform.Rotate(new Vector3(-90, 0, 0));
                }
            }
        }
        //Debug.Log("b");
        
    }
    //接地判定

    void GroundCheck()
    {
        isGround = false;
        aveGroundSpeed = Vector2.zero;
        //Vector2 groundSpeed;
        
        int hitGroundNum = 0;

        int k = 0;
        for (int i = 0; i < GROUNDRAYNUM; i++)
        {
            for (int j = 0; j < GROUNDRAYNUM; j++)
            {
                groundRay = new Ray(new Vector3(transform.position.x - scale.x / 2 + ((scale.x / GROUNDRAYNUM) * i), transform.position.y + 0.1f - scale.y / 2, transform.position.z - scale.z / 2 + ((scale.z / GROUNDRAYNUM) * j)), Vector3.down);
                //20*20のrayを生成
                isHits[i, j] = Physics.Raycast(groundRay, out hits[i, j], 0.6f, groundLayer);

                //Debug.DrawRay(groundRay.origin, groundRay.direction * 0.6f, UnityEngine.Color.green);
                //hit[i,j]が何かに当たったら
                if (isHits[i, j])
                {

                    //地面に当たったら
                    if (hits[i, j].collider.tag == "Ground")
                    {
                        rbGround = hits[i, j].collider.GetComponent<Rigidbody>();
                        //地面の速度を取得
                        if (rbGround != null)
                        {
                            aveGroundSpeed.x = (aveGroundSpeed.x + rbGround.linearVelocity.x) / 2;
                            aveGroundSpeed.y = (aveGroundSpeed.y + rbGround.linearVelocity.z) / 2;
                        }
                        
                        hitGroundNum++;
                        //Debug.Log(hits[i].normal);
                        // //80本のrayが当たったら
                        if (hitGroundNum > (GROUNDRAYNUM * GROUNDRAYNUM) / 5)
                        {
                            
                            isGround = true;
                            break;
                        }
                        //1になるほど垂直に近い
                        if (hits[i, j].normal.y > 0.5)
                        {
                            //hitGroundY[i,j] = hits[i, j].normal.y;
                            k++;
                        }
                        //垂直なのがある程度多かったら
                        if (k > (GROUNDRAYNUM * GROUNDRAYNUM) / 10)
                        {
                            //isGround = true;
                        }
                        else
                        {
                            isGround = false;
                        }
                        //Vector3 ProjectOnPlane = Vector3.ProjectOnPlane(transform.forward, hit.normal);
                        //float angle = Vector3.Angle(transform.forward, ProjectOnPlane);



                    }
                }
                }
        
        

            }
       
        
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy"&&!isMuteki)
        {
        Damage();
        }
        
    }
    void OnCollisionStay(Collision collision)
    { 
        if (collision.gameObject.tag == "Enemy"&&!isMuteki)
        {
        Damage();
        }
        
    }
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Enemy"&&!isMuteki)
        {
       Damage();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy"&&!isMuteki)
        {
        Damage();
        }
        if (other.gameObject.tag == "Save")
        {
            aSource.GameSound(4);
            savepoint = other.gameObject.transform.position;
        }
        if (other.gameObject.tag == "Coin")
        {
            aSource.GameSound(8);
            coinNum++;
            forUICoinText.CoinChange(coinNum);
            if (coinNum >= maxCoinNum)
            {
                aSource.GameSound(9);
                ClearUI.CompleteCoin();
            }
            Destroy(other.gameObject);
        }
    }
    //HPをn変動
    public void Cure(int n){
       // aSource.GameSound(5);
        HP += n;
        if (HP > maxHP)
        {
            HP = maxHP;
            HPSlider hpSliderSc = HPslider.GetComponent<HPSlider>();
            hpSliderSc.Change(HP);
        }   
    }
    //1ダメージ受ける
    public void Damage(){

        if (!isMuteki)
        {
            aSource.GameSound(6);
            HP--;
            isMuteki = true;
            mutekiTime = 0;
            

            if (HP <= 0)
            {
                aSource.GameSound(7);
                Respawn();

            }
            HPSlider hpSliderSc = HPslider.GetComponent<HPSlider>();
            hpSliderSc.Change(HP);
            //forUI = HPslider.GetComponent<ForUI>();
            // forUI.HP(HP);
        }
    }
    //リスポーン
   
    public void Respawn(){
         HP = maxHP;
        transform.position = savepoint;
        HPSlider hpSliderSc = HPslider.GetComponent<HPSlider>();
        hpSliderSc.Change(HP);
        player2D.Respawn();
    }
    public void RestartButton()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
           // aSource.GameSound(4);
            Respawn();
        }
    }
   
       
    
}
