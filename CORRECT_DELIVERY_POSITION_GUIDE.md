# CorrectDeliveryImage 고정 위치 설정 가이드

choi.png 이미지가 항상 화면의 고정된 위치에 표시되도록 설정하는 방법입니다.

---

## 📍 수정할 곳

**Unity 에디터에서 `CorrectDeliveryImage` GameObject의 Rect Transform 설정을 수정합니다.**

---

## 🔧 설정 방법

### 1단계: CorrectDeliveryImage 선택
- Hierarchy 창에서 `CorrectDeliveryImage` 선택

### 2단계: Inspector 창에서 Rect Transform 수정
- Inspector 창에서 `Rect Transform` 컴포넌트 찾기

### 3단계: Anchors 설정 (위치 기준점)

Rect Transform 상단의 **Anchors** 설정을 변경합니다.

**방법 1: 프리셋 사용 (추천)**
- Rect Transform 상단의 Anchors 프리셋 버튼 클릭
- 원하는 위치 선택:
  - `Top-Left`: 좌측 상단
  - `Top-Center`: 상단 중앙
  - `Top-Right`: 우측 상단
  - `Middle-Left`: 좌측 중앙
  - `Center`: 화면 정중앙
  - `Middle-Right`: 우측 중앙
  - `Bottom-Left`: 좌측 하단
  - `Bottom-Center`: 하단 중앙
  - `Bottom-Right`: 우측 하단

**방법 2: 수동 설정**
- `Anchor Min`과 `Anchor Max`를 같은 값으로 설정
- 예: 화면 중앙 = (0.5, 0.5), (0.5, 0.5)
- 예: 우측 상단 = (1, 1), (1, 1)

### 4단계: Position 설정 (고정 위치)

**Anchors를 설정한 후 Position 값을 조정합니다:**

#### 예시 1: 화면 정중앙
- **Anchors**: `Center` (0.5, 0.5)
- **Position**: 
  - `Pos X`: `0`
  - `Pos Y`: `0`
  - `Pos Z`: `0`

#### 예시 2: 화면 상단 중앙
- **Anchors**: `Top-Center` (0.5, 1)
- **Position**: 
  - `Pos X`: `0`
  - `Pos Y`: `-100` (상단에서 100픽셀 아래)
  - `Pos Z`: `0`

#### 예시 3: 화면 우측 상단
- **Anchors**: `Top-Right` (1, 1)
- **Position**: 
  - `Pos X`: `-100` (우측에서 100픽셀 왼쪽)
  - `Pos Y`: `-100` (상단에서 100픽셀 아래)
  - `Pos Z`: `0`

#### 예시 4: 화면 좌측 상단
- **Anchors**: `Top-Left` (0, 1)
- **Position**: 
  - `Pos X`: `100` (좌측에서 100픽셀 오른쪽)
  - `Pos Y`: `-100` (상단에서 100픽셀 아래)
  - `Pos Z`: `0`

#### 예시 5: 화면 하단 중앙
- **Anchors**: `Bottom-Center` (0.5, 0)
- **Position**: 
  - `Pos X`: `0`
  - `Pos Y`: `100` (하단에서 100픽셀 위)
  - `Pos Z`: `0`

### 5단계: 크기 설정 (선택사항)

- **Width**: 이미지 가로 크기 (예: `400`)
- **Height**: 이미지 세로 크기 (예: `400`)

---

## 📐 Anchor와 Position의 관계

- **Anchor**: 화면의 어느 위치를 기준으로 할지 (0~1 사이의 값)
  - 0 = 왼쪽/아래
  - 0.5 = 중앙
  - 1 = 오른쪽/위

- **Position**: Anchor 기준점에서 얼마나 떨어져 있을지 (픽셀 단위)
  - X가 양수 = 오른쪽으로 이동
  - X가 음수 = 왼쪽으로 이동
  - Y가 양수 = 위로 이동
  - Y가 음수 = 아래로 이동

---

## ✅ 권장 설정 (화면 중앙)

가장 일반적인 설정은 **화면 정중앙**입니다:

1. **Anchors**: `Center` 선택 (또는 수동으로 Min: 0.5, 0.5 / Max: 0.5, 0.5)
2. **Position**: 
   - `Pos X`: `0`
   - `Pos Y`: `0`
   - `Pos Z`: `0`
3. **Width/Height**: 이미지 원본 크기 또는 원하는 크기

이렇게 설정하면 화면 크기가 바뀌어도 항상 화면 정중앙에 표시됩니다.

---

## 🎯 다른 UI 요소와 같은 위치에 표시하려면

다른 UI 요소(예: HealthWarningUI, HealthCongratulationsUI)와 같은 위치에 표시하려면:

1. 해당 UI 요소 선택
2. Inspector에서 Rect Transform의 Anchors와 Position 값 확인
3. CorrectDeliveryImage에도 같은 값 적용

---

## 💡 팁

- **Game 뷰에서 확인**: 설정 후 Game 뷰(상단 탭)에서 실제 위치 확인
- **다양한 해상도 테스트**: Game 뷰 상단의 해상도 드롭다운에서 다양한 해상도로 테스트
- **Position 값 조정**: Game 뷰를 보면서 Position 값을 실시간으로 조정 가능

