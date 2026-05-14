using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BtnManager : MonoBehaviour
{
    public VODManager vod_Scr;
    public Setting set_Scr;
    public bool first_Scene = true;

    public GameObject success_Effect;

    public GameObject _main_UI;
    
    public GameObject _select_UI;
    public GameObject[] _select_ON;
    public GameObject[] _select_OFF;
    public GameObject _select_NextBtn;
    public int _select_Num;

    public GameObject _info_UI;

    public GameObject _play_UI;
    public GameObject[] _play_Select_Quiz;
    public GameObject[] _play_Answer_Box;
    public bool _play_First_Word = false;
    public List<GameObject> _play_Quiz_Low_Block;
    public int _play_Quiz_Low_Hint;
    public List<GameObject> _play_Quiz_Middle_Block;
    public int _play_Quiz_Middle_Hint;
    public List<GameObject> _play_Quiz_High_Block;
    public int _play_Quiz_High_Hint;
    public Text _play_Quiz_Info;
    public Text _play_Quiz_CountText;
    public int _play_Quiz_Index;
    public int _play_Quiz_SuccessCount;
    public Text _play_Quiz_SuccessCountText;
    public bool _play_Check = false;
    public Text _play_Quiz_Hint_Count;
    public GameObject _play_Quiz_Hint_Low;
    public GameObject _play_Quiz_Hint_Middle;
    public GameObject _play_Quiz_Hint_High;
    public Button _play_HIntBtn;
    public float _play_Timer;
    public Image _play_Timerbar;

    public GameObject _ending_UI;
    public Text _ending_Score;
    public GameObject _ending_Effect;
    public bool _ending_Check = false;
    public float _ending_Timer;

    private void Update()
    {
        if (_play_Check)
        {
            _play_Timer += Time.deltaTime / set_Scr.playTime;
            _play_Timerbar.fillAmount = 1 - _play_Timer;
        }

        if (_play_Timerbar.fillAmount <= 0)
        {
            if (_play_Check)
            {
                Ending();
                _play_Check = false;
            }
        }

        if (_ending_Check)
        {
            _ending_Timer += Time.deltaTime;
            if (_ending_Timer > set_Scr.backTime)
            {
                ReturnHome();
            }
        }
    }

    public void Start_Btn()
    {
        FindObjectOfType<AudioManager>().PlaySound("Btn");
        first_Scene = false;
        vod_Scr.PlayVOD(1);
        _select_UI.SetActive(true);
        _main_UI.SetActive(false);
    }

    public void Select_Btn(int num)
    {
        FindObjectOfType<AudioManager>().PlaySound("Select");
        for (int i = 0; i < _select_ON.Length; i++)
        {
            _select_OFF[i].SetActive(true);
            _select_ON[i].SetActive(false);
            _play_Select_Quiz[i].SetActive(false);
        }
        for (int i = 0; i < _play_Answer_Box.Length; i++)
        {
            _play_Answer_Box[i].SetActive(false);
        }
        _select_ON[num].SetActive(true);
        _select_OFF[num].SetActive(false);
        _play_Select_Quiz[num].SetActive(true);
        switch (num)
        {
            case 0:
                _play_Quiz_Hint_Count.text = _play_Quiz_Low_Hint.ToString();
                _play_Quiz_Info.text = _play_Quiz_Low_Block[0].GetComponent<QuizData>().quiz_Text;
                if (_play_Quiz_Low_Block[0].name.Length == 2)
                {
                    _play_Answer_Box[0].SetActive(true);
                }
                if (_play_Quiz_Low_Block[0].name.Length == 4)
                {
                    _play_Answer_Box[1].SetActive(true);
                }
                if (_play_Quiz_Low_Block[0].name.Length == 5)
                {
                    _play_Answer_Box[2].SetActive(true);
                }
                if (_play_Quiz_Low_Block[0].name.Length == 6)
                {
                    _play_Answer_Box[3].SetActive(true);
                }
                break;

            case 1:
                _play_Quiz_Hint_Count.text = _play_Quiz_Middle_Hint.ToString();
                _play_Quiz_Info.text = _play_Quiz_Middle_Block[0].GetComponent<QuizData>().quiz_Text;
                if (_play_Quiz_Middle_Block[0].name.Length == 2)
                {
                    _play_Answer_Box[0].SetActive(true);
                }
                if (_play_Quiz_Middle_Block[0].name.Length == 4)
                {
                    _play_Answer_Box[1].SetActive(true);
                }
                if (_play_Quiz_Middle_Block[0].name.Length == 5)
                {
                    _play_Answer_Box[2].SetActive(true);
                }
                if (_play_Quiz_Middle_Block[0].name.Length == 6)
                {
                    _play_Answer_Box[3].SetActive(true);
                }
                break;

            case 2:
                _play_Quiz_Hint_Count.text = _play_Quiz_High_Hint.ToString();
                _play_Quiz_Info.text = _play_Quiz_High_Block[0].GetComponent<QuizData>().quiz_Text;
                if (_play_Quiz_High_Block[0].name.Length == 2)
                {
                    _play_Answer_Box[0].SetActive(true);
                }
                if (_play_Quiz_High_Block[0].name.Length == 4)
                {
                    _play_Answer_Box[1].SetActive(true);
                }
                if (_play_Quiz_High_Block[0].name.Length == 5)
                {
                    _play_Answer_Box[2].SetActive(true);
                }
                if (_play_Quiz_High_Block[0].name.Length == 6)
                {
                    _play_Answer_Box[3].SetActive(true);
                }
                break;
        }
        _select_Num = num;
        _select_NextBtn.SetActive(true);
    }

    public void Select_NextBtn()
    {
        FindObjectOfType<AudioManager>().PlaySound("Btn");
        vod_Scr.PlayVOD(1);
        vod_Scr.LoadingPlayer.Control.Play();
        _info_UI.SetActive(true);
        _select_UI.SetActive(false);
    }

    public void Info_NextBtn()
    {
        FindObjectOfType<AudioManager>().PlaySound("Btn");
        vod_Scr.PlayingPlayer.Control.Rewind();
        vod_Scr.PlayingPlayer.Control.Stop();
        _play_Check = true;
        _play_UI.SetActive(true);
        _info_UI.SetActive(false);
    }

    public void Play_HintBtn()
    {
        FindObjectOfType<AudioManager>().PlaySound("Btn");
        switch (_select_Num)
        {
            case 0:
                _play_Quiz_Low_Hint--;
                _play_Quiz_Hint_Count.text = _play_Quiz_Low_Hint.ToString();
                _play_HIntBtn.interactable = false;
                _play_Quiz_Hint_Low.SetActive(true);
                _play_Quiz_Hint_Low.transform.localPosition = _play_Quiz_Low_Block[0].transform.localPosition;

                break;

            case 1:
                _play_Quiz_Middle_Hint--;
                _play_Quiz_Hint_Count.text = _play_Quiz_Middle_Hint.ToString();
                _play_HIntBtn.interactable = false;
                _play_Quiz_Hint_Middle.SetActive(true);
                _play_Quiz_Hint_Middle.transform.localPosition = _play_Quiz_Middle_Block[0].transform.localPosition;
                break;

            case 2:
                _play_Quiz_High_Hint--;
                _play_Quiz_Hint_Count.text = _play_Quiz_High_Hint.ToString();
                _play_HIntBtn.interactable = false;
                _play_Quiz_Hint_High.SetActive(true);
                _play_Quiz_Hint_High.transform.localPosition = _play_Quiz_High_Block[0].transform.localPosition;
                break;
        }
    }

    public void Low_Success()
    {
        _play_HIntBtn.interactable = false;
        _play_Quiz_Hint_Low.SetActive(false);
        _play_Quiz_SuccessCount++;
        _play_Quiz_SuccessCountText.text = _play_Quiz_SuccessCount.ToString("00");
        _play_Select_Quiz[0].GetComponent<PlayLow>().enabled = false;
        if (_play_Quiz_Low_Block[0].name.Length == 2)
        {
            _play_Answer_Box[0].transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Low_Block[0].name;
        }
        if (_play_Quiz_Low_Block[0].name.Length == 4)
        {
            _play_Answer_Box[1].transform.GetChild(4).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Low_Block[0].name;
        }
        if (_play_Quiz_Low_Block[0].name.Length == 5)
        {
            _play_Answer_Box[2].transform.GetChild(5).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Low_Block[0].name;
        }
        if (_play_Quiz_Low_Block[0].name.Length == 6)
        {
            _play_Answer_Box[3].transform.GetChild(6).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Low_Block[0].name;
        }
        for (int i = 0; i < _play_Quiz_Low_Block[0].GetComponent<QuizData>().blocks.Length; i++)
        {
            _play_Quiz_Low_Block[0].GetComponent<QuizData>().blocks[i].color = _play_Quiz_Low_Block[0].GetComponent<QuizData>()._play_Low_Color;
            GameObject effect_Clone = Instantiate(success_Effect, _play_Quiz_Low_Block[0].GetComponent<QuizData>().blocks[i].transform);
        }

        if (_play_Quiz_SuccessCount == 10)
        {
            _play_Check = false;
        }

        Invoke("Delay_Next_Quiz", 2);
    }

    void Delay_Next_Quiz()
    {
        _play_Quiz_Low_Block.RemoveAt(0);
        _play_First_Word = false;
        if (_play_Quiz_Low_Block.Count != 0)
        {
            switch (_select_Num)
            {
                case 0:
                    if (_play_Quiz_Low_Hint > 0)
                    {
                        _play_HIntBtn.interactable = true;
                    }
                    break;
            }
            _play_Quiz_Index++;
            _play_Quiz_CountText.text = _play_Quiz_Index.ToString("00");
            _play_Quiz_Info.text = _play_Quiz_Low_Block[0].GetComponent<QuizData>().quiz_Text;
            for (int i = 0; i < _play_Answer_Box.Length; i++)
            {
                _play_Answer_Box[i].SetActive(false);
            }
            if (_play_Quiz_Low_Block[0].name.Length == 2)
            {
                _play_Answer_Box[0].SetActive(true);
                _play_Answer_Box[0].transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_Low_Block[0].name.Length == 4)
            {
                _play_Answer_Box[1].SetActive(true);
                _play_Answer_Box[1].transform.GetChild(4).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_Low_Block[0].name.Length == 5)
            {
                _play_Answer_Box[2].SetActive(true);
                _play_Answer_Box[2].transform.GetChild(5).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_Low_Block[0].name.Length == 6)
            {
                _play_Answer_Box[3].SetActive(true);
                _play_Answer_Box[3].transform.GetChild(6).gameObject.GetComponent<TMP_Text>().text = "";
            }
            _play_Select_Quiz[0].GetComponent<PlayLow>().enabled = true;
        }
        else
        {
            Ending();
        }
    }

    void Ending()
    {
        _ending_Check = true;
        _ending_Score.text = _play_Quiz_SuccessCount.ToString("00");
        if (_play_Quiz_SuccessCount >= 9)
        {
            _ending_Effect.SetActive(true);
            vod_Scr.PlayVOD(2);
            vod_Scr.LoadingPlayer.Control.Play();
        }
        if (_play_Quiz_SuccessCount <= 8 && _play_Quiz_SuccessCount >= 5)
        {
            vod_Scr.PlayVOD(3);
            vod_Scr.LoadingPlayer.Control.Play();
        }
        if (_play_Quiz_SuccessCount <= 4)
        {
            vod_Scr.PlayVOD(4);
            vod_Scr.LoadingPlayer.Control.Play();
        }
        Invoke("Delay_Ending_UI", 0.2f);
    }

    void Delay_Ending_UI()
    {
        _ending_UI.SetActive(true);
        _play_UI.SetActive(false);
    }

    public void ReturnHome()
    {
        SceneManager.LoadScene(0);
    }

    public void ReturnHomeBtn()
    {
        FindObjectOfType<AudioManager>().PlaySound("Home");
        SceneManager.LoadScene(0);
    }

    public void Middle_Success()
    {
        _play_HIntBtn.interactable = false;
        _play_Quiz_Hint_Middle.SetActive(false);
        _play_Quiz_SuccessCount++;
        _play_Quiz_SuccessCountText.text = _play_Quiz_SuccessCount.ToString("00");
        _play_Select_Quiz[1].GetComponent<PlayMiddle>().enabled = false;
        if (_play_Quiz_Middle_Block[0].name.Length == 2)
        {
            _play_Answer_Box[0].transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Middle_Block[0].name;
        }
        if (_play_Quiz_Middle_Block[0].name.Length == 4)
        {
            _play_Answer_Box[1].transform.GetChild(4).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Middle_Block[0].name;
        }
        if (_play_Quiz_Middle_Block[0].name.Length == 5)
        {
            _play_Answer_Box[2].transform.GetChild(5).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Middle_Block[0].name;
        }
        if (_play_Quiz_Middle_Block[0].name.Length == 6)
        {
            _play_Answer_Box[3].transform.GetChild(6).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_Middle_Block[0].name;
        }
        for (int i = 0; i < _play_Quiz_Middle_Block[0].GetComponent<QuizData>().blocks.Length; i++)
        {
            _play_Quiz_Middle_Block[0].GetComponent<QuizData>().blocks[i].color = _play_Quiz_Middle_Block[0].GetComponent<QuizData>()._play_Low_Color;
            GameObject effect_Clone = Instantiate(success_Effect, _play_Quiz_Middle_Block[0].GetComponent<QuizData>().blocks[i].transform);
        }

        if (_play_Quiz_SuccessCount == 10)
        {
            _play_Check = false;
        }

        Invoke("Delay_Next_Quiz_MIddle", 2);
    }

    void Delay_Next_Quiz_MIddle()
    {
        _play_Quiz_Middle_Block.RemoveAt(0);
        _play_First_Word = false;
        if (_play_Quiz_Middle_Block.Count != 0)
        {
            switch (_select_Num)
            {
                case 1:
                    if (_play_Quiz_Middle_Hint > 0)
                    {
                        _play_HIntBtn.interactable = true;
                    }
                    break;
            }
            _play_Quiz_Index++;
            _play_Quiz_CountText.text = _play_Quiz_Index.ToString("00");
            _play_Quiz_Info.text = _play_Quiz_Middle_Block[0].GetComponent<QuizData>().quiz_Text;
            for (int i = 0; i < _play_Answer_Box.Length; i++)
            {
                _play_Answer_Box[i].SetActive(false);
            }
            if (_play_Quiz_Middle_Block[0].name.Length == 2)
            {
                _play_Answer_Box[0].SetActive(true);
                _play_Answer_Box[0].transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_Middle_Block[0].name.Length == 4)
            {
                _play_Answer_Box[1].SetActive(true);
                _play_Answer_Box[1].transform.GetChild(4).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_Middle_Block[0].name.Length == 5)
            {
                _play_Answer_Box[2].SetActive(true);
                _play_Answer_Box[2].transform.GetChild(5).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_Middle_Block[0].name.Length == 6)
            {
                _play_Answer_Box[3].SetActive(true);
                _play_Answer_Box[3].transform.GetChild(6).gameObject.GetComponent<TMP_Text>().text = "";
            }
            _play_Select_Quiz[1].GetComponent<PlayMiddle>().enabled = true;
        }
        else
        {
            Ending();
        }
    }

    public void High_Success()
    {
        _play_HIntBtn.interactable = false;
        _play_Quiz_Hint_High.SetActive(false);
        _play_Quiz_SuccessCount++;
        _play_Quiz_SuccessCountText.text = _play_Quiz_SuccessCount.ToString("00");
        _play_Select_Quiz[2].GetComponent<PlayHigh>().enabled = false;
        if (_play_Quiz_High_Block[0].name.Length == 2)
        {
            _play_Answer_Box[0].transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_High_Block[0].name;
        }
        if (_play_Quiz_High_Block[0].name.Length == 4)
        {
            _play_Answer_Box[1].transform.GetChild(4).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_High_Block[0].name;
        }
        if (_play_Quiz_High_Block[0].name.Length == 5)
        {
            _play_Answer_Box[2].transform.GetChild(5).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_High_Block[0].name;
        }
        if (_play_Quiz_High_Block[0].name.Length == 6)
        {
            _play_Answer_Box[3].transform.GetChild(6).gameObject.GetComponent<TMP_Text>().text = _play_Quiz_High_Block[0].name;
        }
        for (int i = 0; i < _play_Quiz_High_Block[0].GetComponent<QuizData>().blocks.Length; i++)
        {
            _play_Quiz_High_Block[0].GetComponent<QuizData>().blocks[i].color = _play_Quiz_High_Block[0].GetComponent<QuizData>()._play_Low_Color;
            GameObject effect_Clone = Instantiate(success_Effect, _play_Quiz_High_Block[0].GetComponent<QuizData>().blocks[i].transform);
        }

        if (_play_Quiz_SuccessCount == 10)
        {
            _play_Check = false;
        }

        Invoke("Delay_Next_Quiz_High", 2);
    }

    void Delay_Next_Quiz_High()
    {
        _play_Quiz_High_Block.RemoveAt(0);
        _play_First_Word = false;
        if (_play_Quiz_High_Block.Count != 0)
        {
            switch (_select_Num)
            {
                case 2:
                    if (_play_Quiz_High_Hint > 0)
                    {
                        _play_HIntBtn.interactable = true;
                    }
                    break;
            }
            _play_Quiz_Index++;
            _play_Quiz_CountText.text = _play_Quiz_Index.ToString("00");
            _play_Quiz_Info.text = _play_Quiz_High_Block[0].GetComponent<QuizData>().quiz_Text;
            for (int i = 0; i < _play_Answer_Box.Length; i++)
            {
                _play_Answer_Box[i].SetActive(false);
            }
            if (_play_Quiz_High_Block[0].name.Length == 2)
            {
                _play_Answer_Box[0].SetActive(true);
                _play_Answer_Box[0].transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_High_Block[0].name.Length == 4)
            {
                _play_Answer_Box[1].SetActive(true);
                _play_Answer_Box[1].transform.GetChild(4).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_High_Block[0].name.Length == 5)
            {
                _play_Answer_Box[2].SetActive(true);
                _play_Answer_Box[2].transform.GetChild(5).gameObject.GetComponent<TMP_Text>().text = "";
            }
            if (_play_Quiz_High_Block[0].name.Length == 6)
            {
                _play_Answer_Box[3].SetActive(true);
                _play_Answer_Box[3].transform.GetChild(6).gameObject.GetComponent<TMP_Text>().text = "";
            }
            _play_Select_Quiz[2].GetComponent<PlayHigh>().enabled = true;
        }
        else
        {
            Ending();
        }
    }
}
