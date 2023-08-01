using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exp : MonoBehaviour
{
    public enum Type { Exp };
    public Type type;
    public int value;

    public GameObject PlayerExp;
    public float magnetStrength;
    public float distanceStretch;
    public int magnetDirection;
    public bool looseMagnet = true;

    public Transform trans;
    private Rigidbody2D thisRb;
    public GameObject magnetTrans;
    public bool zone = false;

    void Awake()
    {
        trans = transform;
        thisRb = trans.GetComponent<Rigidbody2D>();
        magnetTrans = GameObject.Find("MagnetField");
    }

    void Update()
    {
        if (zone)
        {
            Vector2 directionToMagnet = magnetTrans.transform.position - trans.position;
            float distance = Vector2.Distance(magnetTrans.transform.position, trans.position);
            float magnetDistanceStr = (distanceStretch / distance) * magnetStrength;
            thisRb.AddForce(magnetDistanceStr * (directionToMagnet * magnetDirection), ForceMode2D.Force);
        }
         
    }
}
