using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayLow : MonoBehaviour, IPointerClickHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public BtnManager btn_Scr;
    public GameObject effect;
    public GameObject clone_effect;

    public void OnBeginDrag(PointerEventData eventData)
    {
        GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;
        if (btn_Scr._play_Quiz_Low_Block[0].name == clickedObject.name && btn_Scr._play_Quiz_Low_Block.Count > 0)
        {
            btn_Scr._play_First_Word = true;
        }
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        GameObject effect_Clone = Instantiate(effect);
        clone_effect = effect_Clone;
        clone_effect.transform.position = new Vector3(mousePos.x, mousePos.y, 195);
    }

    public void OnDrag(PointerEventData eventData)
    {
        GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;
        if (clickedObject.GetComponent<QuizData>())
        {
            if (btn_Scr._play_Quiz_Low_Block[0].name != clickedObject.name && btn_Scr._play_First_Word == true && btn_Scr._play_Quiz_Low_Block[0].GetComponent<QuizData>().quiz_Number == clickedObject.GetComponent<QuizData>().quiz_Number)
            {
                btn_Scr._play_Quiz_Low_Block[0].GetComponent<QuizData>()._play_Low_Word[clickedObject.GetComponent<QuizData>().quiz_Bool_Index] = true;
            }
        }
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        clone_effect.transform.position = new Vector3(mousePos.x, mousePos.y, 195);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //effect.SetActive(false);
        if (!btn_Scr._play_Quiz_Low_Block[0].GetComponent<QuizData>()._play_Low_Word.Contains(false))
        {
            FindObjectOfType<AudioManager>().PlaySound("O");
            btn_Scr.Low_Success();
            //Debug.Log("success");
        }
        else
        {
            FindObjectOfType<AudioManager>().PlaySound("X");
            btn_Scr._play_First_Word = false;
            for (int i = 0; i < btn_Scr._play_Quiz_Low_Block[0].GetComponent<QuizData>()._play_Low_Word.Count; i++)
            {
                btn_Scr._play_Quiz_Low_Block[0].GetComponent<QuizData>()._play_Low_Word[i] = false;
            }
            //Debug.Log("fail");
        }
        clone_effect.GetComponent<AutoFalse>().enabled = true;
        clone_effect = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;
        //Debug.Log(clickedObject);
    }
}
