# Warehouse Stage 13 — 마무리 검수

## 변경과 네 기준 자기 검수

| 항목 | 변경 | 장면 개연성 | 그림의 인공적 인상 | 색 균형 | 퍼즐 명료성 |
|---|---|---|---|---|---|
| 칠판 III | 기름등 심지의 수직 불꽃을 두 차례 확대, 내부에 성긴 사선 분필선 | 작은 등불에 붙은 한 불꽃, 폭발/방사광 없음 | 기존 끊어진 분필 외곽선 유지, 글자·기호 추가 없음 | 단색 분필 유지 | 약 2m 기본 FOV에서도 I의 꺼진 등과 III의 긴 불꽃 구분. 확대 화면도 확인 |
| 액자 IV / 칠판 IV / I | 두 떡잎과 줄기가 보이는 싹으로 확대, I 씨앗은 원래 길이의 약 절반 | 같은 창·토분·꺼진 기름등, 빛을 받고 자란 결말 | 세피아 잉크·저채도 수채, 비대칭 원본 구도 유지 | 잎은 옅은 회녹색, 햇빛/토분의 황토색과 구분 | 액자/칠판의 두 잎 일치, III와 달리 IV 등불은 꺼져 있음 |
| P2 레시피 | 조개 같은 동심원을 없애고 적주황 각질 비늘 조각, 가루 속 별 알갱이 | 실제 재료 모델의 적주황 병 내용물·불씨, 청백 별 입자를 참고 | 손 잉크·수채 유지. 글자 힌트 없이 I/II/III·화살표·제외 행만 | 비늘의 적갈색과 유리병의 청회색으로 균형 | 버섯과 비늘 실루엣 분리. 별가루가 밀가루 병으로 읽히지 않음 |
| P3 판 / 천 | 실제 보이는 자식 판을 모따기 석판으로 교체, 테두리·작은 정 자국. 직조 천 러너/상단 접힘/단, 중력 방향 주름 | 기존 돌 받침을 유지하고 그 위에 천. 기존 소켓/그림 위치 유지 | 구름 같은 큰 얼룩을 줄인 거친 돌, 천의 스펀지 노이즈 제거. III 덮개/가루 포장 천도 동일 직조 | 돌은 회녹색, 천은 저채도 갈회색. 촛불 아래 따뜻해지는 현상은 남음 | 물/불 각인은 그대로, 새 장식은 단서로 오인할 문자·기호 없음 |
| 문 배너 | 왼쪽 문장 배너와 봉의 렌더러만 숨김 | 오른쪽에만 남은 낡은 학교 장식 | 양쪽 복제 대칭 제거, 새 클립아트 추가 없음 | 붉은 면적 감소, 반대편 액자와 시각적 균형 | 단서가 아닌 장식, 문과 봉인등은 유지 |

### 아직 아쉬운 점

- 1280×720 기본 시야의 칠판은 작다. III의 불꽃은 길어졌지만 세부 물성은 E 확대 쪽이 낫다. 실제 사람의 첫 추론/시력 검증을 대신하지 않는다.
- 수채 원본의 종이 입자가 일정하고, 레시피의 세 칸 구성에는 도해 특유의 정돈된 인상이 남는다. 인공적 느낌이 전혀 없다고 보장하지 않는다.
- 촛불 아래 천은 갈색/황토색으로 보인다. 큰 얼룩은 없앴지만 직조와 주름의 미세한 판독은 가까이서 더 좋다.
- 실제 HMD에서 거리별 그림·글자 가독성은 미검증.

## 보존 계약과 실제 확인

- `WarehouseStage13Apply`가 변경 직전/직후 121개 콜라이더의 계층·타입·직렬화 값·월드 위치·스케일을 비교하여 동일함을 확인했다. 새 장식에는 콜라이더가 없다.
- 기존 EditMode 계약은 정답/ID, 월광초 `(3.75,.78,-2.94)`, 재료 홈, 8개 치우기 피드백/6개 게이트, 액자 부착/높이를 확인한다.
- Core/퍼즐 판정/실패 힌트 기준은 변경하지 않았다. 성공 전 글 힌트·연금술 기호를 새로 넣지 않았다.
- `Warehouse()` 전체 재생성과 작은 Apply 경로 모두 실행했다. 공유 에셋과 Classroom 회귀 씬의 재생성 노이즈는 커밋에서 제외한다.

## 검증

- 최초 EditMode: **18/19**. 승인 픽셀 SHA256이 Stage 12에 고정되어 있던 한 건 실패. 실제 그림을 검수한 후 새 승인 해시로 갱신했다. 검사를 삭제하거나 우회하지 않았다.
- 최종 전체 EditMode: **19/19**, 실패/건너뜀 0.
- 전체 PlayMode: **43/43**, 실패/건너뜀 0. Classroom 회귀와 Warehouse 공용 XRI/치우기/퍼즐/어두워짐 포함.
- Core: **44/44**, 실패/건너뜀 0.
- 전/후 시각 검수: 각각 **1/1**. 최종 소규모 주름 조정 이후 같은 검수 경로 재실행.
- 이 단계의 Editor 로그에는 기존 OpenXR Display 초기화 실패와 Editor 라이선스 access-token 진단이 있었다. 테스트 통과를 이 진단까지 오류 0인 것으로 바꾸어 보고하지 않는다. 헤드셋 없는 standalone 시작 경로는 S11에서 별도 검증한다.
- OOM/네이티브 크래시 없음. Unity 실행 전 6GB 가용 커밋 여유 검사는 유지.

## 증거

`stage13-before-*.png`는 수정 전 현재 씬을 새 촬영한 원본, `stage13-after-*.png`는 수정 후 같은 게임 카메라/HUD에서 촬영했다. SceneView가 아니다. 약 2m 추가 촬영은 `stage13-after-chalk-two-metres.png`.

- 핵심 비교: `chalk`, `chalk-inspect`, `frame-I`, `frame-IV`, `recipe`, `seal-hidden`, `seal-revealed`, `room`.
- 검사 원본 XML/TRX/로그는 로컬에만 보관한다. 기존 추적되지 않은 XML/TRX는 수정·스테이징하지 않았다.
- 승인 칠판 SHA256: `DEEC3A610AE725175712EDA1EBE74650C632DCE593A53ACEB6772FAAA7D960B1`.

## 재현

```powershell
python Tools/Generate-Warehouse-Art.py
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage13-build -Method MagicEscape.EditorTools.ClassroomBuilder.Warehouse
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage13-editmode -Tests -TestPlatform EditMode
$env:MAGICESCAPE_STAGE13='1'
powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/stage13-playmode -Tests
# 수정 전 같은 캡처는 MAGICESCAPE_STAGE12_BEFORE=1도 설정
# 반복 검사 때 원본 결과 파일을 덮어쓰지 않도록 -Name은 새 이름 사용
dotnet test Tests/MagicEscape.Core.Tests --logger 'trx;LogFileName=stage13-core.trx' --results-directory Builds/TestResults
```

## 이미지 제작 경로 / 프롬프트 세트

내장 image_gen 편집 사용. API/별도 유료 CLI는 사용하지 않았다. 원본은 `Assets/Art/Warehouse/Textures/`의 같은 파일이며, 최종도 그 위치에 교체 저장했다. 합성/크기 조절/로마 숫자는 기존 `Generate-Warehouse-Art.py`; 그림을 절차적으로 다시 그리지 않았다.

공통 프롬프트: precise-object-edit, 정확한 구도·나머지 소품 보존, 저채도 손 잉크/수채 또는 성긴 흰 분필선, 글자/숫자/연금술 기호/클립아트/광택 추가 금지.

- `Chalk_3.png`: 심지에 붙은 차분한 수직 물방울형 불꽃만 확대, 성긴 분필 해칭. 첫 편집 후 거리 검수에서 작아 보여 다시 높이 1.8배·폭 1.4배를 요청. 폭발/광선/불씨 확산 금지.
- `Story_4.png`: 싹만 두 떡잎과 줄기로, 폭 약 2배·높이 약 1.6배. 회녹색 잎과 세피아 외곽선, 흙에 뿌리 내림. 꽃/성체 식물 금지. 햇빛과 꺼진 등 유지.
- `Story_1.png`: 씨앗 세 개만 길이/폭 약 45%로, 같은 위치와 색. 싹 추가 금지.
- `Chalk_4.png`: 같은 두 떡잎/줄기를 약 2배 폭·1.6배 높이, 짧은 잎맥 하나. 나머지 분필 구성·사선 햇빛·꺼진 등 유지.
- `RecipeStudy.png`: 가운데 세 조개형 타원을 적갈/적주황의 얇고 깨진 각질 비늘 조각으로 교체. 동심원/잎맥/버섯 주름 금지. 오른쪽 가루 병에는 청백 결정과 눈에 보이는 별 모양 알갱이. 꽃/화살표/불꽃/버섯 제외 행/상단 번호 여백 유지.
