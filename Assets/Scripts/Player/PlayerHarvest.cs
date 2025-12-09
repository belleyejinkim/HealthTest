using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Used to harvest fruits from <see cref="BushFruits"/>
/// </summary>
public class PlayerHarvest : MonoBehaviour
{
    [SerializeField] float harvestRadius;
    [SerializeField] float harvestTime;
    [SerializeField] LayerMask bushesMask;
    [SerializeField] float artifactDeliveryRadius = 2f; // 아티팩트 전달 가능 반경

    PlayerMovement playerMovement;
    PlayerBackpack backpack;
    AudioSource audioSource;
    List<Artifact> artifacts; // 모든 아티팩트 리스트
    CorrectDeliveryUI correctDeliveryUI; // 올바른 전달 시 표시할 UI
    WrongDeliveryUI wrongDeliveryUI; // 잘못된 전달 시 표시할 UI

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        backpack = GetComponent<PlayerBackpack>();
        audioSource = GetComponent<AudioSource>();
        
        // CorrectDeliveryUI 찾기 (씬에서 찾기)
        correctDeliveryUI = FindObjectOfType<CorrectDeliveryUI>();
        if (correctDeliveryUI == null)
        {
            Debug.LogWarning("PlayerHarvest: CorrectDeliveryUI not found in scene. Correct delivery image will not be shown.");
        }
        
        // WrongDeliveryUI 찾기 (씬에서 찾기)
        wrongDeliveryUI = FindObjectOfType<WrongDeliveryUI>();
        if (wrongDeliveryUI == null)
        {
            Debug.LogWarning("PlayerHarvest: WrongDeliveryUI not found in scene. Wrong delivery image will not be shown.");
        }
        
        // 모든 아티팩트 찾기 (태그로 검색)
        artifacts = new List<Artifact>();
        GameObject[] artifactObjs = GameObject.FindGameObjectsWithTag("Artifact");
        foreach(GameObject obj in artifactObjs)
        {
            Artifact artifact = obj.GetComponent<Artifact>();
            if(artifact != null)
            {
                artifacts.Add(artifact);
            }
        }
        
        Debug.Log($"Found {artifacts.Count} artifacts in the scene");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
        {
            // 가방에 열매가 있으면 아티팩트 전달을 우선 시도
            // 가방이 비어있으면 덤불 수확 시도
            if (backpack != null && backpack.current > 0)
            {
                // 열매가 있을 때: 먼저 아티팩트 전달 시도, 전달 실패하면 수확 시도
                if (!TryDeliverToArtifact())
                {
                    TryHarvestClose();
                }
            }
            else
            {
                // 열매가 없을 때: 덤불 수확만 시도
                TryHarvestClose();
            }
        }
    }

    /// <summary>
    /// Harvesting is done in 2 parts: first, it tries to harvest really close bushes to guarantee that if the player harvests near 2 bushes,
    /// it will always harvest the closest one.
    /// <para>Then, if nothing was harvested in a close radius, it tries to harvest in the normal radius with <see cref="TryHarvestFruit"/></para>
    /// </summary>
    /// <returns>True if a bush was harvested, false otherwise</returns>
    bool TryHarvestClose()
    {
        Collider2D hit =
        Physics2D.OverlapCircle(transform.position, harvestRadius / 2, bushesMask);

        if (hit != null)
        {
            BushFruits bush = hit.GetComponent<BushFruits>();
            if (bush.HasFruits())
            {
                audioSource.Play();
                playerMovement.HarvestStopMovement(harvestTime);
                BushVariant fruitType = bush.GetFruitVariant();
                backpack.AddFruits(bush.HarvestFruit(), fruitType);
                return true; // 수확 성공
            }
        }
        else
        {
            return TryHarvestFruit();
        }
        
        return false; // 수확 실패
    }
    /// <summary>
    /// Tries to harvest fruit from bushes in normal radius
    /// </summary>
    /// <returns>True if a bush was harvested, false otherwise</returns>
    bool TryHarvestFruit()
    {
        Collider2D hit =
        Physics2D.OverlapCircle(transform.position, harvestRadius,bushesMask);

        if(hit != null)
        {
            BushFruits bush = hit.GetComponent<BushFruits>();
            if (bush.HasFruits())
            {
                audioSource.Play();
                playerMovement.HarvestStopMovement(harvestTime);
                BushVariant fruitType = bush.GetFruitVariant();
                backpack.AddFruits(bush.HarvestFruit(), fruitType);
                return true; // 수확 성공
            }
        }
        return false; // 수확 실패
    }
    
    /// <summary>
    /// Tries to deliver fruits to all nearby artifacts when player presses E/Space
    /// Distributes fruits evenly among all nearby artifacts
    /// </summary>
    /// <returns>True if fruits were delivered, false otherwise</returns>
    bool TryDeliverToArtifact()
    {
        if(artifacts == null || artifacts.Count == 0 || backpack == null)
        {
            Debug.Log("TryDeliverToArtifact: No artifacts found or backpack is null");
            return false;
        }
        
        if(backpack.current <= 0)
        {
            Debug.Log("TryDeliverToArtifact: Backpack is empty");
            return false;
        }
        
        // 반경 내의 모든 아티팩트 찾기
        List<Artifact> nearbyArtifacts = new List<Artifact>();
        foreach(Artifact artifact in artifacts)
        {
            if(artifact == null)
                continue;
            
            // 아티팩트와의 거리 확인
            float distance = Vector2.Distance(transform.position, artifact.transform.position);
            
            if(distance <= artifactDeliveryRadius)
            {
                nearbyArtifacts.Add(artifact);
                Debug.Log($"Found nearby artifact at distance: {distance}");
            }
        }
        
        // 반경 내의 아티팩트가 없으면 종료
        if(nearbyArtifacts.Count == 0)
        {
            Debug.Log($"TryDeliverToArtifact: No artifacts within {artifactDeliveryRadius} radius");
            return false;
        }
        
        // 가방의 열매를 반경 내의 모든 아티팩트에 균등하게 나눠서 전달
        int totalFruits = backpack.current;
        int fruitsPerArtifact = totalFruits / nearbyArtifacts.Count;
        int remainder = totalFruits % nearbyArtifacts.Count;
        
        Debug.Log($"Delivering {totalFruits} fruits to {nearbyArtifacts.Count} artifact(s)");
        
        // Get the fruit type from backpack before clearing it
        BushVariant? fruitType = backpack.currentFruitType;
        
        if(!fruitType.HasValue)
        {
            Debug.LogWarning("TryDeliverToArtifact: Backpack has fruits but no fruit type assigned!");
            backpack.TakeFruits(); // Clear backpack anyway
            return true;
        }
        
        // Special case: Green (0) and Purple (6) are ALWAYS wrong, never correct
        bool isAlwaysWrong = (fruitType.Value == BushVariant.Green || fruitType.Value == BushVariant.Purple);
        
        Debug.Log($"[PlayerHarvest] Fruit type: {fruitType.Value}, IsAlwaysWrong: {isAlwaysWrong}");
        
        // Separate artifacts into matching (correct) and non-matching (wrong)
        List<Artifact> matchingArtifacts = new List<Artifact>();
        List<Artifact> wrongArtifacts = new List<Artifact>();
        
        // If Green or Purple, ALL artifacts are wrong
        if(isAlwaysWrong)
        {
            wrongArtifacts = new List<Artifact>(nearbyArtifacts);
            Debug.LogWarning($"❌ {fruitType.Value} is ALWAYS WRONG - {nearbyArtifacts.Count} artifact(s) will get penalty. NO MATCHING ARTIFACTS!");
        }
        else
        {
            foreach(Artifact artifact in nearbyArtifacts)
            {
                if(artifact != null)
                {
                    // Use the artifact's IsFruitTypeAccepted logic (which handles the specific rules)
                    // We need to check using the artifact's matching rules
                    bool acceptsThisFruit = artifact.IsFruitTypeAccepted(fruitType.Value);
                    
                    if(acceptsThisFruit)
                    {
                        matchingArtifacts.Add(artifact);
                    }
                    else
                    {
                        wrongArtifacts.Add(artifact);
                    }
                }
            }
        }
        
        // SAFETY CHECK: Green and Purple can NEVER be in matching artifacts
        if(isAlwaysWrong && matchingArtifacts.Count > 0)
        {
            Debug.LogError($"[PlayerHarvest] ERROR! {fruitType.Value} is always wrong but found {matchingArtifacts.Count} matching artifacts! Clearing matching list.");
            matchingArtifacts.Clear();
            wrongArtifacts = new List<Artifact>(nearbyArtifacts);
        }
        
        // If there are matching artifacts, only deliver to them (no penalties)
        Debug.Log($"[PlayerHarvest] Matching artifacts: {matchingArtifacts.Count}, Wrong artifacts: {wrongArtifacts.Count}");
        
        if(matchingArtifacts.Count > 0 && !isAlwaysWrong)
        {
            Debug.Log($"✅ Found {matchingArtifacts.Count} correct artifact(s) that accept {fruitType.Value} fruits. Delivering only to correct artifacts.");
            
            // Distribute fruits only to matching artifacts
            int fruitsPerMatchingArtifact = totalFruits / matchingArtifacts.Count;
            int remainderForMatching = totalFruits % matchingArtifacts.Count;
        
            // 각 올바른 아티팩트에 열매 전달 (건강 회복)
            for(int i = 0; i < matchingArtifacts.Count; i++)
            {
                int fruitsToDeliver = fruitsPerMatchingArtifact;
                // 나머지가 있으면 첫 번째 아티팩트부터 하나씩 추가
                if(i < remainderForMatching)
                {
                    fruitsToDeliver += 1;
                }
                
                if(fruitsToDeliver > 0)
                {
                    int healthBefore = matchingArtifacts[i].health;
                    // Pass fruit type to check if it matches artifact's required type
                    matchingArtifacts[i].DeliverFruits(fruitsToDeliver, fruitType.Value);
                    int healthAfter = matchingArtifacts[i].health;
                    
                    string acceptedTypesStr = matchingArtifacts[i].acceptedFruitTypes != null && matchingArtifacts[i].acceptedFruitTypes.Length > 0 
                        ? string.Join(", ", matchingArtifacts[i].acceptedFruitTypes) 
                        : "None";
                    Debug.Log($"✅ CORRECT: Delivered {fruitsToDeliver} {fruitType.Value} fruits to artifact (accepts: {acceptedTypesStr}). Health: {healthBefore} -> {healthAfter}");
                }
            }
            
            // CORRECT DELIVERY: Give +2 health to ALL artifacts (makes health bar more visible)
            int healthBonusPerFruit = 2; // +2 health per fruit to all artifacts
            int totalHealthBonus = totalFruits * healthBonusPerFruit;
            Debug.Log($"✅ BONUS: Giving +{totalHealthBonus} health (+{healthBonusPerFruit} per fruit) to ALL {artifacts.Count} artifacts for correct delivery!");
            
            foreach(Artifact artifact in artifacts)
            {
                if(artifact != null)
                {
                    int healthBefore = artifact.health;
                    artifact.health += totalHealthBonus;
                    if(artifact.health > artifact.maxHealth)
                    {
                        artifact.health = artifact.maxHealth;
                    }
                    Debug.Log($"  → {artifact.gameObject.name}: {healthBefore} + {totalHealthBonus} = {artifact.health}");
                }
            }
            
            // Show correct delivery UI (choi.png image)
            if (correctDeliveryUI != null)
            {
                correctDeliveryUI.ShowCorrectDelivery();
            }
        }
        else
        {
            // No matching artifacts - player delivered to wrong artifact(s) - apply penalty for education
            Debug.LogWarning($"❌ EDUCATIONAL PENALTY: No nearby artifacts accept {fruitType.Value} fruits. Player threw waste to wrong bin! Applying -2 health penalty per fruit.");
            
            // Distribute fruits to wrong artifacts (they'll get penalty)
            int fruitsPerWrongArtifact = totalFruits / wrongArtifacts.Count;
            int remainderForWrong = totalFruits % wrongArtifacts.Count;
            
            for(int i = 0; i < wrongArtifacts.Count; i++)
            {
                int fruitsToDeliver = fruitsPerWrongArtifact;
                if(i < remainderForWrong)
                {
                    fruitsToDeliver += 1;
                }
                
                if(fruitsToDeliver > 0)
                {
                    int healthBefore = wrongArtifacts[i].health;
                    wrongArtifacts[i].DeliverFruits(fruitsToDeliver, fruitType.Value);
                    int healthAfter = wrongArtifacts[i].health;
                    
                    string acceptedTypesStr = wrongArtifacts[i].acceptedFruitTypes != null && wrongArtifacts[i].acceptedFruitTypes.Length > 0 
                        ? string.Join(", ", wrongArtifacts[i].acceptedFruitTypes) 
                        : "None";
                    Debug.Log($"❌ WRONG BIN (Educational Penalty): Delivered {fruitsToDeliver} {fruitType.Value} fruits to artifact (accepts: {acceptedTypesStr}). Health: {healthBefore} -> {healthAfter} (PENALTY: -2 per fruit)");
                }
            }
            
            // WRONG DELIVERY: Apply -2 health penalty to ALL artifacts (makes health bar more visible)
            int healthPenaltyPerFruit = 2; // -2 health per fruit to all artifacts
            int totalHealthPenalty = totalFruits * healthPenaltyPerFruit;
            Debug.LogWarning($"❌ PENALTY: Applying -{totalHealthPenalty} health (-{healthPenaltyPerFruit} per fruit) to ALL {artifacts.Count} artifacts for wrong delivery!");
            
            foreach(Artifact artifact in artifacts)
            {
                if(artifact != null)
                {
                    int healthBefore = artifact.health;
                    artifact.health -= totalHealthPenalty;
                    if(artifact.health < 0)
                    {
                        artifact.health = 0;
                    }
                    Debug.Log($"  → {artifact.gameObject.name}: {healthBefore} - {totalHealthPenalty} = {artifact.health}");
                }
            }
            
            // Show wrong delivery UI (lee.png image)
            if (wrongDeliveryUI != null)
            {
                wrongDeliveryUI.ShowWrongDelivery();
            }
        }
        
        // 가방 비우기
        backpack.TakeFruits();
        return true;
    }
    private void OnDrawGizmosSelected()
    {
        // 수확 반경 표시
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, harvestRadius);
        
        // 아티팩트 전달 반경 표시
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, artifactDeliveryRadius);
        
        // 반경 내의 모든 아티팩트 표시
        if(artifacts != null)
        {
            foreach(Artifact artifact in artifacts)
            {
                if(artifact == null)
                    continue;
                
                float distance = Vector2.Distance(transform.position, artifact.transform.position);
                if(distance <= artifactDeliveryRadius)
                {
                    // 반경 내 아티팩트는 노란색으로 표시
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawLine(transform.position, artifact.transform.position);
                }
            }
        }
    }
}
