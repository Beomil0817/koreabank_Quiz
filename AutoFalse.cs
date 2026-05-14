using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoFalse : MonoBehaviour
{
    public float _timer;

    private void Start()
    {
        Invoke("Delay_False", _timer);
    }

    void Delay_False()
    {
        Destroy(gameObject);
    }
}
