using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Holds and manages the information about the Artifact's health and provides functions to damage and restore it's health.
/// </summary>
public class Artifact : MonoBehaviour
{
    public int health;
    public int maxHealth;

    public int bleed;
    
    [Header("Fruit Category Matching")]
    [Tooltip("The types of fruits this artifact accepts. Only matching fruits will restore health.")]
    public BushVariant[] acceptedFruitTypes = new BushVariant[] { BushVariant.Green };
    
    [System.Obsolete("Use acceptedFruitTypes instead")]
    public BushVariant requiredFruitType
    {
        get { return acceptedFruitTypes != null && acceptedFruitTypes.Length > 0 ? acceptedFruitTypes[0] : BushVariant.Green; }
        set { 
            if(acceptedFruitTypes == null || acceptedFruitTypes.Length == 0)
                acceptedFruitTypes = new BushVariant[] { value };
            else
                acceptedFruitTypes[0] = value;
        }
    }
    
    AudioSource audioSource;
    AudioSource wrongFruitAudioSource; // For wrong fruit sound
    float timer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        
        // Create a separate audio source for wrong fruit feedback (optional)
        if(wrongFruitAudioSource == null)
        {
            wrongFruitAudioSource = gameObject.AddComponent<AudioSource>();
            wrongFruitAudioSource.playOnAwake = false;
            wrongFruitAudioSource.loop = false;
        }
        
        health = maxHealth;
        timer = Time.time + 1;
    }

    void Update()
    {
        if(Time.time > timer)
        {
            int healthBefore = health;
            health -= bleed;
            if(health < 0)
            {
                health = 0;
            }
            timer = Time.time + 1;
            
            // Debug bleed every 5 seconds to avoid spam
            if(Time.time % 5f < 0.1f)
            {
                Debug.Log($"[Artifact] Bleed: {healthBefore} - {bleed} = {health} (bleed rate: {bleed}/sec)");
            }
        }

        if(health <= 0)
        {
            health = 0;
        }
    }
    public void Damage(int amount)
    {
        health -= amount;
    }
    
    /// <summary>
    /// Delivers fruits from player backpack to restore artifact health.
    /// Called manually by PlayerHarvest when player presses E/Space near artifact.
    /// Each fruit restores 2 health points ONLY if the fruit type matches the artifact's required type.
    /// </summary>
    public void DeliverFruits(PlayerBackpack backpack)
    {
        if(backpack != null && backpack.current > 0)
        {
            // Get fruit type before taking fruits
            BushVariant? fruitType = backpack.currentFruitType;
            int fruitAmount = backpack.TakeFruits();
            
            // Check if fruit type matches any of the artifact's accepted types
            bool isAcceptedType = fruitType.HasValue && IsFruitTypeAccepted(fruitType.Value);
            if(isAcceptedType)
            {
                // CORRECT FRUIT TYPE - Give health points
                int healthBefore = health;
                int healthToAdd = fruitAmount * 2; // Each fruit gives 2 health points
                if(audioSource != null)
                    audioSource.Play();
                health += healthToAdd;
                if(health > maxHealth)
                {
                    health = maxHealth;
                }
                string acceptedTypesStr = GetAcceptedTypesString();
                Debug.Log($"[Artifact] ✅ CORRECT! Delivered {fruitAmount} {fruitType.Value} fruits to artifact (accepts: {acceptedTypesStr}). Health: {healthBefore} + {healthToAdd} = {health}");
            }
            else
            {
                // WRONG FRUIT TYPE - Penalty: Lose 2 health per fruit
                string fruitTypeStr = fruitType.HasValue ? fruitType.Value.ToString() : "Unknown";
                string acceptedTypesStr = GetAcceptedTypesString();
                int healthBefore = health;
                int healthPenalty = fruitAmount * 2; // Lose 2 health per wrong fruit
                health -= healthPenalty;
                if(health < 0)
                {
                    health = 0;
                }
                Debug.Log($"[Artifact] ❌ WRONG! Delivered {fruitAmount} {fruitTypeStr} fruits to artifact (accepts: {acceptedTypesStr}). Health: {healthBefore} - {healthPenalty} = {health} (PENALTY!)");
                
                // Optional: Play wrong fruit sound if you have one
                // if(wrongFruitAudioSource != null && wrongFruitClip != null)
                //     wrongFruitAudioSource.PlayOneShot(wrongFruitClip);
            }
        }
    }
    
    /// <summary>
    /// Delivers a specific amount of fruits with a specific type to restore artifact health.
    /// Used when distributing fruits to multiple artifacts.
    /// Each fruit restores 2 health points ONLY if the fruit type matches the artifact's required type.
    /// </summary>
    public void DeliverFruits(int fruitAmount, BushVariant fruitType)
    {
        if(fruitAmount > 0)
        {
            // Special handling for Green (0) and Purple (6) - ALWAYS wrong, always penalty
            if(fruitType == BushVariant.Green || fruitType == BushVariant.Purple)
            {
                // ALWAYS WRONG - Penalty: Lose 2 health per fruit
                int healthBefore = health;
                int healthPenalty = fruitAmount * 2; // Lose 2 health per wrong fruit
                health -= healthPenalty;
                if(health < 0)
                {
                    health = 0;
                }
                Debug.Log($"[Artifact] ❌ ALWAYS WRONG! {fruitType} fruits are never accepted. Delivered {fruitAmount} {fruitType} fruits to {gameObject.name}. Health: {healthBefore} - {healthPenalty} = {health} (PENALTY!)");
                return;
            }
            
            // Check if fruit type matches this specific artifact based on rules
            bool isAcceptedType = IsFruitTypeAccepted(fruitType);
            if(isAcceptedType)
            {
                // CORRECT FRUIT TYPE - Give health points
                int healthBefore = health;
                int healthToAdd = fruitAmount * 2; // Each fruit gives 2 health points
                if(audioSource != null)
                    audioSource.Play();
                health += healthToAdd;
                if(health > maxHealth)
                {
                    health = maxHealth;
                }
                Debug.Log($"[Artifact] ✅ CORRECT! Delivered {fruitAmount} {fruitType} fruits to {gameObject.name}. Health: {healthBefore} + {healthToAdd} = {health} (max: {maxHealth}, bleed: {bleed}/sec)");
                
                // Force UI update by logging individual artifact health
                Debug.Log($"[Artifact] {gameObject.name} health is now: {health}/{maxHealth}");
            }
            else
            {
                // WRONG FRUIT TYPE - Penalty: Lose 2 health per fruit
                int healthBefore = health;
                int healthPenalty = fruitAmount * 2; // Lose 2 health per wrong fruit
                health -= healthPenalty;
                if(health < 0)
                {
                    health = 0;
                }
                Debug.Log($"[Artifact] ❌ WRONG BIN! Delivered {fruitAmount} {fruitType} fruits to {gameObject.name} (wrong artifact). Health: {healthBefore} - {healthPenalty} = {health} (PENALTY!)");
            }
        }
    }
    
    /// <summary>
    /// Legacy method for backward compatibility. Now requires fruit type to be passed.
    /// </summary>
    public void DeliverFruits(int fruitAmount)
    {
        // This method is deprecated - use DeliverFruits(int, BushVariant) instead
        // For now, we'll assume no match (no health given) if type is not specified
        Debug.LogWarning($"[Artifact] DeliverFruits(int) called without fruit type. No health restored. Use DeliverFruits(int, BushVariant) instead.");
    }
    
    /// <summary>
    /// Checks if a fruit type is accepted by this artifact based on specific rules:
    /// - Element 1 (Cyan) → artifact → +2
    /// - Element 2 (Yellow) → artifact (1) → +2
    /// - Element 3 (Red) OR Element 4 (Blue) → artifact (3) → +2
    /// - Element 5 (Orange) → artifact (2) → +2
    /// - Element 0 (Green) → any artifact → -2 (always wrong)
    /// - Element 6 (Purple) → any artifact → -2 (always wrong)
    /// </summary>
    public bool IsFruitTypeAccepted(BushVariant fruitType)
    {
        // Special cases: Green (0) and Purple (6) are ALWAYS wrong
        if(fruitType == BushVariant.Green || fruitType == BushVariant.Purple)
        {
            return false; // Always wrong, will get penalty
        }
        
        // Get artifact name to determine which artifact this is
        string artifactName = gameObject.name.ToLower();
        
        // Rule 1: Cyan (1) → artifact (not artifact (1), (2), or (3))
        if(fruitType == BushVariant.Cyan)
        {
            // Only "artifact" (parent) accepts Cyan, not "artifact (1)", "artifact (2)", etc.
            return artifactName == "artifact" || (artifactName.Contains("artifact") && !artifactName.Contains("("));
        }
        
        // Rule 2: Yellow (2) → artifact (1)
        if(fruitType == BushVariant.Yellow)
        {
            return artifactName.Contains("artifact (1)");
        }
        
        // Rule 3: Red (3) OR Blue (4) → artifact (3)
        if(fruitType == BushVariant.Red || fruitType == BushVariant.Blue)
        {
            return artifactName.Contains("artifact (3)");
        }
        
        // Rule 4: Orange (5) → artifact (2)
        if(fruitType == BushVariant.Orange)
        {
            return artifactName.Contains("artifact (2)");
        }
        
        // Fallback: Check acceptedFruitTypes array (for backward compatibility)
        // BUT: Green and Purple are NEVER accepted, even if in the array
        if(acceptedFruitTypes != null && acceptedFruitTypes.Length > 0)
        {
            foreach(BushVariant acceptedType in acceptedFruitTypes)
            {
                // Green and Purple are ALWAYS wrong, ignore them even if in array
                if(acceptedType == BushVariant.Green || acceptedType == BushVariant.Purple)
                    continue;
                    
                if(acceptedType == fruitType)
                    return true;
            }
        }
        
        return false;
    }
    
    /// <summary>
    /// Gets a string representation of all accepted fruit types
    /// </summary>
    string GetAcceptedTypesString()
    {
        if(acceptedFruitTypes == null || acceptedFruitTypes.Length == 0)
            return "None";
            
        return string.Join(", ", acceptedFruitTypes);
    }
    
    // 자동 전달 기능 비활성화 - 이제 E/Space 키로 수동 전달
    // private void OnTriggerEnter2D(Collider2D collision)
    // {
    //     if(collision.GetComponent<PlayerBackpack>() != null)
    //     {
    //         if(collision.GetComponent<PlayerBackpack>().current != 0)
    //         {
    //             audioSource.Play();
    //         }
    //         health += collision.GetComponent<PlayerBackpack>().TakeFruits();
    //         if(health > maxHealth)
    //         {
    //             health = maxHealth;
    //         }
    //     }
    // }
}
