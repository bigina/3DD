using System;
using UnityEngine;

public class RaySignPre : MonoBehaviour
{
    [SerializeField] float disapTime;
    float time = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if (time > disapTime)
        {
            Destroy(this.gameObject);
        }
    }
}
