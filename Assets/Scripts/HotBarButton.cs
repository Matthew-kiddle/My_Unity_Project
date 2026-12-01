using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotBarButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public int slotNumber;
    public Inventory inventoryScript;
    public Button dropButton;
    //private TMP_Text buttonText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //buttonText.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //buttonText.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventoryScript.hotBar[slotNumber].resource >= 0)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                // Left click
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                // Right click
                dropButton.gameObject.SetActive(true);
            }
        }
    }

}
