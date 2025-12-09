# 열매 리스폰 메커니즘 상세 분석

## 📋 개요

게임을 시작하면 **모든 덤불의 열매가 처음에는 보이지 않고**, 몇 초 후에 점진적으로 나타납니다. 이는 의도적으로 설계된 게임 메커니즘입니다.

---

## 🔍 왜 처음에 열매가 안 보이나요?

### 설계 의도

게임 시작 시 열매를 숨기는 이유:
1. **게임 밸런스**: 플레이어가 즉시 모든 열매를 수확하는 것을 방지
2. **점진적 등장**: 덤불마다 다른 시간에 열매가 나타나도록 하여 자연스러운 느낌
3. **게임플레이 흐름**: 플레이어가 맵을 탐색하는 동안 열매가 점진적으로 등장

---

## 🔄 작동 메커니즘

### 게임 시작 시 (BushFruits.Start())

```csharp
void Start()
{
    // 1. 모든 덤불은 처음에 과일이 없는 상태로 시작
    ready = false;
    
    // 2. 시작 시 과일 비주얼을 전부 숨김
    bushVisual.HideAllFruitsInstant();
    
    // 3. 타이머 설정 (타입별 기본 시간 + 랜덤 지연)
    timer = Time.time
          + respawnTime[(int)bushVisual.GetVariant()]  // 타입별 기본 시간
          + Random.Range(0f, additionalRandomRespawnDelay);  // 랜덤 지연 (최대 10초)
}
```

**단계별 설명:**

1. **`ready = false`**
   - 덤불에 열매가 없다는 상태로 설정
   - `HasFruits()`가 `false`를 반환

2. **`HideAllFruitsInstant()`**
   - 모든 열매 렌더러를 즉시 비활성화
   - 시각적으로 열매가 보이지 않음

3. **타이머 설정**
   - `respawnTime[타입]`: 덤불 타입별 기본 리스폰 시간
   - `Random.Range(0f, 10f)`: 추가 랜덤 지연 (0~10초)
   - 덤불마다 다른 시간에 열매가 나타나도록 함

### 열매 등장 (BushFruits.Update())

```csharp
void Update()
{
    // 아직 과일이 없고, 타이머를 지났을 때 한 번만 과일을 보여줌
    if (!ready && Time.time > timer)
    {
        ready = true;
        bushVisual.ShowFruits();  // 열매 시각적으로 표시
    }
}
```

**조건:**
- `!ready`: 아직 열매가 없는 상태
- `Time.time > timer`: 타이머가 지난 상태
- 두 조건을 모두 만족하면 열매 표시

---

## ⏱️ 리스폰 시간 계산

### 시간 계산 공식

```
총 리스폰 시간 = 타입별 기본 시간 + 랜덤 지연 (0~10초)
```

### 예시

**Green 덤불 (respawnTime[0] = 3초):**
- 최소: 3 + 0 = **3초**
- 최대: 3 + 10 = **13초**

**Cyan 덤불 (respawnTime[1] = 5초):**
- 최소: 5 + 0 = **5초**
- 최대: 5 + 10 = **15초**

**Yellow 덤불 (respawnTime[2] = 7초):**
- 최소: 7 + 0 = **7초**
- 최대: 7 + 10 = **17초**

### 랜덤 지연의 목적

**`additionalRandomRespawnDelay = 10f`**의 역할:
- 모든 덤불이 동시에 열매를 생성하는 것을 방지
- 자연스러운 점진적 등장 효과
- 게임플레이의 다양성 증가

---

## 📊 타임라인 예시

### 게임 시작부터 열매 등장까지

```
[게임 시작: Time.time = 0]
    ↓
[모든 덤불]
    - ready = false
    - 열매 시각적으로 숨김
    - 타이머 설정
        Green: 0 + 3 + Random(0~10) = 3~13초
        Cyan:  0 + 5 + Random(0~10) = 5~15초
        Yellow: 0 + 7 + Random(0~10) = 7~17초
    ↓
[3초 후]
    - 일부 Green 덤불의 열매 등장 (가장 빠름)
    ↓
[5초 후]
    - 일부 Cyan 덤불의 열매 등장
    ↓
[7초 후]
    - 일부 Yellow 덤불의 열매 등장
    ↓
[13~17초 후]
    - 모든 덤불의 열매가 등장 완료
```

---

## 🎮 수확 후 리스폰

### 수확 시 (BushFruits.HarvestFruit())

```csharp
public int HarvestFruit()
{
    ready = false;  // 열매 상태를 false로 변경
    bushVisual.HideFruits();  // 열매 시각적으로 숨김
    
    // 다음 리스폰 타이머 설정
    timer = Time.time
          + respawnTime[(int)bushVisual.GetVariant()]
          + Random.Range(0f, additionalRandomRespawnDelay);
    
    return 2;
}
```

**특징:**
- 수확 후에도 동일한 메커니즘으로 리스폰
- 타입별 기본 시간 + 랜덤 지연
- 덤불마다 다른 시간에 다시 열매 생성

---

## 🔧 설정 가능한 파라미터

### Unity 에디터에서 설정

**BushFruits 컴포넌트:**
- `respawnTime[]`: 타입별 기본 리스폰 시간 배열
  - `respawnTime[0]`: Green 덤불 (기본값: 3초)
  - `respawnTime[1]`: Cyan 덤불 (기본값: 5초)
  - `respawnTime[2]`: Yellow 덤불 (기본값: 7초)
- `additionalRandomRespawnDelay`: 추가 랜덤 지연 (기본값: 10초)

### 리스폰 시간 조정 방법

**더 빠르게 나타나게 하려면:**
- `respawnTime` 배열의 값을 줄이기
- `additionalRandomRespawnDelay` 값을 줄이기

**예시:**
```csharp
respawnTime[0] = 1;  // Green: 1초
respawnTime[1] = 2;  // Cyan: 2초
respawnTime[2] = 3;  // Yellow: 3초
additionalRandomRespawnDelay = 5f;  // 랜덤 지연: 0~5초
```

**게임 시작 시 바로 나타나게 하려면:**
```csharp
void Start()
{
    ready = false;
    bushVisual.HideAllFruitsInstant();
    
    // 타이머를 0으로 설정하면 즉시 나타남
    timer = Time.time;  // 또는 timer = 0;
}
```

---

## 🎯 왜 이렇게 설계되었나요?

### 게임 디자인 관점

1. **게임 밸런스**
   - 플레이어가 게임 시작 즉시 모든 열매를 수확하는 것을 방지
   - 시간 압박감 조성

2. **자연스러운 느낌**
   - 덤불마다 다른 시간에 열매가 나타나 자연스러움
   - 동시에 모든 열매가 나타나는 것보다 현실적

3. **게임플레이 흐름**
   - 플레이어가 맵을 탐색하는 동안 열매가 점진적으로 등장
   - 지루함 방지

4. **재사용성**
   - 수확 후에도 동일한 메커니즘으로 리스폰
   - 일관된 게임플레이 경험

---

## 💡 열매를 즉시 나타나게 하려면?

### 방법 1: 타이머를 0으로 설정

```csharp
void Start()
{
    ready = false;
    bushVisual.HideAllFruitsInstant();
    
    // 즉시 나타나도록 타이머를 현재 시간으로 설정
    timer = Time.time;  // 또는 timer = 0;
}
```

### 방법 2: Start()에서 바로 표시

```csharp
void Start()
{
    ready = true;  // 바로 ready 상태로 설정
    // HideAllFruitsInstant() 호출 안 함
    // 또는 바로 ShowFruits() 호출
    bushVisual.ShowFruits();
}
```

### 방법 3: 리스폰 시간을 매우 짧게 설정

- Unity 에디터에서 `respawnTime` 배열의 모든 값을 0.1초로 설정
- `additionalRandomRespawnDelay`를 0으로 설정

---

## 📐 코드 흐름도

```
[게임 시작]
    ↓
[BushFruits.Start() 실행]
    ↓
ready = false
HideAllFruitsInstant() → 열매 숨김
timer = Time.time + respawnTime[타입] + Random(0~10)
    ↓
[Update() 매 프레임 실행]
    ↓
!ready && Time.time > timer?
    ├─ NO → 계속 대기
    └─ YES
        ↓
ready = true
ShowFruits() → 열매 표시
    ↓
[열매가 보임]
    ↓
[플레이어가 수확]
    ↓
ready = false
HideFruits() → 열매 숨김
timer = Time.time + respawnTime[타입] + Random(0~10)
    ↓
[다시 리스폰 대기]
```

---

## 🎯 요약

게임 시작 시 열매가 안 보이는 이유:

1. ✅ **의도적 설계**: 게임 밸런스를 위한 의도적인 지연
2. ✅ **타입별 기본 시간**: 덤불 타입마다 다른 리스폰 시간
3. ✅ **랜덤 지연**: 덤불마다 다른 시간에 나타나도록 (0~10초)
4. ✅ **점진적 등장**: 모든 덤불이 동시에 나타나지 않음
5. ✅ **자연스러운 느낌**: 현실적인 열매 성장 시뮬레이션

**리스폰 시간:**
- Green: 3초 + 랜덤(0~10초) = **3~13초**
- Cyan: 5초 + 랜덤(0~10초) = **5~15초**
- Yellow: 7초 + 랜덤(0~10초) = **7~17초**

이 메커니즘은 게임의 재미와 밸런스를 위해 의도적으로 설계된 것입니다!

