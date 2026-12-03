# 홀로그램 스킬 프레임

설치 경로: `C:/suds/UI Love Game/Assets/_Members/LYG/UI/HologramSkillFrame`

이 프로젝트에는 `Assets/Members` 대신 `Assets/_Members`가 있어 실제 경로를 사용했습니다.

## 추가

1. 기존 Canvas를 선택합니다.
2. `GameObject > UI > LYG > Hologram Skill Frames`를 실행합니다.
3. 또는 `Prefabs/HologramSkillFrames.prefab`을 Canvas 아래로 드래그합니다.
4. 기본 위치는 부모 우하단에서 왼쪽 32, 위쪽 32입니다. RectTransform에서 조절합니다.

프레임은 uGUI Image 두 개이며 HologramSkillHUD가 현재 플레이어의 Q/E 스킬에 연결합니다.
HUD의 Skill Module을 지정하지 않으면 기존 PlayerManager.Player.Skill을 사용합니다.
지정된 프리팹에는 두 슬롯 참조가 연결되어 있어 Canvas에 추가하면 됩니다.
Q/E 아이콘 변경은 기존 SkillUIChange.SetSlot이 담당합니다. 홀로그램 HUD는 쿨타임과 꺼짐·켜짐만 관리합니다.
Source Image는 None, Image Type은 Simple로 유지합니다. 스프라이트 아틀라스 UV를 사용하는 셰이더가 아닙니다.
장식 UI이므로 Raycast Target은 꺼져 있습니다.

## 색상과 모양

`Materials/SkillFrame_Teal.mat` 또는 `Materials/SkillFrame_Lavender.mat`을 선택합니다.

| Inspector 항목 | 조절 대상 |
|---|---|
| Frame Color | 본체 테두리와 상단 선 장식의 색상·알파 |
| Panel Color / Opacity | 내부 면의 색상·알파 |
| Scanline Color / Opacity | 가로 스캔라인의 색상·알파 |
| Base Fill / Opacity | 받침대와 중앙 연결부의 색상·알파 |
| Base Edge Color | 받침대 테두리의 색상·알파 |
| Frame Width | 본체 테두리 두께, 화면 픽셀 기준 |
| Base Width (screen pixels) | 받침대 선 두께 |
| Scanline Count | 가로선 개수. 0이면 숨김 |
| Scanline Width | 가로선 두께 |
| Base Length | 받침대 가로 길이 |
| Base Height | 받침대 세로 두께 |
| Neck Height / Neck Width | 중앙 연결부 높이·폭 |
| Overall Opacity | 전체 투명도 |
| Panel Top Color / Opacity | 그라데이션 위쪽 색상·알파 |
| Panel Bottom Color / Opacity | 그라데이션 아래쪽 색상·알파 |
| Gradient Falloff | 밝은 아래쪽 영역의 집중 정도 |
| Base Charge Color / Opacity | 받침대 충전색·알파 |

Image의 Color는 전체 색상에 곱해지는 틴트입니다. 세부 색상은 머티리얼에서 조절합니다.
같은 머티리얼을 사용하는 모든 프레임에 변경이 적용됩니다.
프레임마다 독립적으로 꾸미려면 머티리얼을 복제(Ctrl+D)하고 해당 Image의 Material에 할당합니다.

## 파일 구성

- `HologramSkillFrame.shader`: 텍스처 없이 본체·스캔라인·받침대를 그리는 uGUI 셰이더.
- `Materials/SkillFrame_Teal.mat`: 청록색 기본 설정.
- `Materials/SkillFrame_Lavender.mat`: 보라색 기본 설정.
- `Prefabs/HologramSkillFrames.prefab`: 우하단 앵커, 두 슬롯 배치.
- `Editor/HologramSkillFrameFactory.cs`: 추가 메뉴와 누락된 에셋 생성. 기존 머티리얼/프리팹을 덮어쓰지 않음.
- `Runtime/HologramSkillHUD.cs`: 실제 Q/E 스킬 상태와 슬롯 연결. 교체 시 이전 구독 해제 및 현재 상태 반영.
- `Runtime/HologramSkillSlot.cs`: 슬롯별 TV 전환 상태, 독립 머티리얼 소유 및 해제.

에셋 생성 메뉴는 기존 프리팹의 배치와 머티리얼을 보존하면서 새 슬롯/HUD 컴포넌트와 참조를 추가합니다.

기본 Canvas 기준 해상도는 메뉴가 새 Canvas를 만들 때만 1920x1080으로 설정됩니다.
기존 Canvas의 해상도·스케일 설정은 변경하지 않습니다.
슬롯마다 활성화 시 머티리얼 하나를 복제하여 독립적으로 제어하고, 비활성화 시 원본을 복구하며 복제본을 해제합니다.
Stencil Mask와 RectMask2D용 클리핑 코드를 포함합니다. 중첩 마스크 조합은 별도 검증하지 않았습니다.

## TV 전환과 쿨타임

- 실제 SkillActionSO.Execute에서 쿨타임이 설정되면 SkillUsed 이벤트를 받아 TV 꺼짐을 시작합니다.
- 위쪽 홀로그램이 받침대 바로 위로 내려앉아 가로선이 된 뒤, 하단 투사 지점으로 줄어 사라집니다. 받침대는 유지됩니다.
- 받침대는 `Clamp01(1 - NormalizedCooldown)`으로 왼쪽에서 오른쪽으로 차오릅니다.
- 기존 OnUpdate에서 쿨타임이 0이 되는 순간 CooldownCompleted를 한 번 알립니다.
- 받침대 바로 위의 투사 지점에서 가로선이 펼쳐지고 위로 솟아오르며 다시 켜집니다.
- 스킬 교체/재활성화 시에는 해당 스킬의 현재 상태를 즉시 반영합니다.
- 0초 또는 꺼짐보다 짧은 쿨타임은 꺼짐을 마친 뒤 켜짐을 이어서 재생합니다.
- TV 전환은 unscaledDeltaTime, 실제 충전은 기존 스킬의 deltaTime 쿨타임을 따릅니다.

각 슬롯 컴포넌트의 Shutdown Duration(기본 0.18초), Startup Duration(기본 0.26초)을 조절할 수 있습니다.
별도 아이콘/문자를 연결하려면 그 내용물만 담은 CanvasGroup을 Hologram Content에 지정합니다.
그룹을 원하는 원래 위치에 배치하면 슬롯이 셰이더와 같은 하단 투사 지점을 기준으로 위치와 크기를 변환합니다. 프레임/받침대 본체를 이 그룹에 넣지 않습니다.
Hologram Height/Width/Opacity, TV Flash, Base Charge는 재생 중 슬롯 컴포넌트가 제어합니다.

## 검증

- Unity 6000.3.24f1 / URP 17.3 / uGUI 2.0 환경에서 임포트.
- C# 컴파일 성공, 셰이더 supported=true, 셰이더 컴파일 메시지 없음.
- 실제 Unity 미리보기 씬에서 원래 크기와 1.8배 크기로 렌더링하고 이미지 확인.
- 기존 SkillActionSO에는 SkillUsed와 CooldownCompleted 이벤트만 추가했으며 쿨타임 계산은 유지했습니다.
- 씬은 수정/저장하지 않았습니다. 미저장 씬의 기존 변경을 유지했습니다.
- Play Mode에서 실제 PlayerSkillModule/SkillSetSO/SkillActionSO와 부작용 없는 임시 스킬을 연결해 10개 검증을 통과했습니다.
- 검증: 프레임 진행, 초기 상태/독립 머티리얼, 시간 정지 중 TV 꺼짐, 실제 쿨타임 충전, 재입력 거절,
  완료 시 1회 켜짐, 스킬 교체/구독 해제, 비활성화 자원 정리/재연결, 짧은 쿨타임, 0초 쿨타임.
- 기존 피격 이펙트의 timeScale 변경을 시간 정지 검증 중에만 분리하고 원래 활성 상태로 복구했습니다.
- 실제 Unity 렌더 84프레임을 캡처해 skill-tv-cooldown-bottom.gif로 만들었습니다.
- 기존 PlayerSettingQEffectAction.cs의 CS4014 경고 5개는 수정하지 않았습니다.
- 참고한 설치 문서: uGUI `UICanvas.md`, `UIBasicLayout.md`.

## 스킬 아이콘 연결

프리팹의 각 프레임 아래 HologramContent/SkillIcon이 생성되어 슬롯에 연결되어 있습니다.
표시할 스프라이트와 Image 상태는 기존 SkillUIChange 및 원래 UI 코드가 관리합니다.
SkillIcon의 RectTransform으로 위치와 크기를 조절하며, 비율은 유지합니다.
아이콘은 HologramContent와 함께 받침대 위 기준점으로 접히고 펼쳐집니다.
기존 SkillUIChange 스크립트는 수정하지 않았습니다. 아이콘은 원래 SkillUIChange의 slot1/slot2 참조로 관리합니다.
Play Mode에서 기존 10개와 아이콘 표시/꺼짐/켜짐/교체 및 빈 아이콘 처리를 포함해 14개 검증을 통과했습니다.

## 아이콘 교체 노이즈

스프라이트 변경 담당은 기존 `SkillUIChange.SetSlot()`입니다. 해당 파일은 수정하지 않았습니다.
`HologramSkillHUD`와 `HologramSkillSlot`의 스프라이트 교체 코드는 제거했습니다.
`HologramIconGlitch`는 같은 Image의 렌더링용 스프라이트가 바뀌었는지 감지하여 노이즈만 재생합니다.
스프라이트 대입, 지연 교체, 교체 예약, Image.enabled 변경은 하지 않습니다.
초기 화면에는 효과를 재생하지 않습니다. 연속 변경 후에도 기존 UI가 정한 아이콘을 덮어쓰지 않습니다.

현재 씬의 `SkillUIChange`가 참조하는 다음 Image 두 개에 효과를 연결했습니다.
- Canvas/SkillSlot/QSkill/c/Icon
- Canvas/SkillSlot/ESkill/c/Icon

Glitch Duration(기본 0.24초), Glitch Strength를 조절할 수 있습니다.
Materials/SkillIconGlitch.mat에서 가로 줄 수, 어긋남, 노이즈, 색 분리를 조절합니다.
다른 Image에도 HologramIconGlitch와 이 머티리얼을 연결하면 기존 스크립트의 변경에 맞춰 효과를 재생합니다.
실제 SkillUIChange와 실제 스킬 교체 이벤트를 사용한 6개 검증을 통과했습니다.
씬 연결은 Undo 가능한 미저장 변경으로 유지했습니다. 씬은 저장하지 않았습니다.
## 연결부 하강·상승

꺼짐 순서: 홀로그램 좌우 축소 및 소멸 → 연결부가 받침대 안으로 하강 → 받침대 충전.
켜짐 순서: 충전 완료 → 연결부 상승 완료 → 홀로그램 등장.
각 HologramSkillSlot의 Connector Duration(기본 0.12초)으로 연결부 이동 시간을 조절합니다.
짧은/0초 쿨타임도 하강·상승 순서를 지키며, 상승 중 재사용하면 현재 높이에서 다시 하강합니다.
셰이더 Connector Extension은 슬롯 컴포넌트가 제어합니다. 받침대의 모양과 충전 영역은 고정됩니다.
Play Mode 단계 및 실제 프레임 순서 검증 8개를 통과했고 실제 Unity 렌더링으로 숨김 상태를 확인했습니다.

## 세로선 이동 전환

꺼짐: 좌우 축소 → 세로선 유지 → 선이 받침대 쪽으로 빠르게 하강 → 연결부 하강.
켜짐: 연결부 상승 → 세로선 상승 → 좌우 펼침.
각 슬롯의 Line Travel Duration(기본 0.08초)으로 선의 하강·상승 시간을 조절합니다.
선은 받침대 아래로 그려지지 않으며 내려가면 완전히 숨습니다. 이동 중 아이콘은 숨고 펼칠 때 다시 나타납니다.
0초 쿨타임, 하강 중 쿨타임 완료, 상승 중 재사용, 실제 프레임 순서를 포함한 9개 검증을 통과했습니다.
