using DG.Tweening;
using UnityEngine;

public class MoveFloor : MonoBehaviour
{
    [Tooltip("動き(x,y,z,時間)")]
    [SerializeField] Vector4[] path;
    [Tooltip("ループか開始地点に戻るか")]
    [SerializeField] bool isLoop;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=this.gameObject.GetComponent<Rigidbody>();
        var sequence = DOTween.Sequence();
        foreach (Vector4 youso in path)
        {
            //sequence.Append(this.transform.DOBlendableMoveBy(new Vector3(youso.x,youso.y,youso.z),youso.w).SetRelative().SetEase(Ease.Linear));
            sequence.Append(rb.DOMove(new Vector3(youso.x, youso.y, youso.z), youso.w).SetRelative().SetEase(Ease.Linear));
        }
        if (isLoop)
        {
            sequence.SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            sequence.SetLoops(-1, LoopType.Restart);
        }
        sequence.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
