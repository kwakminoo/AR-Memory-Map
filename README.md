# 을지로 메모리 라인 (Euljiro Memory Line)

AR NPC 퀘스트 기반 도시 탐험 서비스. 을지로의 산업·문화·사람들의 기억을 형상화한 NPC와
대화하고 퀘스트를 수행하며, 골목을 탐험해 사라진 도시 포스터를 복원한다.

- 개발 환경: Unity 6000.3.0b4 / AR Mobile Template / URP
- 우선 플랫폼: Android
- 기획서: 저장소 밖에서 별도 관리 (v0.2, 2026-08-06)

> 이 문서는 **현재 저장소에 실제로 들어 있는 것**을 기준으로 씁니다.
> 기획서에 있지만 아직 코드가 없는 것은 "아직 없는 것" 절에 모아 두었습니다.

---

## 1. 지금 무엇이 되는가

`Assets/_Project/Scenes/11_EuljiroOSMTest.unity` 하나가 현재 유일한 플레이 가능 씬입니다.
Play 하면 다음이 됩니다.

1. OSM2World 로 뽑은 실측 을지로 맵 위, `POI_Station` 옆에서 시작
2. `WASD` 이동 / 마우스 시점 / `Shift` 달리기 / `Space` 점프 / `Esc` 커서 해제
3. 옆에 떠 있는 **을지**(활자 정령)를 조준하면 `[E] 을지 — 말 걸기` 안내가 뜸
4. `E` 로 대사 6줄을 넘기면 선택지 2개가 뜸
5. `1` 을 고르면 메인 퀘스트 "사라진 도시의 이름을 인쇄하라" 시작, 우측 상단에 목표 UI
6. `POI_Printing` 옆의 **장문석**에게 말을 걸면 첫 목표 완료

---

## 2. 구현된 것

### 맵 (OSM2World)

| 항목 | 내용 |
| --- | --- |
| 실측 맵 임포트 | OSM2World OBJ → Unity, 도구화된 셋업 메뉴 |
| 맵 분석·검증 | Bounds / Renderer / Triangle 통계, 성능 리포트, 씬 검증 |
| 테스트 환경 | 평평한 테스트 바닥, 경계 벽, POI 마커 5종 |
| 플레이어 | CharacterController 1인칭 이동, Input System 기반 |
| 포즈 추상화 | `IPlayerPoseProvider` — AR/VPS 로 교체 가능한 지점 |

문서: [`README_OSM2WORLD_TEST.md`](Assets/_Project/README_OSM2WORLD_TEST.md)

### 상호작용과 대화

| 항목 | 내용 |
| --- | --- |
| 범용 상호작용 | 카메라 Raycast → `IInteractable`, `E` 키·모바일 버튼 |
| 대화 | `DialogueData`(원본 SO) + `DialogueRunner`(진행 상태) 분리 |
| 선택지 분기 | 마지막 대사 뒤 선택지, 숫자키로 선택 |
| NPC | `NpcData` 기반 placeholder 생성, POI 앵커 배치 |
| 임시 UI | 조준점·안내·대화창 (OnGUI) |

문서: [`README_PHASE2_NPC.md`](Assets/_Project/README_PHASE2_NPC.md)

### 퀘스트

| 항목 | 내용 |
| --- | --- |
| 퀘스트 | `QuestData`(원본 SO) + `QuestLog`(진행 상태) 분리 |
| 목표 완료 | "NPC 와 대화" 조건, 순서대로만 진행 |
| 목표 UI | 완료/진행중/대기/미구현을 구분해 표시 (OnGUI) |
| 메인 퀘스트 | 6단계, 이 중 1단계가 실제로 완료 가능 |

문서: [`README_PHASE3_QUEST.md`](Assets/_Project/README_PHASE3_QUEST.md)

### 등장 NPC

| NPC | 역할 | 상태 |
| --- | --- | --- |
| 을지 (활자 정령) | 안내자, 첫 퀘스트 제공 | 대화 6줄 + 선택지 2개 |
| 장문석 (마지막 인쇄공) | 메인 퀘스트 제공자 | 대화 6줄 |
| 철구 (공업 로봇) | 조립 미니게임 | 미구현 |
| 네온 (기억의 바텐더) | 분기 대화, 가치 선택 | 미구현 |

---

## 3. 아직 없는 것

기획서 로드맵 8단계 중 **1~3단계까지** 와 있습니다.

| Phase | 내용 | 상태 |
| --- | --- | --- |
| 1 | 프로젝트 골격과 테스트 씬 | 완료 |
| 2 | 범용 상호작용과 을지 NPC | 완료 |
| 3 | 대화 분기와 메인 퀘스트 | 완료 |
| 4 | 경로 안내 (NavMesh, 활자 화살표, 도착 이벤트) | **없음** |
| 5 | 미니게임 (철구 조립, 골목 차이 찾기, 네온 선택) | **없음** |
| 6 | 포스터 조합과 JSON 저장, 도시 여권 | **없음** |
| 7 | AR 연결 (AR Session, 평면 탐지, Anchor) | **없음** |
| 8 | VPS 연동 준비 | **없음** |

그 밖에 없는 것:

- **AR 이 전혀 붙어 있지 않습니다.** AR Mobile Template 기본 씬은 참고용으로만 남아 있고,
  실제 콘텐츠는 전부 일반 3D 가상 모드에서 동작합니다. 기획서 10.1 "가상 모드 우선" 원칙입니다.
- 정식 UI 가 없습니다. 모든 HUD 가 OnGUI 임시 구현입니다.
- 저장이 없습니다. Play 를 멈추면 퀘스트 진행이 사라집니다.
- 실제 NPC 모델이 없습니다. 전부 캡슐 placeholder 입니다.
- 오디오가 없습니다.

---

## 4. 알려진 문제

### 건물 충돌 프록시가 맵 전체를 덮는다

OSM 건물이 몇 개의 거대 메시로 병합되어 들어오는데, `LooksLikeBuilding()` 이 이를 건물로
오인해 `COL_Building_001~003` 을 만듭니다. 실제 크기는 **2039×677m, 525×517m,
804×698m(높이 90m)** 로 맵 대부분을 덮습니다.

그 결과 스폰 계산(위에서 아래로 Raycast)이 박스 지붕을 바닥으로 잡아 플레이어가
**지도 91.2m 상공**에서 시작하고 있었습니다.

현재는 `OsmSceneNpcPrep` 이 XZ 면적 100×100m 를 넘는 프록시를 꺼서 우회합니다.
평평한 테스트 바닥 위를 걷게 되므로 **건물 충돌이 없습니다** — 건물을 통과해 지나갑니다.
근본 해결은 프록시 생성 로직에서 병합 메시를 걸러내거나, 건물을 오브젝트 단위로
분리해 내보내는 쪽입니다.

### POI 가 실제 을지로 위치가 아니다

POI 5개는 맵 전체 경계(3026 × 1066m)의 비율로 찍힌 임시 좌표이며, 그중 4개가
실제 을지로 콘텐츠 영역(원점 기준 약 ±250m) 밖의 도로 스텁 위에 있습니다.
`TestPOIMarker` 자체에도 "실제 을지로 장소 좌표가 아닙니다" 라고 적혀 있습니다.

그 탓에 을지와 장문석이 **약 680m** 떨어져 있어, 달려도 2분 가까이 걸립니다.
NPC 배치는 POI 앵커 기준이므로, POI 를 실제 위치로 옮기면 NPC 도 함께 따라갑니다.

### 맵이 무겁다

882k 정점 / 1.33M 삼각형. D3D12 업로드 버퍼(16MB)보다 큰 리소스(100MB) 경고가 뜹니다.
실제 콘텐츠는 원점 주변 약 500×400m 에 몰려 있고 나머지 3km 폭은 도로·철도 스텁입니다.

### 모바일 버튼이 에디터에서 눌리지 않는다

`VirtualPlayerController` 가 커서 잠금 해제 상태의 좌클릭을 "다시 잠그기"로 소비해,
클릭 순간 커서가 화면 중앙으로 이동하고 OnGUI 버튼이 mouse-up 을 받지 못합니다.
터치 입력에는 커서 개념이 없어 실기기에서는 동작할 것으로 보지만 **아직 확인하지 못했습니다.**
에디터 검증은 `E` 키와 숫자키로 합니다.

### Android 빌드 모듈이 없다

현재 개발 환경에 WebGL 과 Windows Standalone 만 설치되어 있어 온디바이스 AR 빌드를
만들 수 없습니다. Phase 7 전에 설치가 필요합니다.

---

## 5. 추후 개선

### 가까운 것

- **맵 정리** — 건물을 오브젝트 단위로 분리해 실제 충돌을 만들거나, 콘텐츠가 있는
  500×400m 타일만 잘라내 가볍게 만들기
- **POI 실좌표 배치** — 인쇄 골목, 공구 상가, 다방, 네온 거리를 실제 을지로 위치에 지정
- **경로 안내(Phase 4)** — `com.unity.ai.navigation` 패키지가 아직 없어 NavMesh 베이킹이
  불가능합니다. 패키지를 추가하거나, POI 를 잇는 웨이포인트 방식으로 갈 수 있습니다.
  `IPlayerPoseProvider` 처럼 경로 계산도 인터페이스로 갈라두면 나중에 교체가 쉽습니다.
- **정식 UI** — OnGUI 임시 HUD 를 uGUI 또는 UI Toolkit 으로 교체

### 구조적인 것

- **대화 분기 확장** — 지금은 마지막 대사 뒤에 선택지가 한 번 뜹니다.
  줄 단위 분기나 조건부 대사가 필요해지면 `DialogueData` 를 노드 그래프로 확장
- **퀘스트 완료 조건 다양화** — 지금은 "NPC 와 대화" 하나뿐입니다.
  도착, 아이템 수집, 미니게임 클리어 조건이 Phase 4~6 에서 붙습니다
- **저장** — `QuestLog` 의 런타임 상태를 DTO 로 바꿔 JSON 으로 (기획서 10.3)
- **AR 전환** — 콘텐츠 로직이 AR Foundation 을 참조하지 않으므로,
  `ARPlayerPoseProvider` 를 넣고 앵커만 연결하면 됩니다 (기획서 10.2)

---

## 6. 이 맵을 어떻게 쓸 것인가

### 이동을 콘텐츠로 바꾸는 것

기존 지도와 내비게이션은 목적지까지 빠르게 이동시키는 데 초점이 있습니다.
이 프로젝트는 **가는 길 자체를 퀘스트 진행 과정으로** 만듭니다.
실측 OSM 맵을 쓰는 이유가 여기 있습니다 — 게임 속 골목과 실제 골목이 같은 좌표계여야
AR 길안내가 성립합니다.

### 지역 정보를 캐릭터로 전달하는 것

인쇄업, 공구상가, 오래된 다방, 네온 문화 같은 을지로의 특징을 설명문이 아니라
NPC 의 외형·성격·대사·임무로 전달합니다. 사용자는 정보를 읽는 대신 찾아냅니다.

### 다른 역으로 확장하는 것

프로그램을 다시 만들지 않고 **데이터만 교체**해 다른 지하철역 콘텐츠로 넘어가는 것이
기획서의 핵심 설계 목표입니다. 지금 구조가 그 방향에 맞춰져 있습니다.

| 교체 대상 | 현재 위치 |
| --- | --- |
| 지역 맵 | OSM2World OBJ + `Tools/Euljiro/OSM2World/Map Setup` |
| 장소 좌표 | `TestPOIMarker` (POI id 로 참조됨) |
| NPC | `Data/NPCs/*.asset` |
| 대화 | `Data/Dialogues/*.asset` |
| 퀘스트 | `Data/Quests/*.asset` |
| 배치 | `Data/NPCs/NpcPlacements_*.asset` (POI 앵커 기준) |

코드에는 을지로 고유 좌표가 하드코딩되어 있지 않습니다.
NPC 배치도 절대 좌표가 아니라 POI 앵커 기준이라, 다른 역의 맵과 POI 를 넣으면
같은 NPC·대화·퀘스트 구조를 그대로 재사용할 수 있습니다.

### 활용처

- 지역 관광·도시 재생 콘텐츠 — 골목 단위의 이야기를 체험형으로 전달
- 지역 축제·전시·팝업스토어 연계 미션 — 기간 한정 퀘스트를 데이터로 추가
- 소상공인·노포 아카이빙 — NPC 와 대화 데이터가 곧 구술 기록의 그릇이 됨
- 다른 지하철역으로 확장한 도시 탐험 플랫폼

---

## 7. 폴더 구조

```text
Assets/_Project/
├─ Art/Environment/OSM2World/   실측 맵 OBJ·머티리얼·텍스처
├─ Art/Materials/               NPC placeholder 머티리얼
├─ Data/Dialogues/              대사 (ScriptableObject)
├─ Data/NPCs/                   NPC 정의와 배치
├─ Data/Quests/                 퀘스트 정의
├─ Scenes/11_EuljiroOSMTest     현재 유일한 플레이 씬
└─ Scripts/
   ├─ Editor/                   맵 셋업, NPC·퀘스트 빌더, 검증 도구
   └─ Runtime/
      ├─ Core/                  IPlayerPoseProvider, NpcData, 배치 데이터
      ├─ Dialogue/              대화 원본과 진행 상태
      ├─ Environment/           맵 메타데이터, POI 마커
      ├─ Interaction/           범용 상호작용, NPC 상호작용
      ├─ Player/                가상 플레이어 이동과 포즈
      ├─ Quest/                 퀘스트 원본과 진행 상태
      └─ UI/                    임시 HUD (OnGUI)
```

비어 있는 폴더는 Git 에 담기지 않습니다.
`Tools/Euljiro/Create Project Folders` 를 한 번 실행하면 기획서 13장 구조가 만들어집니다.

---

## 8. 개발 규칙

기획서 10장에서 온 것으로, 지키지 않으면 나중에 되돌리기 어려운 것들입니다.

1. **콘텐츠와 AR 시스템 분리** — 대화·퀘스트·아이템·포스터는 AR Foundation 을 직접
   참조하지 않는다. 플레이어 위치는 `IPlayerPoseProvider` 를 통한다.
2. **데이터와 런타임 상태 분리** — 원본은 ScriptableObject/JSON, 진행 상태는 별도 런타임 객체.
3. **씬 YAML 직접 편집 금지** — `.unity` / `.prefab` / `.asset` / `.meta` 를 텍스트로 고치지
   않는다. 씬과 오브젝트 생성은 `UnityEditor` 기반 도구로 한다.
4. **단계별 컴파일** — 한 기능 구현 → 컴파일 → Console Error 0개 확인 → 동작 확인 → 커밋.

---

## 9. 도구 메뉴

| 메뉴 | 하는 일 |
| --- | --- |
| `Tools/Euljiro/OSM2World/Map Setup` | 실측 맵 씬 생성 |
| `Tools/Euljiro/OSM2World/Validate Test Scene` | 맵 씬 검증 |
| `Tools/Euljiro/OSM2World/Print Map Performance Report` | 맵 성능 리포트 |
| `Tools/Euljiro/Create Project Folders` | 기획서 13장 폴더 구조 생성 |
| `Tools/Euljiro/Build Phase 2 NPC` | NPC·상호작용·대화 구성 |
| `Tools/Euljiro/Build Phase 3 Quest` | 위 + 퀘스트·목표 UI·장문석 |
| `Tools/Euljiro/Validate Phase 2 NPC` | 상호작용 구성과 NPC 배치 점검 |
| `Tools/Euljiro/Validate Phase 3 Quest` | 퀘스트 연결과 완료 가능 여부 점검 |

`Build Phase 3 Quest` 하나만 실행하면 NPC 부터 퀘스트까지 전부 구성됩니다.
검증 결과는 Console 에 `PASS / WARNING / FAIL` 로 남습니다.

---

## 10. 지도 데이터 출처

지도 데이터 © OpenStreetMap contributors, OSM2World 로 변환.
