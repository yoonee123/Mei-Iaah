# Mei Iaah

지구에 추락한 외계 고양이 Mei가 인간의 저택에서 탈출해 자신의 우주선으로 돌아가는 3인칭 3D 방탈출 어드벤처.

- 장르: 3인칭 3D 방탈출 어드벤처 (퍼즐 7 : 추격 3)
- 플레이 시간: 40~60분, 1회차
- 엔진: Unity 2022.3.62f3 (URP), C#
- 진행: 인트로 → 1방 → 2방 → 3방 → 야외 추격 → 우주선 엔딩

[TODO: 대표 스크린샷]

플레이 영상: [TODO: 링크]

## 핵심 특징

1. 방탈출 퍼즐
   전투와 스탯이 없다. 방마다 숨겨진 단서를 관찰하고 조합해 잠금장치(색 퍼즐, 키패드, 레버 조합, 자물쇠 휠)를 연다. 각 퍼즐은 조건 검사 → 해제 연출의 같은 흐름으로 개별 구현되어 있다.
2. 개 AI 회피
   저택 밖에서는 순찰하는 개를 피해 우주선까지 이동한다. 개 AI는 순찰·추격·수색 3상태로 동작하며 시야 판정과 은신 상태를 참조한다.
3. 축소와 은신
   3방에서 획득하는 벨트로 몸을 작게 만들 수 있다. 축소 시 캐릭터 컨트롤러와 카메라가 함께 보정되고, 작아진 상태로 수풀에 들어가면 개의 시야에서 숨는다.

## 조작법

키 바인딩은 코드에서 확인한 값이다 (`MovePlayerInput.cs`, `PlayerScaleController.cs`, `ProjectSettings/InputManager.asset` 등).

| 동작 | 키 | 비고 |
|---|---|---|
| 이동 | W / A / S / D, 방향키 | Input Manager `Horizontal` / `Vertical` |
| 달리기 | Left Shift | `MovePlayerInput.m_RunKey` |
| 점프 | Space | Input Manager `Jump` |
| 카메라 회전 | 마우스 이동 | `Mouse X` / `Mouse Y` |
| 카메라 줌 | 마우스 휠 | `Mouse ScrollWheel` |
| 상호작용 | E | 아이템 줍기, 키패드, 레버, 문, 책 퍼즐, 튜토리얼 UI, 카메라 전환, UI 토글 (`PlaneTrigger`) |
| 자물쇠 휠 회전 | 마우스 왼쪽 클릭 | 3방 자물쇠, 일정 거리 안에서만 (`WheelClickHandler`) |
| 축소 / 복귀 | X | 벨트 획득 후 (`PlayerScaleController.scaleKey`) |
| 일시정지 | Esc | 엔딩 중에는 차단 |
| 인트로 스킵 | Esc | |
| 텔레포트 (디버그) | 1 ~ 6 | 개발용 (`TeleportByKey`). 게임 씬에 남아 있음 |

## 실행 방법

1. Unity Hub에서 Unity 2022.3 LTS (권장 2022.3.62f3)를 설치한다.
2. 이 저장소에는 경로 길이가 150자를 넘는 파일이 있어 Windows에서 그대로 클론하면 `Filename too long` 오류가 날 수 있다. 클론 전에 long path를 켜고, 짧은 경로에 클론한다.

   ```
   git config --global core.longpaths true
   git clone https://github.com/yoonee123/Mei-Iaah.git C:\Mei
   ```

3. Unity Hub에서 클론한 폴더를 프로젝트로 추가하고 연다. 에셋 양이 많아 첫 임포트에 시간이 걸린다.
4. `Assets/Mei_Iaah/Scenes/MainTitle.unity`를 열고 Play한다. 게임 본편 씬은 `Assets/Mei_Iaah/Scenes/Mei_iaah_Scene.unity`이다.

빌드 씬 순서 (`ProjectSettings/EditorBuildSettings.asset`):

| 순서 | 씬 | 빌드 포함 |
|---|---|---|
| 0 | `Assets/Mei_Iaah/Scenes/MainTitle.unity` | 포함 (시작 씬) |
| 1 | `Assets/Mei_Iaah/Scenes/Mei_iaah_Scene.unity` | 포함 (게임) |
| - | `Assets/Mei_Iaah/Scenes/SampleScene.unity` | 제외 |

인트로 영상은 별도 씬이 아니라 `MainTitle` 씬의 `IntroController`가 재생한다. `EditorBuildSettings.asset`에 `IntroScene.unity` 경로가 남아 있지만 해당 파일은 저장소에 없는 잔존 항목이다. `Scripts/UI/IntroVideoPlayer.cs`는 어느 씬에도 연결되지 않은 미사용 스크립트다.

## 폴더 구조

```
Assets/Mei_Iaah/
  Scenes/            MainTitle (시작, 인트로 영상 재생 포함), Mei_iaah_Scene (게임), SampleScene (빌드 제외)
  Scripts/           게임 로직
    FirstRoom/       1방: 색 퍼즐(Book), 키패드, 열쇠, 문
    SecondRoom/      2방: 레버 조합, 로켓 부품 픽업
    ThirdRoom/       3방: 자물쇠 휠, 손전등, 벨트, 축소(PlayerScaleController), 카메라 전환
    Outdoor/         야외 트리거, 우주선 엔딩 시퀀스
    Manager/         GameManager, LockManager, PuzzleManager, UIManager
    SavePoint/       체크포인트, 세이브, 스폰, 메뉴
    UI/              인벤토리, 일시정지, 튜토리얼, 인트로, 커서, 타자기 효과
  AI_Dog/            개 모델·애니메이션과 AI 스크립트(순찰·추격·수색, 수풀 판정). 이동 스크립트는 에셋 샘플 컨트롤러를 수정해 사용, 상세는 THIRD_PARTY_ASSETS.md 참고
  Assets/Mei/        플레이어 고양이 모델과 이동·카메라·은신 스크립트. 이동·카메라 스크립트는 에셋 샘플 컨트롤러를 수정해 사용, 상세는 THIRD_PARTY_ASSETS.md 참고
  Assets/            외부 출처 에셋 (가구, 저택, 나무, 지면, 효과음 등)
  Map/               1방 구조물, 키패드, 자물쇠, 시계 모델
  Puzzle/, Prefabs/  퍼즐·방 프리팹
  Pic/               색 퍼즐 이미지, 알파벳 텍스처
  Aud_Vid/           BGM·효과음, 인트로 영상, 한글 폰트
  _MW Skybox/        스카이박스
Docs/                포트폴리오 명세, 공개 저장소 계획
```

## 팀과 담당 범위

역할: 팀장

담당:
- 1방: 키패드, 색깔 탐색 퍼즐, 문
- 2방: 레버 조합, 로켓 부품 (전부)
- 3방: 자물쇠 휠, 손전등, 벨트, 축소 (전부)
- 야외: 개 AI, 수풀 은신, 우주선 엔딩 시퀀스 (전부)
- 공통: 인벤토리, 체크포인트 세이브, 인트로 재생 로직, UI의 Unity 연결 코드
- 팀 리딩: 일정, 분업

비담당:
- 1방 열쇠 스크립트 2개 (팀원: `KeyResponder`, `PickupKey`)
- 인트로 영상 제작 (재생 로직은 담당)
- UI 이미지·디자인 제작 (연결 코드만 담당)

담당 스크립트 수 (2026-09-08, `Assets/Mei_Iaah` 기준):
- 전체 52개 = 파일 55개 − 미사용 3개 (`KeyInventory`, `PlayerStealthState`, `IntroVideoPlayer`)
- 본인 작성 43개. 나머지 9개는 팀원 2개, ithappy 샘플 파생 5개 (`CreatureMoverAI`, `CreatureMover`, `MovePlayerInput`, `PlayerCamera`, `ThirdPersonCamera`), 외부 에셋 동봉 2개 (`RocketRotator`, `Clock`)

## 서드파티 에셋 고지

이 저장소에는 에셋 스토어 및 외부 출처의 모델, 텍스처, 사운드가 포함되어 있다. 각 에셋은 제작자의 라이선스를 따르며 이 저장소를 통해 재배포되는 대상이 아니다. 목록과 출처는 [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md)를 참고한다.

코드만 담은 공개용 저장소를 별도로 만드는 계획은 [Docs/Public_Repo_Plan.md](Docs/Public_Repo_Plan.md)에 있다.
