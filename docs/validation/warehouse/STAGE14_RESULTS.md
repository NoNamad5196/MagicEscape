# Stage 14 — 제단 문양석 간격

## 변경

- `WarehouseStage14Builder.cs`를 `ClassroomBuilder.Warehouse` 생성 경로에 연결했다. 기존 석판의 가로·깊이를 68%로 줄였다(약 28 × 33cm, 면적 약 46%). 두께·놓인 높이·그림문자·한글 이름·공유 재질은 유지했다.
- 여섯 돌을 서로 다른 위치와 -11°~12° 회전으로 흩어 놓았다. 중앙 보상 뚜껑은 비워 두었다. 모든 돌 쌍의 보수적인 월드 AABB 사이에 3.5cm보다 큰 틈이 있으며 콜라이더도 겹치지 않는다.
- 돌마다 하나의 BoxCollider를 석판 크기에 맞추고, 기존 XRSimpleInteractable이 그 콜라이더만 사용하도록 명시했다. PC 시선/E와 VR 선택이 같은 판정을 쓴다. 상호작용 최대 거리는 기존 2.5m다.
- 확인 결과 P1 돌은 원래 `RuneStone` + `XriPress`의 **고정 누름형**이며, XRGrabInteractable/아이템 ID/소켓이 없다. 새 잡기 기능을 추가하지 않았다. 따라서 돌의 손안 크기·소켓 삽입 정렬은 적용 대상이 아니다. 기존 재료 잡기·수정 소켓·VR 잡기는 회귀 테스트로 확인했다.
- 정답 대지→물→불→빛, 아이템 ID, 월광초 위치, Classroom 및 공유 에셋은 변경하지 않았다.
- 전체 Warehouse 재생성 후 기존 씬에 작은 Apply 경로로 동일 변경만 적용해 무관한 오브젝트 ID 재생성 노이즈를 줄였다. `WarehouseStage14Apply`는 절대 스케일을 사용하므로 재실행해도 더 작아지지 않는다.
- 테스트 실행 후 파일 복원 시 발생한 메모리 매핑 파일 잠금을 해결했다. `Run-Unity.ps1`은 변경 없는 파일을 다시 쓰지 않고, 변경 파일의 잠금은 제한된 횟수만 재시도한다.

## 실제 검증

| 검증 | 결과 | 로컬 증거 |
|---|---|---|
| 전체 EditMode | 26/26, 실패·건너뜀 0 | `stage14-editmode-release.xml` |
| 전체 PlayMode | 45/45, 실패·건너뜀 0 | `stage14-playmode.xml` |
| Core | 44/44, 실패·건너뜀 0 | `Builds/Stage14Tests/stage14-core.trx` |
| Windows x64 Development 빌드 | 성공, 빌드 오류·경고 0 | `stage14-build.log`, `Builds/Windows/MagicEscape.exe` |
| 실행 파일 자동 플레이 | 종료 코드 0, managedErrors=0, 출구·엔딩 도달 | `Builds/Stage14PlayerSmoke/result.json`, `Player.log` |

- 새 계약 테스트: 여섯 석판의 축소 크기, 독립 콜라이더, 비중첩과 최소 간격. 기존 비균등 Warehouse 부모 스케일에 의한 렌더러/PhysX 차이는 모서리 기준 1cm 미만으로 제한했다.
- 새 PlayMode 테스트: 여섯 돌 각각을 데스크톱 거리에서 조준했을 때 XRI ray와 E 프롬프트 대상이 일치하며, 실제 가상 키보드 E 입력이 각각 도달한다.
- 기존 PlayMode 전체에는 재료를 집어 가마솥에 넣기, 양쪽 수정 소켓, 시뮬레이션 VR 컨트롤러의 문양 선택·물건 잡기, 전체 탈출 진행과 Classroom 회귀가 포함된다.
- 초기 배치 검사에서 빛–불의 보수적 간격이 약 2.6cm로 드러나 빛 돌을 옮겼다. 최종 전체 계약 검사를 통과했다.
- 새 Windows 실행 파일을 실제 실행해 Automatic→Desktop 시작, 타이틀·오프닝·P1·P2·P3·문·출구 트리거·엔딩을 통과했다. Player.log에는 예외·Assertion·오류 진단이 없고, 결과는 `passed=true`, `managedErrors=0`, `exitTrigger=true`, `ending=true`다.
- Editor에는 기존 라이선스 access-token 진단이 있다. Editor 진단까지 오류 0이라고 주장하지 않는다. standalone Player.log 검사는 별도다.

### 실행 명령

```powershell
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage14-generate -Method MagicEscape.EditorTools.ClassroomBuilder.Warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage14-apply -Method MagicEscape.EditorTools.ClassroomBuilder.WarehouseStage14Apply
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage14-editmode-release -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage14-playmode -Tests -TestPlatform PlayMode
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage14-core.trx' --results-directory Builds/Stage14Tests
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage14-build -Method MagicEscape.EditorTools.WarehousePlayerBuilder.BuildWindows
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/Stage14PlayerSmoke
```

Unity는 순차 실행했고 각 실행은 기존 6GB 커밋 여유 검사 경로를 사용했다. 기존 untracked XML/TRX는 수정·삭제·커밋하지 않았다. Windows 빌드와 원시 로그/테스트 결과는 로컬에만 둔다.

## 스크린샷 및 자기 검수

- `stage14-altar.png`: 가까운 데스크톱 시점, 눈–제단 중심 약 1.37m.
- `stage14-altar-two-metres.png`: 눈–제단 중심 약 1.96m.
- 실제 게임 카메라/HUD, 기본 FOV, 1280×720 렌더다. SceneView·별도 전시용 확대 모델이 아니다.
- 두 원본을 직접 열어 확인했다. 여섯 돌 사이로 제단 표면이 보이며 겹침이 없다. 기존 산·물방울·불꽃·바람결·해·초승달 및 대지·물·불·바람·빛·달을 양쪽 거리에서 구별할 수 있다. 먼 쪽의 빛·달 글자는 작지만 원본 해상도에서 판독 가능하다.

## 한계

실제 HMD의 손 조작성·거리별 가독성과 사람의 첫 플레이 평가는 미검증이다. 시뮬레이션 VR 통과를 실제 HMD 검증으로 대체하지 않는다.
