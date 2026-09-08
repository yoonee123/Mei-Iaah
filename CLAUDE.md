# CLAUDE.md

이 문서는 Mei Iaah (Unity / URP) 프로젝트에서 Claude와 작업할 때 따르는 **세션 운영 및 워크플로우 규칙**이다.
목적은 컨텍스트 오염(Context Pollution)을 막고, 확정된 스펙만 세션 간에 전달하여 결과물 품질을 유지하는 것이다.

---

## 1. 기본 원칙

- **한 세션 = 한 목적.** 세션은 아래 세 유형 중 하나의 역할만 맡는다. 역할이 바뀌면 새 세션을 연다.
- **세션 간에는 대화 전체가 아니라 확정된 스펙만 넘긴다.** 브레인 세션의 미확정 논의, 폐기된 안, 시행착오는 다음 세션으로 가져가지 않는다.
- **새 작업은 새 세션에서 시작한다.** 이전 작업이 끝났으면 같은 창에서 이어 가지 않고 New Chat을 연다.
- 긴 대화는 초기 지시를 희석시키고 토큰을 낭비한다. 대화가 길어졌다고 느껴지면 "확정된 사안만 요약해 줘"로 정리한 뒤 새 세션으로 옮긴다.

---

## 2. 세션 유형과 역할

### 2-1. 브레인 세션 (Brainstorming)

**역할**
- 아이디어 발상 및 방향성 수립
- 요구사항 및 문제 정의
- 전체 아키텍처, 데이터 구조, 인터페이스 구상

**규칙**
- 자유롭게 탐색하는 세션이므로 **여기서 나온 코드는 곧바로 프로젝트에 넣지 않는다.**
- 세션 종료 시 반드시 아래 요청으로 결과를 추출한다.
  > "확정된 최종 사안만 요약해 줘. 폐기된 안과 미확정 사항은 제외하고, 데이터 구조와 인터페이스는 C# Interface 또는 JSON 형태로 정리해 줘."
- 추출된 명세서가 다음 단계의 유일한 입력이 된다.

### 2-2. 주제별 세션 (Topic / Module)

**역할**
- 특정 모듈 또는 기능 단위 구현
- 특정 이슈나 버그 해결
- 문서화, 리팩토링

**규칙**
- **브레인 세션에서 정제된 최종 명세서만 붙여 넣고 시작한다.**
- 세션 이름과 첫 지시에 목적을 명확히 적는다. 예: `인벤토리 모듈 세션`, `UI 애니메이션 세션`, `세이브 데이터 스키마 세션`
- 다른 모듈의 지시를 섞지 않는다. 서버/데이터 로직 세션에 UI 지시가 들어가면 파편화된 코드가 나온다.
- 이 세션에서 나온 코드는 **서브 에이전트 검증을 거친 뒤에만** 메인 프로젝트에 통합한다.

### 2-3. 서브 에이전트 (Sub-Agent)

**역할**
- 단일 기능 검증 및 테스트
- 코드 리뷰, QA
- 에러 로그 및 Unity Console 분석

**규칙**
- 특정 페르소나를 부여하여 독립적으로 수행한다. 예: "너는 Unity 성능 리뷰어다", "너는 보안 검토자다".
- 메인 개발 세션의 컨텍스트를 오염시키지 않기 위해 **검증/리뷰 전용**으로만 사용한다. 여기서 기능을 새로 구현하지 않는다.
- Claude Code에서는 Agent 도구로 리뷰 에이전트를 띄우거나 `/code-review`, `/security-review` 스킬을 사용한다.

---

## 3. 병렬 세션 및 오케스트레이션 패턴

지휘자(사용자 또는 브레인 세션)가 공통 스펙을 배포하고, 여러 병렬 세션이 독립된 역할을 동시에 수행한다.

```
[ 지휘자: 사용자 / 브레인 세션 ]
        │ (공통 데이터 구조 & 스펙 전달)
   ┌────┼────────────┬────────────┐
   ▼                 ▼            ▼
[병렬 세션 A]   [병렬 세션 B]   [서브 에이전트]
(게임 로직/데이터) (UI/애니메이션)  (코드 리뷰/QA)
```

**규칙**
- 병렬 세션들은 **같은 명세서(공통 악보)**를 입력으로 받는다. 세션마다 스펙을 다르게 설명하지 않는다.
- 의존성이 낮은 모듈만 병렬로 나눈다. 서로 강하게 의존하는 작업은 한 세션에서 순서대로 진행한다.
- 세션 간 접점(공유 클래스, 인터페이스, 이벤트, ScriptableObject 구조)은 브레인 세션에서 먼저 확정한다.
- 복잡한 버그나 알고리즘은 **두 세션에 서로 다른 접근 방식을 지시**하고 결과를 비교하여 선택한다 (A/B 검증).
- Claude Code에서 병렬 작업이 필요하면 별도 세션 또는 worktree로 분리한다.

---

## 4. 표준 워크플로우 (4단계)

| 단계 | 세션 | 할 일 | 산출물 |
|---|---|---|---|
| 1. 스펙 확정 | 브레인 세션 | 아이디어 탐색, 요구사항 정의, 인터페이스 확정 | 최종 명세서 (C# Interface / JSON / 데이터 구조) |
| 2. 병렬 분배 | 주제별 세션 A, B ... | 확정 스펙을 공통 악보로 삼아 각 모듈 구현 | 모듈별 코드 |
| 3. 검증 | 서브 에이전트 | 보안, 성능, 규격 준수, 테스트 통과 여부 검토 | 리뷰 결과 및 수정 사항 |
| 4. 통합 및 초기화 | 메인 프로젝트 | 검증 완료된 코드만 통합. 새 작업은 새 세션에서 시작 | 커밋 |

**단계 건너뛰기 금지.** 특히 3단계 검증 없이 2단계 결과물을 바로 통합하지 않는다.

---

## 5. Claude가 이 프로젝트에서 지켜야 할 행동

- 사용자의 요청이 **탐색/구상** 성격이면 코드를 프로젝트에 직접 쓰지 말고, 설계와 인터페이스를 먼저 정리한 뒤 확정 여부를 확인한다.
- 사용자의 요청이 **구현** 성격이면 첨부된 명세서 범위 안에서만 작업하고, 명세에 없는 다른 모듈을 임의로 건드리지 않는다.
- 구현이 끝나면 통합 전에 검증 단계(리뷰 에이전트 또는 `/code-review`)를 제안한다.
- 대화가 길어져 초기 요구사항이 흐려질 조짐이 보이면 "확정된 사안 요약 후 새 세션 진행"을 제안한다.
- 세션 하나에서 서로 다른 모듈(예: 데이터 로직과 UI 애니메이션)을 동시에 요청받으면, 분리 진행을 권한다.

---

## 6. 프로젝트 컨텍스트 (사실 정보)

세션 시작 시 폴더를 다시 탐색하지 않도록 고정 사실을 적어 둔다. 바뀌면 이 절을 갱신한다.

### 6-1. 환경

- Unity 2022.3.62f3 LTS, URP 14.0.12, C#
- 입력: 레거시 `UnityEngine.Input` (Input System 패키지 미사용)
- 사용 패키지: TextMeshPro 3.0.7, Timeline 1.7.7, Test Framework 1.1.33
- MCP for Unity (CoplayDev)는 **manifest에 커밋하지 않는다** (공개 저장소 정리 시 제거됨). 검증 절차에서 Unity MCP가 필요하면 `/unity-mcp` 스킬로 로컬에만 추가하고, `Packages/manifest.json`·`packages-lock.json` 변경은 커밋에서 제외한다.
- 테스트: 아직 없음. 추가 시 `Assets/Tests/EditMode`, `Assets/Tests/PlayMode`에 둔다.
- asmdef 없음. 모든 스크립트가 Assembly-CSharp에 속한다.

### 6-2. 폴더 규칙

- **게임 코드는 `Assets/Mei_Iaah/` 아래에만 있다.** `Assets/` 루트의 나머지 폴더(Bucket, Furnitures, Mansion, Garden Props, polygonTrees 등)는 서드파티 에셋이며 수정하지 않는다.
- 스크립트 위치
  - `Assets/Mei_Iaah/Scripts/Manager/` 매니저
  - `Assets/Mei_Iaah/Scripts/FirstRoom|SecondRoom|ThirdRoom|Outdoor/` 방별 퍼즐·트리거
  - `Assets/Mei_Iaah/Scripts/SavePoint/` 체크포인트·세이브
  - `Assets/Mei_Iaah/Scripts/UI/` UI 연결 코드
  - `Assets/Mei_Iaah/AI_Dog/Scripts/` 개 AI
  - `Assets/Mei_Iaah/Assets/Mei/Scripts/` 플레이어 이동·카메라
- 플레이 씬: `Assets/Mei_Iaah/Scenes/MainTitle.unity` (타이틀), `Assets/Mei_Iaah/Scenes/Mei_iaah_Scene.unity` (본편 단일 씬)
- 명세서: `Docs/` 아래 마크다운. 모듈 명세는 `Docs/Specs/<모듈명>.md`로 둔다.

### 6-3. 핵심 클래스와 역할

| 클래스 | 위치 | 역할 |
|---|---|---|
| `GameManager` | Manager | 싱글톤, DontDestroyOnLoad. 뉴게임 여부 플래그 |
| `UIManager` | Manager | 싱글톤. `OpenUI/CloseUI(GameObject)` |
| `LockManager` | Manager | 3방 자물쇠 휠 각도 판정, 서랍 열림 연출 |
| `PuzzleManager` | Manager | 1방 색 퍼즐 버튼 목록 관리 |
| `Inventory` | UI | 열쇠·손전등·벨트·로켓 보유 플래그와 Add/Remove |
| `SaveSystem` | SavePoint | static. 플레이어 위치 저장·로드·삭제 |
| `Checkpoint`, `PlayerSpawnManager` | SavePoint | 체크포인트 트리거와 스폰 |
| `CreatureAIInput` | AI_Dog | 개 AI. `AwarenessState` 순찰·추격·수색, 시야 범위·추격 배속 파라미터 |
| `PlayerBushState`, `PlayerStealthState` | AI_Dog / Mei | 수풀 은신 판정 |
| `PlayerScaleController` | ThirdRoom | 축소 능력 |
| `SpaceshipEndingTrigger` | Outdoor | 엔딩 시퀀스 진입 |

작성자 구분 (2026-09-08 확정): `Assets/Mei_Iaah` 스크립트 55개 중 미사용 3개(`KeyInventory`, `PlayerStealthState`, `IntroVideoPlayer`)를 뺀 52개가 집계 대상. 그중 43개가 팀장 본인 작성. 팀원 작성은 `KeyResponder`, `PickupKey` 2개. ithappy 샘플 파생 5개(`CreatureMoverAI`, `CreatureMover`, `MovePlayerInput`, `PlayerCamera`, `ThirdPersonCamera`)와 외부 에셋 동봉 2개(`RocketRotator`, `Clock`)는 본인 작성이 아니다. 담당 범위 원문은 Portfolio 저장소(`C:NITYWORKSPACEPORTFOLIO`)̝� `PROJECTS/MEI_IAAH/SPEC.MD` 5̠� (2026-09-08 ̝�ˏ�).

### 6-4. 코딩 규약

- 네임스페이스: 플레이어·AI 계열만 `Controller`, 나머지는 전역. 새 코드는 기존 폴더의 관례를 따르고 임의로 네임스페이스를 늘리지 않는다.
- 싱글톤은 `public static X Instance` + Awake 중복 제거 패턴. 새 매니저도 같은 형태.
- 주석은 한국어. 이모지 주석(✅ 🔥)은 새 코드에 넣지 않는다.
- 인스펙터 노출은 `public` 필드 관례. 새 코드는 `[SerializeField] private`를 우선하되 기존 파일 수정 시 파일의 관례를 따른다.
- 아이템 소지는 `Inventory`의 bool 플래그로 관리한다. 새 아이템은 여기에 추가한다.
- 씬은 본편 단일 씬이므로 방 전환은 텔레포트(`TeleportByKey`, `TriggerForwarderTeleport`)로 처리한다.

### 6-5. 검증 시 Unity MCP 사용

- 컴파일 확인: `refresh_unity` 후 `read_console`로 에러 유무 확인
- 테스트: `run_tests` (EditMode 우선)
- 런타임 확인: `manage_editor`로 Play Mode 진입 후 `read_console`
- 리뷰 에이전트는 코드 읽기만으로 끝내지 말고 위 셋 중 하나 이상을 실제로 실행해 결과를 보고한다.
