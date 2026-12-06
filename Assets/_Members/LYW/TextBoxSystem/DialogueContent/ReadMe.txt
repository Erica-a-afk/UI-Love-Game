대사/배경 추가 (기존 C# 수정 없음)

ReadyCSV: 현재 TextDataMap으로 읽을 수 있게 변환한 대사 116개.
OriginalCSV: 제공한 CSV 원본 복사본. 비교/향후 작업용이며 현 파서에 바로 넣으면 안 됨.
Backgrounds: 제공한 배경 PNG 9개. 원본 이미지 변경 없음.
Tanks: 모든 캐릭터의 그림은 Yachiyo_UI, 대화창은 TallkBox 3. 표시 이름은 원본 역할별로 유지.
Prefabs/Dialogs: 대사별 CSV, 배경을 이미 지정한 프리팹 116개.
Preview/DialogueContentPreview.unity: 새 확인용 씬. 기존 GameScene과 기존 프리팹은 변경하지 않음.

사용:
1. Preview 씬을 열고 Play -> Q: GAME_CRISIS, W: HELP_ACCEPT, E: HELP_REFUSE.
2. 다른 대사는 씬의 GAME_CRISIS 오브젝트를 제거하고 Prefabs/Dialogs 안의 원하는 프리팹 하나를 배치.
3. Q로 해당 대사 재생. _A/_B 파일이 있는 경우 W/E로 각각 따로 재생 가능.
4. 프리팹 안에 EventSystem이 포함되어 있음. 기존 씬에 사용 시 EventSystem은 하나만 남길 것.
5. 직접 호출할 때는 해당 프리팹의 Texter와 ReadyCSV를 기존 CsvDataReader 방식으로 사용.
6. 대화가 끝난 뒤 재생할 것. 대화 도중 Q/W/E 재호출 및 연타 문제는 기존 코드 동작 그대로임.

변환:
- enum 선언 추가 없이 기존 Enum.Parse/CsvHelper가 허용하는 숫자 ID를 CSV와 SO 목록 양쪽에 등록.
  Inspector의 enum 항목이 숫자로 보일 수 있음. ID 표는 ImportManifest.json 참조.
- None 캐릭터는 원래 독백 처리 유지. NARRATOR는 빈 이름의 CharacterSO로 연결.
- Default/Surprised/Shy는 임시 Smile. 모두 같은 Yachiyo 이미지이므로 표정별 새 그림은 없음.
- Player의 Maintain은 Smile로 바꿔 기존 SetCharacter의 조기 return 때문에 첫 등장이 누락되지 않게 함.
- 선택 대사 13개는 isSelect TRUE, isEnd FALSE. 두 선택지와 두 응답은 원문 그대로.
- 세 번째 데이터 칸은 빈 값으로 패딩하고 프리팹의 Select3/Text3을 비활성화. 선택 버튼 배열 3칸은 유지.
- _END가 있으면 선택 결과 뒤 공통 마무리 대사를 이어붙임. GAME_CRISIS는 응답 후 다음 클릭으로 종료.
- GAME_CRISIS 선택 응답은 원래의 짧은 응답만 재생함. HELP_ACCEPT/HELP_REFUSE 전체 파일 자동 분기는 기존 시스템에 없음.
- 각 CSV는 배경이 하나뿐이므로 프리팹의 Image에 해당 배경을 미리 지정. changeScene FALSE는 유지.
  CSV만 다른 프리팹에 갈아 끼우면 배경은 자동 변경되지 않으므로 해당 배경도 지정해야 함.
- <Player> 같은 플레이어 이름 치환, 호감도 증감, CSV 간 자동 진행/스토리 분기는 추가하지 않음.

검증: 실제 기존 Structs.cs + TextDataMap.cs를 외부 .NET 검사기로 참조하여 116개를 CsvHelper로 읽어 검사.
프로젝트에 검사 코드/C# 파일을 추가하지 않았음. Unity Editor 재생 검증은 별도 필요.
