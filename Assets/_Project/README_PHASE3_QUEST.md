# Phase 3 대화 분기와 메인 퀘스트 가이드

Euljiro Memory Line 기획서 **Phase 3**(대화와 메인 퀘스트) 구현입니다.
선택지 분기, 퀘스트 시작, 목표 UI, 장문석 NPC를 다룹니다.

선행: [`README_PHASE2_NPC.md`](README_PHASE2_NPC.md) 의 상호작용·대화 시스템.

---

## 1. 메뉴

| 메뉴 | 하는 일 |
| --- | --- |
| `Tools/Euljiro/Build Phase 3 Quest` | 퀘스트 에셋 생성 + QuestLog·목표 UI 부착 + 장문석 배치 |
| `Tools/Euljiro/Create Phase 3 Quest Data` | ScriptableObject만 생성 |
| `Tools/Euljiro/Validate Phase 3 Quest` | 퀘스트 연결과 완료 가능 여부 점검 |

`Build Phase 1 Prototype` 은 이제 Phase 2와 3까지 이어서 적용합니다.
씬을 새로 만들어도 NPC·퀘스트 구성이 데이터에서 복원됩니다.

---

## 2. 한 바퀴 돌려보기

1. Play → `POI_Station` 옆에서 시작
2. 바로 앞의 **을지**(떠 있는 미색 캡슐)를 조준하고 `E`
3. 대사 6줄을 `E` 로 넘기면 마지막에 선택지가 뜸
   ```
   1.  도울게. 뭘 하면 돼?
   2.  잠깐, 아직 잘 모르겠어.
   ```
4. `1` 키 → **메인 퀘스트 시작**. 오른쪽 위에 목표 UI가 뜨고 을지가 장문석을 알려줌
5. `POI_Printing` 옆의 **장문석**(회청색 캡슐, 사람 크기)에게 `E`
   — 지금 POI 배치 기준으로 약 **680m** 떨어져 있습니다. `Shift` 로 달려도 2분 가까이
   걸리며, 이게 Phase 4 경로 안내가 필요한 이유입니다.
6. 대화를 시작하는 순간 첫 목표가 `v` 로 바뀜

`2` 를 고르면 퀘스트 없이 대화가 끝납니다. 다시 말 걸면 처음부터 나옵니다.

> **선택지는 숫자키로 고릅니다.** 커서가 잠겨 있어 마우스를 쓸 수 없기 때문입니다.
> 같은 이유로 오른쪽 아래 모바일 버튼은 에디터에서 눌리지 않습니다 (Phase 2 문서 참고).

---

## 3. 목표 UI 읽는 법

| 표시 | 뜻 |
| --- | --- |
| `v` (초록) | 완료 |
| `>` (흰색) | 지금 해야 할 목표 |
| `-` (회색) | 아직 차례가 아님. 완료 수단은 이미 있음 |
| `·` (회색) | 완료 수단이 아직 구현되지 않음 — 뒤 Phase에서 붙음 |

메인 퀘스트 "사라진 도시의 이름을 인쇄하라" 는 기획서 8.1 그대로 6단계입니다.

| # | 목표 | 완료 조건 | 상태 |
| --- | --- | --- | --- |
| 1 | 장문석을 찾는다 | 장문석과 대화 | **지금 동작** |
| 2 | 철구의 인쇄기를 고친다 | 미구현 | Phase 5 |
| 3 | 과거와 현재 골목 차이를 찾는다 | 미구현 | Phase 5 |
| 4 | 네온과 대화하고 가치를 고른다 | 네온과 대화 | NPC 배치되면 동작 |
| 5 | 마지막 인쇄소에 도착한다 | 미구현 | Phase 4 |
| 6 | 포스터를 완성한다 | 미구현 | Phase 6 |

즉 **Phase 3에서 실제로 깰 수 있는 목표는 1번뿐입니다.** 나머지는 구조를 보여주기 위해
데이터에 넣어 두었고, 검증기가 "완료 수단이 아직 없습니다" 경고로 알려줍니다.
4번은 철구·네온 NPC를 배치 데이터에 추가하는 것만으로 바로 동작합니다.

---

## 4. 데이터

```text
Assets/_Project/Data/
├─ Dialogues/
│  ├─ DLG_Eulji_First.asset        6줄 + 선택지 2개
│  ├─ DLG_Eulji_Accept.asset       수락 후 3줄
│  └─ DLG_Jangmunseok_First.asset  6줄
├─ NPCs/
│  ├─ NPC_Eulji.asset
│  ├─ NPC_Jangmunseok.asset
│  └─ NpcPlacements_EuljiroVirtual.asset
└─ Quests/
   └─ QST_Main_LostName.asset      메인 퀘스트 6단계
```

Phase 2와 같은 원칙으로 **이미 있는 에셋은 덮어쓰지 않습니다.** 을지 대화에 선택지를
붙일 때도 선택지 배열이 비어 있을 때만 채우므로, 손으로 고친 대사와 선택지는 보존됩니다.
장문석 배치도 배치 데이터에 그 NPC가 없을 때만 추가합니다.

### 선택지 만들기

`DialogueData` 의 `Choices` 배열에 항목을 넣습니다.

- `Text` — 화면에 나올 문구
- `Next Dialogue` — 고른 뒤 이어질 대화. 비우면 대화 종료
- `Starts Quest` — 고른 순간 시작할 퀘스트. 비우면 없음

선택지는 **마지막 대사 뒤에** 한 번 뜹니다. 줄마다 분기하는 구조는 아직 없습니다.

### 퀘스트 목표 만들기

`QuestData` 의 `Objectives` 배열에서 `Complete On Talk To Npc Id` 에 NpcId를 넣으면
그 NPC와 대화를 시작할 때 완료됩니다. 비워 두면 뒤 Phase에서 완료 조건을 붙일 자리입니다.

목표는 **순서대로만** 완료됩니다. 지금 차례인 목표만 검사하므로 3번을 건너뛰고
4번을 먼저 깨지 못합니다. 선형 메인 퀘스트라 이렇게 두었습니다.

---

## 5. 코드 구조

```text
Scripts/Runtime/
├─ Quest/
│  ├─ QuestData.cs      퀘스트 원본 (SO)
│  └─ QuestLog.cs       진행 상태 (런타임). Phase 6에서 이 상태를 DTO로 저장한다
├─ Dialogue/
│  ├─ DialogueData.cs   DialogueChoice 추가
│  └─ DialogueRunner.cs 선택지 대기 상태와 SelectChoice 추가
└─ UI/
   └─ QuestHud.cs       임시 목표 UI (OnGUI)
```

퀘스트 시작 경로: `NpcInteractable.Interact` → `DialogueRunner.Begin`
→ 마지막 줄에서 `E` → `IsAwaitingChoice` → 숫자키 → `SelectChoice`
→ `QuestLog.StartQuest`.

목표 완료 경로: `NpcInteractable.Interact` → `QuestLog.NotifyTalkedTo(npcId)`.

---

## 6. Phase 3에서 하지 않는 것

- NavMesh 경로 안내와 활자 화살표 (Phase 4)
- 철구·네온 NPC와 미니게임 (Phase 5)
- 포스터 조합과 JSON 저장 (Phase 6)
- 정식 대화·목표 UI — 지금은 OnGUI 임시 HUD

---

## 7. 알려진 제약

- 퀘스트를 완료해도 보상이나 다음 퀘스트로 이어지지 않습니다. 로그만 남습니다.
- 진행 상태는 저장되지 않습니다. Play를 멈추면 사라집니다 (Phase 6 저장 담당).
- 퀘스트를 여러 개 동시에 받으면 목표 UI에는 첫 번째만 보입니다.
- 대화 중에도 이동할 수 있어, 말을 걸어놓고 걸어가면 대화창이 따라옵니다.
