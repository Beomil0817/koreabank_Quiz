using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToHome : MonoBehaviour
{
    public BtnManager clickStart;
    public bool firstSceneFlag = true;
    public float t = 0;
    public Setting settingScript;
    public float backTime;

    private void Start()
    {
        backTime = settingScript.touchTime;
    }

    private void Update()
    {
        firstSceneFlag = clickStart.first_Scene;

        if (!firstSceneFlag)
        {
            t += Time.deltaTime;

            if (Input.touchCount > 0 || Input.GetMouseButtonDown(0))
            {
                t = 0;
            }

            if (t > backTime)
            {
                t = 0;
                SceneManager.LoadScene(0);
            }
        }
    }
}
