# 올바른 전달 시 이미지 표시 설정 가이드

올바른 아티팩트에 열매가 전달되었을 때 choi.png 이미지가 2초 동안 표시되도록 설정하는 방법입니다.

## 1. 스크립트 확인
- `Assets/Scripts/UI/CorrectDeliveryUI.cs` 파일이 생성되었는지 확인

## 2. Unity 에디터 설정

### 2.1. Canvas에 UI 요소 추가
1. `Assets > Scenes > level.unity` 씬 열기
2. Hierarchy에서 `Canvas` 선택
3. Canvas 하위에 빈 GameObject 생성 (이름: `CorrectDelivery`)
4. `CorrectDelivery` 하위에 Image 생성 (UI > Image)
   - 이름: `CorrectDeliveryImage`

### 2.2. 이미지 설정
1. `CorrectDeliveryImage` 선택
2. Inspector에서 Image 컴포넌트의 Source Image에 `choi.png` 할당
   - 경로: `Assets/Sprites/ArtPass 2/choi.png`
3. Rect Transform 설정:
   - Anchors: Center
   - Position: (0, 0, 0)
   - Width/Height: 이미지 크기에 맞게 조정
   - 또는 전체 화면을 덮도록 설정

### 2.3. CorrectDeliveryUI 컴포넌트 추가
1. `CorrectDelivery` GameObject 선택
2. Inspector에서 `Add Component` 클릭
3. `Correct Delivery UI` 스크립트 추가
4. `Correct Delivery UI` 컴포넌트에서:
   - `Delivery Image` 필드에 `CorrectDeliveryImage` 할당
   - `Display Duration`은 기본값 2초로 유지 (필요시 조정)

### 2.4. 초기 상태 설정
1. `CorrectDeliveryImage` 선택
2. Inspector에서 Image GameObject의 체크박스 해제 (게임 시작 시 숨김 상태)

## 3. 테스트
1. 게임 실행
2. 덤불에서 열매 수확
3. 올바른 아티팩트에 열매 전달 (E 또는 Space 키)
4. choi.png 이미지가 2초 동안 표시되는지 확인

## 참고사항
- 이미지는 올바른 아티팩트에 열매가 전달되었을 때만 표시됩니다
- 잘못된 아티팩트에 전달하면 표시되지 않습니다
- 이미지는 2초 후 자동으로 사라집니다

