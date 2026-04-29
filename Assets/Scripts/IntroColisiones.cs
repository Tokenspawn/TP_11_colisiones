using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroColisiones : MonoBehaviour
{
void OnCollisionEnter(Collision col)
{
    Debug.Log("Colisión con: " + col.gameObject.name);
    Destroy(col.gameObject, 3f);
}
    
}