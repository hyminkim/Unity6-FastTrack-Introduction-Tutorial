# 2DShootingTutorial
## 출처
https://wikidocs.net/book/19601
초코글쟁님의 Fast Track 빠르게 익히는 Unity 6: 입문편
마지막 챕터 통합 실습
## 06.24
### 매니저 설정
#### 시스템 매니저
- gamemanager : 게임 상태 관리
- uimanager : ui의 출력과 상태 별 on off 관리
#### 로직 매니저
- scoremanager : 점수 계산 + playing 상태에서 점수 출력
	코드 효율 상 여기에 ui 출력도 일부 배치
- playercontroller : 플레이어 조작, 충돌
- enemyspawner : 적군 주기적으로 자동 생성

### 시스템/UI (게임 상태 별로 만듬)
Title : 타이틀 시작 버튼, 타이틀 텍스트
Playing : 게임 중 점수 텍스트
gameover : 게임오버 텍스트, 최종 점수 텍스트

### 액션/이펙트
UI 오브젝트와 배경 같은 부모로 둬서 gamemanager에서 on off

## 06.26 추가 사항

Mcp for unity 추가해서 claude code 연결

배경은 uimanager에 background 헤더 추가해서 backgroundcanvas 단위로 관리
각 게임 상태에 맞는 Sprite로 변경하는 느낌
크기는 앵커 strech 전부 늘려서 화면에 꽉 차게 설정

scriptableobject 형태로 몬스터를 관리

## 06.27 추가 사항

총알 로직 추가
다른 물체랑 똑같이 kinematic으로 만들고 trigger로만 이벤트 관리
충돌 시 getdamage는 enemy.cs에서 진행하므로 spawner에서 enemy에게 
scoremanager 주소 전달해서 addscore 실행되도록 함

## 06.29 추가 사항

체력바 추가

스테이지 진행 시간에 비례하여 적 생성 주기 감소와 이동 속도 증가 로직 추가
gamemanager에 스테이지 진행 시간 체크 변수 추가
enemyspawner.cs에 최대 배속 변수와 각 배속 변수 계산 로직 추가

점수가 4자리가 되면 텍스트가 안보이는 버그 수정. 그냥 텍스트 바의 크기를 늘림

## 06.30 추가 사항

화면 밖으로 안나가게 임시로 차단막 설치

soundmanager 추가
사망 sfx, 배경 bgm, 음악 중지 정도 가능

여러 코드에서 scoremanager를 호출하기 때문에 싱글톤으로 변경
