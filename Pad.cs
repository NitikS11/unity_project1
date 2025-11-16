using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Security.Cryptography;
public class GameManager : MonoBehaviour
{
    public Pad pad;
    public Ball ball;
    public static Vector2 bottomLeft;
    public static Vector2 topRight;
    void Start()
    {
       bottomLeft=Camera.main.ScreenToWorldPoint(new Vector2(0,0));
       topRight=Camera.main.ScreenToWorldPoint(new Vector2(Screen.width,Screen.height));
       Instantiate(ball);
       Pad padVar1=Instantiate(pad) as Pad;
       Pad padVar2=Instantiate(pad) as Pad;
       padVar1.Init(true);
       padVar2.Init(false); 
    }
}
