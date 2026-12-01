using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class CraftingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{

    private TMP_Text buttonText;
    public int slotNumber;
    public Inventory inventoryScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        buttonText = GetComponentInChildren<TMP_Text>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventoryScript.craftingSlots[slotNumber].resource > 0)
        {
            inventoryScript.CraftItem(slotNumber);
        }
    }

}
