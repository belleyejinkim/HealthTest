# 아티팩트 열매 전달 메커니즘 상세 분석

## 📋 개요

아티팩트에 열매를 전달하는 것은 **자동 충돌 감지 시스템**을 사용합니다. 플레이어가 아티팩트의 **트리거 영역**에 접근하면 자동으로 열매가 전달됩니다. **별도의 키 입력이 필요 없습니다.**

---

## 🎯 작동 방식

### 핵심 메커니즘: OnTriggerEnter2D

아티팩트는 Unity의 **2D 트리거 충돌 시스템**을 사용합니다.

```csharp
private void OnTriggerEnter2D(Collider2D collision)
{
    if(collision.GetComponent<PlayerBackpack>() != null)
    {
        if(collision.GetComponent<PlayerBackpack>().current != 0)
        {
            audioSource.Play();
        }
        health += collision.GetComponent<PlayerBackpack>().TakeFruits();
        if(health > maxHealth)
        {
            health = maxHealth;
        }
    }
}
```

---

## 🔄 전달 프로세스

### 전체 플로우차트

```
[플레이어가 아티팩트 근처로 이동]
        ↓
[아티팩트의 트리거 영역에 진입]
        ↓
[OnTriggerEnter2D() 자동 호출]
        ↓
[충돌한 오브젝트가 PlayerBackpack 컴포넌트를 가지고 있는가?]
    ├─ NO → 아무것도 하지 않음
    └─ YES
        ↓
[가방에 열매가 있는가? (current != 0)]
    ├─ NO → 아무것도 하지 않음
    └─ YES
        ↓
[회복 사운드 재생]
        ↓
[가방의 모든 열매 가져오기]
    (TakeFruits() 호출)
        ↓
[아티팩트 건강 회복]
    (health += 열매 개수)
        ↓
[최대 건강 초과 확인]
    ├─ 초과 → health = maxHealth
    └─ 미만 → 그대로 유지
        ↓
[완료]
```

---

## 🔧 상세 작동 원리

### 1. 트리거 충돌 감지

**필수 설정:**
- 아티팩트 GameObject에 **Collider2D** 컴포넌트 필요
- Collider2D의 **Is Trigger** 옵션이 **체크**되어 있어야 함
- 플레이어 GameObject에도 **Collider2D** 컴포넌트 필요 (Trigger 체크 안 함)

**물리 설정:**
```
Artifact:
  - Collider2D (Is Trigger = true)
  
Player:
  - Collider2D (Is Trigger = false)
  - Rigidbody2D (필수)
```

### 2. 진입 감지

**OnTriggerEnter2D의 특징:**
- **한 번만 호출**: 트리거 영역에 처음 진입할 때만 실행
- **자동 실행**: Unity 물리 엔진이 자동으로 호출
- **실시간 감지**: 매 프레임 충돌을 체크

**시각적 표현:**
```
┌─────────────────────────┐
│   아티팩트 트리거 영역    │
│                         │
│      [Artifact]        │
│                         │
│  ┌───────────────┐     │
│  │               │     │
│  │   (영역 밖)    │     │
│  │               │     │
│  └───────────────┘     │
│        ↓               │
│    [Player]            │
│        ↓               │
│  ┌───────────────┐     │
│  │               │     │
│  │ (영역 안 진입) │     │
│  │               │     │
│  └───────────────┘     │
│                         │
│  → OnTriggerEnter2D 호출!│
└─────────────────────────┘
```

### 3. 컴포넌트 확인

```csharp
if(collision.GetComponent<PlayerBackpack>() != null)
```

**의미:**
- 충돌한 오브젝트가 `PlayerBackpack` 컴포넌트를 가지고 있는지 확인
- 플레이어만 반응하도록 필터링
- 다른 오브젝트(적, 덤불 등)는 무시

### 4. 열매 존재 확인

```csharp
if(collision.GetComponent<PlayerBackpack>().current != 0)
```

**의미:**
- 가방에 열매가 있는지 확인 (`current > 0`)
- 열매가 없으면 사운드도 재생하지 않음
- 불필요한 처리 방지

### 5. 사운드 재생

```csharp
audioSource.Play();
```

**조건:**
- 열매가 있을 때만 재생
- 아티팩트의 AudioSource 컴포넌트 사용
- 회복 사운드 효과

### 6. 열매 전달 및 건강 회복

```csharp
health += collision.GetComponent<PlayerBackpack>().TakeFruits();
```

**TakeFruits() 메서드:**
```csharp
public int TakeFruits()
{
    int ret = current;        // 현재 열매 개수 저장
    current = 0;              // 가방 비우기
    currentFruitType = null;  // 열매 타입 초기화
    return ret;               // 열매 개수 반환
}
```

**건강 회복 계산:**
- 각 열매 = **2 건강 포인트**
- 예: 가방에 10개 열매 → 20 건강 회복
- 예: 가방에 30개 열매 → 60 건강 회복

### 7. 최대 건강 제한

```csharp
if(health > maxHealth)
{
    health = maxHealth;
}
```

**의미:**
- 건강이 최대값을 초과하지 않도록 제한
- 초과분은 버려짐 (손실)

---

## 📊 전달 조건 체크리스트

열매가 전달되려면 다음 조건을 **모두** 만족해야 합니다:

1. ✅ **트리거 설정**: 아티팩트의 Collider2D가 Is Trigger로 설정됨
2. ✅ **플레이어 충돌체**: 플레이어에 Collider2D가 있음
3. ✅ **물리 엔진**: 플레이어에 Rigidbody2D가 있음
4. ✅ **영역 진입**: 플레이어가 아티팩트 트리거 영역에 진입
5. ✅ **컴포넌트**: 충돌 오브젝트가 PlayerBackpack 컴포넌트를 가짐
6. ✅ **열매 존재**: 가방에 열매가 있음 (`current > 0`)

---

## 🎮 게임플레이 특징

### 자동 전달의 장점

1. **직관적**: 별도 키 입력 불필요
2. **빠른 플레이**: 접촉만으로 즉시 전달
3. **자연스러움**: 물리 기반 상호작용

### 주의사항

1. **한 번만 실행**: `OnTriggerEnter2D`는 진입 시 한 번만 호출
   - 영역 안에 계속 있으면 추가 전달 안 됨
   - 나갔다가 다시 들어와야 재전달 가능

2. **전체 전달**: 가방의 모든 열매가 한 번에 전달됨
   - 일부만 전달하는 기능 없음
   - 가방이 비워짐

3. **즉시 처리**: 진입 즉시 전달
   - 확인 메시지 없음
   - 되돌릴 수 없음

---

## 🔄 수확 → 전달 전체 사이클

```
[1. 수확 단계]
    E/Space 키 입력
        ↓
    덤불에서 열매 수확 (2개)
        ↓
    가방에 저장 (current += 2)
        ↓

[2. 이동 단계]
    WASD로 이동
        ↓
    아티팩트 근처로 이동
        ↓

[3. 전달 단계]
    아티팩트 트리거 영역 진입
        ↓
    OnTriggerEnter2D 자동 호출
        ↓
    가방의 모든 열매 전달
        ↓
    아티팩트 건강 회복
        ↓
    가방 비우기 (current = 0)
        ↓

[4. 반복]
    다시 덤불로 이동하여 수확
        ↓
    (1단계로 돌아감)
```

---

## 💡 최적화 및 개선 가능한 부분

### 현재 구현의 장점
- ✅ 자동화된 시스템으로 사용자 편의성 높음
- ✅ 물리 엔진 활용으로 안정적
- ✅ 간단하고 명확한 로직

### 개선 가능한 부분

1. **연속 전달 방지**
   ```csharp
   // 현재: 나갔다가 다시 들어와야 재전달
   // 개선: 쿨다운 추가 가능
   ```

2. **부분 전달**
   ```csharp
   // 현재: 전체 전달만 가능
   // 개선: 일부만 전달하는 옵션 추가 가능
   ```

3. **시각적 피드백 강화**
   ```csharp
   // 현재: 사운드만 재생
   // 개선: 파티클 효과, UI 메시지 등 추가 가능
   ```

4. **확인 메시지**
   ```csharp
   // 현재: 즉시 전달
   // 개선: 확인 대화상자 추가 가능
   ```

---

## 🎯 수확 vs 전달 비교

| 항목 | 수확 (Harvest) | 전달 (Delivery) |
|------|---------------|----------------|
| **입력** | E 또는 Space 키 | 자동 (키 입력 불필요) |
| **조건** | 덤불 근처 + 열매 있음 | 아티팩트 근처 + 가방에 열매 있음 |
| **감지 방식** | Physics2D.OverlapCircle | OnTriggerEnter2D |
| **반경** | harvestRadius | 트리거 Collider 크기 |
| **실행 시점** | 키 입력 시 | 영역 진입 시 |
| **결과** | 가방에 열매 추가 | 아티팩트 건강 회복 |

---

## 📐 물리 설정 가이드

### 아티팩트 설정

```
GameObject: Artifact
├─ Transform
├─ SpriteRenderer
├─ Collider2D
│   ├─ Is Trigger: ✅ (체크)
│   └─ Shape: Circle/Box (원하는 크기)
└─ AudioSource
    └─ AudioClip: 회복 사운드
```

### 플레이어 설정

```
GameObject: Player
├─ Transform
├─ SpriteRenderer
├─ Rigidbody2D
│   └─ Body Type: Dynamic
├─ Collider2D
│   └─ Is Trigger: ❌ (체크 안 함)
└─ PlayerBackpack (컴포넌트)
```

---

## 🐛 문제 해결

### 열매가 전달되지 않는 경우

1. **트리거 설정 확인**
   - 아티팩트의 Collider2D에서 Is Trigger가 체크되어 있는지 확인

2. **플레이어 Rigidbody2D 확인**
   - 플레이어에 Rigidbody2D가 있는지 확인
   - Body Type이 Dynamic인지 확인

3. **레이어 설정 확인**
   - 아티팩트와 플레이어가 서로 충돌할 수 있는 레이어에 있는지 확인

4. **컴포넌트 확인**
   - 플레이어에 PlayerBackpack 컴포넌트가 있는지 확인

5. **가방 상태 확인**
   - 가방에 열매가 있는지 확인 (`current > 0`)

---

## 📊 전달 시나리오 분석

| 상황 | 결과 |
|------|------|
| 가방에 열매 10개, 아티팩트 진입 | ✅ 20 건강 회복, 가방 비움 |
| 가방에 열매 0개, 아티팩트 진입 | ❌ 아무것도 하지 않음 |
| 가방에 열매 30개, 건강 95/100 | ✅ 건강 100/100 (최대치), 5 포인트 손실 |
| 가방에 열매 5개, 건강 50/100 | ✅ 건강 60/100, 가방 비움 |
| 아티팩트 영역 안에 계속 있음 | ❌ 추가 전달 안 됨 (나갔다가 다시 들어와야 함) |

---

## 🎯 요약

아티팩트에 열매를 전달하는 시스템은:

1. **자동화**: 키 입력 없이 자동으로 작동
2. **물리 기반**: Unity의 트리거 충돌 시스템 사용
3. **즉시 처리**: 영역 진입 시 즉시 전달
4. **전체 전달**: 가방의 모든 열매를 한 번에 전달
5. **건강 회복**: 열매 1개당 2 건강 포인트 회복
6. **최대치 제한**: 건강이 최대값을 초과하지 않도록 제한

이 시스템은 플레이어가 아티팩트 근처로 이동하기만 하면 자동으로 열매를 전달받아 건강을 회복시킵니다.

