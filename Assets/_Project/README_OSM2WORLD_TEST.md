# OSM2World 을지로 맵 테스트 가이드

Euljiro Memory Line Phase 1 — OSM2World OBJ를 Unity에 올려 이동/충돌을 검증하는 도구입니다.

## 1. 파일 배치

OSM2World에서 **OBJ**로 내보낸 뒤 아래 경로에 둡니다.

```text
Assets/_Project/Art/Environment/OSM2World/Source/
├─ Euljiro_OSM.obj          ← 메인 파일명 고정 권장
├─ Euljiro_OSM.mtl
└─ Textures/
   └─ (MTL이 참조하는 텍스처)
```

- GLB만 있으면 자동 변환하지 않습니다. OSM2World에서 OBJ로 다시 내보내세요.
- 원본 OBJ/MTL/텍스처는 도구가 수정·삭제하지 않습니다.
- 파일이 없으면 씬을 Cube 등으로 대체하지 않고 오류만 표시합니다.

## 2. Map Setup 메뉴

1. Unity 메뉴: `Tools/Euljiro/OSM2World/Map Setup`
2. OBJ 모델이 자동 탐지되면 `Euljiro_OSM.obj`가 기본 선택됩니다.
3. Transform / 테스트 환경 옵션을 조정합니다.
4. 버튼을 순서대로 실행합니다.

### 권장 순서

1. **Analyze Model** — Bounds, Renderer, Triangle, 경고 확인
2. **Build OSM Test Scene** — `11_EuljiroOSMTest.unity` 생성
3. Play Mode로 이동 테스트
4. **Validate OSM Test Scene**
5. `Tools/Euljiro/OSM2World/Print Map Performance Report`

## 3. Transform 보정

| 증상 | 조치 |
|------|------|
| 맵이 누워 있음 | Rotation X = 90 또는 -90 후 Rebuild |
| 좌우가 뒤집힘 | Rotation Y 조정 |
| 크기가 너무 작/큼 | Import Scale 조정 (예: 0.1, 10) |
| 바닥에 떠 있거나 파묻힘 | Place Bottom At Y Zero + Ground Offset |
| 원점에서 멀리 있음 | Center Map At Origin 유지 |

기본값: Scale 1, Rotation (0,0,0), Center/Bottom 정렬 ON.

## 4. 플레이어 조작

- WASD 이동 / Mouse 시점 / Shift 달리기 / Space 점프 / Esc 커서 해제
- 맵 아래로 떨어지면 SpawnPoint로 복귀

## 5. Collider 방식

- OSM 도로에 MeshCollider를 자동 생성하지 않습니다.
- `TestGround` BoxCollider로 Phase 1 보행을 보장합니다 (최종 공간 충돌 아님).
- 건물로 추정되는 Renderer만 `CollisionProxies` 아래 BoxCollider Proxy 생성.
- 모델이 **하나의 거대 Mesh**면 Proxy를 만들지 않고 경고합니다. Blender에서 오브젝트 분리를 권장합니다.

## 6. Missing Material

1. Source에 MTL/Textures가 있는지 확인
2. Analyze Model로 누락 목록 확인
3. Map Setup의 **Apply Fallback Material** 또는 `Apply Fallback Materials If Missing`로 씬 인스턴스에만 임시 적용
4. 원본 Material을 무조건 덮어쓰지 않습니다.

Fallback: `Assets/_Project/Art/Environment/OSM2World/Materials/M_OSM_Fallback.mat`

## 7. 출처 표기

HUD 및 메타데이터에 `© OpenStreetMap contributors`를 표시합니다.

## 8. 다음 단계

- POI를 Scene View에서 실제 을지로 위치에 수동 배치
- NavMesh / 경로 안내
- NPC, 대화, 퀘스트, AR/VPS는 이후 Phase

## 관련 메뉴

- `Tools/Euljiro/OSM2World/Map Setup`
- `Tools/Euljiro/OSM2World/Validate Test Scene`
- `Tools/Euljiro/OSM2World/Print Map Performance Report`
