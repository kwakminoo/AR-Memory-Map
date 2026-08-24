# Phase 2 상호작용과 을지 NPC 가이드

Euljiro Memory Line 기획서 **Phase 2**(범용 상호작용과 을지 NPC) 구현입니다.
카메라 Raycast 상호작용, E키·모바일 버튼, placeholder NPC, 을지 첫 대화를 다룹니다.

선행: [`README_PHASE1_VIRTUAL.md`](README_PHASE1_VIRTUAL.md) 의 `10_EuljiroVirtual` 씬이 있어야 합니다.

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
`NpcPlacements_EuljiroVirtual` 의 배열에 위치와 함께 추가한 뒤 `Build Phase 2 NPC` 를 실행합니다.

---

## 4. 을지 placeholder

기획서 7.1의 활자 정령입니다. 실제 모델 대신 캡슐을 씁니다 (기획서 16장 — 외부 에셋 제외).

- 위치: 인쇄 골목 초입 `(1.2, 8.5)`, 역에서 북쪽으로 올라오는 플레이어를 마주 봄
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
