# 서드파티 에셋 목록

이 저장소에 포함된 외부 에셋(모델, 텍스처, 사운드, 스카이박스 등)은 각 제작자의 라이선스를 따르며, 이 저장소를 통해 재배포되는 대상이 아니다. 포트폴리오 열람 목적으로만 포함되어 있으며, 개별 에셋을 이 저장소에서 가져가 사용해서는 안 된다. 출처가 확인되지 않은 항목은 `[TODO: 출처 확인]`으로 표시했다.

조사 방법: 각 폴더 안의 readme / license / documentation 파일을 찾아 기록했다. 파일이 없는 경우 폴더명이나 파일명에서 추정할 수 있는 정보만 적고 확정하지 않았다.

## 라이선스 또는 출처 문서를 찾은 에셋

| 폴더 | 에셋 | 제작자 | 라이선스 / 근거 |
|---|---|---|---|
| `Assets/Mei_Iaah/Assets/SoundEffect` | Casual Game Sound - One Shot SFX Pack | Dustyroom | CC0. `license.pdf` 명시 (상업·비상업 무료, 크레딧 선택) |
| `Assets/Mei_Iaah/Assets/Rockets` | Rockets, Missiles & Bombs - Cartoon Low Poly Pack | BenjaTheMaker | 상업 프로젝트 사용 허용. `Documentation - Rockets, Missiles and Bombs Pack.pdf` 명시. 재배포 조건은 문서에 없음 |
| `Assets/Mei_Iaah/Assets/Blood` | Blood splatter decal package | Saturn Entertainment | `readme.txt`에 제작자만 기재. 라이선스 조항 없음 `[TODO: 출처 확인]` |
| `Assets/Mei_Iaah/Assets/Morgue Room PBR` | Modular PBR Morgue Room | `[TODO: 출처 확인]` | `info_morgueroom.txt`에 구성만 기재. 제작자·라이선스 없음 |
| `Assets/Mei_Iaah/Assets/polygonTrees` | Polygon Trees (Props package) | `[TODO: 출처 확인]` | `toTheDeveloper/toTheDeveloper.pdf`: Unity Asset Store 판매 패키지. 제작자명·라이선스 조항 없음 (에셋 스토어 EULA로 추정) |
| `Assets/Mei_Iaah/_MW Skybox` | City Street Skyboxes Vol. 1 | `[TODO: 출처 확인]` | `Documentation/Documentation City Street Skyboxes Vol. 1.txt`: 사용법만 기재 |
| `Assets/Mei_Iaah/Assets/Mei` | 고양이 모델 Kitty_001 + 컨트롤러 샘플 | ithappy (추정) | `Render_Pipeline_Convert/Documentation.txt`에 Discord 지원 링크만 있음. 폴더 구조가 `AI_Dog`(ithappy Animals_FREE)와 동일하고 `Scripts/CreatureMover.cs`가 ithappy 스크립트의 파생이므로 같은 제작자로 추정. `Scripts/`의 파생 스크립트: `CreatureMover.cs` (외부 골격 + 본인 수정: 발소리, 로켓 보유 시 점프 2배, Jump 구현), `MovePlayerInput.cs` (외부 코드 가능성 높음), `PlayerCamera.cs` (외부 코드 가능성 높음), `ThirdPersonCamera.cs` (외부 기반 + 본인 수정: wallMask, 보간) |
| `Assets/Mei_Iaah/AI_Dog` | 개 모델 Dog_001 + 애니메이션 | ithappy (추정) | 원래 `Assets/ithappy/Animals_FREE/`에 있던 파일을 이동한 것 (git 이력 기준). 폴더 안에 라이선스 파일 없음. `Scripts/CreatureMoverAI.cs`는 `Assets/ithappy/Animals_FREE/Scripts/CreatureMoverAI.cs`에서 이동한 외부 스크립트 (94% 동일, 차이는 `using UnityEditor` 삭제와 `SetSpeedMultiplier` 17줄 추가뿐). 자체 작성 스크립트는 `CreatureAIInput.cs` (순찰·추격·수색 3상태 FSM), `PlayerBushState.cs`, `TriggerForwarder.cs`, `TriggerForwarderTeleport.cs` |

## 출처 문서를 찾지 못한 에셋

아래 폴더에는 readme / license 파일이 없다. 모두 `[TODO: 출처 확인]`.

| 폴더 | 내용 | 비고 |
|---|---|---|
| `Assets/Mei_Iaah/Assets/Furnitures/Vintage Living Room Game Pack` | 빈티지 거실 가구 | 폴더명이 에셋 스토어 패키지명 |
| `Assets/Mei_Iaah/Assets/Furnitures` (그 외) | 가구 모델, `door wooden.fbx` | |
| `Assets/Mei_Iaah/Assets/Mansion` | 저택 씬 | |
| `Assets/Mei_Iaah/Assets/Bathroom` | 욕실 프리팹 | |
| `Assets/Mei_Iaah/Assets/HouseBackground` | 주택 배경 모델 | |
| `Assets/Mei_Iaah/Assets/Garden Props` | 정원 소품 | |
| `Assets/Mei_Iaah/Assets/Playground Low Poly` | 놀이터 로우폴리 | |
| `Assets/Mei_Iaah/Assets/YughuesFreeGroundMaterials` | 지면 머티리얼 | 폴더·패키지명이 Yughues (Nobiax) 무료 머티리얼 |
| `Assets/Mei_Iaah/Assets/Materials` | `YughuesFreeManmadeMaterials_*.unitypackage` 포함 | 위와 같은 출처로 추정 |
| `Assets/Mei_Iaah/Assets/Ground` | 잔디 텍스처 | |
| `Assets/Mei_Iaah/Assets/SBS Space` | 우주 스카이박스 | |
| `Assets/Mei_Iaah/Assets/SpaceShuttle` | 우주왕복선 모델 | |
| `Assets/Mei_Iaah/Assets/Camera/Digital Camera` | 디지털 카메라 모델 | |
| `Assets/Mei_Iaah/Assets/Flashlight` | 손전등 모델 | `source/`, `textures/` 구조 (Sketchfab 형식으로 추정) |
| `Assets/Mei_Iaah/Assets/Belt` | 벨트 텍스처 | |
| `Assets/Mei_Iaah/Assets/Lock` | 자물쇠 모델 `lock_LP.fbx` | |
| `Assets/Mei_Iaah/Assets/Lever` | 레버 텍스처 | |
| `Assets/Mei_Iaah/Assets/Bucket` | 양동이 모델 | |
| `Assets/Mei_Iaah/Assets/Jar` | 병 모델 | `source/`, `textures/` 구조 |
| `Assets/Mei_Iaah/Assets/Duct` | 덕트 모델 | `source/`, `textures/` 구조 |
| `Assets/Mei_Iaah/Assets/Organ` | 장기 모델 | `source/`, `textures/` 구조 |
| `Assets/Mei_Iaah/Assets/EyeBalls` | 안구 모델 | `source/`, `textures/` 구조 |
| `Assets/Mei_Iaah/Assets/Claw` | Raptor Claw 모델 | |
| `Assets/Mei_Iaah/Assets/Skeleton` | 고양이 골격 `Feline_Skeleton_dec.OBJ` | |
| `Assets/Mei_Iaah/Assets/Skull` | 고양이 두개골 `domestic cat (Felis catus)_437.03.obj` | 파일명 형식상 박물관·학술 스캔 데이터로 추정 |
| `Assets/Mei_Iaah/Assets/stone`, `stone-elephant` | 석상 모델 | `source/`, `textures/` 구조 |
| `Assets/Mei_Iaah/Assets/oiiaii_cat` | 고양이 모델 | `source/`, `textures/` 구조 |
| `Assets/Mei_Iaah/Assets/Footstep SFX` | 발소리 효과음 | |
| `Assets/Mei_Iaah/Aud_Vid/UseAud` | BGM, 효과음 (`MainMusic.mp3`, `Dog Bark Sound Effect.wav` 등) | 파일명이 외부 효과음 사이트 다운로드 형태. 개별 확인 필요 |
| `Assets/Mei_Iaah/Aud_Vid/NotoSansKR-Medium.ttf` | Noto Sans KR 폰트 | Google Fonts, SIL Open Font License 1.1 (원본 라이선스 파일은 포함되지 않음) |
| `Assets/Mei_Iaah/Map/Models`, `Map/Keypad`, `Map/key_lock`, `Map/Clock` | 1방 벽·가구, 키패드, 자물쇠, 시계 | 일부 자체 제작 가능성. `Map/Clock/Scripts/Clock.cs`는 외부 샘플로 보임 |
| `Assets/Mei_Iaah/Pic` | 사진 이미지 (`KakaoTalk_*.png`, `Diary.jpg`, `Diary Pic.jpg`, `France.jpg` 등) | 색 퍼즐·단서용 사진. 촬영자·출처 `[TODO: 출처 확인]` |
| `Assets/Mei_Iaah/Puzzle/Prefabs` | `Lever Switch.fbx`, `prf_lock_01.prefab`, `prf_v_key_03.prefab`, `RMB_28.prefab` | 파일명 형식상 외부 출처 가능성 `[TODO: 출처 확인]` |
| `Assets/UIBlur` | UI 블러 셰이더 | |

## 기타

- `Assets/TextMesh Pro`: Unity 공식 패키지 리소스. `Sprites/EmojiOne Attribution.txt` 참고.
- `Assets/TutorialInfo`, `Assets/Readme.asset`: Unity URP 템플릿 기본 파일.

## 요약

- 라이선스 조항까지 확인된 에셋: 2개 (Dustyroom SFX, BenjaTheMaker Rockets)
- 문서는 있으나 제작자 또는 라이선스가 불명확한 에셋: 6개
- 문서가 전혀 없는 에셋 폴더: 34개 (위 표 기준)
