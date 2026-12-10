# FM27 플레이 루프와 동반자 참견 지점 (리서치 노트)

- 작성일: 2026-11-12. 웹 조사 5갈래(게임 루프, 경기일, 경기 사이 관리, 플레이어 습관, 기존 도구·AI 동반자)를 합쳤다.
- 표기: [공식] footballmanager.com, [매체] 리뷰·기사, [커뮤니티] 포럼·가이드, [구버전] FM24 이전. "스니펫"은 검색 요약만 본 것(원문 403 등).
- 한계: FM27은 2026-11-10 출시라 FM27 근거 대부분이 출시 전 개발 빌드 기사다. 출시 후 리뷰는 스니펫 수준. Reddit·Steam FM27 토론은 직접 읽지 못했다.
- 같은 폴더의 [`fm-game-systems.md`](fm-game-systems.md)(시스템별 필드), [`fm-advice-playbook.md`](fm-advice-playbook.md)(상황별 조언)와 함께 읽는다. 이 문서는 "언제, 무엇을 보고 끼어드나"에 집중한다.

## 1. 이 게임은 무엇인가

- 플레이어는 클럽 감독이다. 선수를 직접 조작하지 않는다. 라인업, 전술, 훈련, 이적, 선수 관리, 미디어 대응을 결정하고, 경기는 매치 엔진이 시뮬레이션한다.
- 하나의 세이브(커리어)를 여러 시즌 이어 간다. 오래 하는 플레이어가 많다. FM21 커뮤니티 글: 약 210시간에 3시즌, 한 사용자는 세 팀에 약 1,200시간 [구버전, 커뮤니티]([fmscout](https://www.fmscout.com/q-22593-How-long-a-season-usually-takes-for-you-in-real-time.html)). FM26/27의 세션 길이·시즌 수 통계는 찾지 못했다.
- 세이브의 재미는 이야기에서 나온다. 스트리머 Zealand는 작은 클럽을 키우는 세이브를 주로 하고 "세이브 자체가 흥미로워야 한다"고 말한다 [매체, 2021]([sportsuntold](https://sportsuntold.substack.com/p/new-waters-for-the-virtual-beautiful)). 유스 전용, 하부리그 재건, 저니맨 같은 도전 세이브 전통이 있다 [커뮤니티]([FM Scout 도전 목록](https://www.fmscout.com/a-challenge-index-test.html)).
- 기억에 남는 순간: 유망주가 크는 것, 언더독의 챔피언스리그 우승, 핵심 선수 매각 후의 대패, 데드라인 데이, 경질 [커뮤니티·공식 기사]([footballmanager.com/node/169](https://footballmanager.com/node/169), [arnoldfurious](https://arnoldfurious.com/?p=6315)).

## 2. 시간이 흐르는 방식

### 2.1 Continue 루프 (경기 사이)

- 사용자는 Continue를 눌러 시간을 진행한다. FM27의 Continue Flow는 게임이 멈추는 빈도를 정한다. 프리셋은 Streamlined, Balanced, Comprehensive, Custom이고, 모든 메시지를 거칠지 안 읽은 것만 거칠지 고른다. 세이브 중간에도 바꿀 수 있다 [공식]([deeper world](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world)).
- Continue는 FM27에서 뉴스 피드가 아니라 다른 화면으로 데려갈 수도 있다 [공식](같은 페이지).
- 회의나 경기 결정은 Continue 타임아웃 중에도 게임을 멈춘다 [커뮤니티, 스니펫]([fmscout](https://www.fmscout.com/q-22593-How-long-a-season-usually-takes-for-you-in-real-time.html)).
- Continue 한 번에 며칠이 지나는지, 시즌당 경기 수, 시즌 주 수는 출처를 찾지 못했다. 프로브로 측정한다(§6).
- 메시지 허브는 Portal이다. FM26에서 Home과 Inbox를 합쳤고, 필터는 All, New, Tasks, Unread [공식]([FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface)). FM27 메시지는 주제별 색으로 나뉘고, 뉴스와 스카우트 리포트가 메시지 안에 들어가며, 이적 제안을 메시지 안에서 처리한다 [공식]([FM27 UI](https://www.footballmanager.com/fm27/features/fm27-clearer-interface-smoother-navigation)).
- 플레이어가 시간을 많이 쓰는 곳: 메일, 스카우팅, 계약, 스태프, 선수·훈련 확인. 첫 시즌이 특히 느리다 [구버전, 커뮤니티](같은 fmscout 글). 정량적 시간 배분은 찾지 못했다.

### 2.2 시즌 달력

| 시기 | 무슨 일 | 근거 |
|---|---|---|
| 프리시즌 | 친선경기, 컨디션 회복, 선수단 정비 | [구버전, 공식](https://www.footballmanager.com/de/node/494) |
| 이적 기간 (여름·겨울) | 영입·매각, 에이전트 제안이 기간 내내 Recruitment에 표시되고 마감 직전 늘어난다. Deadline Day가 FM27에 복귀 | [공식](https://www.footballmanager.com/node/1101) |
| 시즌 중 | 리그·컵 경기, Cup Draw가 대화형으로 복귀 | [공식](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| 매월 | 재정, 임대 선수 성적, 이사회·팬 평가 월간 보고 | [공식](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 연 1회 | 유스 인테이크(계약 제안 결정) | [공식, FM26](https://www.footballmanager.com/the-dugout/developing-and-maximising-your-youth-intakes-fm26) |
| 시즌 막판·종료 | 강등권·최종전 뉴스, 시즌 어워드 | [공식](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| A매치 휴식기 | FM26/27 동작은 찾지 못함 | - |

## 3. 경기일

순서(FM27 정확한 순서는 미확인; FM26·구버전 근거로 재구성):

1. **경기 전**: 상대 리포트, Data Hub의 사전 핵심 발견 메시지 [공식](https://www.footballmanager.com/node/1120), 라인업과 전술, 상대 맞춤 지시. FM26부터 경기 전 덕아웃 조언이 xG·xA를 반영한다 [공식, FM26](https://www.footballmanager.com/features/where-storytelling-evolves-fm26s-match-day-experience).
2. **경기 전 팀토크**: 화면이 있다 [매체, 스니펫](https://www.thesixthaxis.com/?p=467032). FM26에서 제스처·톤이 사라지고 텍스트 응답이 됐다는 보고 [커뮤니티·매체, 스니펫]. FM27 팀토크 체계는 미확인.
3. **경기**: 하이라이트로 본다. FM26 동적 하이라이트는 큰 경기에서 더 많이 보여주고, 하이라이트 사이에 2D 경기 개요 화면이 있다 [공식, FM26]. 많은 플레이어가 하이라이트만 보고 실시간으로 보지 않는다 [구버전, 커뮤니티]. FM27은 경기 후 바로 지난 경기를 다시 볼 수 있다 [공식].
4. **경기 중 결정**:
   - Tactical Tweaks: 전술 화면 없이 덕아웃에서 팀·선수 단위 조정. 개수 제한 없음, 서로 모순 가능, 스태프가 언제 켜고 끌지 조언 [공식](https://www.footballmanager.com/node/1108).
   - Shouts: FM26 출시 때 빠졌다가 돌아왔고, FM27에서 정신 상태에 영향을 주도록 재설계. 덕아웃 피드와 스쿼드 바로 반응을 보여준다 [공식](https://www.footballmanager.com/node/1108).
   - 교체: FM27 스태미나가 후반 컨디션 하락에 더 크게 작용해 교체가 중요해졌다 [공식](https://www.footballmanager.com/node/1108).
   - 어시스턴트 제안 예: "편하게 이기고 있으면 템포를 낮추라" [공식, FM26].
   - 통계: 히트맵·액션 존 복귀, xG/xA 소수점 확장, 패스 Short/Medium/Long 분리 [공식, FM27 2D]. 모멘텀 그래프 [매체, FM26].
5. **하프타임**: 하프타임 리포트와 팀토크. 하프타임 교체는 즉시 적용 [매체](https://www.passion4fm.com/?p=20411).
6. **풀타임**: 팀토크, 경기 후 리포트, Data Hub의 경기 후 인사이트와 패스 맵 [공식](https://www.footballmanager.com/node/1108).
7. **기자회견**: 직접 하거나 위임. 반복적이라 많은 플레이어가 위임하거나 같은 답을 고른다 [커뮤니티·매체](https://www.operationsports.com/which-responsibilities-you-should-and-shouldnt-delegate-in-football-manager-26). FM27에서도 인터뷰는 바뀐 게 적다는 초기 리뷰 [매체](https://ingenuityfantasy.com/?p=11624).

## 4. 경기 사이 결정과 빈도

| 영역 | 결정 | 빈도 | 무엇이 알려주나 | 무시하면 |
|---|---|---|---|---|
| 로테이션 | 휴식할 선수, 60~70분 교체 | 경기마다, 연전 때 매주 | Medical Centre의 피로·부상 위험, 최근 14일 출전 부하 | 피로한 선수 부상. 초록 하트도 피로를 숨길 수 있다 [커뮤니티](https://sortitoutsi.net/content/74657/fm26-guide-mastering-squad-rotation) |
| 훈련 | 주간 일정, 강도, 개인 슬롯 | 한 번 설정, 주·월 조정 | 훈련 화면, 스태프 보고 | 피로 누적, 성장 정체 [커뮤니티](https://www.fmscout.com/a-fm26-training-guide-and-schedules-by-jonasmorais.html) |
| 부상 | 위험 선수 휴식 | 매주, 막판 경쟁 전 | Medical Centre [공식, 스니펫](https://www.footballmanager.com/node/1067) | 중요한 때 핵심 선수 부상 |
| 사기·약속 | 약속 지키기, 출전 불만 대응 | 수시(메시지로 도착) | 선수 메시지, Dynamics 화면 | 불만, 경기력 저하. 스타는 몇 번 벤치에 앉히면 바로 불만 [매체](https://vaporlens.app/app/3551340/football_manager_26) |
| 계약 | 재계약, 사전 계약 | 기간마다, 만료 6개월 전 | 만료 메시지 | 자유 이적 유출 [공식, FM26](https://www.footballmanager.com/the-dugout/10-tips-successful-mid-season-transfer-window-fm26). FM27: 어린 선수가 출전 시간을 따진다 [공식](https://www.footballmanager.com/node/1101) |
| 이적 | 목표 선정, 제안 수락·거절, 임대 | 이적 기간마다 + 데드라인 데이 | Recruitment 허브, DoF 추천 | 패닉 바이, 헐값 놓침 [커뮤니티](https://www.fmscout.com/a-fm26-recruitment-revamp.html) |
| 유스 | 인테이크 계약 | 연 1회 | 인테이크 메시지, 유스 책임자 보고 | 재능 유출 |
| 스태프 | 채용, 위임 | 변동 시 | Staff > Responsibilities | 맞지 않는 미디어 대응 [구버전] |
| 이사회·재정 | 비전, 예산 요청 | 시즌 초, 월간, 결과 후 | 이사회 메시지, 기대치 화면 | 경질 위험 [커뮤니티](https://sortitoutsi.net/content/76097/fm26-club-philosophy-guide). FM27 Squad Cost Ratio 규칙 [공식] |
| 미디어 | 참석·위임, 답변 | 경기·사건마다 | 기자회견 팝업 | 이사회·선수·언론 반응 변화 |

- 흔히 위임: 기자회견, 스카우팅·이적 실무(DoF), 미디어. 플레이어가 가장 신경 쓰는 것은 로테이션·피로·부상, 이적·데드라인 데이, 사기·약속으로 보인다(가이드 분량에서 추론, 설문 아님).

## 5. 동반자 설계에 주는 시사점

### 5.1 이미 있는 것과 겹치지 않기

- 게임 안에 조언자가 많다: 어시스턴트의 팀 미팅 제안·팀토크 추천·경기 중 제안 [구버전](https://www.fmscout.com/a-fm19-assistant-manager-hints-and-tips.html), 리크루트 회의 [구버전](https://www.passion4fm.com/football-manager-staff-responsibilities-backroom-advices-explained/), Data Hub [구버전, 공식 매뉴얼 스니펫], FM27 덕아웃의 트윅 조언 [공식]. 동반자가 같은 말을 되풀이하면 소음이다. 동반자의 몫은 **스태프가 하지 않는 것**: 감정과 이야기(같이 기뻐하고 아쉬워하기), 세이브의 맥락 기억(지난 시즌, 약속, 사용자 습관), 사용자의 결정에 대한 의견.
- 기존 FM 도구(FM Dossier, Genie Scout, FMRTE)는 세이브를 읽어 선수를 분석하는 도구다. 경기 중에 먼저 말을 거는 FM 동반자는 출처를 찾지 못했다 [조사 결과].

### 5.2 언제 말하나

- 일반 AI 게임 동반자(Microsoft Gaming Copilot, G-Assist)는 대부분 사용자가 불러야 답한다. Copilot은 능동 코칭을 향후 과제로 둔다 [공식](https://news.xbox.com/en-us/2025/09/18/gaming-copilot-xbox-pc-mobile/). 플레이어 불만: 청하지 않은 힌트가 재미를 망침, 이미 해결한 뒤 힌트, 끄기 스위치 요구 [매체](https://80.lv/articles/players-complain-that-god-of-war-ragnar-k-companions-solve-puzzles-for-them/).
- 따라서 원칙:
  1. **결정 직전, 게임이 멈춘 때**에 말한다(팀토크 화면, 하프타임, 기자회견, 이적 제안, 경기 전). 사용자가 다음 행동을 고르는 순간이다.
  2. **감정이 큰 순간**에는 짧게 반응한다(득점·실점, 퇴장, 경기 결과, 우승·강등, 경질 위기). 판단보다 공감.
  3. **Continue 연타 중**과 **하이라이트 재생 중 매 장면**에는 말하지 않는다. 쌓아서 다음 정지 지점에 모아 말한다(batched).
  4. 같은 종류의 참견은 쿨다운을 둔다. 사용자가 끌 수 있어야 한다.
- 이것은 YUI의 firing/judgment 구분과 맞는다: 브릿지·플러그인은 순간을 감지해 신호를 보내고(urgent/batched), 말할지와 무슨 말인지는 백엔드가 도구로 상태를 읽고 정한다. 레포의 Factorio 플러그인이 같은 구조다(이벤트 캐시 → wake 종류만 urgent 신호 → 에이전트가 MCP 도구로 읽음).

### 5.3 턴 후보 전체 목록 (가설, 이후 버전용. 첫 버전은 §6)

| 순간 | 전달 | 백엔드가 읽어야 할 것 |
|---|---|---|
| 경기 입장 (경기 전) | urgent | 상대, 순위, 최근 폼, 내 라인업·전술, 결장자, 경기 중요도 |
| 득점·실점, 퇴장, 부상 (경기 중) | urgent, 짧게 | 스코어, 분, 관련 선수, 해설 문장, 점유율·xG·슈팅 |
| 하프타임 | urgent | 전반 지표, 선수 평점·컨디션, 활성 트윅 |
| 풀타임 | urgent | 결과, 지표, 기대치, 다음 경기 |
| 팀토크 화면 | urgent | 상황(스코어·기대치), 어시스턴트 추천(겹치지 않게) |
| 기자회견 시작 | urgent (위임 안 했을 때만) | 질문, 최근 결과 |
| 이적 제안 도착, 데드라인 데이 | urgent | 대상 선수, 금액, 스쿼드 내 위치 |
| 선수 불만·약속 메시지 | batched | 선수, 출전 기록, 약속 내용 |
| 부상 소식(경기 밖), 계약 만료 임박 | batched | 선수, 기간, 대체 자원 |
| 월간 보고, 다른 경기 결과, 뉴스 | batched | 요약 |
| 시즌 마일스톤(우승, 강등, 경질 위기) | urgent | 시즌 기록 |

### 5.4 필요한 데이터 (브릿지가 노출할 것)

1. **이벤트 흐름**: 경기 이벤트·해설(완료), 엔진→UI 이벤트(EventFromPlugin), 사용자 행동(Fmx* 이벤트: Continue, 경기 입장, 팀토크, 기자회견, 이적 응답).
2. **현재 화면과 그 값**: 바인딩 트리(`/bindings`)로 사용자가 지금 보는 화면과 값.
3. **경기 지표**: `MatchReference`의 점유율, xG, 슈팅, 유효슈팅, 코너, 파울, 라인업 (스키마 확인됨, 읽는 길은 미확인).
4. **세이브 맥락**: 순위, 일정, 스쿼드(컨디션, 사기, 계약), 메시지 본문. 상당 부분은 백엔드 메모리에 쌓는 것이 맞다(세이브 이야기 기억).

## 6. 첫 버전 설계: 경기만 (2026-11-12 결정)

사용자 결정: 역할은 **친구 + 코치 혼합**(평소엔 같이 보는 친구처럼 반응, 하프타임·풀타임엔 지표를 근거로 코치처럼 의견), 빈도는 **자주**, 범위는 **경기만**.

### 6.1 지연을 설계에 넣는다

이벤트 → 백엔드 판단 → TTS 재생까지 수 초가 걸린다. 브릿지는 읽기 전용이라 게임을 멈출 수 없다. 그래서 장면 하나하나에 실시간으로 반응하지 않고, **하이라이트 하나를 한 묶음**으로 본다. 하이라이트가 끝나면(`HighlightEnded`) 그 안의 해설 문장을 모아 한 번 신호를 보낸다. FM26 이후 하이라이트 사이에는 2D 경기 개요 화면이 있어서([공식, FM26](https://www.footballmanager.com/features/where-storytelling-evolves-fm26s-match-day-experience)), 그 틈에 말하는 것이 자연스럽다.

### 6.2 턴 (첫 버전)

| 순간 | 감지 (브릿지 이벤트) | 신호 | 역할 | 신호에 담을 것 |
|---|---|---|---|---|
| 경기 시작 | 해설 `event_id: EventStartMatch` (관측됨) | urgent | 친구 | 대진, 스코어 0-0 |
| 하이라이트 하나 끝남 | `match.state` `HighlightStarted`~`HighlightEnded` 사이 해설 (관측됨) | urgent | 친구, 짧게 | 그 하이라이트의 해설 문장 원문, 분, 스코어 |
| 득점·실점 | 해설 event_id 중 득점 계열 (**미확인**: id 목록 수집 필요) | urgent | 친구 | 득점자, 스코어, 해설 문장 |
| 하프타임 | **미확인** (match.state 또는 해설 id) | urgent | 코치 | 전반 지표(점유율, xG, 슈팅, 유효슈팅), 해설 요약 |
| 풀타임 | **미확인** | urgent | 코치 + 친구 | 결과, 경기 지표 |

- 전부 `urgent`다. `batched`는 5분 간격이라 경기 흐름에 늦다. 빈도 조절은 YUI가 이미 한다: urgent는 사용자가 있고 파이프라인이 비었을 때만 바로 나가고, 캐릭터가 말하는 중에 온 신호는 버퍼에 쌓였다가 끝나면 한 턴으로 모여 나간다([`signals-ingress.md`](https://github.com/yw0nam/YUI/blob/main/docs/reference/signals-ingress.md) § Urgent, 버퍼 최대 5그룹). "자주"는 이 자연스러운 속도로 충분하다.
- 득점이 들어간 하이라이트는 "하이라이트 끝" 신호 하나로 합친다(같은 순간을 두 번 말하지 않게). `event_type`만 `match.goal`로 올린다.
- 말할지 말지, 무엇을 말할지는 백엔드가 정한다. 신호는 순간과 재료만 준다(firing ≠ judgment). 사용자는 YUI의 signals 스위치로 끈다.

### 6.3 Factorio와 다른 점: 재료를 신호에 싣는다

Factorio 플러그인은 신호에 "읽을 범위"만 싣고 에이전트가 도구로 읽는다. 경기에서는 지연이 문제라, 반응에 필요한 재료(해설 문장, 스코어, 분)를 **신호에 바로 싣는다**. 도구 호출 없이 바로 말할 수 있게 하기 위해서다. 깊은 분석이 필요할 때만 도구를 쓴다.

### 6.4 백엔드 도구 (MCP, 읽기 전용)

| 도구 | 반환 | 상태 |
|---|---|---|
| `fm27_status` | 게임 연결, 경기 중 여부, 마지막 이벤트 seq | `/health` 있음 |
| `fm27_events(since)` | 경기 이벤트·해설 | `/events` 있음 |
| `fm27_match_stats` | 양 팀 점수, 점유율, xG, 슈팅, 유효슈팅, 코너, 파울 | 스키마에 이름 있음, **읽는 경로 미확인** |

사용자가 "오늘 우리 점유율 어때?"처럼 물을 때도 같은 도구를 쓴다.

### 6.5 구성

1. 게임 플러그인 Fm27Bridge (이 레포, C#): 이벤트·해설·지표를 `127.0.0.1:8790`으로 노출. YUI를 모른다.
2. YUI `plugins/fm27` (Rust, stdio MCP): `/events`를 폴링해 하이라이트 단위로 묶고 `POST /presets/<id>/signals`로 보내며, §6.4 도구를 제공. 레포에 넣을 때는 CONTRIBUTING(워크트리 → PR)을 따른다.
3. 백엔드 스킬: 친구/코치 역할 전환 기준과 짧게 말하기 규칙.

### 6.6 다음에 검증할 것 (경기 한 판, 이벤트 프로브)

1. 해설 `event_id` 전체 목록: 득점, 슈팅, 카드, 부상, 하프타임, 풀타임이 각각 어떤 id인지.
2. 하이라이트 하나에 해설이 몇 줄, 몇 초인지. 하이라이트 사이 간격(말할 틈)이 몇 초인지.
3. `match.state`의 하프타임·풀타임 표시 여부.
4. 경기 중 `MatchReference` 지표가 바인딩 트리(`/bindings`)에 실시간으로 있는지.
5. 엔진→UI 이벤트(EventFromPlugin) 중 경기 이벤트가 있는지(해설보다 정확한 신호일 수 있음).
