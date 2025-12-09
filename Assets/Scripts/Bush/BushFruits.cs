using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This component is responsible for the main behaviour of bushes and communicates directly with <see cref="BushVisual"/>
/// </summary>
public class BushFruits : MonoBehaviour
{
    //Hacked away solution with prefabs, would work better using Scriptable objects for this data
    [SerializeField] int[] amountPerType;
    [SerializeField] float[] respawnTime;
    // Extra random delay added on top of respawnTime so that different bushes don't all pop at the same time
    [SerializeField] float additionalRandomRespawnDelay = 10f;

    BushVisual bushVisual;
    bool ready;
    float timer;
    
    void Start()
    {
        bushVisual = GetComponent<BushVisual>();

        // 모든 덤불은 처음에 과일이 없는 상태로 시작
        ready = false;

        // 시작 시 과일 비주얼을 전부 숨김 (혹시 프리팹에서 켜져 있어도 강제로 OFF)
        bushVisual.HideAllFruitsInstant();

        // 이후 일정 시간이 지난 뒤에 과일이 "툭" 하고 나타나도록 타이머 설정
        timer = Time.time
              + respawnTime[(int)bushVisual.GetVariant()]
              + Random.Range(0f, additionalRandomRespawnDelay);
    }

    void Update()
    {
        // 아직 과일이 없고, 타이머를 지났을 때 한 번만 과일을 보여줌
        if (!ready && Time.time > timer)
        {
            ready = true;
            bushVisual.ShowFruits();
        }
    }

    /// <summary>
    /// Returns true if the bush has fruits, used by <see cref="PlayerHarvest"/> and <see cref="EnemyAI"/>
    /// </summary>
    public bool HasFruits()
    {
        return ready;
    }

    /// <summary>
    /// Harvests the bush and returns the amount of fruits harvested
    /// </summary>
    public int HarvestFruit()
    {
        if (!ready)
            return 0;

        // 과일 수확
        ready = false;

        // 과일이 하나씩 사라지는 연출
        bushVisual.HideFruits();

        // 다음 리스폰 시간 설정 (타입별 기본 시간 + 랜덤 지연)
        timer = Time.time
              + respawnTime[(int)bushVisual.GetVariant()]
              + Random.Range(0f, additionalRandomRespawnDelay);

        // 항상 2개 과일을 준다.
        // 타입별로 다르게 하고 싶으면 아래처럼 바꿀 수 있음:
        // return amountPerType[(int)bushVisual.GetVariant()];
        return 2;
    }

    /// <summary>
    /// Returns the fruit variant type of this bush
    /// </summary>
    public BushVariant GetFruitVariant()
    {
        return bushVisual.GetVariant();
    }

    /// <summary>
    /// Used by <see cref="EnemyAI"/> to eat bushes
    /// </summary>
    public void EatBush()
    {
        enabled = false;
        bushVisual.SetToDry();
    }
}