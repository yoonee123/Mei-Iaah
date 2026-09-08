# 공개용 포트폴리오 저장소 계획

작성일: 2026-09-08

> 2026-09-08: 포트폴리오 문서와 빌드 스크립트(`Portfolio_PRD.md`, `Portfolio_Spec.md`, `Specs/Portfolio_PPT_Revision.md`, `portfolio_build/`, pptx)는 별도 저장소 `C:/Unity/Workspace/Portfolio` 로 이동했다. 아래 본문의 해당 경로 언급은 이동 전 기준이다.

현재 저장소(`yoonee123/Mei-Iaah`)는 외부 에셋과 대용량 미디어를 포함한 전체 Unity 프로젝트다. 채용 담당자에게 코드를 보여 주는 목적이라면, 재배포 문제가 없는 파일만 담은 별도의 공개 저장소를 만드는 편이 안전하다. 이 문서는 그 저장소를 만들 때의 범위와 절차를 정리한 것이다. **이 문서는 계획이며, 실제 저장소 생성과 push는 작성자가 직접 수행한다.**

## 1. 목적

- 자체 작성한 C# 코드와 설계 문서만 공개한다.
- 외부 에셋(모델, 텍스처, 사운드, 스카이박스)은 어떤 형태로도 포함하지 않는다.
- 클론이 가볍고(수 MB), Windows 경로 길이 문제가 없어야 한다.
- 열어 본 사람이 Unity 없이도 README와 코드만으로 구조를 파악할 수 있어야 한다.

## 2. 포함할 것

| 경로 (원본) | 내용 | 공개 저장소 경로 |
|---|---|---|
| `Assets/Mei_Iaah/Scripts/` | 게임 로직 전체 (FirstRoom, SecondRoom, ThirdRoom, Outdoor, Manager, SavePoint, UI) | `Scripts/` |
| `Assets/Mei_Iaah/AI_Dog/Scripts/` | 개 AI 자체 코드 (CreatureAIInput, PlayerBushState, TriggerForwarder, TriggerForwarderTeleport). `CreatureMoverAI.cs`는 ithappy 샘플 컨트롤러 파생이므로 **라이선스 확인 전까지 제외** | `Scripts/AI_Dog/` |
| `Assets/Mei_Iaah/Assets/Mei/Scripts/` | 플레이어 이동·카메라 (CreatureMover, MovePlayerInput, PlayerCamera, ThirdPersonCamera). 4개 모두 ithappy 샘플 컨트롤러 파생이므로 **라이선스 확인 전까지 폴더 전체 제외**. `PlayerStealthState.cs`는 스크립트·씬·프리팹 어디서도 참조되지 않는 미사용 파일이므로 어떤 경우에도 제외 | `Scripts/Player/` (조건부) |
| `Docs/Portfolio_Spec.md`, `Docs/Portfolio_PRD.md`, `Docs/Public_Repo_Plan.md` | 포트폴리오 명세, PRD, 이 문서 (pptx 등 대용량 파일 제외) | `Docs/` |
| `README.md` | 원본 README를 기반으로 공개 저장소용으로 수정 | `README.md` |
| `THIRD_PARTY_ASSETS.md` | 원본 프로젝트에서 사용한 외부 에셋 목록 (에셋 자체는 미포함) | `THIRD_PARTY_ASSETS.md` |
| `ProjectSettings/ProjectVersion.txt` | Unity 버전 표기용 | `ProjectSettings/ProjectVersion.txt` |

주의:
- `.cs.meta` 파일은 함께 복사한다. 나중에 Unity 프로젝트로 다시 가져올 때 GUID 참조가 유지된다.
- `Assets/Mei_Iaah/Assets/Mei/Scripts/`의 `CreatureMover`, `MovePlayerInput`, `PlayerCamera`, `ThirdPersonCamera`는 고양이 모델 에셋(ithappy 추정)의 샘플 컨트롤러를 바탕으로 수정한 것이다. `Assets/Mei_Iaah/AI_Dog/Scripts/CreatureMoverAI.cs`도 같은 제작자의 `Animals_FREE` 스크립트를 이동한 것(94% 동일, `SetSpeedMultiplier`만 추가)이므로 같은 조건을 적용한다. 공개 전에 원본 에셋의 라이선스에서 스크립트 재배포가 허용되는지 확인하고, 허용되지 않으면 해당 파일은 제외하거나 수정 부분만 diff 형태로 설명한다.
- `Assets/Mei_Iaah/Assets/Mei/Scripts/PlayerStealthState.cs`는 미사용 파일이다 (개 AI는 `PlayerBushState.IsInBush`와 `PlayerScaleController.IsSmall`을 직접 사용). 복사 후 삭제한다.
- 외부 스크립트 제외 후보: `Assets/Mei_Iaah/Assets/Rockets/Scripts/RocketRotator.cs`(BenjaTheMaker), `Assets/Mei_Iaah/Map/Clock/Scripts/Clock.cs`는 포함하지 않는다. `CreatureMoverAI.cs`와 `Player/` 컨트롤러 4개는 위 라이선스 확인 결과에 따라 제외한다.
- `Scripts/TeleportByKey.cs`는 디버그용이다. 포함하되 README에 개발용임을 적는다.

### 2-1. 확정 파일 목록 (2026-09-08 실제 경로 기준)

원본 프로젝트에서 `find`로 확인한 결과다. 각 `.cs`에는 같은 이름의 `.cs.meta`가 있고, 폴더에도 `.meta`가 있다. 스크립트 폴더 안에 `.cs` / `.meta` 이외 파일은 없다.

**게임 로직 `Assets/Mei_Iaah/Scripts/` → `Scripts/` (41개. 미사용 `KeyInventory.cs`, `IntroVideoPlayer.cs` 2개는 제외)**

| 하위 폴더 | 파일 |
|---|---|
| `FirstRoom/Book/` | `ColorChanger.cs`, `ColorPuzzleManager.cs`, `PuzzleTrigger.cs` |
| `FirstRoom/Door/` | `DoorInteract.cs` |
| `FirstRoom/Key/` | `KeyResponder.cs`, `PickupKey.cs` (팀원 작성. README 담당 범위에 표기) — `KeyInventory.cs`는 미사용이라 제외 |
| `FirstRoom/Keypad/` | `KeypadTrigger.cs`, `KeypadUI.cs` |
| `SecondRoom/` | `LeverController.cs`, `LeverManager.cs`, `RocketPickup.cs` |
| `ThirdRoom/` | `BeltPickup.cs`, `CameraSwitcher.cs`, `LampCollider.cs`, `LightPickup.cs`, `LockWheel.cs`, `PlayerScaleController.cs` |
| `Outdoor/` | `OutdoorTriggerHandler.cs`, `SpaceshipEndingTrigger.cs` |
| `Manager/` | `GameManager.cs`, `LockManager.cs`, `PuzzleManager.cs`, `UIManager.cs` |
| `SavePoint/` | `Checkpoint.cs`, `MenuController.cs`, `PlayerSpawnManager.cs`, `SaveSystem.cs` |
| `UI/` | `CursorManager.cs`, `ExitButton.cs`, `IntroController.cs`, `Inventory.cs`, `ItemPickupUI.cs`, `PauseBlocker.cs`, `PauseMenu.cs`, `PauseMusic.cs`, `PlaneTrigger.cs`, `TutorialTrigger.cs`, `TypewriterEffect.cs`, `WheelClickHandler.cs` |
| (루트) | `GameBGMPlayer.cs`, `TeleportByKey.cs` (디버그용, README에 표기) |

**개 AI `Assets/Mei_Iaah/AI_Dog/Scripts/` → `Scripts/AI_Dog/` (4개 포함, 1개 제외)**

- 포함: `CreatureAIInput.cs`, `PlayerBushState.cs`, `TriggerForwarder.cs`, `TriggerForwarderTeleport.cs`
- 제외 (라이선스 확인 전): `CreatureMoverAI.cs`

**플레이어 `Assets/Mei_Iaah/Assets/Mei/Scripts/` → `Scripts/Player/` (라이선스 확인 전까지 0개)**

- 조건부: `CreatureMover.cs`, `MovePlayerInput.cs`, `PlayerCamera.cs`, `ThirdPersonCamera.cs`
- 항상 제외: `PlayerStealthState.cs` (미사용)

**항상 제외하는 외부 스크립트**

- `Assets/Mei_Iaah/Assets/Rockets/Scripts/RocketRotator.cs` (BenjaTheMaker)
- `Assets/Mei_Iaah/Map/Clock/Scripts/Clock.cs` (외부 샘플)
- `Assets/TutorialInfo/Scripts/` (Unity 템플릿)

**문서·설정**

- `README.md`, `THIRD_PARTY_ASSETS.md` (공개용으로 수정)
- `Docs/Portfolio_Spec.md`, `Docs/Portfolio_PRD.md`, `Docs/Public_Repo_Plan.md`
- `ProjectSettings/ProjectVersion.txt` (`m_EditorVersion: 2022.3.62f3`)
- 넣지 않음: `Docs/*.pptx`, `Docs/portfolio_build/`, `Docs/Portfolio_정서윤.pptx` (개인정보)

## 3. 제외할 것

- `Assets/Mei_Iaah/Assets/` 전체 (Mei/Scripts 제외). 외부 모델·텍스처·머티리얼·사운드
- `Assets/Mei_Iaah/_MW Skybox/`, `Assets/Mei_Iaah/Map/`, `Assets/Mei_Iaah/Puzzle/`, `Assets/Mei_Iaah/Prefabs/`, `Assets/Mei_Iaah/Pic/`, `Assets/Mei_Iaah/Materials/`
- `Assets/Mei_Iaah/AI_Dog/`의 Scripts 외 폴더 (모델, 애니메이션, 텍스처)
- `Assets/Mei_Iaah/Aud_Vid/` (BGM, 효과음, `IntroVid.mp4`, 폰트)
- `Assets/Mei_Iaah/Scenes/` (씬 파일은 외부 에셋 GUID를 참조하므로 단독으로 의미가 없음)
- `Assets/TextMesh Pro/`, `Assets/TutorialInfo/`, `Assets/UIBlur/`, `Assets/Settings/`, URP 에셋 파일
- `Packages/`, `ProjectSettings/` (ProjectVersion.txt 제외), `Library/`, `Temp/`, `Logs/`, `UserSettings/`
- `Docs/*.pptx`, `Docs/portfolio_build/` 등 대용량·생성물
- 스크린샷과 영상은 저장소에 넣지 않고 README에 외부 링크(YouTube, 이미지 호스팅)로 건다. 대표 이미지 1~3장만 `Docs/images/`에 넣되 각 1MB 이하로 줄인다.

## 4. 공개 저장소 구조 (목표)

```
Mei-Iaah-Portfolio/
  README.md
  THIRD_PARTY_ASSETS.md
  Docs/
    Portfolio_Spec.md
    Portfolio_PRD.md
    Public_Repo_Plan.md
    images/                (선택, 소용량 스크린샷)
  ProjectSettings/
    ProjectVersion.txt
  Scripts/
    FirstRoom/ SecondRoom/ ThirdRoom/ Outdoor/ Manager/ SavePoint/ UI/
    GameBGMPlayer.cs  TeleportByKey.cs
    AI_Dog/              (CreatureMoverAI.cs 제외)
    Player/              (ithappy 라이선스 확인 후에만 추가)
```

## 5. 만드는 절차

아래 명령은 Windows PowerShell 기준이다. `C:\Mei` 자리는 실제 원본 프로젝트 경로로 바꾼다. **아직 실행하지 않았다.**

### 5-1. 로컬에 새 폴더와 빈 저장소 만들기

```powershell
New-Item -ItemType Directory -Force C:\Mei-Iaah-Portfolio
Set-Location C:\Mei-Iaah-Portfolio
git init -b main
```

### 5-2. 코드 폴더 복사

```powershell
$src = "C:\Mei"   # 원본 프로젝트 루트

# 게임 로직
robocopy "$src\Assets\Mei_Iaah\Scripts" ".\Scripts" /E /XF KeyInventory.cs KeyInventory.cs.meta IntroVideoPlayer.cs IntroVideoPlayer.cs.meta

# 개 AI (ithappy 파생 CreatureMoverAI는 라이선스 확인 전까지 제외)
robocopy "$src\Assets\Mei_Iaah\AI_Dog\Scripts" ".\Scripts\AI_Dog" /E /XF CreatureMoverAI.cs CreatureMoverAI.cs.meta

# 플레이어 이동·카메라: 4개 모두 ithappy 파생이라 라이선스 확인 전까지 복사하지 않는다.
# 확인 후 허용되면 아래 줄의 주석을 풀어 실행한다 (미사용 PlayerStealthState는 항상 제외).
# robocopy "$src\Assets\Mei_Iaah\Assets\Mei\Scripts" ".\Scripts\Player" /E /XF PlayerStealthState.cs PlayerStealthState.cs.meta

# 문서 (pptx, 생성물 제외)
New-Item -ItemType Directory -Force .\Docs
Copy-Item "$src\Docs\Portfolio_Spec.md" .\Docs\
Copy-Item "$src\Docs\Portfolio_PRD.md" .\Docs\
Copy-Item "$src\Docs\Public_Repo_Plan.md" .\Docs\

# Unity 버전 표기
New-Item -ItemType Directory -Force .\ProjectSettings
Copy-Item "$src\ProjectSettings\ProjectVersion.txt" .\ProjectSettings\

# README, 서드파티 고지
Copy-Item "$src\README.md" .\
Copy-Item "$src\THIRD_PARTY_ASSETS.md" .\
```

### 5-3. 복사 결과 점검

```powershell
# .cs / .cs.meta / .md / .txt 이외 파일이 섞여 있지 않은지 확인
Get-ChildItem -Recurse -File | Where-Object { $_.Extension -notin ".cs", ".meta", ".md", ".txt" }

# 전체 용량 확인 (수 MB 이내여야 함)
(Get-ChildItem -Recurse -File | Measure-Object -Property Length -Sum).Sum / 1MB

# 가장 긴 경로 길이 확인 (100자 이하 목표)
Get-ChildItem -Recurse -File | ForEach-Object { $_.FullName.Length } | Sort-Object -Descending | Select-Object -First 3
```

### 5-4. README 수정

원본 README에서 아래 항목을 고친다.
- "실행 방법" 절: 이 저장소는 코드만 담고 있어 그대로 실행되지 않는다고 적고, 실행 가능한 전체 프로젝트는 별도 요청 시 제공한다고 안내한다. longpaths 안내는 삭제한다.
- "폴더 구조" 절: 4절의 구조로 교체한다.
- 스크린샷·영상 링크의 `[TODO]`를 채운다.

### 5-5. .gitignore 작성

```powershell
@'
# OS / IDE
.DS_Store
Thumbs.db
.vs/
.idea/
*.csproj
*.sln
*.suo

# 대용량 미디어는 넣지 않는다
*.pptx
*.mp4
*.wav
*.mp3
*.fbx
*.FBX
*.obj
*.OBJ
*.unitypackage
'@ | Out-File -Encoding utf8 .gitignore
```

### 5-6. 커밋

```powershell
git add .
git status          # 포함 목록이 2절과 일치하는지 눈으로 확인
git commit -m "Initial import of Mei Iaah portfolio code"
```

### 5-7. 원격 저장소 연결과 push (작성자가 직접 수행)

1. GitHub에서 새 빈 저장소를 만든다. 예: `yoonee123/Mei-Iaah-Portfolio`, Public, README·.gitignore·license는 추가하지 않는다.
2. 원격을 연결하고 push한다.

```powershell
git remote add origin https://github.com/yoonee123/Mei-Iaah-Portfolio.git
git push -u origin main
```

3. GitHub 저장소 설정에서 About에 한 줄 소개와 플레이 영상 링크를 적는다.

## 6. 공개 후 점검 목록

- [ ] 저장소를 시크릿 창에서 열어 README의 이미지·링크가 모두 보이는지 확인
- [ ] `Scripts/` 안에 외부 스크립트(`RocketRotator.cs`, `Clock.cs`)가 없는지 확인
- [ ] `Scripts/AI_Dog/CreatureMoverAI.cs`와 `Scripts/Player/` 컨트롤러 4개(`CreatureMover`, `MovePlayerInput`, `PlayerCamera`, `ThirdPersonCamera`)의 원본 에셋 라이선스 확인 결과를 README 또는 THIRD_PARTY_ASSETS.md에 기록하고, 허용되지 않으면 제외
- [ ] 미사용 `PlayerStealthState.cs`, `KeyInventory.cs`, `IntroVideoPlayer.cs`가 복사되지 않았는지 확인
- [ ] 라이선스 확인 전이라면 `Scripts/AI_Dog/CreatureMoverAI.cs`와 `Scripts/Player/` 폴더가 없는지 확인. `Scripts/` 안의 `.cs` 개수는 45개(게임 로직 41 + 개 AI 4)여야 한다. 그중 본인 작성은 43개, 팀원 작성은 `KeyResponder.cs`, `PickupKey.cs` 2개
- [ ] `THIRD_PARTY_ASSETS.md`의 `[TODO: 출처 확인]` 항목을 가능한 만큼 채움
- [ ] 원본 저장소(`Mei-Iaah`)는 Private으로 전환하거나, README 상단에 "외부 에셋 포함, 재배포 금지" 문구가 있는지 확인
