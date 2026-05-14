using System;
using System.IO;
using UnityEngine;

public class Setting : MonoBehaviour
{
    string[] stringArray;

    public int screenW;
    public int screenH;
    public bool fullScreen;
    public bool cursorVisiable;
    public float playTime;
    public float backTime;
    public float touchTime;

    void Awake()
    {
        if (File.Exists("Setting.txt"))
        {
            FileStream file = new FileStream("Setting.txt", FileMode.Open, FileAccess.Read);

            StreamReader theReader = new StreamReader(file);

            using (theReader)
            {
                stringArray = theReader.ReadToEnd().Split('\n');

                screenW = int.Parse(stringArray[0].Split('=')[1].Trim());
                screenH = int.Parse(stringArray[1].Split('=')[1].Trim());
                fullScreen = bool.Parse(stringArray[2].Split('=')[1].Trim());
                cursorVisiable = bool.Parse(stringArray[3].Split('=')[1].Trim());
                playTime = float.Parse(stringArray[4].Split('=')[1].Trim());
                backTime = float.Parse(stringArray[5].Split('=')[1].Trim());
                touchTime = float.Parse(stringArray[6].Split('=')[1].Trim());

                theReader.Close();
            }
            file.Close();

            Screen.SetResolution(screenW, screenH, fullScreen);
            Cursor.visible = cursorVisiable;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Cursor.visible)
            {
                Cursor.visible = false;
                cursorVisiable = false;
            }
            else
            {
                Cursor.visible = true;
                cursorVisiable = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}
