선택 이벤트 사용법 (CSV 하나당 선택지 한 묶음)

1. GameScene의 TalkBox를 선택하고 Texter 컴포넌트의 Choice Events를 펼친다.
2. 목록 항목 하나는 현재 CSV + 버튼 번호 한 개의 실행 내용을 뜻한다.
3. Csv에는 현재 재생할 파일을, Button Index에는 첫 번째 0 / 두 번째 1을 넣는다.
4. Next Csv에는 이어서 재생할 CSV를 넣는다. 없으면 비워둔다.
5. On Selected에는 버튼 On Click처럼 호출할 함수를 연결한다.

이미 등록한 예:
GAME_CRISIS / 0 -> HELP_ACCEPT
GAME_CRISIS / 1 -> HELP_REFUSE
GameScene은 UITexts 파일, Preview 프리팹은 ReadyCSV 파일을 사용한다.
이름이 같아도 다른 CSV 에셋이면 다른 파일로 취급하므로 실제 재생하는 파일을 연결할 것.

실행 순서:
선택 버튼 닫기 -> On Selected 한 번 실행 -> Next Csv가 있으면 현재 대화 종료 후 다음 CSV 첫 줄부터 재생.
Next Csv가 없으면 기존 selectionText 응답과 나머지 대사를 계속 재생.
같은 Csv/버튼 번호는 목록에 한 번만 등록. 처음 찾은 설정 하나만 실행한다.

직접 재생할 때: texter.StartDialogue(csv).Forget();
이제 Texter가 CSV를 직접 읽고 현재 파일을 기억한다. 테스트 코드의 Q/W/E도 이 방식으로 변경했다.
대화가 진행 중일 때 재생 요청은 무시한다. 배경은 새 CSV의 첫 행 설정으로 바꾼다.
