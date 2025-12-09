# 플레이어 수확(Harvest) 작동 방식 상세 분석

## 📋 개요

플레이어의 수확 시스템은 **2단계 우선순위 기반** 수확 메커니즘을 사용하여, 여러 덤불이 근처에 있을 때 가장 가까운 덤불을 우선적으로 수확하도록 설계되었습니다.

---

## 🎮 입력 시스템

### 입력 키
- **E 키** 또는 **Space 키**를 누르면 수확 시도
- `Input.GetKeyDown()` 사용 → 키를 누르는 순간 한 번만 실행

```csharp
if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
{
    TryHarvestClose();
}
```

---

## 🔍 2단계 수확 시스템

### 설계 목적
여러 덤불이 근처에 있을 때, 항상 **가장 가까운 덤불**을 우선적으로 수확하기 위함.

### 작동 순서

#### 1단계: 가까운 반경 수확 시도 (`TryHarvestClose()`)

```
┌─────────────────────────────────────┐
│  플레이어 위치를 중심으로            │
│  harvestRadius / 2 반경 내 덤불 탐색 │
└─────────────────────────────────────┘
              ↓
    덤불 발견?
    ├─ YES → 수확 진행 (2단계 스킵)
    └─ NO  → 2단계로 진행
```

**코드:**
```csharp
Collider2D hit = Physics2D.OverlapCircle(
    transform.position, 
    harvestRadius / 2,  // 전체 반경의 절반
    bushesMask          // 덤불 레이어만 검사
);
```

**특징:**
- 반경이 `harvestRadius / 2`로 **절반**으로 줄어듦
- 가장 가까운 덤불만 우선적으로 선택됨
- 덤불을 찾으면 즉시 수확하고 종료

#### 2단계: 일반 반경 수확 시도 (`TryHarvestFruit()`)

1단계에서 덤불을 찾지 못한 경우에만 실행됩니다.

```
┌─────────────────────────────────────┐
│  플레이어 위치를 중심으로            │
│  harvestRadius 전체 반경 내 덤불 탐색 │
└─────────────────────────────────────┘
              ↓
    덤불 발견?
    ├─ YES → 수확 진행
    └─ NO  → 아무것도 하지 않음
```

**코드:**
```csharp
Collider2D hit = Physics2D.OverlapCircle(
    transform.position, 
    harvestRadius,      // 전체 반경
    bushesMask
);
```

---

## 🎯 수확 프로세스 상세

### 전체 플로우차트

```
[E 또는 Space 키 입력]
        ↓
[TryHarvestClose() 호출]
        ↓
[반경 = harvestRadius / 2로 탐색]
        ↓
    덤불 발견?
    ├─ YES ───────────────────┐
    │                         │
    └─ NO                     │
        ↓                     │
[TryHarvestFruit() 호출]       │
        ↓                     │
[반경 = harvestRadius로 탐색]  │
        ↓                     │
    덤불 발견?                 │
    ├─ YES ───────────────────┤
    └─ NO → 종료              │
        ↓                     │
[덤불에 열매가 있는지 확인]    │
    (bush.HasFruits())        │
        ↓                     │
    열매 있음?                 │
    ├─ YES ───────────────────┤
    └─ NO → 종료              │
        ↓                     │
[수확 사운드 재생]            │
        ↓                     │
[플레이어 이동 정지]          │
    (harvestTime 동안)        │
        ↓                     │
[덤불에서 열매 수확]          │
    (bush.HarvestFruit())     │
        ↓                     │
[열매 타입 확인]              │
    (bush.GetFruitVariant())  │
        ↓                     │
[가방에 열매 추가]            │
    (backpack.AddFruits())    │
        ↓                     │
[완료]
```

---

## 🔧 핵심 컴포넌트 상호작용

### 1. PlayerHarvest → PlayerMovement

**이동 정지 메커니즘:**
```csharp
playerMovement.HarvestStopMovement(harvestTime);
```

**PlayerMovement.cs에서 처리:**
```csharp
public void HarvestStopMovement(float time)
{
    harvesting = true;           // 수확 중 플래그 설정
    timer = Time.time + time;    // 타이머 설정
}

void FixedUpdate()
{
    if (harvesting)
    {
        rigidbody.velocity = Vector2.zero;  // 이동 완전 정지
    }
    // ...
}

void Update()
{
    if(Time.time > timer)
    {
        harvesting = false;  // 시간 지나면 수확 상태 해제
    }
}
```

**효과:**
- 수확 중에는 플레이어가 움직일 수 없음
- `harvestTime` 동안 이동이 완전히 차단됨
- 시간이 지나면 자동으로 이동 가능 상태로 복귀

### 2. PlayerHarvest → BushFruits

**수확 요청:**
```csharp
BushVariant fruitType = bush.GetFruitVariant();  // 열매 타입 확인
int fruitCount = bush.HarvestFruit();            // 열매 수확
```

**BushFruits.cs에서 처리:**
```csharp
public int HarvestFruit()
{
    if (!ready)  // 열매가 없으면
        return 0;
    
    ready = false;                    // 열매 상태를 false로 변경
    bushVisual.HideFruits();          // 시각적으로 열매 숨김 (애니메이션)
    
    // 다음 리스폰 타이머 설정
    timer = Time.time 
          + respawnTime[(int)bushVisual.GetVariant()]
          + Random.Range(0f, additionalRandomRespawnDelay);
    
    return 2;  // 항상 2개 반환
}
```

**효과:**
- 덤불의 `ready` 상태를 `false`로 변경
- 열매가 순차적으로 사라지는 시각적 효과
- 다음 리스폰 타이머 설정

### 3. PlayerHarvest → PlayerBackpack

**가방에 추가:**
```csharp
backpack.AddFruits(bush.HarvestFruit(), fruitType);
```

**PlayerBackpack.cs에서 처리:**
```csharp
public void AddFruits(int amount, BushVariant fruitType)
{
    current += amount;              // 열매 개수 추가
    currentFruitType = fruitType;   // 열매 타입 저장
    if (current > max)              // 최대 용량 초과 방지
        current = max;
}
```

**효과:**
- 가방에 열매 개수 추가 (최대 30개)
- 현재 열매 타입 저장 (UI 표시용)

---

## 📐 물리 감지 시스템

### Physics2D.OverlapCircle()

**사용법:**
```csharp
Collider2D hit = Physics2D.OverlapCircle(
    center: transform.position,      // 중심점 (플레이어 위치)
    radius: harvestRadius / 2,        // 반경
    layerMask: bushesMask            // 레이어 마스크
);
```

**특징:**
- 원형 범위 내의 Collider2D를 감지
- `bushesMask`로 지정된 레이어의 오브젝트만 검사
- 가장 가까운 하나의 오브젝트만 반환 (첫 번째로 발견된 것)

### 레이어 마스크 (LayerMask)

- Unity의 레이어 시스템을 사용
- 덤불만 검사하도록 필터링
- 다른 오브젝트(플레이어, 적 등)는 무시

---

## 🎨 시각적 피드백

### 1. 수확 중 UI 표시

**HarvestUI.cs:**
- 수확 중일 때만 텍스트 표시
- `player.IsHarvesting()`으로 상태 확인

### 2. 열매 사라지는 애니메이션

**BushVisual.cs:**
```csharp
public void HideFruits()
{
    // 각 열매를 순차적으로 숨김
    for (int i = 0; i < fruitsRenderers.Length; i++)
    {
        StartCoroutine(HideFruit(HideTimePer * (i + 1), i));
    }
}
```

- 열매가 하나씩 순차적으로 사라짐
- `HideTimePer` 간격으로 숨김

### 3. 디버그 기즈모

**OnDrawGizmosSelected():**
```csharp
Gizmos.color = Color.green;
Gizmos.DrawWireSphere(transform.position, harvestRadius);
```

- Unity 에디터에서 수확 반경을 시각적으로 확인 가능
- 플레이어 오브젝트 선택 시 녹색 원으로 표시

---

## 🔄 수확 조건 체크리스트

수확이 성공하려면 다음 조건을 모두 만족해야 합니다:

1. ✅ **입력**: E 또는 Space 키가 눌림
2. ✅ **범위**: 플레이어 반경 내에 덤불이 있음
3. ✅ **레이어**: 덤불이 올바른 레이어에 있음
4. ✅ **상태**: 덤불에 열매가 있음 (`bush.HasFruits() == true`)
5. ✅ **활성화**: 덤불이 활성화되어 있음 (`bush.enabled == true`)

---

## ⚙️ 설정 가능한 파라미터

Unity Inspector에서 설정할 수 있는 값들:

| 파라미터 | 타입 | 설명 |
|---------|------|------|
| `harvestRadius` | float | 수확 가능한 최대 반경 |
| `harvestTime` | float | 수확 중 이동이 정지되는 시간 |
| `bushesMask` | LayerMask | 덤불이 있는 레이어 |

**예시 값 (추정):**
- `harvestRadius`: 약 1.0 ~ 2.0 정도
- `harvestTime`: 약 0.5 ~ 1.0초 정도

---

## 🐛 주의사항 및 제한사항

### 1. 단일 덤불만 수확
- `OverlapCircle()`은 하나의 Collider2D만 반환
- 여러 덤불이 범위 내에 있어도 가장 먼저 감지된 것만 수확

### 2. 거리 기반이 아닌 감지 순서 기반
- 실제로는 가장 가까운 것이 아니라, **Physics2D가 먼저 감지한 것**이 선택됨
- 하지만 2단계 시스템으로 인해 대부분의 경우 가장 가까운 것이 선택됨

### 3. 수확 중 이동 불가
- `harvestTime` 동안 완전히 이동이 차단됨
- 연속 수확 시 약간의 딜레이 발생

### 4. 열매 없으면 수확 불가
- `bush.HasFruits() == false`이면 아무것도 하지 않음
- 사운드도 재생되지 않음

---

## 💡 최적화 포인트

### 현재 구현의 장점
1. **2단계 시스템**: 가까운 덤불 우선 선택 보장
2. **레이어 필터링**: 불필요한 오브젝트 검사 방지
3. **상태 체크**: 열매가 있을 때만 수확

### 개선 가능한 부분
1. **거리 정렬**: 여러 덤불 중 실제로 가장 가까운 것 선택
2. **연속 수확**: 여러 덤불을 빠르게 연속 수확 가능하도록
3. **시각적 피드백**: 수확 불가능할 때도 피드백 제공

---

## 📊 수확 성공률 분석

### 시나리오별 동작

| 상황 | 1단계 결과 | 2단계 결과 | 최종 결과 |
|------|-----------|-----------|----------|
| 가까운 덤불 1개 (열매 있음) | ✅ 수확 | - | ✅ 수확 성공 |
| 가까운 덤불 1개 (열매 없음) | ❌ 스킵 | ✅ 수확 시도 | ❌ 수확 실패 |
| 멀리 있는 덤불 1개 | ❌ 없음 | ✅ 수확 | ✅ 수확 성공 |
| 덤불 없음 | ❌ 없음 | ❌ 없음 | ❌ 수확 실패 |
| 여러 덤불 (가까운 것 우선) | ✅ 가까운 것 수확 | - | ✅ 가까운 것 수확 |

---

## 🎯 요약

플레이어의 수확 시스템은 **스마트한 2단계 우선순위 시스템**을 사용하여:

1. **가까운 덤불 우선**: 반경의 절반 내에서 먼저 탐색
2. **안전한 폴백**: 가까운 곳에 없으면 전체 반경에서 탐색
3. **상태 확인**: 열매가 있을 때만 수확
4. **이동 제어**: 수확 중 이동 정지로 몰입감 향상
5. **시각적 피드백**: 사운드, UI, 애니메이션으로 피드백 제공

이 시스템은 플레이어가 여러 덤불 사이에서도 직관적으로 수확할 수 있도록 설계되었습니다.

