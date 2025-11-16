using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField]
    float speed;
    float radius;
    Vector2 direction;
    void Start()
    {
        direction=Vector2.one.normalized;
        radius=transform.localScale.x/2;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction*speed*Time.deltaTime);
        if (transform.position.y <GameManager.bottomLeft.y+radius && direction.y<0)
        {
            direction.y=-direction.y;
        }
        if (transform.position.y >GameManager.topRight.y -radius && direction.y>0)
        {
            direction.y=-direction.y;
        }
        if (transform.position.x <GameManager.bottomLeft.x+radius && direction.x<0)
        {
            UnityEngine.Debug.Log('Right Win');
        }
        if (transform.position.x>GameManager.topRight.x-radius && direction.x>0)
        {
            UnityEngine.Debug.Log('Left Win');
        }

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag=="Pad")
        {
            bool isRight=other.GetComponent<Pad>().isRightPad;
            if (isRight==true && direction.x>0)
            {
                direction.x=-direction.x;
            }
            if (isRight==false && direction.x<0)
            {
                direction.x=-direction.x;
            }
        }
    }
}
