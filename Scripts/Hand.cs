using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    public bool isLeft;
    public bool isHand;
    public SpriteRenderer spriter;

    SpriteRenderer player;

    Vector3 rightpos = new Vector3(0.35f,-0.15f,0);
    Vector3 rightposReverse = new Vector3(-0.15f, -0.15f, 0);
    Quaternion leftRot = Quaternion.Euler(0, 0, -35);
    Quaternion leftRotReverse = Quaternion.Euler(0, 0, -135);
    Quaternion backLeftRot = Quaternion.Euler(0, 0, 45);
    Quaternion backLeftRotReverse = Quaternion.Euler(0, 0, -45);



    void Awake()
    {
        player = GetComponentsInParent<SpriteRenderer>()[1];
    }

    void LateUpdate()
    {
        bool isReverse = player.flipX;

        if (isLeft && isHand)
        {
            transform.localRotation = isReverse ? leftRotReverse : leftRot;
            spriter.flipY = isReverse;
            spriter.sortingOrder = isReverse ? 4 : 6;
        }
        else if(isHand)
        {
            transform.localPosition = isReverse ? rightposReverse : rightpos;
            spriter.flipX = isReverse;
            spriter.sortingOrder = isReverse ? 6 : 4;
        }
        else if(isLeft)
        {
            transform.localRotation = isReverse ? backLeftRotReverse : backLeftRot;
        }
        else
        {
            transform.localRotation = isReverse ? backLeftRotReverse : backLeftRot;
        }
    }
}
