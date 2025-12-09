# 열매 아이콘 UI 표시 메커니즘 상세 분석

## 📋 개요

열매를 수확하면 우측 상단에 해당 열매 타입의 아이콘이 자동으로 표시됩니다. 이 시스템은 **실시간 폴링 방식**으로 작동하여, 가방의 상태가 변경될 때마다 UI가 자동으로 업데이트됩니다.

---

## 🔄 전체 작동 흐름

### 데이터 흐름도

```
[플레이어가 덤불에서 열매 수확]
        ↓
[PlayerHarvest.cs]
    bush.GetFruitVariant() → 열매 타입 확인
    bush.HarvestFruit() → 열매 개수 획득
        ↓
[PlayerBackpack.cs]
    backpack.AddFruits(amount, fruitType)
        ↓
    current += amount (열매 개수 증가)
    currentFruitType = fruitType (열매 타입 저장)
        ↓
[FruitIconUI.cs - Update() 매 프레임 실행]
    backpack.current > 0? (열매가 있는가?)
    backpack.currentFruitType.HasValue? (타입이 있는가?)
        ↓
    YES → fruitImage.enabled = true (아이콘 표시)
    fruitImage.sprite = fruitSprites[fruitTypeIndex] (스프라이트 변경)
        ↓
[UI에 열매 아이콘 표시]
```

---

## 🎯 핵심 컴포넌트

### 1. PlayerHarvest.cs - 열매 수확

**수확 시 열매 타입 전달:**
```csharp
BushVariant fruitType = bush.GetFruitVariant();  // 덤불의 열매 타입 확인
backpack.AddFruits(bush.HarvestFruit(), fruitType);  // 가방에 열매와 타입 저장
```

**역할:**
- 덤불에서 열매 타입을 가져옴
- 가방에 열매 개수와 타입을 함께 전달

### 2. PlayerBackpack.cs - 열매 저장

**열매 추가 메서드:**
```csharp
public void AddFruits(int amount, BushVariant fruitType)
{
    current += amount;                    // 열매 개수 증가
    currentFruitType = fruitType;        // 열매 타입 저장 ⭐
    if (current > max)
    {
        current = max;
    }
}
```

**핵심 필드:**
```csharp
public int current;                        // 현재 열매 개수
public BushVariant? currentFruitType;     // 현재 열매 타입 (nullable)
```

**특징:**
- `currentFruitType`은 nullable 타입 (`BushVariant?`)
- 가방이 비어있으면 `null`
- 열매가 있으면 `Green`, `Cyan`, `Yellow` 중 하나

**열매 제거 시:**
```csharp
public int TakeFruits()
{
    int ret = current;
    current = 0;
    currentFruitType = null;  // 타입도 초기화 ⭐
    return ret;
}
```

### 3. FruitIconUI.cs - UI 표시

**Update() 메서드 (매 프레임 실행):**
```csharp
void Update()
{
    if (backpack != null && fruitImage != null)
    {
        // 열매가 있고 타입이 있으면 표시
        if (backpack.current > 0 && backpack.currentFruitType.HasValue)
        {
            // 열매 타입 가져오기
            BushVariant fruitType = backpack.currentFruitType.Value;
            int fruitTypeIndex = (int)fruitType;  // enum을 int로 변환
            
            // 아이콘 활성화
            if (!fruitImage.enabled)
            {
                fruitImage.enabled = true;
            }
            
            // 스프라이트 업데이트
            if (fruitTypeIndex >= 0 && fruitTypeIndex < fruitSprites.Length 
                && fruitSprites[fruitTypeIndex] != null)
            {
                fruitImage.sprite = fruitSprites[fruitTypeIndex];
            }
        }
        else
        {
            // 열매가 없으면 아이콘 숨김
            if (fruitImage.enabled)
            {
                fruitImage.enabled = false;
            }
        }
    }
}
```

**핵심 로직:**
1. **조건 확인**: `backpack.current > 0` AND `backpack.currentFruitType.HasValue`
2. **타입 변환**: `BushVariant` enum → `int` 인덱스
3. **스프라이트 선택**: `fruitSprites[fruitTypeIndex]` 배열에서 선택
4. **UI 업데이트**: Image 컴포넌트 활성화 및 스프라이트 변경

---

## 🎨 열매 타입과 스프라이트 매핑

### BushVariant Enum

```csharp
public enum BushVariant { Green, Cyan, Yellow }
```

**인덱스 매핑:**
- `Green` = 0
- `Cyan` = 1
- `Yellow` = 2

### FruitIconUI 스프라이트 배열

```csharp
[SerializeField] Sprite[] fruitSprites = new Sprite[3];
```

**Unity 에디터 설정:**
- `fruitSprites[0]` = Green 열매 스프라이트 (fruit0P2)
- `fruitSprites[1]` = Cyan 열매 스프라이트 (fruit1P2)
- `fruitSprites[2]` = Yellow 열매 스프라이트 (fruit2P2)

**중요:** 배열 순서가 `BushVariant` enum 순서와 일치해야 합니다!

---

## 🔍 상세 작동 시나리오

### 시나리오 1: Green 열매 수확

```
1. 플레이어가 Green 덤불에서 열매 수확
   ↓
2. PlayerHarvest: fruitType = BushVariant.Green
   ↓
3. PlayerBackpack: 
   - current = 2 (열매 2개 추가)
   - currentFruitType = BushVariant.Green
   ↓
4. FruitIconUI (다음 프레임):
   - backpack.current > 0? → YES (2 > 0)
   - backpack.currentFruitType.HasValue? → YES (Green)
   - fruitTypeIndex = (int)Green = 0
   - fruitImage.sprite = fruitSprites[0] (Green 열매 이미지)
   - fruitImage.enabled = true
   ↓
5. UI에 Green 열매 아이콘 표시 ✅
```

### 시나리오 2: 다른 타입 열매 추가 수확

```
1. 가방에 Green 열매 2개 있음
   ↓
2. 플레이어가 Cyan 덤불에서 열매 수확
   ↓
3. PlayerBackpack:
   - current = 2 + 2 = 4
   - currentFruitType = BushVariant.Cyan (덮어쓰기) ⚠️
   ↓
4. FruitIconUI:
   - fruitTypeIndex = (int)Cyan = 1
   - fruitImage.sprite = fruitSprites[1] (Cyan 열매 이미지)
   ↓
5. UI가 Green → Cyan으로 변경 ✅
```

**주의:** 가방에 이미 열매가 있어도, 새로운 열매를 수확하면 타입이 덮어씌워집니다!

### 시나리오 3: 아티팩트에 열매 전달

```
1. 가방에 Green 열매 10개 있음
   - UI에 Green 아이콘 표시 중
   ↓
2. 플레이어가 아티팩트에 열매 전달
   ↓
3. PlayerBackpack:
   - TakeFruits() 호출
   - current = 0
   - currentFruitType = null
   ↓
4. FruitIconUI (다음 프레임):
   - backpack.current > 0? → NO (0 > 0)
   - fruitImage.enabled = false
   ↓
5. UI에서 열매 아이콘 사라짐 ✅
```

---

## ⚙️ 기술적 세부사항

### 1. 실시간 폴링 (Polling)

**방식:**
- `FruitIconUI.Update()`가 매 프레임 실행
- 가방 상태를 지속적으로 확인
- 변경 사항이 있으면 즉시 UI 업데이트

**장점:**
- 구현이 간단
- 이벤트 시스템 불필요
- 안정적

**단점:**
- 매 프레임 체크 (성능 영향 미미)

### 2. Image 컴포넌트 활성화/비활성화

**방식:**
```csharp
fruitImage.enabled = true;   // 표시
fruitImage.enabled = false;  // 숨김
```

**특징:**
- GameObject를 비활성화하지 않음
- Image 컴포넌트만 활성화/비활성화
- 게임 시작 시 Image는 비활성화 상태

### 3. Nullable 타입 사용

```csharp
public BushVariant? currentFruitType;  // nullable
```

**이유:**
- 가방이 비어있을 때 타입이 없음을 표현
- `HasValue`로 타입 존재 여부 확인 가능
- `null` 체크로 안전하게 처리

---

## 🎯 UI 업데이트 조건

### 아이콘 표시 조건 (모두 만족해야 함)

1. ✅ `backpack != null` (가방 참조가 있음)
2. ✅ `fruitImage != null` (이미지 컴포넌트가 있음)
3. ✅ `backpack.current > 0` (열매가 1개 이상)
4. ✅ `backpack.currentFruitType.HasValue` (타입이 있음)

### 아이콘 숨김 조건

1. ✅ `backpack.current == 0` (열매가 없음)
2. ✅ `!backpack.currentFruitType.HasValue` (타입이 없음)

---

## 🔧 Unity 에디터 설정

### FruitIconUI 컴포넌트 설정

```
Fruit Icon UI Script:
├─ Backpack: Player (PlayerBackpack 컴포넌트)
├─ Fruit Image: FruitIcon (Image 컴포넌트)
└─ Fruit Sprites:
    ├─ Element 0: fruit0P2 (Green 열매)
    ├─ Element 1: fruit1P2 (Cyan 열매)
    └─ Element 2: fruit2P2 (Yellow 열매)
```

### 초기 상태

- **FruitIcon GameObject**: 활성화 ✅
- **FruitIcon Image 컴포넌트**: 비활성화 ❌ (게임 시작 시)

---

## 📊 상태 변화 타임라인

```
[게임 시작]
    ↓
FruitIcon Image: disabled (숨김)
    ↓
[플레이어가 Green 열매 수확]
    ↓
Frame 1: backpack.current = 2, currentFruitType = Green
    ↓
Frame 2: FruitIconUI.Update() 실행
    - 조건 확인: current > 0 ✅, HasValue ✅
    - fruitImage.enabled = true
    - fruitImage.sprite = fruitSprites[0]
    ↓
[UI에 Green 아이콘 표시]
    ↓
[플레이어가 Cyan 열매 추가 수확]
    ↓
Frame N: backpack.current = 4, currentFruitType = Cyan
    ↓
Frame N+1: FruitIconUI.Update() 실행
    - fruitImage.sprite = fruitSprites[1] (스프라이트만 변경)
    ↓
[UI가 Cyan 아이콘으로 변경]
    ↓
[플레이어가 아티팩트에 열매 전달]
    ↓
Frame M: backpack.current = 0, currentFruitType = null
    ↓
Frame M+1: FruitIconUI.Update() 실행
    - 조건 확인: current > 0 ❌
    - fruitImage.enabled = false
    ↓
[UI에서 아이콘 사라짐]
```

---

## 🐛 주의사항 및 제한사항

### 1. 열매 타입 덮어쓰기

**문제:**
- 가방에 Green 열매가 있어도 Cyan 열매를 수확하면 타입이 Cyan으로 변경됨
- 혼합 타입을 지원하지 않음

**현재 동작:**
```
가방: Green 10개
→ Cyan 2개 수확
→ 가방: Cyan 12개 (Green이 사라진 것처럼 보임)
```

### 2. 스프라이트 배열 순서

**중요:**
- `fruitSprites` 배열의 순서가 `BushVariant` enum 순서와 일치해야 함
- 순서가 다르면 잘못된 이미지가 표시됨

### 3. 성능 고려사항

**현재:**
- 매 프레임 `Update()`에서 조건 확인
- 대부분의 경우 성능 영향 없음

**최적화 가능:**
- 이벤트 기반 시스템으로 변경 (AddFruits/TakeFruits 호출 시에만 업데이트)

---

## 💡 개선 가능한 부분

### 1. 이벤트 기반 시스템

```csharp
// PlayerBackpack.cs
public event Action<int, BushVariant?> OnFruitsChanged;

public void AddFruits(int amount, BushVariant fruitType)
{
    // ... 기존 코드 ...
    OnFruitsChanged?.Invoke(current, currentFruitType);
}

// FruitIconUI.cs
void Start()
{
    backpack.OnFruitsChanged += UpdateFruitIcon;
}

void UpdateFruitIcon(int count, BushVariant? type)
{
    // UI 업데이트
}
```

**장점:**
- 매 프레임 체크 불필요
- 상태 변경 시에만 업데이트
- 더 효율적

### 2. 혼합 타입 지원

```csharp
// 여러 타입의 열매를 동시에 저장
Dictionary<BushVariant, int> fruits = new Dictionary<BushVariant, int>();
```

**장점:**
- 여러 타입의 열매를 동시에 보관 가능
- UI에 여러 아이콘 표시 가능

---

## 🎯 요약

열매 아이콘 UI 시스템은 다음과 같이 작동합니다:

1. **수확 시**: `PlayerHarvest` → `PlayerBackpack.AddFruits()` → 열매 타입 저장
2. **표시 시**: `FruitIconUI.Update()` → 가방 상태 확인 → 스프라이트 선택 → UI 업데이트
3. **전달 시**: `PlayerBackpack.TakeFruits()` → 타입 초기화 → UI 숨김

**핵심 포인트:**
- ✅ 실시간 폴링 방식으로 작동
- ✅ 열매 타입에 따라 다른 스프라이트 표시
- ✅ 가방이 비어있으면 자동으로 숨김
- ⚠️ 마지막으로 수확한 열매 타입만 표시 (혼합 타입 미지원)

이 시스템은 간단하고 직관적이며, 플레이어가 현재 가진 열매 타입을 쉽게 확인할 수 있게 해줍니다.

