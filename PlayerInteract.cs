using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
/*
 * Author: James Zheng
 * Date: 9/22/2025
 * Description: File to help Player interact with items and characters, plus an inventory system.
 */

public class PlayerInteract : MonoBehaviour
{
    // Press E to interact and initiate box colliders to items/characters.
    // Also need a checking system to see if player gotten the specific dialouge and unlocks the item.
    // Will need to make a menu option and an inventory slot to see your items and its descriptions.

    public string[] inventory = new string[4];
    public int characters = 5; // Jon: 1, Mabel: 2, Arnold: 3, Vix: 4, Walker: 5.
    private GameObject objectInRange;
    public TextMeshProUGUI interactionPromptText;

    [System.Obsolete]
    void Start()
    {
        if (interactionPromptText == null)
        {
            interactionPromptText = FindObjectOfType<TextMeshProUGUI>();
        }

        if (interactionPromptText != null)
        {
            interactionPromptText.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        if (objectInRange != null && Input.GetKeyDown(KeyCode.E))
        {
            if (objectInRange.CompareTag("Item"))
            {
                string itemName = objectInRange.name;
                AddToInventory(itemName);
                switch (itemName) // Unlocks a dialogue option. After Obtaining the items, display an image. 
                {
                    case "Shredded_Cloth":
                        Debug.Log("Picked up Shredded Cloth. Unlocks Mabel dialogue.");
                        break;
                    case "Knife_Cover":
                        Debug.Log("Picked up Knife Cover. Unlocks Arnold dialogue.");
                        break;
                    case "Letter":
                        Debug.Log("Picked up Letter. Unlocks Vix dialogue.");
                        break;
                    case "Photo":
                        Debug.Log("Picked up Photo. Unlocks Walker dialogue.");
                        break;
                    default:
                        Debug.Log("Picked up unknown item: " + itemName);
                        break;
                }

                Destroy(objectInRange);
                HideInteractionPrompt();
            }
            else if (objectInRange.CompareTag("Character")) // May send to different script for the dialouge itself.
            {
                string charName = objectInRange.name;
                switch (charName)
                {
                    case "Jon":
                        Debug.Log("Interacted with Jon (Dead).");
                        break;
                    case "Mabel":
                        Debug.Log("Interacted with Mabel.");
                        break;
                    case "Arnold":
                        Debug.Log("Interacted with Arnold.");
                        break;
                    case "Vix":
                        Debug.Log("Interacted with Vix.");
                        break;
                    case "Walker":
                        Debug.Log("Interacted with Walker.");
                        break;
                    default:
                        Debug.Log("Interacted with unknown character: " + charName);
                        break;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item") || other.CompareTag("Character"))
        {
            objectInRange = other.gameObject;
            ShowInteractionPrompt("Press E to interact with " + other.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == objectInRange)
        {
            objectInRange = null;
            HideInteractionPrompt();
        }
    }

    private void AddToInventory(string item)
    {
        // Add item if there’s an empty slot
        for (int i = 0; i < inventory.Length; i++)
        {
            if (string.IsNullOrEmpty(inventory[i]))
            {
                inventory[i] = item;
                Debug.Log(item + " added to inventory slot " + i);
                return;
            }
        }

        Debug.Log("Could Not Add Item " + item);
    }

    private void ShowInteractionPrompt(string message)
    {
        if (interactionPromptText != null)
        {
            interactionPromptText.text = message;
            interactionPromptText.gameObject.SetActive(true);
        }
    }

    private void HideInteractionPrompt()
    {
        if (interactionPromptText != null)
        {
            interactionPromptText.gameObject.SetActive(false);
        }
    }
}
