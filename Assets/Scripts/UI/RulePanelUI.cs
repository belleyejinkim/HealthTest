using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the rule panel visibility - shows/hides when player presses R key
/// </summary>
public class RulePanelUI : MonoBehaviour
{
    [Header("Rule Panel Settings")]
    [Tooltip("The main panel GameObject that contains all rule UI elements")]
    [SerializeField] GameObject rulePanel;
    
    [Tooltip("Optional: Text component that displays the rules")]
    [SerializeField] Text ruleText;
    
    [Tooltip("Optional: Image component for the rule panel background")]
    [SerializeField] Image ruleImage;
    
    [Tooltip("Start with rule panel hidden")]
    [SerializeField] bool startHidden = true;
    
    bool isPanelVisible = false;

    void Start()
    {
        Debug.Log("[RulePanelUI] Script started!");
        
        // IMPORTANT: If rulePanel is not assigned, try to find it by name
        if(rulePanel == null)
        {
            // Try to find RulePanel in the scene
            GameObject foundPanel = GameObject.Find("RulePanel");
            if(foundPanel != null)
            {
                rulePanel = foundPanel;
                Debug.Log($"[RulePanelUI] Found RulePanel by name: {rulePanel.name}");
            }
            else
            {
                // If not found and script is on the panel itself, we can't use gameObject
                // because it will be inactive. Warn the user.
                Debug.LogWarning($"[RulePanelUI] Rule Panel not assigned and not found by name. Script is on: {gameObject.name}. Please assign Rule Panel in Inspector or move script to Canvas/Manager GameObject.");
            }
        }
        else
        {
            Debug.Log($"[RulePanelUI] Rule Panel assigned: {rulePanel.name}");
        }
        
        // Initialize panel state
        if(rulePanel != null)
        {
            isPanelVisible = rulePanel.activeSelf;
            Debug.Log($"[RulePanelUI] Initial panel state: {(isPanelVisible ? "visible" : "hidden")}");
            
            // If startHidden is true, hide the panel at start
            if(startHidden)
            {
                rulePanel.SetActive(false);
                isPanelVisible = false;
                Debug.Log("[RulePanelUI] Panel hidden at start (startHidden = true)");
            }
        }
        else
        {
            Debug.LogError("[RulePanelUI] Rule Panel is null after initialization!");
        }
    }

    void Update()
    {
        // Toggle panel visibility when R key is pressed
        // Check if R key is pressed
        if(Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("[RulePanelUI] R key pressed!");
            ToggleRulePanel();
        }
        
        // Safety check: if rulePanel is null, try to find it again
        if(rulePanel == null)
        {
            GameObject foundPanel = GameObject.Find("RulePanel");
            if(foundPanel != null)
            {
                rulePanel = foundPanel;
                Debug.Log($"[RulePanelUI] Re-found RulePanel: {rulePanel.name}");
            }
        }
    }
    
    /// <summary>
    /// Toggles the rule panel visibility on/off
    /// </summary>
    public void ToggleRulePanel()
    {
        Debug.Log("[RulePanelUI] ToggleRulePanel() called");
        
        // If rulePanel is not assigned, use the GameObject this script is attached to
        if(rulePanel == null)
        {
            rulePanel = gameObject;
            Debug.Log($"[RulePanelUI] Rule Panel was null, now using: {gameObject.name}");
        }
        
        if(rulePanel == null)
        {
            Debug.LogError("[RulePanelUI] Rule Panel is still null! Cannot toggle.");
            return;
        }
        
        isPanelVisible = !isPanelVisible;
        rulePanel.SetActive(isPanelVisible);
        
        Debug.Log($"[RulePanelUI] Rule panel {(isPanelVisible ? "shown" : "hidden")} - GameObject: {rulePanel.name}, Active: {rulePanel.activeSelf}");
    }
    
    /// <summary>
    /// Shows the rule panel
    /// </summary>
    public void ShowRulePanel()
    {
        // If rulePanel is not assigned, use the GameObject this script is attached to
        if(rulePanel == null)
        {
            rulePanel = gameObject;
        }
        
        rulePanel.SetActive(true);
        isPanelVisible = true;
    }
    
    /// <summary>
    /// Hides the rule panel
    /// </summary>
    public void HideRulePanel()
    {
        // If rulePanel is not assigned, use the GameObject this script is attached to
        if(rulePanel == null)
        {
            rulePanel = gameObject;
        }
        
        rulePanel.SetActive(false);
        isPanelVisible = false;
    }
    
    /// <summary>
    /// Sets the rule text content (if ruleText is assigned)
    /// </summary>
    public void SetRuleText(string text)
    {
        if(ruleText != null)
        {
            ruleText.text = text;
        }
    }
}

