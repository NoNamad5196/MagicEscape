# Stage 16 — 손 크기 재료와 네 장의 불비늘

## 변경 내용

- `WarehouseIngredientBuilder.cs`와 CodeDrafts 미러를 수정하고 `ClassroomBuilder.Warehouse` 전체 batchmode 빌더로 씬을 재생성했다. Unity가 씬·메쉬·메타를 생성했으며 YAML은 직접 편집하지 않았다.
- 독버섯 모델은 기존의 **45%**, 월광초 모델은 **55%**로 균등 축소했다. 월광초 원점 `(3.75, .78, -2.94)`과 창가 선반·화분 위치는 그대로다. 새 보이는 메쉬 바운드의 실제 측정값은 다음과 같다.

| 재료 | 폭 × 높이 × 깊이 | 형태 |
|---|---|---|
| 월광초 | 21.51 × 27.75 × 20.88cm | 작은 화분의 백합 한 송이 |
| 독버섯 | 12.60 × 6.76 × 12.60cm | 손에 쥘 만한 흰 점의 붉은 갓 |
| 불도마뱀 비늘 | 14.53 × 5.61 × 15.15cm | 네 장이 겹친 작은 더미 전체 |

- 비늘은 기존 60개 조각을 제거하고 **네 장의 둥근 방패/물방울형 볼록 껍질**로 다시 만들었다. 각 장은 닫힌 밑면, 약간 휜 윗면, 밝은 테두리를 가진다. 얼굴은 주황·적갈색, 가장자리는 밝은 황갈색이다. 짙은 빨강과 잎 같은 각진 팬 모양을 없앴다.
- 놓인 모델과 실제 XRI로 드는 모델은 동일하다. 가마솥도 같은 `WarehouseIngredientModel`을 복제하고 축소 비율을 보존한다. 정상 재료 세 종뿐 아니라 독버섯 오답 투입도 캡처하고 복제 스케일을 검사했다.
- Warehouse 아이콘 네 종은 실제 모델을 다시 렌더했다. 개별 자동 확대 대신 동일한 0.5m 정사영 프레임을 사용해 아이콘 사이의 상대 크기도 유지한다. 수정 가루의 월드 모델은 바꾸지 않았다.
- 전체 보이는 메쉬에서 공유 BoxCollider를 다시 맞췄다. 각 축에 총 12mm 여유만 더하며, 같은 collider 하나를 XRGrabInteractable에 등록한다. 데스크톱 초점/[E] 프롬프트와 VR ray/grip 선택이 이 볼륨을 공유한다. 공통 도달 거리 2.5m는 유지했다.
- 새 EditMode 회귀는 크기·곡률·정확히 네 장·단일 공유 볼륨·바깥 ray 거부·월광초 좌표를 검사한다. 새 PlayMode 회귀는 세 재료 각각의 실제 초점/[E] 잡기와 시뮬레이션 VR grip 잡기를 검사한다.
- 감사/캡처 도구에 `WAREHOUSE_CAPTURE_PREFIX`를 추가해 Stage 15 증거를 덮어쓰지 않고 재사용했다. 캡처의 레시피 오버레이는 가마솥 투입까지 유지한다.
- 정답 순서 **달꽃→불비늘→별가루**, 모든 아이템 ID와 퍼즐 규칙은 변경하지 않았다. 런타임 게임 코드는 변경하지 않았다.

## 실제 검증

| 검증 | 최종 결과 | 로컬 원시 증거 |
|---|---|---|
| Stage 15 공간 감사 재실행 | **0건** | `stage16-overlaps-after.txt`, `stage16-audit-final.log` |
| 전체 EditMode | **33/33**, 실패·건너뜀 0 | `stage16-editmode-final.xml` |
| 전체 PlayMode | **50/50**, 실패·건너뜀 0 | `stage16-playmode-accepted.xml` |
| 독립 전체 탈출 재현 | **1/1** | `stage16-fullflow-view.xml` |
| Core | **44/44**, 실패·건너뜀 0 | `stage16-core.trx` |
| Windows x64 Development 빌드 | **성공**, 오류 0·경고 0 | `stage16-build.log`, `Builds/Windows/MagicEscape.exe` |
| 새 실행 파일 자동 플레이 | **종료 코드 0**, managedErrors=0, 출구·엔딩 도달 | `Builds/Stage16PlayerSmoke/result.json`, `Player.log` |
| Player.log 오류 진단 검색 | **0건** | Exception/Assertion/Error/XR_ERROR 검색 |
| 기존 XML/TRX 보존 | **158개 해시 동일**, 변경 0 | 로컬 `Builds/stage16-existing-evidence-hashes.json` |

감사는 원래 자리, 각 치우기 상태, 전부 치운 상태, Z 레일의 전체 swept AABB를 검사한다. 세 축 모두 25mm를 넘는 침투를 집계하며 Stage 15의 기존 제외 기준을 바꾸지 않았다. 인위적 겹침 및 레일 중간 장애물을 넣는 양성 대조 테스트도 전체 EditMode에 포함된다.

초기 검수의 실패도 남겨 두었다. 첫 크기 검사에서 월광초 높이 상한과 부동소수점 완전 일치 가정이 맞지 않아 실측 크기 범위와 1mm 좌표 허용치로 수정했다. 자동 잡기 카메라를 메쉬 중심으로 일괄 조준하면 수정 가루가 궤짝 옆판에 가려지는 문제를 확인했다. 조준 변경은 불비늘에만 적용하고, 가루는 기존 윗부분 조준을 유지하면서 이미 캡처로 확인된 열린 궤짝 앞 시점으로 옮겼다. 게임의 궤짝/가루 위치나 콜라이더를 바꾸어 우회하지 않았으며, 독립 탈출 후 전체 PlayMode를 다시 실행해 통과했다.

모든 Editor/Player는 6GB 커밋 여유 검사와 단일 실행 가드를 사용해 순차 실행했다. Editor의 기존 라이선스 access-token 진단은 standalone Player.log 오류와 구분한다.

### 실행 명령

```powershell
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage16-generate -Method MagicEscape.EditorTools.ClassroomBuilder.Warehouse
$env:WAREHOUSE_CAPTURE_PREFIX='stage16-'
$env:STAGE15_AUDIT_SUFFIX='after'
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage16-editmode-final -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage16-fullflow-view -Tests -TestFilter WarehouseXriTests.DesktopFullFlowTurnsOffThreeSealsAndOpensExit
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage16-playmode-accepted -Tests -TestPlatform PlayMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage16-audit-final -Method MagicEscape.EditorTools.WarehouseOverlapAudit.Run
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage16-core.trx' --results-directory docs/validation/warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage16-build -Method MagicEscape.EditorTools.WarehousePlayerBuilder.BuildWindows
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/Stage16PlayerSmoke
```

결과 XML과 플레이어 증거 디렉터리에는 덮어쓰기 방지가 있으므로 재실행할 때는 새 이름을 사용한다.

## 스크린샷

커밋한 증거는 `docs/validation/warehouse/`의 다음 **14장**이다. 실제 게임 카메라/HUD의 1280×720 PNG이며 SceneView나 합성 모델 그림이 아니다. 재료 그림 우상단에는 테스트 전용 원본 `PictureRecipe.png` 비교 오버레이가 있다.

- `stage16-item-{ing_moonpetal,ing_salamander_scale,ing_toadstool}-{home,held}.png`: 대상 세 종의 놓인 모습·실제 XRI 잡기 6장. 놓인 시점은 약 1.4~1.6m 거리다. 창가 화분의 작은 꽃, 손 크기의 점박이 갓, 네 장의 주황 비늘 및 들었을 때 화면 비중을 원본 PNG로 확인했다.
- `stage16-item-ing_crystal_dust-{home,held}.png`: 비교용 기존 병 2장.
- `stage16-item-{ing_moonpetal,ing_salamander_scale,ing_crystal_dust,ing_toadstool}-cauldron.png`: 동일 비율 모델의 투입 중간 프레임 4장. 독버섯은 의도된 오답 처리 후 정상 레시피를 순서대로 재실행한다.
- `stage16-player-exit-open.png`, `stage16-player-ending.png`: 새 Windows 실행 파일의 실제 출구·엔딩 2장.

도구가 부가 생성한 `stage16-chalk*.png`, `stage16-overlap-*-after.png`는 로컬 보조 증거이며 이번 커밋에서는 제외한다.

## 커밋 범위와 남은 문제

- Warehouse 빌더/감사, 회귀 테스트, Warehouse 씬·전용 메쉬/아이콘/비늘 재질, 씬 목록과 위 검증 증거만 포함한다. Classroom·공유 에셋 재생성 변경, 빌드 결과물, 원시 로그/XML/TRX는 포함하지 않는다.
- 기존 untracked XML/TRX는 수정·삭제하지 않았다. Stage 15 및 다른 단계의 기존 추적 증거도 커밋 변경이 없다.
- 최종 자동 검증에서 남은 실패는 없다. **실제 HMD의 손 조작성과 처음 보는 사람의 레시피 매칭 플레이테스트는 미검증**이다. 시뮬레이션 VR 통과를 실제 HMD 검증으로 간주하지 않는다.
