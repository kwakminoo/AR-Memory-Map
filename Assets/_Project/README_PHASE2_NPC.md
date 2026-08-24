# Phase 2 상호작용과 을지 NPC 가이드

Euljiro Memory Line 기획서 **Phase 2**(범용 상호작용과 을지 NPC) 구현입니다.
카메라 Raycast 상호작용, E키·모바일 버튼, placeholder NPC, 을지 첫 대화를 다룹니다.

NPC 는 친구가 만든 실측 맵 씬 **`11_EuljiroOSMTest`** 위에 올라갑니다.
씬 자체를 만드는 방법은 [`README_OSM2WORLD_TEST.md`](README_OSM2WORLD_TEST.md) 를 보세요.

---

## 1. 메뉴

| 메뉴 | 하는 일 |
| --- | --- |
| `Tools/Euljiro/Build Phase 2 NPC` | 씬에 NPC·Interactor·DialogueRunner·HUD를 붙이고 저장 |
| `Tools/Euljiro/Create Phase 2 NPC Data` | NPC/대화 ScriptableObject만 생성 |
| `Tools/Euljiro/Validate Phase 2 NPC` | 상호작용 구성과 NPC 배치 점검 |

`Build Phase 1 Prototype` 을 다시 실행해도 NPC가 배치 데이터에서 자동으로 복원됩니다.
Phase 1 씬을 새로 만들 때 NPC 계층이 비어버리는 문제를 피하기 위한 것입니다.

---

## 2. 조작

| 입력 | 동작 |
| --- | --- |
| 화면 가운데 조준점 | NPC를 조준하면 노란색으로 바뀌고 `[E] 을지 — 말 걸기` 가 뜸 |
| `E` | 대화 시작 / 다음 줄 / 마지막 줄에서 대화 종료 |
| 오른쪽 아래 버튼 | `E` 와 같은 동작 (모바일용) |

상호작용 사거리는 기본 3.5m입니다. Player의 `Interactor` 컴포넌트에서 조정합니다.

> **오른쪽 아래 버튼은 데스크톱 에디터에서 눌리지 않습니다 (미해결).**
> `VirtualPlayerController` 가 커서 잠금 해제 상태의 좌클릭을 "다시 잠그기"로 소비해서,
> 클릭하는 순간 커서가 화면 중앙으로 이동해 OnGUI 버튼이 mouse-up 을 받지 못합니다.
> 커서가 버튼 위일 때만 재잠금을 막는 방식을 시도했지만 해결되지 않아 되돌렸습니다.
> 터치 입력에는 커서 개념이 없으므로 실기기(Phase 7 Android)에서는 그대로 동작할 것으로 보지만,
> **아직 실기기에서 확인하지 못했습니다.** 에디터 검증은 `E` 키로 합니다.

---

## 3. 데이터

기획서 10.3에 따라 원본 데이터는 ScriptableObject, 진행 상태는 런타임 객체로 분리했습니다.

```text
Assets/_Project/Data/
├─ Dialogues/
│  └─ DLG_Eulji_First.asset      을지 첫 대사 6줄
└─ NPCs/
   ├─ NPC_Eulji.asset            이름, 역할, placeholder 색·크기, 첫 대화 참조
   └─ NpcPlacements_EuljiroVirtual.asset   어떤 NPC를 어디에 놓을지
```

**이 에셋들은 이미 있으면 도구가 덮어쓰지 않습니다.** Inspector에서 대사를 고치거나
배치를 옮겨도 메뉴를 다시 실행해서 날아가지 않습니다. 처음부터 다시 만들고 싶으면
에셋을 지우고 `Create Phase 2 NPC Data` 를 실행하세요.

대사를 추가하려면 `DLG_Eulji_First` 의 `Lines` 배열에 항목을 넣으면 됩니다.
`Speaker` 를 비워 두면 `Default Speaker`(을지)가 쓰입니다.

새 NPC를 넣으려면 `Create > Euljiro > NPC` 로 NpcData를 만들고,
`NpcPlacements_EuljiroOSM` 의 배열에 추가한 뒤 `Build Phase 2 NPC` 를 실행합니다.

### POI 앵커

배치는 절대 좌표 대신 **POI 기준**으로 잡습니다.

- `Anchor Poi Id` — 기준으로 삼을 `TestPOIMarker` 의 PoiId (`station`, `printing`, `tool`, `neon`, `final_shop`)
- `Position` — 앵커가 있으면 그 POI 기준 XZ 오프셋, 비어 있으면 절대 좌표

친구 README의 다음 단계 첫 줄이 "POI를 Scene View에서 실제 을지로 위치에 수동 배치" 인데,
**그 작업을 하면 NPC가 앵커를 따라 같이 옮겨집니다.** 좌표를 두 번 잡지 않기 위한 구조입니다.

> 현재 POI 5개는 맵 전체 경계(3026 × 1066m)의 비율로 찍힌 임시 위치이며,
> 그중 4개는 실제 을지로 콘텐츠 영역(원점 ±250m) 밖에 있습니다.
> `TestPOIMarker` 자체에도 "실제 을지로 장소 좌표가 아닙니다" 라고 적혀 있습니다.

---

## 3-1. 씬 준비 (`OsmSceneNpcPrep`)

`Build Phase 2 NPC` 는 NPC를 놓기 전에 맵 씬을 걸어다닐 수 있게 손봅니다.

- **덩어리 콜라이더 비활성화** — OSM 건물이 몇 개의 거대 메시로 병합되어 들어오는 탓에
  친구 도구의 `LooksLikeBuilding()` 이 이를 건물로 오인해 `COL_Building_001~003` 을 만듭니다.
  실제 크기는 2039×677m, 525×517m, 804×698m(높이 90m)로 맵 대부분을 덮습니다.
  XZ 면적이 100×100m를 넘는 프록시를 꺼서 평평한 `TestGround`(y=0) 위를 걷게 합니다.
- **스폰 지면 복귀** — 위 박스 때문에 스폰 Raycast가 지붕을 바닥으로 잡아
  플레이어가 **91.2m 상공**에서 시작하고 있었습니다. `POI_Station` 옆 지면으로 내립니다.
- **Build Settings 정리** — 파일이 없어진 씬 항목을 제거합니다.

> 이 둘은 근본적으로 친구 쪽 프록시 생성 로직에서 고쳐야 하는 문제입니다.
> 여기서는 NPC 작업을 진행하기 위해 덮어두기만 합니다. 건물 충돌은 없는 상태입니다.

---

## 4. 을지 placeholder

기획서 7.1의 활자 정령입니다. 실제 모델 대신 캡슐을 씁니다 (기획서 16장 — 외부 에셋 제외).

- 위치: `POI_Station` 앵커 기준 `(0, 0, +2)`, 스폰 지점을 마주 봄
- 크기: 높이 0.9m, 반지름 0.28m — "작은 생명체"
- **바닥에서 1.2m 떠 있습니다.** 정령이라는 설정에 맞기도 하고, 0.9m짜리를 바닥에 두면
  눈높이 1.6m에서 쏘는 Raycast가 위로 지나가 조준이 안 되기 때문입니다.
- 색: 종이·납활자 느낌의 따뜻한 미색

`NpcData` 의 `Placeholder Prefab` 에 실제 모델을 넣으면 캡슐 대신 그 프리팹을 씁니다.

---

## 5. 코드 구조

```text
Scripts/Runtime/
├─ Core/
│  ├─ NpcData.cs             NPC 원본 데이터 (SO)
│  └─ NpcPlacementSet.cs     배치 데이터 (SO)
├─ Dialogue/
│  ├─ DialogueData.cs        대사 원본 (SO)
│  └─ DialogueRunner.cs      진행 상태만 들고 있는 런타임 객체
├─ Interaction/
│  ├─ IInteractable.cs       범용 상호작용 인터페이스
│  ├─ Interactor.cs          카메라 Raycast + E키
│  └─ NpcInteractable.cs     NPC용 구현
└─ UI/
   └─ InteractionHud.cs      임시 조준점·안내·대화창 (OnGUI)
```

`IInteractable` 은 NPC 전용이 아닙니다. Phase 5의 소품·미니게임도 이 인터페이스만
구현하면 같은 `Interactor` 가 처리합니다.

AR Foundation을 어디서도 참조하지 않습니다 (기획서 10.2). 플레이어 위치가 필요해지면
`IPlayerPoseProvider` 를 통합니다.

---

## 6. Phase 2에서 하지 않는 것

기획서 Phase 3 이후로 미룬 것:

- 선택지 분기 — 지금은 선형 대사만
- 퀘스트 수락·목표 UI
- 장문석·철구·네온 NPC
- NavMesh 경로 안내
- 정식 대화 UI (지금은 OnGUI 임시 HUD)

`DialogueData` 는 선택지를 붙일 때 구조를 바꾸지 않아도 되도록 줄 단위로 나눠 뒀습니다.

---

## 7. 알려진 제약

- **모바일 버튼이 에디터에서 안 눌립니다.** 위 2장 참고. 실기기 확인이 필요한 미해결 항목입니다.
- 대화 중에도 이동할 수 있습니다. 대화 중 이동 잠금은 기획서에 없어서 넣지 않았습니다.
- 조준점과 대화창은 OnGUI라 Game 뷰에서만 보입니다.
- NPC 캡슐에는 일반 Collider가 있어 통과할 수 없습니다. POI 구체는 트리거라
  Raycast가 무시하므로 POI 뒤에 있는 NPC도 조준됩니다.
