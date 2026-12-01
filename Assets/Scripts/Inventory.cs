using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using NUnit.Framework;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

public class Inventory : MonoBehaviour
{
    public Sprite[] resourceImg = new Sprite[200];//array for resource imgs
    public Resources[] resources;
    
    //crafting menu variables
    bool crafting = false;
    public GameObject craftingMenuUI;
    public HotBarSlot[] hotBar;
    public CraftingSlot[] craftingSlots;

    // Resources
    private int wood = 0;
    private int stone = 1;
    private int gold = 2;
    private int diamond = 3;
    private int emerald = 4;
    private int amethyst = 5;
    private int ruby = 6;
    private int berry = 7;
    private int pineBerry = 8;
    private int deluxeBerry = 9;
    private int wheat = 10;
    private int potato = 11;
    private int carrot = 12;
    private int pumpkin = 13;
    private int melon = 14;
    private int cactus = 15;

    private int woodAxe = 151;
    private int stoneAxe = 152;
    private int goldAxe = 153;
    private int diamondAxe = 154;
    private int emeraldAxe = 155;
    private int amethystAxe = 156;
    private int rubyAxe = 157;
    private int woodSword = 158;
    private int stoneSword = 159;
    private int goldSword = 160;
    private int diamondSword = 161;
    private int emeraldSword = 162;
    private int amethystSword = 163;
    private int rubySword = 164;
    // Start is called before the first frame update
    //Dictionary <Key : Function> call the function directly
    void Start()
    {
        resources = new Resources[200];//Create array for resources
        for (int i = 0; i < resources.Length; i++) {
            resources[i] = new Resources(resourceImg[i]);//Initialize each resource with its image
        }

        //Name each resource
        resources[wood].name = "Wood";
        resources[stone].name = "Stone";
        resources[gold].name = "Gold";
        resources[diamond].name = "Diamond";
        resources[emerald].name = "Emerald";
        resources[amethyst].name = "Amethyst";
        resources[ruby].name = "Ruby";

        //Initialize Crafting Values for each item
        resources[woodAxe].name = "Wood Axe";
        resources[woodAxe].craftingResources.Add(wood, 15);
        resources[stoneAxe].name = "Stone Axe";
        resources[stoneAxe].craftingResources.Add(woodAxe, 1);
        resources[stoneAxe].craftingResources.Add(wood, 45);
        resources[stoneAxe].craftingResources.Add(stone, 25);
        resources[goldAxe].name = "Gold Axe";
        resources[goldAxe].craftingResources.Add(stoneAxe, 1);
        resources[goldAxe].craftingResources.Add(wood, 75);
        resources[goldAxe].craftingResources.Add(stone, 50);
        resources[goldAxe].craftingResources.Add(gold, 30);
        resources[diamondAxe].name = "Diamond Axe";
        resources[diamondAxe].craftingResources.Add(goldAxe, 1);
        resources[diamondAxe].craftingResources.Add(wood, 105);
        resources[diamondAxe].craftingResources.Add(stone, 75);
        resources[diamondAxe].craftingResources.Add(gold, 50);
        resources[diamondAxe].craftingResources.Add(diamond, 25);
        resources[emeraldAxe].name = "Emerald Axe";
        resources[emeraldAxe].craftingResources.Add(diamondAxe, 1);
        resources[emeraldAxe].craftingResources.Add(wood, 135);
        resources[emeraldAxe].craftingResources.Add(stone, 100);
        resources[emeraldAxe].craftingResources.Add(gold, 70);
        resources[emeraldAxe].craftingResources.Add(diamond, 40);
        resources[emeraldAxe].craftingResources.Add(emerald, 25);
        resources[amethystAxe].name = "Amethyst Axe";
        resources[amethystAxe].craftingResources.Add(emeraldAxe, 1);
        resources[amethystAxe].craftingResources.Add(wood, 165);
        resources[amethystAxe].craftingResources.Add(stone, 125);
        resources[amethystAxe].craftingResources.Add(gold, 90);
        resources[amethystAxe].craftingResources.Add(diamond, 55);
        resources[amethystAxe].craftingResources.Add(emerald, 35);
        resources[amethystAxe].craftingResources.Add(amethyst, 25);
        resources[rubyAxe].name = "Ruby Axe";
        resources[rubyAxe].craftingResources.Add(amethystAxe, 1);
        resources[rubyAxe].craftingResources.Add(wood, 195);
        resources[rubyAxe].craftingResources.Add(stone, 150);
        resources[rubyAxe].craftingResources.Add(gold, 110);
        resources[rubyAxe].craftingResources.Add(diamond, 70);
        resources[rubyAxe].craftingResources.Add(emerald, 45);
        resources[rubyAxe].craftingResources.Add(amethyst, 30);
        resources[rubyAxe].craftingResources.Add(ruby, 25);
    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.eKey.wasPressedThisFrame) //Open & Close Crafting Menu when e pressed
        {
            if(crafting) {
                CloseCrafting();
            } else {
                OpenCrafting();
            }
        }
               
    }

    //check if resource is collected
    public (bool, int) CheckCollected(int resource) {
        //return true if collected or there is an empty slot
        if (resources[resource].collected || !hotBar[hotBar.Length - 1].collected) {
            return (true, resources[resource].amount);
        }
        return (false, 0);
    }

    //update resource slot
    public void UpdateResource(int resource, int number) {
        if (!resources[resource].collected) {//if collected update
         for (int i = 0; i < hotBar.Length; i++) {//checks slots till one is empty

                if (!hotBar[i].collected) {//if slot isn't being used
                    resources[resource].collected = true;
                    hotBar[i].collected = true;//slot now used
                    hotBar[i].resource = resource;//record which resource is in slot
                    resources[resource].slotNumber = i;//give resource slot number
                    hotBar[i].img.enabled = true;//activate slot image
                    hotBar[i].img.sprite = resources[resource].sprite;//update slots image to resource image
                    break;
                }

            }
        }   
        if (resources[resource].collected) 
        { //updates amount of resource
            resources[resource].amount += number;
            //update slot to show amount of resource
            hotBar[resources[resource].slotNumber].slotText.text = resources[resource].amount.ToString();
        }

        if (resources[resource].amount <= 0) {//Reset Slot if ran out of resource
            int slotN = resources[resource].slotNumber;
            resources[resource].collected = false;
            resources[resource].amount = 0;
            hotBar[slotN].collected = false;
            hotBar[slotN].slotText.text = "";
            hotBar[slotN].img.sprite = null;
            hotBar[slotN].img.enabled = false;
        }

    }

    public void OpenCrafting() {
        crafting = true;
        craftingMenuUI.SetActive(true);
        Time.timeScale = 0f;

        int[] recipes = RecipeCheck();
        //open crafting menu
        for (int i = 0; i < 32; i++)
        {
            if (recipes[i] != 0) {//Valid recipe -> Assign to slot
                craftingSlots[i].resource = recipes[i];
                craftingSlots[i].img.enabled = true;
                craftingSlots[i].img.sprite = resources[recipes[i]].sprite;
                craftingSlots[i].slotText.text = resources[recipes[i]].name;
                string textString = "";
                foreach (KeyValuePair<int, int> pair in resources[recipes[i]].craftingResources)
                {
                    textString += resources[pair.Key].name + ": " + pair.Value + "\n";
                }
                craftingSlots[i].amountText.text = textString;
            } else {//No valid recipe -> Clear slot
                craftingSlots[i].resource = 0;
                craftingSlots[i].img.enabled = false;
                craftingSlots[i].img.sprite = null;
                craftingSlots[i].slotText.text = "";
                craftingSlots[i].amountText.text = "";
            }
            craftingSlots[i].amountText.enabled = false;
        }
    }
    public void CloseCrafting() {
        crafting = false;
        Time.timeScale = 1f;
        craftingMenuUI.SetActive(false);
        //close crafting menu
    }

    public int[] RecipeCheck() { //check if player has enough resources to craft item
        int[] availableRecipes = new int[32];
        int recipeCount = 0;
        bool craftable = false;

        //for (int i = 151; i <= resources.Length; i++)//Go through all craftable resources until end or break
        for (int i = 151; i <= 155; i++)
        {
            foreach (KeyValuePair<int, int> pair in resources[i].craftingResources)
            {
                if (resources[pair.Key].amount >= pair.Value) {//Check each resource needed to craft
                    craftable = true;
                } else
                {
                    craftable = false;
                    break;//end loop if don't have enough resources
                }
            }
            if (craftable)
            {
                availableRecipes[recipeCount] = i;
                recipeCount ++;
                if (recipeCount >= 32)
                {
                    break;
                }
            } 
        }
        
        while (recipeCount < 32) {//Fill rest of array with 0s
            availableRecipes[recipeCount] = 0;
            recipeCount++;
        }
       
        return availableRecipes;
    }

    public void CraftItem(int slot) {//Called on button press and gives which slot is pressed
        //Debug.Log("CraftItem Function called");
        int item = craftingSlots[slot].resource;//item being crafted
        if (!hotBar[hotBar.Length - 1].collected || resources[item].collected) {//Space to collect or already collected
            foreach (KeyValuePair<int, int> pair in resources[item].craftingResources)
            {
                UpdateResource(pair.Key, -pair.Value);
            }
            UpdateResource(item, 1);
            CloseCrafting();
        } else {
            //Debug.Log("Not enough space to collect item");
        }
    }

}

[System.Serializable]
public class Resources
{
    public bool collected;
    public int amount;
    public string name;
    public int slotNumber;
    public Sprite sprite;
    public Dictionary<int, int> craftingResources = new Dictionary<int, int>();
    
    public Resources(Sprite resourceImg)
    {
        amount = 0;
        name = "";
        collected = false;
        slotNumber = -1;
        sprite = resourceImg;
    }
}