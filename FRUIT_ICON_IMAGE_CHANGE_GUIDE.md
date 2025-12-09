# 열매 아이콘 이미지 변경 가이드

## 📋 개요

현재 시스템은 **마지막으로 수확한 열매 타입**만 UI에 표시합니다. 이 가이드는 Unity 에디터에서 열매 아이콘 이미지를 변경하는 방법을 설명합니다.

---

## 🎯 현재 작동 방식

### 마지막 수확 열매 타입만 표시

현재 `FruitIconUI.cs`는 다음과 같이 작동합니다:

```csharp
// PlayerBackpack에서 마지막으로 수확한 열매 타입 저장
currentFruitType = fruitType;  // 새로운 열매를 수확하면 덮어쓰기

// FruitIconUI에서 마지막 타입의 이미지 표시
BushVariant fruitType = backpack.currentFruitType.Value;
int fruitTypeIndex = (int)fruitType;
fruitImage.sprite = fruitSprites[fruitTypeIndex];
```

**특징:**
- ✅ 마지막으로 수확한 열매 타입만 저장됨
- ✅ 해당 타입의 이미지만 UI에 표시됨
- ⚠️ 이전에 수확한 다른 타입의 열매는 타입 정보가 사라짐

---

## 🖼️ Unity 에디터에서 이미지 변경하기

### 방법 1: FruitIconUI 컴포넌트에서 직접 변경

1. **씬 열기**
   - `Assets > Scenes > level.unity` 열기

2. **FruitIcon GameObject 찾기**
   - Hierarchy 창에서 `Canvas > FruitIcon` 찾기
   - 또는 검색창에 "FruitIcon" 입력

3. **Fruit Icon UI Script 컴포넌트 확인**
   - Inspector 창에서 `Fruit Icon UI Script` 컴포넌트 찾기
   - `Fruit Sprites` 배열 확인:
     ```
     Fruit Sprites (3)
     ├─ Element 0: [현재 Green 열매 스프라이트]
     ├─ Element 1: [현재 Cyan 열매 스프라이트]
     └─ Element 2: [현재 Yellow 열매 스프라이트]
     ```

4. **스프라이트 변경**
   - 변경하고 싶은 Element 옆의 **원형 아이콘** (🎯) 클릭
   - 또는 **None** 필드를 클릭하여 드롭다운 열기
   - 원하는 스프라이트 선택
   - 또는 Project 창에서 스프라이트를 **드래그 앤 드롭**

5. **적용 확인**
   - 게임을 실행하여 열매를 수확하면 새로운 이미지가 표시됨

### 방법 2: Project 창에서 스프라이트 찾기

1. **스프라이트 위치**
   - `Assets > Sprites` 폴더 확인
   - 열매 관련 스프라이트 파일 찾기:
     - `fruit0P2` (Green 열매)
     - `fruit1P2` (Cyan 열매)
     - `fruit2P2` (Yellow 열매)

2. **새 스프라이트 사용**
   - Project 창에서 원하는 스프라이트 찾기
   - FruitIcon의 Inspector로 드래그 앤 드롭
   - 해당 Element에 할당

---

## 🔧 코드에서 이미지 참조 변경하기

만약 다른 스프라이트를 코드에서 직접 참조하고 싶다면:

### 옵션 1: Resources 폴더 사용

1. **스프라이트를 Resources 폴더로 이동**
   ```
   Assets/
     └── Resources/
         └── Fruits/
             ├── fruit0P2.png
             ├── fruit1P2.png
             └── fruit2P2.png
   ```

2. **코드 수정**
   ```csharp
   void Start()
   {
       // Resources에서 스프라이트 로드
       fruitSprites[0] = Resources.Load<Sprite>("Fruits/fruit0P2");
       fruitSprites[1] = Resources.Load<Sprite>("Fruits/fruit1P2");
       fruitSprites[2] = Resources.Load<Sprite>("Fruits/fruit2P2");
   }
   ```

### 옵션 2: 직접 스프라이트 할당

```csharp
[SerializeField] Sprite greenFruitSprite;
[SerializeField] Sprite cyanFruitSprite;
[SerializeField] Sprite yellowFruitSprite;

void Update()
{
    // ...
    Sprite spriteToUse = null;
    switch(fruitType)
    {
        case BushVariant.Green:
            spriteToUse = greenFruitSprite;
            break;
        case BushVariant.Cyan:
            spriteToUse = cyanFruitSprite;
            break;
        case BushVariant.Yellow:
            spriteToUse = yellowFruitSprite;
            break;
    }
    
    if(spriteToUse != null)
    {
        fruitImage.sprite = spriteToUse;
    }
}
```

---

## 📐 스프라이트 배열 순서

**중요:** `fruitSprites` 배열의 순서는 `BushVariant` enum 순서와 일치해야 합니다!

```
BushVariant Enum:
├─ Green = 0
├─ Cyan = 1
└─ Yellow = 2

fruitSprites 배열:
├─ [0] = Green 열매 스프라이트
├─ [1] = Cyan 열매 스프라이트
└─ [2] = Yellow 열매 스프라이트
```

**순서가 다르면:**
- Green 열매를 수확했는데 Cyan 이미지가 표시될 수 있음
- 잘못된 이미지가 표시될 수 있음

---

## 🎨 이미지 변경 예시

### 예시 1: Green 열매 이미지만 변경

1. Hierarchy에서 `FruitIcon` 선택
2. Inspector에서 `Fruit Icon UI Script` 찾기
3. `Fruit Sprites` 배열의 `Element 0` 클릭
4. 새로운 Green 열매 스프라이트 선택
5. 게임 실행하여 Green 열매 수확 시 새 이미지 확인

### 예시 2: 모든 열매 이미지 변경

1. `Fruit Sprites` 배열의 각 Element에 새로운 스프라이트 할당:
   - Element 0: 새로운 Green 열매 이미지
   - Element 1: 새로운 Cyan 열매 이미지
   - Element 2: 새로운 Yellow 열매 이미지

---

## 🔍 현재 설정 확인하기

### Unity 에디터에서 확인

1. **FruitIcon 선택**
   - Hierarchy: `Canvas > FruitIcon`

2. **Inspector 확인**
   ```
   Fruit Icon UI Script
   ├─ Backpack: Player (PlayerBackpack)
   ├─ Fruit Image: FruitIcon (Image)
   └─ Fruit Sprites (3)
       ├─ Element 0: [스프라이트 이름]
       ├─ Element 1: [스프라이트 이름]
       └─ Element 2: [스프라이트 이름]
   ```

3. **스프라이트 미리보기**
   - 각 Element 옆에 스프라이트 미리보기 표시
   - 클릭하면 Inspector 하단에 상세 정보 표시

---

## ⚠️ 주의사항

### 1. 스프라이트가 null인 경우

**문제:**
- `fruitSprites[fruitTypeIndex]`가 `null`이면 이미지가 표시되지 않음

**해결:**
- Unity 에디터에서 모든 Element에 스프라이트 할당 확인
- 코드에서 null 체크가 있지만, 스프라이트는 반드시 할당해야 함

### 2. 배열 크기

**현재:**
- 배열 크기는 3으로 고정 (Green, Cyan, Yellow)

**확장 시:**
- 새로운 열매 타입을 추가하려면 `BushVariant` enum과 배열 크기 모두 수정 필요

### 3. 스프라이트 해상도

**권장:**
- UI에 표시될 크기에 맞는 해상도 사용
- 너무 큰 이미지는 메모리 낭비
- 너무 작은 이미지는 흐릿하게 보일 수 있음

---

## 🎯 요약

열매 아이콘 이미지를 변경하려면:

1. ✅ **Unity 에디터에서 변경** (가장 간단)
   - Hierarchy에서 `FruitIcon` 선택
   - Inspector에서 `Fruit Sprites` 배열 수정
   - 각 Element에 원하는 스프라이트 할당

2. ✅ **현재 시스템은 이미 마지막 수확 열매만 표시**
   - 추가 코드 수정 불필요
   - Unity 에디터에서 이미지만 변경하면 됨

3. ✅ **배열 순서 중요**
   - Element 0 = Green
   - Element 1 = Cyan
   - Element 2 = Yellow

이제 Unity 에디터에서 `FruitIcon`의 `Fruit Sprites` 배열을 수정하여 원하는 열매 이미지로 변경할 수 있습니다!

