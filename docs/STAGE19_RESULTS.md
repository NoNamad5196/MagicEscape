# Stage 19 — 창고에서 가까이 보고 조작하기

가마솥 앞에서 왼쪽으로 시선을 돌리면 마법서가 보인다. [가마솥과 독서대](validation/warehouse/stage19-lectern-far.png) · [가마솥 앞에서 회전](validation/warehouse/stage19-review-turn.png) · [정면 59 cm](validation/warehouse/stage19-lectern-close.png)

## 배치와 접근성

수정 전에는 마법서·칠판·오른쪽 소켓 3곳에서 PC 캡슐이 정면까지 닿지 못했다(`stage19-base.log`의 BLOCKED). 상자와 월광초는 움직이지 않았다.

| 대상 | 원인과 변경 | 결과 |
|---|---|---|
| 마법서 | 뒤쪽 상자와 책장 사이에서 가마솥 왼쪽으로 이동. 독서대·책·페이지·결계를 한 묶음으로 키우고 받침 충돌체와 국소광 추가. 바닥 중심 (1.71, 0, 0.48), 페이지 높이 1.196 m | 정면 0.60 m. 별도 0.59 m 시점에서 페이지 중심이 화면 중심의 2% 이내, 너비는 화면의 32% 초과 |
| 칠판 | 남서쪽 고정 상자·궤짝 너머에서 출구 왼쪽 북벽으로 이동. 테두리·그림·번호·조명 포함, 높이 1.87 m 유지 | 정면 0.80 m. 서쪽 밀기 상자의 위치와 독립 |
| 오른쪽 소켓 | 보상 상자와 받침대 사이가 캡슐 지름보다 좁았다. 봉인 장치와 연출·조명을 북쪽으로 0.41 m 이동 | 정면 0.785 m(적용본). 좌우 소켓·비문·봉인핵 모두 접근 가능 |

`Assets/Tests/PlayMode/WarehouseStage19Tests.cs`의 **Stage19FrontAccess**: 시작점에서 실제 PC CharacterController(지름 0.60 m, 높이 1.80 m)로 10 cm 격자의 연결 경로를 탐색한다. 각 구간과 최종 지점을 캡슐 스윕·겹침으로 검사한다. 바닥 접촉 오차 5 mm, 트리거·자기 자신 제외. 치우기 전, 궤짝 뚜껑과 액자 개방 후, 재료 노출 후에 경로를 다시 계산한다.

- 거리 기준은 플레이어 축에서 대상 중심(경첩은 덮개 중심)까지의 **수평거리**다. 정면부터 좌우 최대 25° 안에서 탐색하고 정착 후 중앙 XRI 광선의 첫 충돌도 확인했다. 액자 III와 천은 궤짝 모서리를 피해 20°에서 접근한다.
- [**30/30**](validation/warehouse/stage19-access.txt): 문양석 6, 액자 4, 칠판, 마법서, 재료 4, 가마솥, 비문·소켓 2·봉인핵, 치우기 8(상자 2·천·책 더미 2·궤짝 뚜껑·포장 천·나무통 뚜껑), 출구.
- **Stage19RecipeAndRoom**: [결계](validation/warehouse/stage19-review-ward.png) 표시 중 E로 열리지 않음 → P1 해결과 동시에 결계 비활성·P2 활성 → E로 [그림 확대](validation/warehouse/stage19-review-picture.png) → E로 닫기. InspectableObject와 OpenPictureRecipe가 같은 PictureRecipe 텍스처를 사용한다.
- 정답·아이템 ID·월광초·문양석·수첩·폰트·효과음 및 실패 전 힌트 제한은 변경하지 않았다.

## Astra의 초심자 검토 — 아래는 제안만, 미수정

| 우선순위 | 관찰과 영향 | 근거 |
|---|---|---|
| 높음 | 서쪽에서 액자 두 점은 상자 뒤로 일부만 보이고 한 점은 천으로 가려진다. 손잡이도 그늘에 묻혀, 첫 플레이에서 벽에 걸린 한 점만 단서로 보고 지나치기 쉽다. 손잡이와 바닥 레일의 밝기 차를 먼저 비교해 볼 만하다. | [서쪽](validation/warehouse/stage19-review-west.png) · [입구](validation/warehouse/stage19-review-entry.png) |
| 높음 | 손에 든 것이 거부될 때 무반응처럼 보일 가능성이 있다. PC 경로는 소켓이 허용해야 투입하고, 거부돼도 별도 안내 없이 반환할 수 있다. 특히 잠긴 솥과 재료 아닌 물건을 구별하기 어렵다. 오류 확정이 아닌 코드상 위험이다. | `Assets/Scripts/Runtime/Player/DesktopXriDriver.cs:64–90`, `Assets/Scripts/Runtime/Interaction/XriPuzzleSocket.cs:18–25` |
| 중간 | 칠판의 네 장면에서 작은 불꽃과 싹이 멀리서 구분되지 않는다. 칠판과 명판이 서로 다른 벽에 있어 시선 이동 중 순서를 잊기 쉽다. 정답 문구 대신 두 그림의 공통 특징을 더 선명하게 하는 방향을 권한다. | [칠판](validation/warehouse/stage19-review-board.png) · [서쪽](validation/warehouse/stage19-review-west.png) |
| 중간 | 동쪽 창가 꽃은 밝은 반면 작업대 앞 책과 나무통 뚜껑은 주변 목재에 섞인다. 솥에서 창가로 바로 가면 두 치우기 대상을 지나치기 쉽다. | [동쪽](validation/warehouse/stage19-review-east.png) |
| 중간 | 봉인 해제 전 비문은 빈 판처럼 보이고 중앙 장식과 소켓 높이가 낮다. 출구만 보며 접근하면 조사할 장치보다 가구처럼 읽힌다. | [봉인 장치](validation/warehouse/stage19-review-seal.png) |
| 중간 | 독서대의 받침판은 기울었는데 기존 책 모델은 수평이고 낱장 그림이 표지보다 넓다. 측면에서는 두꺼운 닫힌 책 위에 종이를 올린 인상이고, 정면 근접 시 하단 그림은 랜턴 반사로 밝다. 모델과 페이지 각도는 검토 대상으로 남겼다. | [측면](validation/warehouse/stage19-review-turn.png) · [근접](validation/warehouse/stage19-lectern-close.png) |
| 낮음 | 남쪽 상자는 색과 간격이 비슷하고, 제단의 여섯 석판은 균등 배열이다. 삽화의 질감에 비해 배경이 반복 배치한 모형처럼 보인다. 판독에 필요한 문양 대신 상자의 마모·색차부터 검토할 만하다. | [남쪽](validation/warehouse/stage19-review-south.png) · [제단](validation/warehouse/stage19-review-altar.png) |


## 전체 재생성 검증

Stage18Apply의 변경은 이미 전체 빌더에도 연결돼 있었다. `WarehouseBuilder.cs`의 Warehouse가 ConfigureWarehouseTypography → ConfigureWarehouseIngredients(카탈로그에 NotebookData 추가) → ConfigureWarehouseSeparation → ConfigureStage18 순으로 실행한다. 마지막 함수는 궤짝 방향·앞판·뚜껑·읽기 영역·오디오를 함께 적용한다. 이번에는 그 뒤에 ConfigureStage19를 연결하고, 기존 씬에는 같은 함수를 WarehouseStage19Apply로 적용해 기존 씬 ID 6,069개를 모두 유지했다.

전체 재생성 비교에서 비활성 칠판 라벨 높이와 같은 Z에 있는 벽등 두 개의 순서가 달랐다. 후자는 마지막까지 켜지는 벽등을 바꿀 수 있어 X를 보조 정렬 키로 고정했다. 유리의 프리멀티플라이드 알파 블렌드, 별과 레시피의 발광 플래그도 저장된 머티리얼과 맞췄다. 별가루 아이콘을 구울 때만 기존 블렌드 설정을 사용한다. 재생성 직후 Art·Data·Settings에 추적 파일 차이가 없었다.

최종 재생성본과 적용본의 계층·위치 1,510행, 소등 순서, 수첩 포함 카탈로그, 폰트 참조, 읽기 영역과 효과음 설정을 대조했다. 재생성본에서 Stage18·19 PlayMode 5/5를 확인한 뒤 ID 보존본으로 복귀했다. 빌드·스모크 뒤에도 최종 에디터 코드로 재생성 검증을 한 번 더 했다. 새 씬의 임의 ID까지 바이트 단위로 같다는 의미는 아니다.

## 검증 및 재현

| 검사 | 결과 | 로컬 근거 |
|---|---|---|
| EditMode | 33/33 | stage19-editmode.xml |
| PlayMode | 55/55 | stage19-playmode.xml |
| Core | 45/45 | stage19-core.trx |
| 재생성 회귀 | 5/5 | stage19-regen-verified.xml |
| 겹침 | [0건](validation/warehouse/stage19-overlaps-after.txt) | 기본·개별·전체 치우기와 레일 전 구간, 세 축 모두 25 mm 초과 기준 |
| Windows | 빌드 오류·경고 0, 스모크 종료 코드 0·관리 코드 오류 0 | s11-build.log, Builds/Stage19PlayerSmoke/result.json |

Stage18SlotsThroughEnding은 Input System 키보드·마우스 이벤트로 수첩, 문양 입력, 치우기·수집·슬롯 교체, 재료 투입, 비문·소켓·봉인핵, 문 열림, W 이동·엔딩을 확인한다. 접근 경로는 별도 물리 검사이고, 입력 테스트의 각 출발점과 조준은 코드로 지정한다. 연속 수동 플레이·실제 HMD·초심자 대상 사용성 실험은 하지 않았다.

저장소 루트에서 Unity 한 번에 하나씩 실행한다. 결과 파일명은 재실행 시 새 이름을 사용한다. 전체 재생성은 별도 사본에서 실행하거나 기존 씬과 매니페스트를 먼저 백업한다.

```powershell
$env:WAREHOUSE_CAPTURE_PREFIX='stage19-'
$env:STAGE15_AUDIT_SUFFIX='after'
function Run19($name, $method) {
  powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage19-$name -Method MagicEscape.EditorTools.$method
}
Run19 apply2 ClassroomBuilder.WarehouseStage19Apply
Run19 audit2 WarehouseOverlapAudit.Run
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage19-editmode -Tests -TestPlatform EditMode
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage19-playmode -Tests -TestPlatform PlayMode
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage19-core.trx' --results-directory docs/validation/warehouse
# 별도 사본에서
Run19 regen4 ClassroomBuilder.Warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage19-regen-verified -Tests -TestFilter 'Stage18;Stage19'
# ID 보존본으로 돌아와서
powershell -ExecutionPolicy Bypass -File Tools/Build-Windows.ps1
powershell -ExecutionPolicy Bypass -File Tools/Test-WindowsPlayer.ps1 -Evidence Builds/Stage19PlayerSmoke
```
