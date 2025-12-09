using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple script that updates a <see cref="Slider"/> with the average health of all artifacts
/// </summary>
public class ArtifactHealthUI : MonoBehaviour
{
    Slider slider;
    List<Artifact> artifacts = new List<Artifact>();
    int previousHealth = -1;
    int maxHealth = 100; // Default, will be set from artifacts

    void Start()
    {
        slider = GetComponent<Slider>();
        
        // Find all artifacts in the scene
        FindAllArtifacts();
        
        if(artifacts.Count > 0)
        {
            // Calculate average max health
            int totalMaxHealth = 0;
            foreach(Artifact artifact in artifacts)
            {
                if(artifact != null)
                {
                    totalMaxHealth += artifact.maxHealth;
                }
            }
            maxHealth = totalMaxHealth / artifacts.Count;
            slider.maxValue = maxHealth;
            
            // Initialize with current average health
            int currentAvgHealth = CalculateAverageHealth();
            previousHealth = currentAvgHealth;
            slider.value = currentAvgHealth;
            
            Debug.Log($"[ArtifactHealthUI] Found {artifacts.Count} artifacts. Max health: {maxHealth}");
        }
        else
        {
            Debug.LogError("[ArtifactHealthUI] No artifacts found in the scene!");
        }
    }

    void FindAllArtifacts()
    {
        artifacts.Clear();
        
        // Method 1: Find all GameObjects with "Artifact" tag
        GameObject[] artifactObjs = GameObject.FindGameObjectsWithTag("Artifact");
        foreach(GameObject obj in artifactObjs)
        {
            Artifact artifact = obj.GetComponent<Artifact>();
            if(artifact != null && !artifacts.Contains(artifact))
            {
                artifacts.Add(artifact);
            }
        }
        
        // Method 2: Find all Artifact components directly (more reliable)
        Artifact[] allArtifacts = FindObjectsOfType<Artifact>();
        foreach(Artifact artifact in allArtifacts)
        {
            if(artifact != null && !artifacts.Contains(artifact))
            {
                artifacts.Add(artifact);
            }
        }
        
        Debug.Log($"[ArtifactHealthUI] Found {artifacts.Count} artifacts in the scene");
    }

    int CalculateAverageHealth()
    {
        if(artifacts.Count == 0)
            return 0;
            
        int totalHealth = 0;
        int validArtifacts = 0;
        string healthDetails = "";
        
        foreach(Artifact artifact in artifacts)
        {
            if(artifact != null)
            {
                totalHealth += artifact.health;
                validArtifacts++;
                healthDetails += $"{artifact.gameObject.name}:{artifact.health} ";
            }
        }
        
        int avgHealth = validArtifacts > 0 ? totalHealth / validArtifacts : 0;
        
        // Debug: Show individual artifact healths
        if(Mathf.Abs(avgHealth - previousHealth) > 0)
        {
            Debug.Log($"[ArtifactHealthUI] Individual healths: {healthDetails}→ Average: {avgHealth}");
        }
        
        return avgHealth;
    }

    void Update()
    {
        if(slider == null || artifacts.Count == 0)
            return;
            
        int currentAvgHealth = CalculateAverageHealth();
        
        // Always update slider to ensure it's in sync (even if value didn't change)
        slider.value = currentAvgHealth;
        
        // Only log when health actually changed
        if(currentAvgHealth != previousHealth)
        {
            // Debug log when health changes
            int healthChange = currentAvgHealth - previousHealth;
            if(Mathf.Abs(healthChange) > 0)
            {
                // Show detailed breakdown
                string breakdown = "";
                foreach(Artifact artifact in artifacts)
                {
                    if(artifact != null)
                    {
                        breakdown += $"{artifact.gameObject.name}:{artifact.health} ";
                    }
                }
                Debug.Log($"[ArtifactHealthUI] Average health changed: {previousHealth} -> {currentAvgHealth} (change: {healthChange:+0;-0}) | Breakdown: {breakdown}");
            }
            
            previousHealth = currentAvgHealth;
        }
    }
}
