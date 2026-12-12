# Stage 18 — 궤짝 시야, 실습 수첩, 상호작용 소리

## 창고에서 달라진 점

- 별가루 궤짝을 통로(+Z) 쪽으로 돌렸다. 경첩은 Z −1.985 m에서 남쪽 벽 쪽 −2.615 m로 옮겼다. 뚜껑이 100° 열리면서 앞판 상단 22 cm도 함께 들린다. 뚜껑만 연 직후에는 기존 포장 천이 남는다. 천을 들고 놓으면 병이 드러나고 같은 접근 방향에서 바로 집을 수 있다. 병과 월광초의 위치는 바꾸지 않았다.
- 독버섯 나무통은 동쪽 벽으로 열리고, 제단 덮개는 뒤로 밀리며, 액자 III의 천은 위로 걷힌다. 접근 시점에서 보상과 그림을 가리지 않아 세 동작은 유지했다.
- 창고 게임을 시작하면 1번 칸에 **실습 수첩**(`practice_notebook`)이 선택된다. 오프닝 완료 또는 건너뛰기 후 한 번만 안내한다. E·좌클릭으로 읽고 E·Esc로 닫는다. 우클릭은 수첩을 버리지 않고 선택을 해제한다. 다시 읽으려면 1번이나 휠을 쓴다. VR은 오른손 기본 버튼으로 선택하고 트리거로 열고 닫는다.
- 기존 읽기 패널과 Noto Sans KR을 사용했다. 기존 재료와 같은 방식으로 표지·책등·종이·장식을 모델링해 아이콘을 렌더링했다. 수첩에는 진행 구조와 조작만 있으며 물리 픽업과 소켓 대상이 아니다. 기존 7개 ID와 정답·실패 힌트 조건·문양석은 유지했다.

## 소리

기존 Kenney Interface Sounds(CC0, `Assets/ThirdParty/KenneyInterface` 라이선스)의 원본을 사용했다. 높은 클릭과 상승음을 구분하기 위해 원본 주파수 분포를 비교했다. 예를 들어 click_002의 주 피크는 약 2,064 Hz, maximize_001은 약 5,456 Hz였다. 소리가 짧게 튀는 부분은 재생 속도를 낮추고 저역 통과 필터와 시작·끝 페이드를 적용했다. 아래 재질명은 녹음 대상이 아니라 가공한 소리의 용도다.

| 이벤트 | 기존 | 교체 (Kenney 원본 → 파일) | 볼륨 |
|---|---|---|---|
| Interact / UiClick | click_001 | switch_005 + 접촉·마찰음 → SoftTimber | 0.50 → 0.20 / 0.12 |
| Pickup / 치우기 후 발견 | confirmation_001 | glass_004 + 접촉·마찰음 → SoftGlass | 0.50 → 0.20 |
| RunePress / RuneSolved | click_002 / confirmation_002 | click_001 + scratch_003 → SoftStone | 0.50 → 0.20 |
| CauldronAccept / PotionSolved | click_002 / confirmation_003 | glass_004 + 접촉·마찰음 → SoftGlass | 0.50 → 0.20 |
| SocketPlace | maximize_001 | click_001 + scratch_003 → SoftStone | 0.50 → 0.20 |
| 나무·책 착지 / 천·포장 착지 | 합성 착지음 | SoftTimber / scratch_001·002 → SoftLinen | 0.32 → 0.16 |
| 마찰 | 합성 마찰음 | 천·포장은 SoftLinen, 나머지는 합성음 유지 | 0.17 → 0.085 |

같은 효과음은 120 ms, 같은 소품의 착지음은 180 ms 이내 재생을 막았다. 데스크톱 E가 XRI 동작음 위에 일반 클릭음을 덧씌우지 않는다. 파일은 `Assets/Art/Warehouse/Soft*.wav`에 있다. 새 출처는 없다. `python Tools/Generate-Warehouse-Sounds.py`로 기존 `Tools/asset-cache/interface/Audio`에서 다시 만들 수 있다(FFmpeg·NumPy·SciPy). 짧은 접촉음에는 click_001을, 마찰음에는 위상을 분산한 scratch 샘플을 섞었다.

## 검증

| 항목 | 결과 | 근거 |
|---|---|---|
| EditMode | 33/33 | stage18-editmode-final.xml |
| PlayMode | 53/53 | stage18-playmode-final.xml |
| Core | 45/45 | stage18-core-final.trx |
| 겹침 감사 | 0건 | stage18-overlaps-after.txt |
| Windows 빌드 | 성공, 오류·경고 0 | s11-build.log |
| 자동 Desktop 플레이어 | 종료 코드 0, 관리 코드 오류 0 | Builds/Stage18PlayerSmoke/result.json |

- `Stage18Notebook`은 시작 슬롯·아이콘·토스트, E와 좌클릭, E와 Esc 닫기, 다시 읽기, 본문 넘침과 투입 거부를 검사한다. Core에서는 실제 활성화된 가마솥과 양쪽 소켓의 거부 결과를 확인한다. VR은 시뮬레이션 컨트롤러로 선택·읽기·닫기 후 문양석과 물건 조작을 확인했다.
- `Stage18CoversFaceAwayFromAisle`은 뚜껑이 병 뒤로 열리고, 천을 들어낸 다음 같은 접근 방향에서 카메라 광선이 병에 직접 닿는지 확인한다. 겹침 감사는 기존 기준(세 축에서 모두 25 mm 초과 침투, 원위치·개별·전체 치우기와 슬라이드 레일 전 구간)을 유지한다.
- `Stage18SlotsThroughEnding`은 Input System에 키보드·마우스 이벤트를 넣어 수첩 닫기 → P1 → 치우기·슬롯 전환 → P2 → P3 → 문 열림 → W 이동 → 출구 트리거와 엔딩을 확인한다. 각 상호작용의 출발 위치와 조준은 테스트가 지정한다. Windows 스모크는 별도로 자연 오프닝과 게임 로직·출구를 검사하며, 수동 플레이를 대체하지 않는다.
- 실제 HMD 및 사용자 스피커 환경에서의 체감 음색은 미검증이다.

## 캡처

`docs/validation/warehouse/`의 1280×720 데스크톱 게임 카메라와 HUD:

- [시작·토스트](validation/warehouse/stage18-start.png) · [읽기 패널](validation/warehouse/stage18-notebook.png)
- [궤짝 열기 전](validation/warehouse/stage18-chest-before.png) · [열기 직후](validation/warehouse/stage18-chest-open.png) · [포장 천 치운 뒤](validation/warehouse/stage18-chest-after.png)
- [나무통](validation/warehouse/stage18-barrel.png) · [제단](validation/warehouse/stage18-altar.png) · [액자 천](validation/warehouse/stage18-cloth.png) · [엔딩](validation/warehouse/stage18-ending.png)

## 재현 명령

Unity 에디터는 한 번에 하나만 실행한다. 전체 `ClassroomBuilder.Warehouse` 생성 경로와 별도로 기존 씬 ID를 보존하는 `WarehouseStage18Apply`를 사용해 최종 변경을 저장했다. XML·TRX·플레이어 증거 폴더는 로컬용이다. 재실행 시 기존 결과와 다른 이름을 쓴다.

```powershell
Get-Process Unity -ErrorAction SilentlyContinue
$env:WAREHOUSE_CAPTURE_PREFIX='stage18-'
$env:STAGE15_AUDIT_SUFFIX='after'
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage18-scene -Method MagicEscape.EditorTools.ClassroomBuilder.Warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage18-apply-final -Method MagicEscape.EditorTools.ClassroomBuilder.WarehouseStage18Apply
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage18-audit-final -Method MagicEscape.EditorTools.WarehouseOverlapAudit.Run
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage18-editmode-final -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage18-playmode-final -Tests -TestPlatform PlayMode
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage18-core-final.trx' --results-directory docs/validation/warehouse
powershell -ExecutionPolicy Bypass -File Tools/Build-Windows.ps1
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/Stage18PlayerSmoke
```
