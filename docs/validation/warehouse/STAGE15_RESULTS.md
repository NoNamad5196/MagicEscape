# Stage 15 — 칠판 불꽃·재료 형태·상호작용 공간 정리

## 변경 내용

### A. 칠판 III

- 중단된 변경을 이어서 화분 옆 기름등의 심지에 붙은 세 갈래 분필 불꽃을 반영했다. 폭발·공중의 독립 아이콘이 아니라 같은 작업대 장면의 등잔 불이다.
- 원본 커밋과 칠판 아틀라스의 각 384px 구역을 픽셀 비교했다. I·II·IV는 동일하고 III만 다르다. 월드 칠판과 확대 그림은 같은 아틀라스를 사용한다.
- 커밋: `0b0e720`.

### B. 그림 레시피와 같은 재료

- `WarehouseIngredientBuilder.cs`: 흰 백합형 꽃잎 6장·수술·줄기·잎, 겹친 적갈색 비늘 조각 세 묶음, 별 입자와 가루가 든 작은 유리병, 흰 줄기와 흰 점이 있는 붉은 버섯을 만들었다. 원색 구형 알약/젤리 모델과 이전 입자 장식은 제거했다.
- 아이템 ID와 재료의 원점 좌표를 유지했다. 특히 월광초는 `(3.75, .78, -2.94)` 그대로다. 기존 국소 조명·어두워짐·치우기 게이트도 유지한다.
- 각 재료의 실제 보이는 메쉬 전체에서 BoxCollider 하나를 맞추고 동일 XRGrabInteractable에 명시적으로 등록했다. 데스크톱과 VR이 이 볼륨을 공유한다.
- Warehouse 전용 ItemData/아이콘으로 Classroom 데이터를 건드리지 않았다. 아이콘은 실제 모델을 렌더한다. 집은 물건은 같은 메쉬를 유지하며, `WarehouseIngredientDrop`도 같은 모델을 복제해 가마솥에 떨어뜨린다. 인벤토리/E와 물리 소켓 투입 모두 같은 경로다.
- 빈 꽃 메쉬와 빈 아이콘을 초기 검수에서 발견해 수정했다. 꽃잎 폭 계산의 음수 부동소수점 오차를 제한하고, 기존 메쉬의 GPU 데이터 갱신과 복제 모델의 실제 바운드 기준 아이콘 카메라를 고쳤다. 메쉬 유효성·비어 있지 않은 아이콘 테스트가 이를 방어한다.
- 커밋: `a53ef8d`. 최종 생성 과정에서 Unity가 정규화한 Warehouse 유리/별 재질은 공간 정리 커밋에 포함한다.

### C. 공간 감사와 관통 해소

- `WarehouseOverlapAudit.cs`가 아이템·문양석·액자·누름 장치·소켓 등 상호작용 조립체의 메쉬 렌더러 바운드를 다른 조립체 및 일반 장식과 비교한다. 비활성 보상 모델도 포함한다.
- 집계는 **수정 전 78건 → 수정 후 0건**이다. 78은 상태별 경로 쌍을 합친 건수이며, 상태를 합치면 서로 다른 경로 쌍은 10개다. 삼각형 수나 개별 접촉점 수가 아니다.
- 초기 위치, 8개 치우기 대상의 각각 치워진 위치, 전부 치워진 위치를 검사한다. 밀기 상자는 양 끝만 검사하지 않고 고정 방향 Z 레일의 전체 swept AABB를 검사해 중간에 놓는 위치까지 포함한다.
- 접촉 허용 기준: 세 축 모두 25mm를 넘는 AABB 침투를 보고한다. 동일 조립체 내부, 지정된 경첩 접합면, 액자를 덮는 천, 비물리적 달빛/결계 볼륨과 TMP는 제외한다. 일반 아이템/장식 쌍을 임의로 면제하지 않는다.
- I·IV 앞 상자를 벽에서 28cm 더 떨어뜨려 기대 놓은 액자와 분리했다. 액자 순서와 Z 이동 레일은 유지했다.
- 서쪽 이동 레일 안의 장식 책·책더미·두루마리를 제거했다. 동쪽 작업대와 주차된 책을 관통하던 책장/책 묶음도 제거했다.
- 천 묶음의 주차점과 옆 선반을 동쪽으로 12cm 옮겨 궤짝 옆판과 분리했다. 봉인핵은 위로 12cm, 앞으로 20cm 옮겨 받침대와 비문판을 피했다.
- EditMode는 감사 0건일 때만 통과한다. 인위적으로 겹치는 장식과 레일 중간 장애물을 삽입하는 양성 대조 테스트도 통과했다.
- `ClassroomBuilder.Warehouse` 전체 생성 경로에 모두 연결했다. Unity가 씬/메쉬/재질/메타를 생성했으며 YAML을 직접 작성하지 않았다. CodeDrafts 미러도 동기화했다.

정답은 대지→물→불→빛, 달꽃→불비늘→별가루 그대로다. 실패 후에만 나오는 힌트 기준도 바꾸지 않았다.

## 실제 검증

| 검증 | 결과 | 로컬 원시 증거 |
|---|---|---|
| 최종 공간 감사 | 78 → 0 | `stage15-overlaps-before.txt`, `stage15-overlaps-after.txt` |
| 전체 EditMode, swept 레일 검사 포함 | 30/30, 실패·건너뜀 0 | `stage15-editmode-swept-accepted.xml` |
| 전체 PlayMode | 49/49, 실패·건너뜀 0 | `stage15-playmode-accepted.xml` |
| 최종 캡처/기준 이미지 보존 재검증 | 4/4, 실패·건너뜀 0 | `stage15-visuals-final-camera.xml` |
| Core | 44/44, 실패·건너뜀 0 | `stage15-core-final.trx` |
| Windows x64 Development 빌드 | 성공, 오류 0·경고 0 | `stage15-build.log`, `Builds/Windows/MagicEscape.exe` |
| 실행 파일 자동 플레이 | 종료 코드 0, managedErrors=0, 출구·엔딩 도달 | `Builds/Stage15PlayerSmoke/result.json`, `Player.log` |

- 전체 PlayMode에는 기존 Classroom 회귀, 실제 XRI 선택/잡기/가마솥·수정 소켓, 시뮬레이션 VR 및 전체 탈출 검증이 포함된다. 마지막 추가 실행은 게임 코드를 바꾸지 않고 들고 있는 병이 궤짝 앞판에 가려지지 않도록 캡처 시점을 정리한 뒤 수행했다.
- 실행 파일은 HMD 없는 환경에서 Automatic→Desktop으로 시작했다. Player.log의 예외·Assertion·Error·XR_ERROR 진단 검사도 통과했다. Editor의 기존 라이선스 access-token 진단과 standalone 오류 검사는 구분한다.
- 남아 있던 Unity 관련 프로세스를 정리한 다음 시작했고 모든 Editor/Player를 순차 실행했다. 기존 6GB 커밋 여유 검사와 단일 Editor 가드를 사용했다.

### 사용한 명령

```powershell
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage15-generate-accepted -Method MagicEscape.EditorTools.ClassroomBuilder.Warehouse
$env:STAGE15_AUDIT_SUFFIX='after'
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage15-audit-after-swept -Method MagicEscape.EditorTools.WarehouseOverlapAudit.Run
Remove-Item Env:STAGE15_AUDIT_SUFFIX
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage15-editmode-swept-accepted -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage15-playmode-accepted -Tests -TestPlatform PlayMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage15-visuals-final-camera -Tests -TestFilter WarehouseStage15VisualTests
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage15-core-final.trx' --results-directory docs/validation/warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage15-build -Method MagicEscape.EditorTools.WarehousePlayerBuilder.BuildWindows
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/Stage15PlayerSmoke
```

수정 전 감사/비교 그림은 추측해서 재구성하지 않았다. 최종 네이티브 씬을 로컬에 보관하고 `0b0e720`의 변경 전 Warehouse 씬을 복원해 실제로 재생·감사한 다음 최종 씬을 되돌렸다. 수정 전 재생에서 `STAGE15_BASELINE_CAPTURE=1`을 사용했고, 일반 회귀 실행은 기준 PNG 존재만 확인해 덮어쓰지 않는다.

## 스크린샷

`docs/validation/warehouse/` 안의 `stage15-*.png` 총 21장이다. 실제 게임 카메라/HUD의 1280×720 렌더이며 SceneView가 아니다.

- 칠판: `stage15-chalk.png`, `stage15-chalk-two-metres.png` — 정면과 카메라–칠판 중심 2m. 2m 그림은 기본 플레이 FOV다.
- 재료 4종: `stage15-item-{ing_moonpetal,ing_salamander_scale,ing_crystal_dust,ing_toadstool}-{home,held}.png` — 놓인 곳 4장과 실제 XRI로 집은 모습 4장. 우상단은 비교용 원본 PictureRecipe이며 테스트에만 존재하는 오버레이다. 들고 있는 모습은 공통의 빈 통로에서 찍어 병이 궤짝에 가려지지 않게 했다.
- 놓인 모습의 눈–재료 거리는 약 1.0~1.6m다. 백합/잎, 비늘의 겹친 윤곽, 병/별 입자, 버섯 갓의 점과 집었을 때의 줄기를 원본 PNG로 직접 확인했다.
- 가마솥: `stage15-item-{ing_moonpetal,ing_salamander_scale,ing_crystal_dust}-cauldron.png` — 같은 모델이 투입되는 실제 중간 프레임 3장.
- 겹침 비교: `stage15-overlap-{west,workbench,chest}-{before,after}.png` — 서쪽 액자/상자/바닥 장식, 작업대/책장, 궤짝 주변의 같은 시점 비교 6장. 치워진 주차점과 레일 전체의 비중첩은 별도 감사와 테스트로 확인했다.
- 실행 파일: `stage15-player-exit-open.png`, `stage15-player-ending.png` — 실제 새 Windows 플레이어의 출구와 엔딩.

## 커밋 범위와 남은 문제

- A·B·C를 기능 단위로 분리한다. 이 문서, 감사/테스트, 최종 Warehouse 씬과 비교 증거는 C에 포함한다.
- Classroom·공유 에셋 재생성 변경, Windows 빌드, 원시 로컬 로그/XML/TRX는 커밋하지 않는다. 기존 untracked XML/TRX는 수정하거나 삭제하지 않았다. 기존 stage9 PNG도 커밋에서 제외했다.
- 소프트웨어 검증에서 남은 실패는 없다. 실제 HMD에서의 손 조작성/거리별 가독성과 처음 보는 사람의 레시피 매칭 플레이테스트는 미검증이다. 자동 시뮬레이션 통과를 실제 HMD 검증으로 간주하지 않는다.
