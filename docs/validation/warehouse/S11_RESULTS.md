# Warehouse S11 — Windows x64 빌드 검증

## 결과와 산출물

- Unity `6000.3.28f1`, Windows x64, Development Player, D3D11, 기본 창 크기 1280×720.
- 빌드 **Succeeded**, BuildReport 오류 **0**, 경고 **0**, 보고 크기 **231169879 bytes**.
- 실행 파일: `C:/Users/nonam/Documents/MagicEscape/Builds/Windows/MagicEscape.exe`.
- 전달할 때는 `Builds/Windows/` 전체를 복사한다. exe/Data/MonoBleedingEdge/DLL을 분리하지 않는다.
- 빌드 씬은 `Assets/Scenes/Warehouse.unity` **1개뿐**이다. 첫 씬도 Warehouse이며 Classroom은 포함하지 않는다.
- 빌드 폴더/원본 로그와 새 테스트 XML/TRX는 Git에서 제외했다. 기존 untracked XML/TRX는 수정하거나 스테이징하지 않았다.

## 빌드·시작 경로

- `Tools/Build-Windows.ps1`과 `WarehousePlayerBuilder`가 씬 allowlist/Windows x64 빌드를 담당한다. 빌드 중만 바꾼 PlayerSettings/그래픽 API/XR loader는 finally에서 복원한다.
- 기본 OpenXR loader는 RigSelector보다 먼저 native pre-init을 실행했다. 수동 초기화 설정만으로는 런타임 없는 PC의 `XR_ERROR_RUNTIME_UNAVAILABLE` 로그를 막지 못했다.
- 빌드 중 패키지의 `OpenXRLoaderNoPreInit`으로 교체한다. VR 코드를 제외하지 않으며 임시 loader asset은 빌드 후 제거한다. 출력 boot.config에 `xrsdk-pre-init-library=UnityOpenXR`가 없는 것도 확인했다.
- RigSelector는 Desktop 카메라부터 켜고 Windows 활성 런타임 manifest가 있을 때만 XR을 초기화한다. 활성 장치가 없으면 Desktop을 유지한다. `--desktop` 옵션은 있으나 최종 검증에는 사용하지 않았다.
- Unity .NET Standard에 없는 Registry 참조 대신 Windows API를 사용한다. URP 카메라는 `allowXRRendering`으로 분리하여 built-in 전용 stereoTargetEye 경고를 제거했다.
- 정답/아이템 ID, 월광초 위치, 실패 후 힌트 기준은 변경하지 않았다.

## 실제 standalone 실행

`Tools/Test-WindowsPlayer.ps1 -Evidence Builds/PlayerSmokeAccepted`로 빌드된 exe를 별도 프로세스로 실행했다. Editor 테스트를 Player 실행으로 대체하지 않았다.

- 자동 리그 **Desktop**, `runtimeManifest=False`, `deviceActive=False`. `--desktop` 없음.
- 종료 코드 **0**, managed Error/Exception/Assert **0**.
- 최종 Player.log의 native XR 오류/예외/실패 진단도 **0**. D3D 장치 생성 실패 진단도 없다.
- 로컬 로그: `C:/Users/nonam/Documents/MagicEscape/Builds/PlayerSmokeAccepted/Player.log`.
- 제목 → 자연 종료 오프닝 → 치우기 게이트 → P1 → P2 → P3 → 문 개방 → CharacterController로 실제 ExitTrigger 통과 → 엔딩 패널을 확인했다.
- `--warehouse-smoke`에서만 설치되는 opt-in Development Player 진단이다. 실제 퍼즐 어댑터/XRI 치우기 경로를 호출하며 Core를 강제로 Solved로 바꾸거나 탈출 완료 함수를 직접 호출하지 않는다. 카메라 이동/입력은 자동이므로 사람의 마우스/컨트롤러 플레이나 조작감 검증은 아니다.
- PNG는 실행 중인 Player의 게임 카메라와 HUD를 RenderTexture로 1280×720 렌더했다. 숨김 창의 backbuffer 캡처나 SceneView가 아니다. 제목/엔딩 한글·버튼, 가마솥, 열린 출구를 직접 이미지 검수했다.
- 캡처: `s11-title.png`, `s11-p2-solved.png`, `s11-exit-open.png`, `s11-ending.png`. 기계 요약: `s11-player-result.json`.

## 발견하고 고친 실패

- S11 초안의 Registry 참조 누락과 존재하지 않는 PotionPuzzle.IsSolved 참조로 컴파일이 실패했다. API/상태 조회를 수정했다.
- 첫 Player 실행의 native OpenXR pre-init 오류와 숨김 창 ScreenCapture 실패를 NoPreInit/D3D11과 카메라+HUD 캡처로 수정했다.
- 고정 150프레임 보행이 높은 프레임률에서 너무 짧아 탈출 검증이 실패했다. 진단 코드만 10초 제한의 실제 시간 기반 보행으로 수정했다. 게임의 문/콜라이더/트리거는 바꾸지 않았다.
- 스크립트 편집 중 BOM 재인코딩 오류가 난 실행도 있었다. ASCII param 선언으로 복구하고 빌드/Player 실행을 다시 통과했다.
- 실패 실행은 로컬 `Builds/PlayerSmoke/`, `Builds/PlayerSmokeFinal/`에 남겨 두었다. 최종 성공은 `PlayerSmokeAccepted`만 사용한다.

## 테스트

- EditMode **25/25**, 실패/건너뜀 0: `s11-accepted-editmode.xml` (기존 19 + S11 시작/manifest 계약 6).
- 전체 PlayMode **43/43**, 실패/건너뜀 0: `s11-accepted-playmode.xml`. Classroom 회귀, Warehouse XRI/치우기/퍼즐/실패 힌트/어두워짐 포함.
- Core **44/44**, 실패/건너뜀 0: `Builds/TestResults/s11-accepted-core.trx`.
- PowerShell 실행 스크립트 3개 parser 검사: 오류 0.

Editor 라이선스 access-token 진단은 Player 오류와 구분한다. 테스트 통과를 Editor 전체 로그의 모든 진단 0으로 표현하지 않는다.

Stage 13 최종 구분선 시각 검수도 `s11-resume-separators` **1/1** 통과했다. [Stage 13 검수](STAGE13_RESULTS.md)의 칠판 기본 시야/약 2m/확대 PNG를 갱신했다. 나머지 Stage 13 장면은 같은 씬/그림을 유지하며 동적 광원 타이밍만 다른 재촬영 파일은 커밋에서 제외했다.

## 재현

기존 증거를 덮어쓰지 않도록 테스트 `-Name`과 Player `-Evidence`는 새 이름을 쓴다. Unity Editor/Player는 하나씩, 가용 커밋 여유 6GB 이상에서 실행한다.

```powershell
powershell -ExecutionPolicy Bypass -File Tools/Build-Windows.ps1
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/PlayerSmokeNext
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/s11-next-editmode -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/s11-next-playmode -Tests
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=s11-next-core.trx' --results-directory Builds/TestResults
```

## 사람이 확인할 것

- [플레이테스트 체크리스트](../../PLAYTEST_CHECKLIST.md): 처음 보는 사람의 그림 추론, 치우기 조작감, 실패/재시도, 재시작/종료 버튼, 최저 밝기, 음향, 노트북/프로젝터 성능.
- 실제 HMD/컨트롤러는 미연결이다. NoPreInit 수동 초기화를 포함한 자동 VR 선택, 양안 렌더/추적, 손 조작/텔레포트/스냅 회전, 월드 UI, 전체 플레이는 헤드셋을 빌려 따로 확인해야 한다.
- 현재 PC는 런타임 manifest 자체가 없다. 런타임은 설치되어 있지만 HMD만 빠진 PC의 native 초기화, 실행 중 HMD 분리/재연결은 별도 실기 검증 대상이다.
- Release/IL2CPP 배포, 외부 PC 설치/압축 전달, 60fps 보장은 이번 결과에 포함하지 않는다.
