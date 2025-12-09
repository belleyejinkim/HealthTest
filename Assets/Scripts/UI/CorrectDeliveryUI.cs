using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays choi.png image when correct fruit delivery happens
/// Shows for 2 seconds then hides automatically
/// </summary>
public class CorrectDeliveryUI : MonoBehaviour
{
    [SerializeField] Image deliveryImage;
    [SerializeField] float displayDuration = 2f;
    
    Coroutine hideCoroutine;
    
    void Start()
    {
        // Start with UI hidden
        if (deliveryImage != null)
        {
            deliveryImage.gameObject.SetActive(false);
        }
    }
    
    /// <summary>
    /// Shows the correct delivery image for displayDuration seconds
    /// </summary>
    public void ShowCorrectDelivery()
    {
        if (deliveryImage == null)
        {
            Debug.LogWarning("CorrectDeliveryUI: deliveryImage is not assigned!");
            return;
        }
        
        // Show the image
        deliveryImage.gameObject.SetActive(true);
        
        // Stop any existing hide coroutine
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }
        
        // Hide after displayDuration seconds
        hideCoroutine = StartCoroutine(HideAfterDelay());
    }
    
    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        
        // Hide the image
        if (deliveryImage != null)
        {
            deliveryImage.gameObject.SetActive(false);
        }
    }
}

