인트로 구성 (SUMMON 마지막까지, C# 수정 없음)

GameScene 또는 DialogueContentPreview 씬에서 Play 후 Q로 시작.
Q: INTRO_START = GAME_CRISIS (PROLOGUE 전체는 시작 흐름에서 제외)
수락: INTRO_ACCEPT = HELP_ACCEPT + SUMMON
거절: INTRO_REFUSE = HELP_REFUSE 후 종료
W/E: 수락/거절 이후 구간만 각각 직접 테스트.

잠들 때 방 -> 검정, 눈뜰 때 검정 -> 숲으로 기존 changeScene 기능을 사용해 전환.
숲에서 정체불명 화자가 처음 말을 걸 때 설정쨩 이미지 등장. 이름을 밝힌 뒤 파란 설정쨩 이름표로 표시.
Player/NARRATOR는 자기 이미지 없이 기존 인물을 유지. 같은 화자의 일반 대사마다 BackFade를 실행하지 않음.
INTRO의 첫 줄만 캐릭터 10 + 표정 Maintain으로 이전 테스트에서 남은 인물을 정리하고 인물 생성 없이 시작.
각 분기 마지막 대사는 클릭할 때까지 유지하고, 빈 종료 제어행에서 닫음.

UI_SETTING: 기존에 가져온 02.Sprites/settingchan.png의 큰 settingchan_0 Sprite를 모든 감정에 연결.
원본 PNG와 Sprite 분할, 기존 개별 CSV는 변경하지 않음. 합친 CSV는 각 폴더의 00_Intro에 추가.

현재는 대사 종료까지의 구성이다. 실제 튜토리얼 조작 씬 이동/입력 활성화는 추가하지 않음.
기존 TextPrinter에는 본문의 <Player>를 저장된 이름으로 바꾸는 처리가 없어 원문 자리표시자를 유지함.
이름표는 사용자가 수정한 기존 DialogueManager의 저장 이름 표시 코드를 그대로 사용함.

설정쨩 중앙 배치 / 배경 페이드 (C# 수정 없음)
캐릭터 18은 완전 투명한 DummyLeft. 설정쨩 등장 행은 characters=18|12, emotions=Smile|Smile로 호출.
더미가 왼쪽 슬롯을 차지하고 설정쨩이 중앙 슬롯으로 입장하며, 이후 설정쨩 대사에도 더미를 유지함.
GameScene과 완성형 대화 프리팹의 렌더 순서: 배경 -1, BackgroundFadeCanvas 0, 캐릭터 1, 대화창 3, 선택지 4.
기존 Fade 호출은 유지하되 검은 이미지가 배경만 덮으므로 캐릭터/대화창은 함께 어두워지지 않음.
페이드 시간과 ChangeBackground의 대기 시간은 기존 코드 그대로임.

시작 전체 화면 페이드 (C# 수정 없음)
StartupFullFadeCanvas가 시작부터 화면 전체를 검정으로 가린다.
기존 StartDialogue 준비 시간 2.75초 동안 유지한 뒤 0.75초에 걸쳐 투명해짐.
기존 대사 출력은 StartDialogue의 FadeOut 완료 뒤에 시작하므로, 화면이 밝아진 다음 첫 대사가 출력됨.
StartupFullFade는 한 번만 재생하고 투명 상태를 유지. 이후 숲 등 배경 전환은 기존 배경 전용 페이드 유지.
시작 대기/페이드 시간을 코드에서 바꾸면 StartupFullFade.anim의 2.75/3.5초 키도 함께 맞출 것.
