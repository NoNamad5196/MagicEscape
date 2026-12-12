# Stage 17 — 창고 PC 슬롯 전환과 고딕 글꼴

## 재현과 수정

수정 전 PC PlayMode에서 불도마뱀 비늘을 잡고 8번 빈칸을 선택했다. 선택 아이템은 `null`이 됐지만 `DesktopXriDriver.Held`는 `ing_salamander_scale`이었다(`stage17-repro.xml`). 숫자키나 휠을 못 읽은 것이 아니다. `PlayerInteraction`은 인벤토리만 바꿨고, XRI 레이는 이전 물체를 계속 잡았다. 클릭 시 소켓에는 그 물체가 전달됐고, 누르기 상호작용에서는 손에 든 ID를 다시 선택했다. 비늘 전용 코드가 아닌 PC 공통 경로의 문제다.

- `PlayerInteraction`과 `DesktopXriDriver`에서 슬롯 입력 때 기존 XRI 선택을 끝내고 같은 실물을 보관한다. 빈칸은 손을 비우고, 채워진 칸은 그 물체를 다시 잡는다. 다른 재료를 바로 집어도 기존 재료는 보관된다. 장부 변경 이벤트마다 자동으로 잡지 않으므로 소켓 소모 중에 선택이 재진입하지 않는다.
- 우클릭은 보관과 달리 실물을 월드에 놓는다. 다시 잡아도 장부에 중복 추가하지 않는다. 손에 든 물체는 줍기 프롬프트에서 제외했다. VR로 전환하면 보관한 실물을 원위치에 돌려놓는다. Core, 아이템 ID, 정답, 월광초 위치, 실패 후 힌트 기준과 문양석 픽토그램은 바꾸지 않았다.
- 기존 Windows 스모크는 `WarehousePlayerSmoke.Collect/Select`와 퍼즐 `Interact`를 직접 호출한다. 기존 XRI 제조 테스트도 한 번에 하나씩 집어 바로 넣었다. 두 경로 모두 잡은 상태에서 슬롯을 바꾸지 않았다.

## 입력 회귀 범위

`WarehouseXriTests.Stage17SlotsThroughEnding`은 Unity Input System에 가상 키보드·마우스 이벤트를 보낸다. P1 대지→물→불→빛, 궤짝·천 묶음·책·나무통 치우기, 비늘 E 획득→8번 빈칸→휠 순환→우클릭→재획득을 검사한다. 네 재료를 모두 모으면서 각각 손에 든 상태에서 다른 칸으로 바꾸고, 장부와 실제 XRI 선택을 비교한다. 달꽃→불비늘→별가루를 좌클릭/E로 투입하고 독버섯이 남는지 확인한다. 물약과 좌우 수정을 사용한 뒤 봉인핵 클릭, 문 열림, W 이동으로 출구 트리거 통과와 엔딩 표시까지 검사한다.

게임 시작·오프닝 건너뛰기와 각 지점의 위치·조준 설정은 테스트 보조 코드다. 퍼즐 정답 입력·줍기·슬롯 선택·투입·탈출을 내부 API로 대신하지 않았다. 사람이 직접 전 구간을 걸어 플레이한 검증이나 실제 HMD 검증은 아니다.

## 글꼴

`WarehouseTypography.cs`에서 프로젝트의 `Assets/Fonts/NotoSansKR.ttf`로 창고 전용 정적 SDF를 구웠다. 기존 Classroom용 공유 에셋은 변경하지 않았다. 제목·HUD·프롬프트·토스트·읽기·일시정지·엔딩·인벤토리를 포함한 TMP 50개에 같은 글꼴과 재질을 지정하고 크레딧을 수정했다. 기본 Thin 획은 SDF 굵기를 보정했다. `Tools/Generate-Warehouse-Art.py`에서 명판과 문양석 이름 6종, 레시피 번호도 Noto Sans KR로 렌더링했다.

전체 `ClassroomBuilder.Warehouse` 재생성과 입력 테스트 후, 기존 씬의 무관한 오브젝트 ID를 유지하도록 같은 설정을 `ClassroomBuilder.WarehouseTypographyApply`로 적용했다. EditMode는 비활성 텍스트를 포함해 모든 창고 TMP의 폰트 이름, 정적 아틀라스와 소스·표시 문자열의 글리프를 폴백 없이 검사한다.

## 검증 결과

| 검증 | 결과 | 로컬 근거 |
|---|---|---|
| 전체 EditMode | 33/33 통과 | stage17-editmode.xml |
| 전체 PlayMode | 51/51 통과 | stage17-playmode.xml |
| Core | 44/44 통과 | stage17-core.trx |
| 겹침 감사 | 0건 | stage17-overlaps-after.txt |
| Windows 빌드 | 성공, 오류·경고 0 | s11-build.log |
| Windows 스모크 | 자동 Desktop, 출구·엔딩 통과, 종료 코드 0, 관리 코드 오류 0 | Builds/Stage17PlayerSmoke/result.json |

겹침 감사는 원위치·개별 치우기·전체 치우기와 레일 전 구간에서 세 축 모두 25mm 초과 침투를 검사한다. 인위적으로 겹침과 레일 장애물을 넣는 양성 대조도 통과했다. XML/TRX와 빌드 출력은 커밋하지 않았다.

## 캡처

`docs/validation/warehouse/` 아래 1280×720 PNG를 확인했다. `stage17-slot-before.png`와 `stage17-slot-after.png`는 같은 시점에서 1번 비늘→2번 월광초로 손의 모델, 이름, 선택 테두리가 함께 바뀐다. `stage17-title.png`는 새 Windows 플레이어, `stage17-pause.png`, `stage17-plaque.png`, `stage17-ending.png`는 PlayMode 게임 카메라다. 확인한 한글에 네모나 잘림은 없었고, 명판의 ‘물’과 작은 슬롯 이름도 구분됐다. 하단 제작진 표기는 본문보다 작다.

## 실행 명령

저장소 루트에서 PowerShell로 실행한다. 재실행 시 결과 이름과 스모크 폴더는 새 이름을 사용한다.

```powershell
$env:WAREHOUSE_CAPTURE_PREFIX='stage17-'
$env:STAGE15_AUDIT_SUFFIX='after'
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage17-scene -Method MagicEscape.EditorTools.ClassroomBuilder.Warehouse
# 전체 재생성 대신 기존 씬에 글꼴만 적용할 때:
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage17-text -Method MagicEscape.EditorTools.ClassroomBuilder.WarehouseTypographyApply
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage17-editmode -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage17-playmode -Tests -TestPlatform PlayMode
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage17-core.trx' --results-directory docs/validation/warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage17-audit -Method MagicEscape.EditorTools.WarehouseOverlapAudit.Run
powershell -ExecutionPolicy Bypass -File Tools/Build-Windows.ps1
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/Stage17PlayerSmoke
```
