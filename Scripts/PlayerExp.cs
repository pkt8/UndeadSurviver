using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerExp : MonoBehaviour
{
    private Transform trans;
    public Rigidbody2D target;
    public GameObject magnetField;
    void Awake()
    {
        trans = transform;
    }

    // Update is called once per frame
    void Update()
    {
        target = GameManager.instance.player.GetComponent<Rigidbody2D>();
        trans.position = target.position;

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "ExpItem")
        {
            Exp exp = other.GetComponent<Exp>();
            GameManager.instance.GetExp(exp.value);
            Destroy(other.gameObject);
        }
        else if (other.tag == "MagnetItem")
        {
            //magnetField.gameObject.SetActive(true);
            Destroy(other.gameObject);
        }
    }
}


