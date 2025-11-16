using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using System.Diagnostics;
public class Pad2 : MonoBehaviour
{
    [SerializeField]
    float speed;
    string height;
    public bool isRightPad;
    // Start is called before the first frame update
    void Start()
    {
        height=transform.localScale.y;
    }
    public void Init(bool isRight)
    {
        isRightPad=isRight;
        Vector2 pos=Vector2.zero;
        if(isRight)
        {
            pos=new Vector2(GameManager.topRight.x,0);
            pos -=Vector2.right*transform.localScale.x;
            inpt='PadRight';
        }
        else
        {
            pos=new Vector2(GameManager.bottomLeft.x,0);
            pos+=Vector2.right*transform.localScale.x;
            inpt='PadLeft';
        }
        transform.position=pos;
        transform.name=inpt;
    }

    // Update is called once per frame
    void Update()
    {
        float move=UnityEngine.Input.GetAxis(inpt)*Time.deltaTime*speed;
        if (transform.position.y<GameManager.bottomLeft.y+height/2&& move<0)
        {
            move=0
        }
    }
}
