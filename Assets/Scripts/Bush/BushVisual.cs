using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This component cointains and manages the visual aspect of bushes, managed by <see cref="BushFruits"/>
/// </summary>
public class BushVisual : MonoBehaviour
{
    //Hacked away solution with prefabs, would work better using Scriptable objects for this data
    [SerializeField] Sprite[] sprites;
    [SerializeField] Sprite[] fruitSprites;
    [SerializeField] Sprite[] drySprites;

    [SerializeField] SpriteRenderer[] fruitsRenderers;

    //The type of bush, defined randomly at Start
    BushVariant variant;    
    
    //Delay for the sequential hiding of each fruit on harvest
    public float HideTimePer;
    SpriteRenderer sprite;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        //Defines a variant at random.
        variant = (BushVariant)Random.Range(0, sprites.Length);

        sprite.sprite = sprites[(int)variant];

        //Also randomly flips the sprite
        if (Random.Range(0, 2) == 1)
        {
            sprite.flipX = true;
        }

        // 인스펙터에 fruitsRenderers가 비어 있으면,
        // 부모(덤불 몸통) 제외한 모든 자식 SpriteRenderer를 자동으로 과일로 인식
        if (fruitsRenderers == null || fruitsRenderers.Length == 0 || fruitsRenderers[0] == null)
        {
            List<SpriteRenderer> childSprites = new List<SpriteRenderer>();
            var allRenderers = GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < allRenderers.Length; i++)
            {
                if (allRenderers[i] != sprite)
                {
                    childSprites.Add(allRenderers[i]);
                }
            }
            fruitsRenderers = childSprites.ToArray();
        }

        // 여기서 한 번 모든 과일을 즉시 숨긴다 (시작 시 0개 보이도록)
        HideAllFruitsInstant();

        // 과일 렌더러가 하나도 없으면 과일 관련 작업은 스킵
        if (fruitsRenderers == null || fruitsRenderers.Length == 0)
            return;

        // 각 과일 렌더러에 이 덤불 타입에 맞는 과일 스프라이트 지정
        for (int i = 0; i < fruitsRenderers.Length; i++)
        {
            if (fruitsRenderers[i] != null)
            {
                fruitsRenderers[i].sprite = fruitSprites[(int)variant];
            }
        }
    }

    /// <summary>
    /// Instantly hides all fruit renderers without any animation.
    /// Used at game start so no fruits are visible initially.
    /// </summary>
    public void HideAllFruitsInstant()
    {
        if (fruitsRenderers == null)
            return;

        for (int i = 0; i < fruitsRenderers.Length; i++)
        {
            if (fruitsRenderers[i] != null)
            {
                fruitsRenderers[i].enabled = false;
            }
        }
    }

    /// <summary>
    /// Used by <see cref="BushFruits.HarvestFruit"/> to sequentially hide the fruits visuals
    /// </summary>
    public void HideFruits()
    {
        if (fruitsRenderers == null)
            return;

        float add = HideTimePer;
        for (int i = 0; i < fruitsRenderers.Length; i++)
        {
            StartCoroutine(HideFruit(add, i));
            add += HideTimePer;
        }
    }

    IEnumerator HideFruit(float time, int index)
    {
        yield return new WaitForSeconds(time);
        if (fruitsRenderers != null && index >= 0 && index < fruitsRenderers.Length && fruitsRenderers[index] != null)
        {
            fruitsRenderers[index].enabled = false;
        }
    }

    /// <summary>
    /// Used by the main Update loop of <see cref="BushFruits"/> when the bush has regenerated fruits.
    /// </summary>
    public void ShowFruits()
    {
        if (fruitsRenderers == null)
            return;

        for (int i = 0; i < fruitsRenderers.Length; i++)
        {
            if (fruitsRenderers[i] != null)
            {
                fruitsRenderers[i].enabled = true;
            }
        }
    }

    /// <summary>
    /// Used by <see cref="BushFruits"/> to define how often the fruits regenerate based on BushVariant
    /// </summary>
    public BushVariant GetVariant()
    {
        return variant;
    }

    /// <summary>
    /// Used by <see cref="BushFruits.EatBush"/> to update the bush visual to a dry one
    /// </summary>
    public void SetToDry()
    {
        sprite.sprite = drySprites[(int)variant];
    }
}

/// <summary>
/// Indicates the type of bush variant for visual and a couple of logical purposes
/// 7 fruit types for categorization system
/// </summary>
public enum BushVariant { Green, Cyan, Yellow, Red, Blue, Orange, Purple }