# 서드파티 에셋 목록

이 저장소에 포함된 외부 에셋(모델, 텍스처, 사운드, 스카이박스 등)은 각 제작자의 라이선스를 따르며, 이 저장소를 통해 재배포되는 대상이 아니다. 포트폴리오 열람 목적으로만 포함되어 있으며, 개별 에셋을 이 저장소에서 가져가 사용해서는 안 된다. 출처가 확인되지 않은 항목은 `[TODO: 출처 확인]`으로 표시했다.

조사 방법 (2026-09-08 2차 조사까지 반영):
- 각 폴더 안의 readme / license / documentation 파일을 읽었다.
- 파일명·폴더 구조에서 출처 플랫폼을 추정했다. `source/` + `textures/` 구조, 원본 zip/rar 보존, `internal_ground_ao_texture.jpeg`는 Sketchfab 다운로드 형식이다. 이 경우 플랫폼은 적되 제작자·라이선스는 `[TODO]`로 남겼다 (Sketchfab은 모델마다 라이선스가 다르다).
- 텍스처 PNG의 메타데이터(Photoshop 레이어명)와 PDF 문서 안의 링크를 확인했다.
- git 이력은 도움이 되지 않았다. 에셋 전체가 한 커밋(`d90ee1b`)으로 추가되어 폴더 이동·원본 경로 기록이 없다. 2026-09-01자 프로젝트 백업 zip에도 같은 구조만 있다.
- Unity Asset Store 다운로드 캐시(`AppData/Roaming/Unity/Asset Store-5.x`)는 비어 있어 구매 이력을 복원할 수 없었다.
- 졸업작품 제출본의 계획서·보고서 PDF는 이미지로만 저장되어 텍스트 검색이 되지 않았다. 원본 문서(hwp/pptx)에 에셋 출처 목록이 있다면 그것이 가장 빠른 확인 경로다.

## 제작자 또는 출처가 확인된 에셋

| 폴더 | 에셋 | 제작자 | 라이선스 / 근거 |
|---|---|---|---|
| `Assets/Mei_Iaah/Assets/SoundEffect` | Casual Game Sound - One Shot SFX Pack | Dustyroom | CC0. `license.pdf` 명시 (상업·비상업 무료, 크레딧 선택). 파일명 `DM-CGS-01~50.wav`가 이 팩의 명명 규칙 |
| `Assets/Mei_Iaah/Assets/Rockets` | Rockets, Missiles & Bombs - Cartoon Low Poly Pack | BenjaTheMaker | 상업 프로젝트 사용 허용. `Documentation - Rockets, Missiles and Bombs Pack.pdf`에 제작자 SNS 링크(twitter / youtube / twitch `BenjaTheMaker`) 포함. 재배포 조건은 문서에 없음 |
| `Assets/Mei_Iaah/Assets/Mei` | 고양이 모델 Kitty_001 + 애니메이션 + 컨트롤러 샘플 | ithappy | `Textures/Texture.png`의 Photoshop 레이어명이 `ithappy` 워터마크 (PNG tEXt `photoshop:LayerName`). `Render_Pipeline_Convert/Documentation.txt`에 Discord 지원 링크. 라이선스 파일 없음. 에셋 스토어 EULA 적용으로 추정, 스크립트 재배포 가능 여부 `[TODO: 라이선스 확인]` |
| `Assets/Mei_Iaah/AI_Dog` | 개 모델 Dog_001 + 애니메이션 | ithappy | `Textures/Texture.png`가 `Assets/Mei/Textures/Texture.png`와 바이트 단위로 동일 (같은 ithappy 워터마크). 폴더 구조도 동일. 라이선스 파일 없음 `[TODO: 라이선스 확인]` |
| `Assets/Mei_Iaah/Assets/Blood` | Blood splatter decal package | Saturn Entertainment | `readme.txt`에 제작자만 기재. 라이선스 조항 없음 `[TODO: 라이선스 확인]` |
| `Assets/Mei_Iaah/Assets/YughuesFreeGroundMaterials` | Yughues Free Ground Materials | Yughues (Nobiax) | 폴더명과 `M_YFGM_*` 접두어. Unity Asset Store 무료 패키지. 라이선스 파일 없음 |
| `Assets/Mei_Iaah/Assets/Materials` | Yughues Free Manmade Materials | Yughues (Nobiax) | `M_YFMaM_*`, `T_YFMaM_*` 접두어. 원본 `YughuesFreeManmadeMaterials_URP.unitypackage`, `_HDRP.unitypackage`가 작업 폴더에 있으나 `.gitignore`(`*.unitypackage`)로 저장소에는 없음 |
| `Assets/Mei_Iaah/_MW Skybox` | City Street Skyboxes Vol. 1 | `[TODO: 출처 확인]` | `Documentation/Documentation City Street Skyboxes Vol. 1.txt`: 사용법만 기재. `_MW` 접두어가 제작자 태그로 보임 |
| `Assets/Mei_Iaah/Assets/Morgue Room PBR` | Modular PBR Morgue Room | `[TODO: 출처 확인]` | `info_morgueroom.txt`에 구성(48 프리팹, 2048px 텍스처)만 기재. 제작자·라이선스 없음 |
| `Assets/Mei_Iaah/Assets/polygonTrees` | Polygon Trees (Props package) | `[TODO: 출처 확인]` | `toTheDeveloper/toTheDeveloper.pdf`, `SmallRecommendationsAndTips.pdf`: Unity Asset Store 판매 패키지. 제작자명·라이선스 조항 없음 |
| `Assets/Mei_Iaah/Assets/Furnitures/Vintage Living Room Game Pack` | Vintage Living Room Game Pack | `[TODO: 출처 확인]` | 폴더명이 에셋 스토어 패키지명. 동봉된 `Hdri/moonlit_golf_4k.exr`는 Poly Haven HDRI (CC0) |
| `Assets/Mei_Iaah/Aud_Vid/NotoSansKR-Medium.ttf` | Noto Sans KR 폰트 | Google Fonts | SIL Open Font License 1.1 (원본 라이선스 파일은 포함되지 않음) |

### 파생 스크립트 (ithappy 샘플 컨트롤러 기반)

| 파일 | 상태 |
|---|---|
| `Assets/Mei_Iaah/Assets/Mei/Scripts/CreatureMover.cs` | 외부 골격 + 본인 수정 (발소리, 로켓 보유 시 점프 2배, Jump 구현, `SetSpeedMultiplier`) |
| `Assets/Mei_Iaah/Assets/Mei/Scripts/MovePlayerInput.cs` | 외부 코드 가능성 높음 |
| `Assets/Mei_Iaah/Assets/Mei/Scripts/PlayerCamera.cs` | 외부 코드 가능성 높음 |
| `Assets/Mei_Iaah/Assets/Mei/Scripts/ThirdPersonCamera.cs` | 외부 기반 + 본인 수정 (wallMask, 보간) |
| `Assets/Mei_Iaah/AI_Dog/Scripts/CreatureMoverAI.cs` | `CreatureMover.cs`와 같은 `Controller` 네임스페이스, 같은 `MovementHandler` / `AnimationHandler` 내부 클래스 구조. 공백 무시 기준 337줄 중 142줄이 `CreatureMover.cs`와 동일. AI용으로 입력 처리를 떼어내고 `SetSpeedMultiplier`를 추가한 파생본 |

자체 작성 스크립트 (파생 아님): `AI_Dog/Scripts/CreatureAIInput.cs` (순찰·추격·수색 3상태 FSM), `PlayerBushState.cs`, `TriggerForwarder.cs`, `TriggerForwarderTeleport.cs`, 그리고 `Assets/Mei_Iaah/Scripts/` 하위 게임 로직 전체.

## 플랫폼만 확인된 에셋 (Sketchfab 다운로드 형식)

`source/` + `textures/` 구조이고 원본 압축 파일 또는 Sketchfab 자동 생성 파일(`internal_ground_ao_texture.jpeg`)이 남아 있다. 제작자와 모델별 라이선스는 모두 `[TODO: 출처 확인]`. Sketchfab 모델은 CC-BY 등 저작자 표기 의무가 있는 경우가 많으므로 공개 전 반드시 확인한다.

| 폴더 | 내용 | 근거 |
|---|---|---|
| `Assets/Mei_Iaah/Assets/Flashlight` | 손전등 | 원본 `source/T_Flashlight.zip` 보존, `internal_ground_ao_texture.jpeg` |
| `Assets/Mei_Iaah/Assets/Jar` | 병 (내용물: 장기·눈) | `source/banka2.fbx`, 텍스처 `kishki.jpg`, `glaz.jpeg` (러시아어 파일명), Sketchfab CDN 해시 파일명 |
| `Assets/Mei_Iaah/Assets/Duct` | 덕트 | `source/Ducts2.fbx`, `textures/vl3iaiedy_2K_Albedo.jpeg` |
| `Assets/Mei_Iaah/Assets/Organ` | 장기 | `source/Organ Lambung.fbx` (인도네시아어 파일명) |
| `Assets/Mei_Iaah/Assets/EyeBalls` | 안구 | `source/Eye (brown).fbx`, `Oog-buiten_*` 텍스처 (네덜란드어 파일명) |
| `Assets/Mei_Iaah/Assets/stone` | 석상 (사진측량 스캔) | 원본 `source/0612-010.zip` 보존, `.rcInfo` (RealityCapture 프로젝트 파일), `_u1_v1_diffuse` UDIM 명명 |
| `Assets/Mei_Iaah/Assets/stone-elephant` | 코끼리 석상 | 원본 `source/elefante.rar` 보존, `internal_ground_ao_texture.jpeg` |
| `Assets/Mei_Iaah/Assets/oiiaii_cat` | 고양이 (Oiia cat 밈 팬 모델) | `source/OiiaioooooiaiFin.fbx`, `textures/Muchkin2_BaseColor.png` |

## 출처 문서를 찾지 못한 에셋

아래 폴더에는 readme / license 파일이 없다. 모두 `[TODO: 출처 확인]`. 파일명에서 읽히는 단서만 적었다.

| 폴더 | 내용 | 단서 |
|---|---|---|
| `Assets/Mei_Iaah/Assets/Furnitures` (Vintage 팩 제외) | 가구 모델, `door wooden.fbx` | `Bad_01.FBX`, `Bank_01.FBX`, `Column_01.FBX` 등 번호 접미 명명. 둘 이상의 팩이 섞였을 가능성 |
| `Assets/Mei_Iaah/Assets/Bathroom` | 욕실 모델·프리팹 | `Bathtub.FBX`, `ToiletRollHolder.FBX` |
| `Assets/Mei_Iaah/Assets/HouseBackground` | 주택 배경 모델 | `cornerterrace1c.FBX`, `terraced1am.FBX` (영국식 terraced house 명명, `m` = 미러 변형) |
| `Assets/Mei_Iaah/Assets/Garden Props` | 정원 소품 | `Hydrangea.fbx`, `NameStake.fbx`, `Pruner.fbx`, 데모 씬 포함 |
| `Assets/Mei_Iaah/Assets/Playground Low Poly` | 놀이터 로우폴리 | `SM_Alcove_01.fbx`, `T_Generic_colors.mat` (UE 스타일 `SM_` / `T_` / `M_` 접두어) |
| `Assets/Mei_Iaah/Assets/Ground` | 잔디 텍스처 | `Grass01_BigUV.png` 한 장 |
| `Assets/Mei_Iaah/Assets/SBS Space` | 우주 스카이박스 | `SBS Space 5.asset`, `Skybox_Space 5 Large.mat`. 번호가 있는 스카이박스 세트의 일부 |
| `Assets/Mei_Iaah/Assets/SpaceShuttle` | 우주왕복선 모델 | `SpaceShuttle_01.fbx`, `Ship_01_ColorMap / GlowMap / UVMap.png` |
| `Assets/Mei_Iaah/Assets/Camera/Digital Camera` | 디지털 카메라 모델 | `Digital Camera.fbx`, `Mini Tripod/`, 스튜디오 HDRI 동봉 (에셋 스토어 소품 팩 형식) |
| `Assets/Mei_Iaah/Assets/Belt` | 벨트 | `belt.fbx`, `belt_dark_BaseColor.jpg` |
| `Assets/Mei_Iaah/Assets/Lock` | 자물쇠 | `model/lock_LP.fbx`, Substance 형식 텍스처 세트 (`_LP` = low poly) |
| `Assets/Mei_Iaah/Assets/Lever` | 레버 텍스처 | `Lever_Switch_DefaultMaterial_*.png`. 메시는 `Puzzle/Prefabs/Lever Switch.fbx` |
| `Assets/Mei_Iaah/Assets/Bucket` | 양동이 | `Mesh/bucket.fbx`, 데모 씬 포함 |
| `Assets/Mei_Iaah/Assets/Claw` | Raptor Claw 모델 | `Raptor Claw.FBX`, `Raptor Claw_Texture.jpg` |
| `Assets/Mei_Iaah/Assets/Skeleton` | 고양이 골격 | `Feline_Skeleton_dec.OBJ` (`_dec` = decimated, 스캔 데이터 축소본으로 추정) |
| `Assets/Mei_Iaah/Assets/Skull` | 고양이 두개골 | `domestic cat (Felis catus)_437.03.obj`. 학명 + 표본 번호 형식이라 박물관·학술 3D 스캔 저장소(MorphoSource 등) 출처로 추정 |
| `Assets/Mei_Iaah/Assets/Footstep SFX` | 발소리 효과음 | `Floor_step0~20.wav`, `Forest_ground_running_loop.wav` 등 표면별 체계적 명명. 상용 발소리 팩으로 추정 |
| `Assets/Mei_Iaah/Aud_Vid/UseAud` | BGM, 효과음 31개 | 파일명이 외부 사이트·YouTube 다운로드 제목 형태. `Elevator Arrived on the Floor Sound Effect - UH Sound.wav`, `lever pull sound effect - DDosKey.mp3`는 채널명이 붙어 있음. `Floor_step1.wav`는 `Footstep SFX`에서 복사. **라이선스 근거가 전혀 없어 가장 위험한 항목. 개별 확인 필요** |
| `Assets/Mei_Iaah/Map/Models` | 1방 벽·가구 모듈 | `Wall_Door_01_Short.FBX`, `Plinth_Up.FBX`, `Wardrobe_01.FBX` (모듈러 룸 킷) |
| `Assets/Mei_Iaah/Map/Keypad` | 키패드 | `KeypadMeshUrp.fbx` + `KeypadMeshhStandard.fbx`, `Materials/Standard/`·`Urp/` 이중 세트, 예제 씬, `Fonts/Digits.TTF` (에셋 스토어 패키지 관례) |
| `Assets/Mei_Iaah/Map/key_lock`, `Puzzle/Prefabs/prf_lock_01.prefab`, `prf_v_key_03.prefab` | 열쇠·자물쇠 | `sm_key_01.fbx`, `sm_lock_01.fbx`, `m_key_01_m_s.png`, `prf_v_key_02.prefab`. 같은 `sm_` / `m_` / `prf_` 접두어 체계의 한 팩 |
| `Assets/Mei_Iaah/Map/Clock` | 시계 모델 + `Scripts/Clock.cs` | `Clock.FBX`, `Arrow.FBX`. 스크립트는 외부 샘플로 보임 |
| `Assets/Mei_Iaah/Pic` | UI·단서 이미지 | `KakaoTalk_20250723_172832715.png`, `Frame 162~164.png`, `Rectangle 55.png`는 카카오톡 전송·Figma 내보내기 파일명 (팀 제작). `France.jpg`, `Diary.jpg`, `Diary Pic.jpg`, `Safe.jpg`는 촬영자·출처 `[TODO: 출처 확인]` |
| `Assets/UIBlur` | UI 블러 셰이더 | `UIBlur.shader`, `UIBlurMat.mat`. 2026-05-04 커밋에서 추가. 튜토리얼 파생 가능성 |

## 기타 (서드파티 아님 또는 Unity 기본)

- `Assets/Mei_Iaah/Assets/Mansion`: 자체 씬 폴더 (`Scenes/SampleScene.unity`, 라이팅 설정). 외부 에셋 아님.
- `Assets/Mei_Iaah/Puzzle/Prefabs`: 위 외부 모델을 참조하는 자체 프리팹. `RMB_28.prefab`만 이름 형식상 외부 출처 가능성 `[TODO: 출처 확인]`.
- `Assets/TextMesh Pro`: Unity 공식 패키지 리소스. `Sprites/EmojiOne Attribution.txt` 참고.
- `Assets/TutorialInfo`, `Assets/Readme.asset`: Unity URP 템플릿 기본 파일.

## 요약

- 라이선스 조항까지 확인된 에셋: 3개 (Dustyroom SFX, BenjaTheMaker Rockets, Noto Sans KR)
- 제작자는 확인됐으나 라이선스 조항이 없는 에셋: 4개 (ithappy 고양이·개, Saturn Entertainment Blood, Yughues 머티리얼 2종)
- 문서는 있으나 제작자가 불명확한 에셋: 4개 (_MW Skybox, Morgue Room, polygonTrees, Vintage Living Room)
- 플랫폼(Sketchfab)만 확인된 에셋: 8개
- 아무 단서가 없는 에셋 폴더: 23개
- 공개 전 최우선 확인 대상: `Aud_Vid/UseAud` 사운드 31개, Sketchfab 모델 8개, ithappy 스크립트 재배포 가능 여부
