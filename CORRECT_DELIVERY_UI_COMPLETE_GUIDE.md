# 올바른 전달 시 choi.png 이미지 표시 - 완전한 설정 가이드

올바른 아티팩트에 열매가 전달되었을 때 choi.png 이미지가 2초 동안 화면에 표시되도록 설정하는 전체 과정입니다.

---

## 📋 1단계: 씬 열기

1. **Unity 에디터 실행**
2. **프로젝트 열기**: `HealthTest` 프로젝트
3. **씬 열기**: 
   - Project 창에서 `Assets/Scenes/level.unity` 더블클릭
   - 또는 Hierarchy 창 상단에 `level`이라고 표시되어 있는지 확인

---

## 📋 2단계: 이미지 파일 확인

1. **Project 창에서 이미지 확인**
   - Project 창 (보통 왼쪽 하단)에서 `Assets` 폴더 열기
   - `Sprites` 폴더 열기
   - `ArtPass 2` 폴더 열기
   - **`choi.png` 파일이 있는지 확인**

2. **이미지가 없다면**:
   - `choi.png` 파일을 `Assets/Sprites/ArtPass 2/` 폴더로 복사
   - Unity 에디터에서 자동으로 임포트됨

3. **이미지 Import Settings 확인** (선택사항):
   - Project 창에서 `choi.png` 클릭
   - Inspector 창에서 확인:
     - **Texture Type**: `Sprite (2D and UI)` (중요!)
     - 만약 다르다면 변경 후 **Apply** 클릭

---

## 📋 3단계: Canvas 찾기

1. **Hierarchy 창 확인** (보통 왼쪽 상단)
2. **Canvas 찾기**:
   - Hierarchy 창에서 `Canvas` GameObject 찾기
   - `Canvas`는 UI 요소들을 담는 부모 컨테이너입니다
   - `Canvas`가 보이지 않으면 Hierarchy 창 상단의 검색창에 "Canvas" 입력

---

## 📋 4단계: CorrectDelivery 빈 GameObject 생성

1. **Canvas 선택**:
   - Hierarchy 창에서 `Canvas` 클릭 (선택됨)

2. **빈 GameObject 생성**:
   - **방법 1**: Hierarchy 창에서 `Canvas` 우클릭 → `Create Empty` 선택
   - **방법 2**: 상단 메뉴 `GameObject` → `Create Empty` 클릭
   - **방법 3**: Hierarchy 창 상단의 `+` 버튼 클릭 → `Create Empty` 선택

3. **이름 변경**:
   - 생성된 GameObject 이름을 `CorrectDelivery`로 변경
   - Hierarchy 창에서 GameObject 이름 더블클릭하거나 F2 키 누르기

4. **확인**:
   - Hierarchy 창에서 `Canvas` 아래에 `CorrectDelivery`가 있는지 확인
   - 구조: `Canvas` → `CorrectDelivery`

---

## 📋 5단계: CorrectDeliveryImage UI Image 생성

1. **CorrectDelivery 선택**:
   - Hierarchy 창에서 `CorrectDelivery` 클릭 (선택됨)

2. **UI Image 생성**:
   - Hierarchy 창에서 `CorrectDelivery` 우클릭
   - `UI` → `Image` 선택
   - 또는 상단 메뉴 `GameObject` → `UI` → `Image` 선택

3. **이름 변경**:
   - 생성된 Image GameObject 이름을 `CorrectDeliveryImage`로 변경

4. **확인**:
   - Hierarchy 창에서 구조 확인:
     ```
     Canvas
       └─ CorrectDelivery
           └─ CorrectDeliveryImage
     ```

---

## 📋 6단계: 이미지 할당

1. **CorrectDeliveryImage 선택**:
   - Hierarchy 창에서 `CorrectDeliveryImage` 클릭

2. **Inspector 창 확인** (보통 오른쪽 상단):
   - `Image` 컴포넌트가 보이는지 확인
   - `Source Image` 필드가 비어있는지 확인

3. **이미지 할당** (두 가지 방법 중 하나 선택):

   **방법 1: 드래그 앤 드롭 (추천)**
   - Project 창에서 `Assets/Sprites/ArtPass 2/choi.png` 찾기
   - `choi.png`를 Inspector 창의 `Source Image` 필드로 드래그 앤 드롭
   - `Source Image` 필드에 `choi.png`가 표시되면 성공

   **방법 2: 원형 아이콘 클릭**
   - Inspector 창의 `Image` 컴포넌트에서 `Source Image` 필드 옆의 **작은 원형 아이콘** 클릭
   - 열리는 "Select Sprite" 창에서 `choi.png` 찾아서 선택
   - `Select` 버튼 클릭

4. **확인**:
   - Inspector 창 하단에 "Image Size: [가로]x[세로]" 표시 확인
   - `Source Image` 필드에 `choi.png`가 표시되어 있는지 확인

---

## 📋 7단계: Image 크기 및 위치 설정

1. **CorrectDeliveryImage 선택** (이미 선택되어 있을 수 있음)

2. **Inspector 창에서 Rect Transform 설정**:
   - **Anchors**: `center` 선택 (또는 수동으로 0.5, 0.5)
   - **Position**: 
     - `Pos X`: `0`
     - `Pos Y`: `0`
     - `Pos Z`: `0`
   - **Width**: 원하는 크기 (예: `400` 또는 이미지 원본 크기)
   - **Height**: 원하는 크기 (예: `400` 또는 이미지 원본 크기)

3. **전체 화면을 덮도록 하려면**:
   - Rect Transform에서 `Anchors`를 `stretch-stretch`로 설정
   - `Left`, `Right`, `Top`, `Bottom` 모두 `0`으로 설정

---

## 📋 8단계: CorrectDeliveryUI 스크립트 추가

1. **CorrectDelivery 선택**:
   - Hierarchy 창에서 `CorrectDelivery` 클릭 (CorrectDeliveryImage가 아님!)

2. **스크립트 추가**:
   - Inspector 창에서 `Add Component` 버튼 클릭
   - 검색창에 "CorrectDeliveryUI" 입력
   - `Correct Delivery UI` 선택

3. **확인**:
   - Inspector 창에 `Correct Delivery UI` 컴포넌트가 추가되었는지 확인

---

## 📋 9단계: 스크립트에 Image 연결

1. **CorrectDelivery 선택** (이미 선택되어 있을 수 있음)

2. **Inspector 창에서 Correct Delivery UI 컴포넌트 확인**:
   - `Delivery Image` 필드가 비어있는지 확인

3. **Image 연결**:
   - Hierarchy 창에서 `CorrectDeliveryImage` 찾기
   - `CorrectDeliveryImage`를 Inspector 창의 `Delivery Image` 필드로 드래그 앤 드롭
   - 또는 `Delivery Image` 필드 옆의 원형 아이콘 클릭 → `CorrectDeliveryImage` 선택

4. **확인**:
   - `Delivery Image` 필드에 `CorrectDeliveryImage`가 표시되어 있는지 확인
   - `Display Duration`이 `2`로 설정되어 있는지 확인 (기본값)

---

## 📋 10단계: 초기 상태 설정 (게임 시작 시 숨김)

1. **CorrectDeliveryImage 선택**:
   - Hierarchy 창에서 `CorrectDeliveryImage` 클릭

2. **GameObject 비활성화**:
   - Inspector 창 상단에서 GameObject 이름 옆의 **체크박스를 해제**
   - 또는 Hierarchy 창에서 `CorrectDeliveryImage` 이름 옆의 체크박스 해제

3. **확인**:
   - Hierarchy 창에서 `CorrectDeliveryImage`가 회색으로 표시되거나 체크박스가 해제되어 있는지 확인
   - 이렇게 하면 게임 시작 시 이미지가 숨겨져 있습니다

---

## 📋 11단계: 최종 확인

### 구조 확인:
Hierarchy 창에서 다음 구조가 맞는지 확인:
```
Canvas
  └─ CorrectDelivery (Correct Delivery UI 컴포넌트 있음)
      └─ CorrectDeliveryImage (체크박스 해제됨, choi.png 이미지 할당됨)
```

### Inspector 확인:
1. **CorrectDelivery 선택**:
   - `Correct Delivery UI` 컴포넌트:
     - `Delivery Image`: `CorrectDeliveryImage` 할당됨
     - `Display Duration`: `2`

2. **CorrectDeliveryImage 선택**:
   - `Image` 컴포넌트:
     - `Source Image`: `choi.png` 할당됨
   - GameObject 체크박스: **해제됨** (비활성화)

---

## 📋 12단계: 테스트

1. **씬 저장**:
   - `Ctrl + S` (Windows) 또는 `Cmd + S` (Mac)
   - 또는 `File` → `Save`

2. **게임 실행**:
   - 상단의 `Play` 버튼 클릭 (▶️)

3. **테스트 시나리오**:
   - 덤불에서 열매 수확 (E 또는 Space 키)
   - **올바른 아티팩트**에 열매 전달 (E 또는 Space 키)
   - choi.png 이미지가 2초 동안 화면에 표시되는지 확인
   - 2초 후 자동으로 사라지는지 확인

4. **잘못된 전달 테스트** (선택사항):
   - 잘못된 아티팩트에 열매 전달
   - 이미지가 표시되지 않는지 확인

---

## 🔧 문제 해결

### 이미지가 표시되지 않을 때:

1. **스크립트 연결 확인**:
   - `CorrectDelivery`의 `Correct Delivery UI` 컴포넌트에서
   - `Delivery Image` 필드에 `CorrectDeliveryImage`가 할당되어 있는지 확인

2. **이미지 할당 확인**:
   - `CorrectDeliveryImage`의 `Image` 컴포넌트에서
   - `Source Image`에 `choi.png`가 할당되어 있는지 확인

3. **이미지 Import Settings 확인**:
   - Project 창에서 `choi.png` 선택
   - Inspector에서 `Texture Type`이 `Sprite (2D and UI)`인지 확인

4. **Console 창 확인**:
   - 하단의 Console 창에서 에러 메시지 확인
   - "CorrectDeliveryUI: deliveryImage is not assigned!" 메시지가 나오면 연결이 안 된 것

### 이미지가 계속 보일 때:

1. **초기 상태 확인**:
   - `CorrectDeliveryImage` GameObject의 체크박스가 해제되어 있는지 확인
   - 게임 시작 시 비활성화되어 있어야 함

---

## ✅ 완료!

이제 올바른 아티팩트에 열매를 전달하면 choi.png 이미지가 2초 동안 화면에 표시됩니다!

