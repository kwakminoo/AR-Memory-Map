# Phase 1 가상 테스트 골목 가이드

Euljiro Memory Line 기획서 **Phase 1**(프로젝트 골격과 가상 테스트 씬) 구현입니다.
Cube 기반 골목에서 플레이어 이동·충돌·카메라·구역 구분·NPC 배치 위치를 검증합니다.

AR과 실측 OSM 맵은 이 단계에서 다루지 않습니다. 실측 맵 테스트는
[`README_OSM2WORLD_TEST.md`](README_OSM2WORLD_TEST.md)(`11_EuljiroOSMTest`)를 참고하세요.
같은 씬에 올라가는 NPC와 상호작용은 [`README_PHASE2_NPC.md`](README_PHASE2_NPC.md)를 보세요.

---

## 1. 메뉴

| 메뉴 | 하는 일 |
| --- | --- |
| `Tools/Euljiro/Build Phase 1 Prototype` | 폴더 구조 생성 + `10_EuljiroVirtual` 씬 생성 + 검증 |
| `Tools/Euljiro/Create Project Folders` | 기획서 13장 폴더 구조만 생성 |
| `Tools/Euljiro/Validate Phase 1 Scene` | 씬을 열고 완료 조건 점검 |

씬이 이미 있으면 **백업 후 다시 만들기 / 취소 / 덮어쓰기** 를 묻습니다.
백업은 `Assets/_Project/Scenes/10_EuljiroVirtual_Backup_<날짜시각>.unity` 로 저장됩니다.

> 씬을 다시 만들면 Hierarchy에서 손으로 추가한 오브젝트는 사라집니다.
> 배치를 유지해야 하면 백업 옵션을 쓰거나 Prefab으로 빼 두세요.

---

## 2. 확인 절차 (기획서 15장)

1. Unity 컴파일 완료
2. Console Error 0개 확인
3. `Tools/Euljiro/Build Phase 1 Prototype` 실행
4. 생성된 씬이 자동으로 열리는지 확인
5. Hierarchy 확인
6. Play
7. `WASD` 이동
8. 마우스 시점 회전
9. 벽 충돌 확인
10. 마지막 인쇄소까지 이동
11. `Esc` 로 커서 잠금 해제
12. 씬 저장 및 커밋

조작: `WASD` 이동 / 마우스 시점 / `Shift` 달리기 / `Space` 점프 / `Esc` 커서 해제
(`Esc` 후 좌클릭하면 다시 잠깁니다.)

---

## 3. 골목 배치

기획서 12장 수치를 따릅니다. 전체 **73m × 32m**, 통로 폭 **5m**, 벽 높이 **5~8m**,
플레이어 시작 위치 `(0, 1, 0)`, 마지막 인쇄소까지 직선거리 **61m**.

동선은 직선이 아니라 네 번 꺾입니다 — 이후 Phase 4 경로 안내를 검증하기 위한 형태입니다.

```text
역 출구 (0,0)
  ↓ 북쪽
인쇄 골목
  ↓ 북쪽
공구 골목 → 동쪽으로 꺾임
              ↓ 북쪽
           기억 골목
              ↓ 북쪽
           네온 골목 → 서쪽으로 꺾임
  ↓ 북쪽
마지막 인쇄소 (0,61)
```

| 구역 | X 범위 | Z 범위 | 벽 높이 | 임시 색상 |
| --- | --- | --- | --- | --- |
| StationZone | -6 ~ 6 | -6 ~ 6 | 6m | 중성 회색 |
| PrintingAlley | -2.5 ~ 2.5 | 6 ~ 26 | 8m | 종이색 |
| ToolAlley | -2.5 ~ 26 | 26 ~ 31 | 5m | 금속 회색 |
| MemoryAlley | 21 ~ 26 | 31 ~ 50 | 6m | 빛바랜 갈색 |
| NeonAlley | -6 ~ 26 | 50 ~ 55 | 7m | 어두운 남색·보라 |
| FinalPrintShop | -6 ~ 6 | 55 ~ 67 | 8m | 따뜻한 주황색 |

수치를 바꾸려면 `Scripts/Editor/Phase1Constants.cs`(규격·색상)와
`Scripts/Editor/Phase1Layout.cs`(구역 좌표·통로)만 고치면 됩니다.
벽은 각 구역 네 변에서 통로 구간을 뺀 나머지로 자동 생성되므로,
구역 좌표를 바꿔도 벽을 손으로 맞출 필요가 없습니다.

---

## 4. 씬 계층 (기획서 11.2)

```text
10_EuljiroVirtual
├─ Environment
│  ├─ Ground              공용 바닥 (구역 바닥보다 5cm 낮음)
│  ├─ StationZone         각 구역 = <이름>_Floor + Walls/
│  ├─ PrintingAlley
│  ├─ ToolAlley
│  ├─ MemoryAlley
│  ├─ NeonAlley
│  └─ FinalPrintShop
├─ Landmarks              POI_Station / Printing / Tool / Memory / Neon / FinalShop
├─ Player                 CharacterController + VirtualPlayerController
│  └─ CameraPivot
│     └─ Main Camera
├─ NPCs                   Phase 2 에서 채움 (지금은 비어 있음)
├─ Navigation
│  └─ SpawnPoint          (0, 1, 0)
├─ Interactions           Phase 2 에서 채움 (지금은 비어 있음)
├─ UI
│  └─ VirtualSceneHUD     임시 OnGUI HUD
├─ Lighting
└─ Managers
```

`11_EuljiroOSMTest` 와 플레이어·POI 컴포넌트를 공유합니다
(`VirtualPlayerController`, `VirtualPlayerPoseProvider`, `IPlayerPoseProvider`, `TestPOIMarker`).

---

## 5. 검증 항목

`Validate Phase 1 Scene` 이 확인하는 것:

- 루트 계층 9개 존재 여부
- 각 구역의 바닥·벽, POI 6개와 트리거 Collider
- 플레이어 컴포넌트 구성과 시작 위치 `(0, 1, 0)`
- 임시 HUD, Directional Light
- 전체 치수, 통로 폭 4~6m, 벽 높이 4~8m
- 구역 사이 통로가 실제로 열려 있는지
- 시작점 → 마지막 인쇄소 거리 60~70m
- Build Settings 등록 여부

결과는 Console에 `PASS / WARNING / FAIL` 로 남습니다.

---

## 6. Phase 1에서 하지 않는 것 (기획서 16장)

AR Session·XR Origin 수정, NPC 대화, 퀘스트, NavMesh, 외부 에셋,
실제 을지로 모델링, 모바일 조이스틱, 최종 UI, 자유대화 AI, 서버·DB.

`NPCs` / `Interactions` 는 계층만 잡아 둔 빈 오브젝트입니다.

---

## 7. 알려진 제약

- 비어 있는 폴더는 Git에 커밋되지 않습니다. `Create Project Folders` 로 만든 폴더 중
  파일이 들어가지 않은 것은 PR에 포함되지 않으며, 받는 쪽에서 메뉴를 한 번 실행하면 됩니다.
- Material은 `Assets/_Project/Art/Materials/M_Phase1_*.mat` 에 자동 생성됩니다.
  손으로 색을 바꿔도 씬을 다시 만들면 `Phase1Constants` 값으로 되돌아갑니다.
- `Ground` 와 구역 바닥 사이에 5cm 단차가 있습니다. CharacterController 의
  `stepOffset`(0.3m)이 흡수하므로 이동에는 영향이 없습니다.
