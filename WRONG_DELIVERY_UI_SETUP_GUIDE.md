# 잘못된 전달 시 lee.png 이미지 표시 설정 가이드

잘못된 아티팩트에 열매가 전달되었을 때 lee.png 이미지가 2초 동안 표시되도록 설정하는 방법입니다.
**중요**: lee.png의 위치와 크기는 choi.png(CorrectDeliveryImage)와 동일하게 설정합니다.

---

## 📋 1단계: 씬 열기

1. **Unity 에디터 실행**
2. **씬 열기**: `Assets/Scenes/level.unity` 씬 열기

---

## 📋 2단계: 이미지 파일 확인

1. **Project 창에서 이미지 확인**
   - Project 창에서 `Assets/Sprites/ArtPass 2/lee.png` 파일 확인
   - 파일이 없으면 해당 폴더에 복사

2. **이미지 Import Settings 확인** (선택사항):
   - Project 창에서 `lee.png` 클릭
   - Inspector 창에서 확인:
     - **Texture Type**: `Sprite (2D and UI)` (중요!)
     - 만약 다르다면 변경 후 **Apply** 클릭

---

## 📋 3단계: Canvas 찾기

1. **Hierarchy 창에서 `Canvas` GameObject 찾기**

---

## 📋 4단계: WrongDelivery 빈 GameObject 생성

1. **Canvas 선택**:
   - Hierarchy 창에서 `Canvas` 클릭

2. **빈 GameObject 생성**:
   - Hierarchy 창에서 `Canvas` 우클릭 → `Create Empty` 선택
   - 또는 상단 메뉴 `GameObject` → `Create Empty` 클릭

3. **이름 변경**:
   - 생성된 GameObject 이름을 `WrongDelivery`로 변경

4. **확인**:
   - Hierarchy 창에서 `Canvas` 아래에 `WrongDelivery`가 있는지 확인

---

## 📋 5단계: WrongDeliveryImage UI Image 생성

1. **WrongDelivery 선택**:
   - Hierarchy 창에서 `WrongDelivery` 클릭

2. **UI Image 생성**:
   - Hierarchy 창에서 `WrongDelivery` 우클릭 → `UI` → `Image` 선택

3. **이름 변경**:
   - 생성된 Image GameObject 이름을 `WrongDeliveryImage`로 변경

4. **확인**:
   - Hierarchy 창에서 구조 확인:
     ```
     Canvas
       └─ WrongDelivery
           └─ WrongDeliveryImage
     ```

---

## 📋 6단계: 이미지 할당

1. **WrongDeliveryImage 선택**:
   - Hierarchy 창에서 `WrongDeliveryImage` 클릭

2. **Inspector 창에서 Image 컴포넌트 확인**:
   - `Source Image` 필드가 비어있는지 확인

3. **이미지 할당**:
   - Project 창에서 `Assets/Sprites/ArtPass 2/lee.png` 찾기
   - `lee.png`를 Inspector 창의 `Source Image` 필드로 드래그 앤 드롭
   - 또는 `Source Image` 필드 옆의 원형 아이콘 클릭 → `lee.png` 선택

4. **확인**:
   - Inspector 창 하단에 "Image Size: [가로]x[세로]" 표시 확인
   - `Source Image` 필드에 `lee.png`가 표시되어 있는지 확인

---

## 📋 7단계: Image 크기 및 위치 설정 (choi.png와 동일하게)

**중요**: lee.png의 위치와 크기를 choi.png(CorrectDeliveryImage)와 동일하게 설정합니다.

### 방법 1: CorrectDeliveryImage 설정 복사 (추천)

1. **CorrectDeliveryImage 선택**:
   - Hierarchy 창에서 `CorrectDeliveryImage` 클릭

2. **Rect Transform 값 확인**:
   - Inspector 창에서 `Rect Transform` 컴포넌트의 다음 값들을 확인:
     - **Anchors**: (예: Center, Top-Center 등)
     - **Position**: X, Y, Z 값
     - **Width**: 값
     - **Height**: 값

3. **WrongDeliveryImage 선택**:
   - Hierarchy 창에서 `WrongDeliveryImage` 클릭

4. **같은 값 적용**:
   - Inspector 창의 `Rect Transform`에서:
     - **Anchors**: CorrectDeliveryImage와 동일하게 설정
     - **Position**: CorrectDeliveryImage와 동일한 X, Y, Z 값 입력
     - **Width**: CorrectDeliveryImage와 동일한 값 입력
     - **Height**: CorrectDeliveryImage와 동일한 값 입력

### 방법 2: 수동 설정 (CorrectDeliveryImage가 없는 경우)

일반적인 설정 (화면 중앙):
- **Anchors**: `Center` (0.5, 0.5)
- **Position**: 
  - `Pos X`: `0`
  - `Pos Y`: `0`
  - `Pos Z`: `0`
- **Width**: `400` (또는 원하는 크기)
- **Height**: `400` (또는 원하는 크기)

---

## 📋 8단계: WrongDeliveryUI 스크립트 추가

1. **WrongDelivery 선택**:
   - Hierarchy 창에서 `WrongDelivery` 클릭 (WrongDeliveryImage가 아님!)

2. **스크립트 추가**:
   - Inspector 창에서 `Add Component` 버튼 클릭
   - 검색창에 "WrongDeliveryUI" 입력
   - `Wrong Delivery UI` 선택

3. **확인**:
   - Inspector 창에 `Wrong Delivery UI` 컴포넌트가 추가되었는지 확인

---

## 📋 9단계: 스크립트에 Image 연결

1. **WrongDelivery 선택** (이미 선택되어 있을 수 있음)

2. **Inspector 창에서 Wrong Delivery UI 컴포넌트 확인**:
   - `Delivery Image` 필드가 비어있는지 확인

3. **Image 연결**:
   - Hierarchy 창에서 `WrongDeliveryImage` 찾기
   - `WrongDeliveryImage`를 Inspector 창의 `Delivery Image` 필드로 드래그 앤 드롭
   - 또는 `Delivery Image` 필드 옆의 원형 아이콘 클릭 → `WrongDeliveryImage` 선택

4. **확인**:
   - `Delivery Image` 필드에 `WrongDeliveryImage`가 표시되어 있는지 확인
   - `Display Duration`이 `2`로 설정되어 있는지 확인 (기본값)

---

## 📋 10단계: 초기 상태 설정 (게임 시작 시 숨김)

1. **WrongDeliveryImage 선택**:
   - Hierarchy 창에서 `WrongDeliveryImage` 클릭

2. **GameObject 비활성화**:
   - Inspector 창 상단에서 GameObject 이름 옆의 **체크박스를 해제**
   - 또는 Hierarchy 창에서 `WrongDeliveryImage` 이름 옆의 체크박스 해제

3. **확인**:
   - Hierarchy 창에서 `WrongDeliveryImage`가 회색으로 표시되거나 체크박스가 해제되어 있는지 확인

---

## 📋 11단계: 최종 확인

### 구조 확인:
Hierarchy 창에서 다음 구조가 맞는지 확인:
```
Canvas
  └─ WrongDelivery (Wrong Delivery UI 컴포넌트 있음)
      └─ WrongDeliveryImage (체크박스 해제됨, lee.png 이미지 할당됨)
```

### Inspector 확인:
1. **WrongDelivery 선택**:
   - `Wrong Delivery UI` 컴포넌트:
     - `Delivery Image`: `WrongDeliveryImage` 할당됨
     - `Display Duration`: `2`

2. **WrongDeliveryImage 선택**:
   - `Image` 컴포넌트:
     - `Source Image`: `lee.png` 할당됨
   - `Rect Transform`:
     - **Anchors**: CorrectDeliveryImage와 동일
     - **Position**: CorrectDeliveryImage와 동일
     - **Width/Height**: CorrectDeliveryImage와 동일
   - GameObject 체크박스: **해제됨** (비활성화)

---

## 📋 12단계: 테스트

1. **씬 저장**:
   - `Ctrl + S` (Windows) 또는 `Cmd + S` (Mac)

2. **게임 실행**:
   - 상단의 `Play` 버튼 클릭 (▶️)

3. **테스트 시나리오**:
   - 덤불에서 열매 수확 (E 또는 Space 키)
   - **잘못된 아티팩트**에 열매 전달 (E 또는 Space 키)
   - lee.png 이미지가 2초 동안 화면에 표시되는지 확인
   - 2초 후 자동으로 사라지는지 확인
   - **위치와 크기가 choi.png와 동일한지 확인**

4. **올바른 전달 테스트** (선택사항):
   - 올바른 아티팩트에 열매 전달
   - choi.png가 표시되고, lee.png는 표시되지 않는지 확인

---

## 🔧 문제 해결

### 이미지가 표시되지 않을 때:

1. **스크립트 연결 확인**:
   - `WrongDelivery`의 `Wrong Delivery UI` 컴포넌트에서
   - `Delivery Image` 필드에 `WrongDeliveryImage`가 할당되어 있는지 확인

2. **이미지 할당 확인**:
   - `WrongDeliveryImage`의 `Image` 컴포넌트에서
   - `Source Image`에 `lee.png`가 할당되어 있는지 확인

3. **이미지 Import Settings 확인**:
   - Project 창에서 `lee.png` 선택
   - Inspector에서 `Texture Type`이 `Sprite (2D and UI)`인지 확인

4. **Console 창 확인**:
   - 하단의 Console 창에서 에러 메시지 확인
   - "WrongDeliveryUI: deliveryImage is not assigned!" 메시지가 나오면 연결이 안 된 것

### 위치가 choi.png와 다를 때:

1. **CorrectDeliveryImage의 Rect Transform 확인**:
   - `CorrectDeliveryImage` 선택
   - Inspector에서 `Rect Transform`의 모든 값 확인

2. **WrongDeliveryImage에 동일한 값 적용**:
   - `WrongDeliveryImage` 선택
   - Inspector에서 `Rect Transform`의 모든 값을 CorrectDeliveryImage와 동일하게 설정

---

## ✅ 완료!

이제 잘못된 아티팩트에 열매를 전달하면 lee.png 이미지가 choi.png와 동일한 위치와 크기로 2초 동안 화면에 표시됩니다!

