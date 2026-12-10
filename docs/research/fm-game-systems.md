# Football Manager 27 게임 시스템 지도

조사 기준일: 2026-11-11. 목적: FM27을 사람이 플레이할 때 화면과 결정 지점을 파악하는 AI 동반자용 게임 지도.

## 0. 범위와 표기 규칙

- FM27 출시일은 2026-11-10이며 PC, 콘솔, 모바일에서 동시 출시되었다고 공식 뉴스가 밝힌다 ([공식 뉴스](https://www.footballmanager.com/news/football-manager-27-launches-10-november)).
- 표기: **[FM27]** 공식 FM27 페이지 또는 FM27 출시 전 개발 빌드 기사. **[FM26]** FM26 공식 페이지 또는 FM26 기준 자료. **[이전]** FM24 이전 자료로, 현재 버전에 그대로 적용된다고 볼 수 없다.
- 출시 전 기사는 개발 빌드 화면을 근거로 하므로 최종 출시본과 다를 수 있다. FM27 출시 후 리뷰는 검색으로 찾지 못했다. 이 부분은 **미확인**이다.
- 공식 매뉴얼이나 전 화면 목록은 확보하지 못했다. 화면 이름은 공식 기사에 언급된 것만 적었다.

## 1. 핵심 게임 루프

| 단계 | 내용 | 버전 / 출처 |
|---|---|---|
| 프리시즌 | 선수들이 컨디션이 낮은 상태로 복귀하므로 체력 기반 훈련이 중요하다. 공식 글은 FM21 제목을 달고 있어 FM26·FM27 적용은 **미확인**. | [이전, 공식](https://www.footballmanager.com/de/node/494) |
| 이적 기간 | Transfer Deadline Day가 FM26에서 빠졌다가 FM27에 복귀. 에이전트 제안은 기간 내내 Recruitment 화면에 표시된다. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| 리그·컵 경기 | 매치데이 화면에서 경기가 진행되고, 경기 후 하이라이트를 볼 수 있다. Cup Draw는 FM27에서 대화형 추첨으로 돌아왔다. | [FM27 2D 엔진 기사](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades), [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| 월간 보고 | 재정, 임대 선수 성적, 이사회와 팬 평가가 월간 메시지로 온다. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 시즌 종료 | 리그와 자기 클럽의 우수 선수를 다루는 시즌 어워드 메시지가 나온다. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 계속 진행 | **Continue Flow** 설정으로 뉴스, 메시지, 결과, 일정에서 게임이 멈추는 빈도를 조절한다. 프리셋은 Streamlined, Balanced, Comprehensive, Custom. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world), 빈도 설명은 [검색 요약 기반 블로그](https://www.footballmanagerblog.org/2026/09/fm27-deeper-world-deep-dive.html)(원문 미확인) |

**인터럽트 요소**

- **메시지(인박스):** FM26부터 Inbox는 Portal 안으로 들어갔다. Portal은 Home과 Inbox를 합친 허브로, 메시지, 뉴스, 결과, 일정, 2주 캘린더를 한곳에 보여준다 ([FM26 UI 기사](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface)).
- **스태프 제안:** FM27은 스태프 회의의 제안을 메시지 하나로 모으고, 전부 또는 일부를 실행할 수 있다 ([FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades)).
- **기자회견:** 위임할 수 있다 ([FM26 스태프 기사](https://www.footballmanager.com/node/1049)). FM26에서 제스처 선택지가 제거됐다는 내용은 [검색 요약](https://sortitoutsi.net/content/76465/fm26-guide-press-conferences)에 있으나 원문은 확인하지 못했다.
- **뉴스 피드:** FM27에서 뉴스 피드가 개편되었고, 'For You' 뉴스가 이적·업데이트 뉴스와 분리되었다 ([FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world)).

## 2. 시스템별 데이터 필드

### 2.1 선수 프로필

| 필드 | 내용 | 버전 / 출처 |
|---|---|---|
| 기술 속성 | Technical 14개, Mental 14개, Physical 8개. 골키퍼는 별도 세트. | [passion4fm 속성 가이드](https://www.passion4fm.com/football-manager-player-attributes/) (척도 설명이 FM24 이전 기준) |
| 속성 척도 | 가시 속성은 1~20. 글은 "FM24까지" 기준이라고 명시하므로 최신 척도는 **미확인**. | 같은 글 |
| 숨은 속성 | 일관성, 다재다능, 부상 성향 등. 스카우팅으로 공개되며 스카우트 리포트에 장단점으로 나온다. | 같은 글 |
| CA | 1~200 능력치를 별 0.5~5개로 표시. 별은 내 스쿼드 기준 상대 평가. | 같은 글 |
| PA | 잠재 능력. 산정 방식은 확보한 자료에서 **미확인**. | - |
| 역할 | 역할은 IP(공격 시)와 OOP(수비 시)로 나뉘며 각각 별점이 있다. | [FM26 공식](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution), [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| OOP 역할 속성 | Player Database에 OOP 역할 관련 핵심 속성이 추가됨. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 체력·컨디션 | 스태미나가 커버 능력, 반복 스프린트, 90분 동안의 컨디션 손실에 더 큰 영향을 준다. 후반 스프린트가 떨어져 교체가 중요해졌다. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| 샤프니스 | 휴식 후 경기 감각이 떨어진다는 개념. 친선경기나 회복 훈련으로 유지. 공식 글은 연도 미표시. | [공식](https://www.footballmanager.com/de/node/494), [FM-Arena 댓글](https://fm-arena.com/find-comment/51750/)(버전 미확인) |
| 사기 | 선수단 역학, 팀 응집력, 훈련, 폼에 영향. 원인은 결과, 출전 시간, 약속, 팀 토크 등. | [passion4fm 검색 요약](https://www.passion4fm.com/how-to-improve-players-morale-happiness-in-football-manager/)(버전 미확인) |
| 부상 | FM27에서 뇌진탕 회복 프로토콜이 생겼다. 신경과 의사 승인이 필요하며 진행 상황은 Medical Centre, 체력 리포트, 선수 상태 툴팁에 나온다. 일반 부상 확률은 **미확인**. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 계약 | FM27에 Squad Cost Ratio 규칙이 있다. 계약 협상은 Director of Football이 맡을 수 있다. 세부 필드는 **미확인**. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world), [FM26 스태프](https://www.footballmanager.com/node/1049) |
| 상태 플래그 | 최대 3개까지 쌓이며, FM27에 언어 과정, 코칭 배지, 리더십 훈련, 리저브·유스 가용성 플래그 4종이 추가. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |

### 2.2 전술

| 필드 | 내용 | 버전 / 출처 |
|---|---|---|
| 뷰 | In Possession, Out of Possession, Both(나란히 비교), Combined(평균 위치). Combined에서는 선수 교체가 두 형태에 모두 적용된다. | [FM26 공식](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution) |
| IP 역할 예 | No-Nonsense GK, Ball-Playing GK, Overlapping CB, Playmaking Wing-Back, Advanced Wing-Back, Midfield Playmaker, Wide CM, Wide Forward, Channel Forward, Inside Forward, Defensive Midfield 등. | [FM26 공식](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution) |
| OOP 역할 예 | Pressing Defensive Midfielder, Screening Central Midfielder. | [FM26 공식](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution), [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| 제거된 역할 | Mezzala, Enganche, Trequartista. 옛 Defend/Support/Attack 의무(duty)도 사라졌다. | [FM26 공식](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution), [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| 팀 지시(IP) | 개요: Passing Directness, Tempo(Lower/Standard/Higher), Time Wasting(Less Often/Standard/More Often), Attacking Transition, Attacking Width, Creative Freedom, Play for Set Pieces. 빌드업, 전진, 최종 3분의 1 구역별 세부 항목이 있다. | [fmscout FM26 지시 가이드](https://www.fmscout.com/a-fm26-team-instructions-guide.html) |
| 팀 지시(OOP) | Line of Engagement, Defensive Line, Defensive Line Behaviour, Trigger Press, Defensive Transition, Tackling. High Press, Mid Block, Low Block별로 Pressing Trap, Cross Engagement 등. | [fmscout](https://www.fmscout.com/a-fm26-team-instructions-guide.html) |
| 템포·시간 끌기 | 전용 All Instructions 페이지에서만 변경 가능하다고 설명. 공격 멘탈리티는 템포를 높이고 시간 끌기를 줄인다. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| 선수 지시 (FM27) | 최종 3분의 1 공격 방식 지시. 포지션별 옵션이 다르고, 근포스트·원포스트·중앙 등 공격 위치를 고른다. Anticipation과 Off The Ball이 달리기 성공률에 영향. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| 전술 스타일 | 10개의 스타일과 Clean Slate(직접 설계). 각 스타일의 장단점과 적용 지시가 표시된다. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| 멘탈리티 | 공격/수비 멘탈리티가 폭과 수비 깊이를 바꾼다. fmscout 글에는 멘탈리티 설명이 없어 출처 간 차이가 있다. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/), 대조: [fmscout](https://www.fmscout.com/a-fm26-team-instructions-guide.html) |
| 익숙함 (FM26) | 어시스턴트의 포메이션 추천은 역할 익숙함, 본래 포지션, 전체 능력을 함께 본다. 역할별 별점이 익숙함을 나타낸다. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| 익숙함 (FM27) | Tactical Familiarity 신설. 전술이 복잡할수록 팀이 익히는 데 오래 걸리며, 팀과 선수별 익숙함 수치가 있고 선수 속성이 적응 속도에 영향. 예: 4-3-3에서 3-4-3으로 바꾸면 적응이 오래 걸린다. | [britbrief, FM27 개발 빌드 체험기, 2026-10-28](https://britbrief.co.uk/entertainment/gaming/fm27-hands-on-back-to-familiar-tactics-board.html) |
| Visualiser | 팀 지시 메뉴나 피치 화면에서 연다. Build-Up, In Transition, Progression, 좌우 측면, Final Third, Low Block, High Press 단계별로 팀 형태와 선수 움직임을 보여준다. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |

### 2.3 훈련과 발전

| 필드 | 내용 | 버전 / 출처 |
|---|---|---|
| 훈련 철학 (FM27) | 개별 선수 성장보다 전술 익숙함과 다음 경기 승리를 중심으로 재설계. | [britbrief, 개발 빌드](https://britbrief.co.uk/entertainment/gaming/fm27-hands-on-back-to-familiar-tactics-board.html) |
| 속성 성장 요인 | 훈련 품질, 1군 출전 시간, 훈련 종류. 성장 순서(육체→기술→정신)는 검색 요약에만 있어 **미확인**. | [검색 요약](https://www.passion4fm.com/football-manager-player-attributes/) |
| 주간 스케줄 | 스케줄을 파일로 불러올 수 있다(Calendar → Training → Create new Schedule → Custom → Load). 경로는 `Documents\Sports Interactive\Football Manager 26\schedules`. | [fmscout, FM26](https://www.fmscout.com/q-33952-Knap-FM-26-Tactics.html?p=309512) |
| 개별 훈련 | FM26에서 개별 훈련 초점이 바뀌는 문제가 포럼에 보고되었다. 재현 여부는 **미확인**. | [포럼 검색 요약](https://ok-vatutinki.ru/e8kdl7/fm26-individual-training-keeps-changing.html) |

### 2.4 스태프

| 역할 | 책임 | 버전 / 출처 |
|---|---|---|
| Assistant Manager | 프리시즌 친선경기 등 과제를 위임받는다. 포메이션 추천을 한다. | [FM26 스태프](https://www.footballmanager.com/node/1049) |
| Chief Scout | 스카우팅 과제를 만들고 상대 분석 리포트를 맡는다. | [FM26 스태프](https://www.footballmanager.com/node/1049) |
| Analyst | 스카우팅 회의와 상대 리포트에 적합하다고 설명. | [passion4fm 스태프](https://www.passion4fm.com/football-manager-staff-attributes/) |
| Director of Football | 선수 계약과 선택 시 스태프 계약 협상. FM27에서 이적·대여 수수료와 지불 구조에 대한 조언을 준다. | [FM26 스태프](https://www.footballmanager.com/node/1049), [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| Technical Director | 스태프 채용을 맡는다. | [FM26 스태프](https://www.footballmanager.com/node/1049) |
| Coaches | 속성에 따라 세트피스 루틴 등 책임을 맡는다. | [FM26 스태프](https://www.footballmanager.com/node/1049) |
| Medical | Physiotherapy, Sports Science. 스포츠 사이언티스트가 체력과 부상 위험을 보고. 이 설명은 FM21 기준이므로 FM26·27 **미확인**. | [passion4fm 검색 요약](https://www.passion4fm.com/football-manager-staff-attributes/) |

- **스태프 속성:** 코치와 매니저는 coaching·mental 속성, 스카우트와 메디컬은 분석과 의료 속성을 가진다. 판단 속성은 Judging Potential Ability, Judging Current Ability, Judging Player Ability, Judging Staff Ability, Negotiating, Set Pieces, Tactical Knowledge 등이다 ([FM26 스태프](https://www.footballmanager.com/node/1049)).
- **등급:** Elite(20), Outstanding(18~19), Very Good(15~17), Good(12~14), Average(10~11), Competent(7~9), Reasonable(4~6) ([passion4fm](https://www.passion4fm.com/?p=5863) 검색 요약).
- **고문 영역:** Coaching, Recruitment, Development, Staffing 네 영역에서 고문을 받는다 ([FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface)).
- **FM27 여성 축구 규정:** FIFA 여자 축구 규정에 따라 인간과 AI 팀 모두 여성 백룸 스태프가 최소 2명 있어야 하며, 그중 1명은 감독 또는 코치다 ([FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades)).
- **매치 중 보고:** 스태프는 상대 감독의 전술 변화를 알려주고, 전술 조정을 언제 쓰고 멈출지도 조언한다 ([FM27 매치 기사](https://www.footballmanager.com/node/1108)).

### 2.5 이적·계약·재정

| 필드 | 내용 | 버전 / 출처 |
|---|---|---|
| Transfers 화면 | 최상위 루머와 완료된 거래를 강조해 보여준다. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| Recruitment 화면 | 에이전트 제안을 이적 기간 내내 보여준다. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| 이적 제안 메시지 | 같은 선수에 대한 여러 제안을 한 메시지에 모으고, 메시지 안에서 바로 처리할 수 있다. | [FM27 UI 기사](https://www.footballmanager.com/nl/node/1099) |
| 재정 | 예산은 Control Panel에서 확인. 월간 보고에 재정이 나온다. | [FM27 UI 기사](https://www.footballmanager.com/nl/node/1099), [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 이적 협상 조언 | 영입 조언이 협상 단계까지 이어진다. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 규정 | Squad Cost Ratio 규칙. 잉글랜드 취업 허가(work permit) 중 ESC 허가는 U-23 선수로 제한되었다. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world), [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |

### 2.6 스카우팅과 영입

- 스카우트 리포트 메시지에 리포트 내용이 직접 들어가서 타일을 열 필요가 없다. 메시지 안에서 행동할 수 있다 ([FM27 UI](https://www.footballmanager.com/nl/node/1099)).
- 스카우팅 진행 메시지는 목록과 카드 보기를 지원한다. NXGN 50은 유망주 상위 50명을 메시지 본문에 보여준다 ([FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades)).
- 숨은 속성은 스카우팅 범위 안에서만 공개되며, 범위 밖 선수는 회색 처리되거나 범위로 표시된다 ([passion4fm](https://www.passion4fm.com/football-manager-player-attributes/)).
- Chief Scout에게 스카우팅 과제를 맡길 수 있다 ([FM26 스태프](https://www.footballmanager.com/node/1049)).

### 2.7 이사회와 클럽 비전

- FM27 월간 보고에 이사회 평가와 팬 평가가 들어간다 ([FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades)).
- FM26 Portal의 Agenda 탭이 핵심 우선순위와 목표를 보여준다는 설명이 검색 요약에 있으나 원문 URL을 확보하지 못해 **미확인**이다.
- 이사회 목표 협상과 5년 계획은 FM24 가이드에 근거한 설명으로, 현재 버전 적용은 **미확인**.

### 2.8 역학 (Dynamics)

| 필드 | 내용 | 버전 / 출처 |
|---|---|---|
| Dynamics 센터 | 선수단 행복도, 팀 응집력, 감독에 대한 지지를 한곳에서 본다. | [공식 가이드](https://footballmanager.com/node/722) (FM23) |
| 행복도 항목 | Morale, Training, Treatment, Club, Management, Playing Time. | [공식 가이드](https://footballmanager.com/node/722) (FM23) |
| 계층 (Hierarchy) | 영향력이 큰 선수들을 그룹으로 묶는다. | [SI 매뉴얼 FM21](https://community.sports-interactive.com/manual/football-manager-2021/your-squad-team-report-and-dynamics-r766) |
| 약속 (Promises) | 출전 시간 등 약속을 어기면 사기가 떨어지고 이적을 요구하거나 감독에게 등을 돌릴 수 있다. | [sortitoutsi FM24](https://sortitoutsi.net/content/70873/fm24-guide-how-to-avoid-broken-promises-ruining-your-experience) |
| 좋아하고 싫어하는 사람 | FM26 기준 설명이 있으나 원문 미확인. | [sortitoutsi FM26](https://sortitoutsi.net/content/77604/fm26-guide-how-liked-and-disliked-peopleclubs-work) (미확인) |
| FM27 변경 | 불만 있는 팀원과 대화하지 않는 이유 설명 강화. 주장단 Captains 화면에서 드래그 앤 드롭 복원. 팀 미팅은 Squad 화면 Control Panel에 있다. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades), [FM27 UI](https://www.footballmanager.com/nl/node/1099) |

### 2.9 미디어와 기자회견

- 기자회견은 직접 응하거나 스태프에게 맡길 수 있다. 기자회견은 미디어, 선수, 이사회와의 관계에 영향을 준다고 설명된다 ([FM26 스태프](https://www.footballmanager.com/node/1049), 검색 요약).
- FM27 뉴스 피드는 메시지 안에 뉴스를 넣는 방식으로 바뀌었다 ([FM27 UI](https://www.footballmanager.com/nl/node/1099)).
- 기자회견 답변이 관계 수치에 미치는 정확한 영향은 **미확인**.

### 2.10 경기일

| 필드 | 내용 | 버전 / 출처 |
|---|---|---|
| 매치데이 화면 | Tactical Tweaks와 Shouts를 함께 둔다. 타일 교체와 적응형 레이아웃을 지원한다. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Tactical Tweaks | 전술 탭을 열지 않고 경기 중 팀이나 선수 단위로 변경. 팀 조정은 더 긴박하게, 더 길게 패스, 측면 활용, 압박 축소. 개인 조정은 측면 교환, 골키퍼 전진 등. 개수 제한이 없고 서로 모순될 수 있다. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Tweak 이름 예 | Shut Up Shop(리드 지키기), Throw the Kitchen Sink(공격 올인). | [britbrief](https://britbrief.co.uk/entertainment/gaming/fm27-hands-on-back-to-familiar-tactics-board.html) |
| Shouts | 재작성되어 설명이 자세해졌고, 선수의 정신 상태에 영향을 준다. 반응은 성격과 상황에 따라 다르며 스태프 피드와 선수 바에 표시된다. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| 통계 | 패스를 Short, Medium, Long으로 나누어 완료 수와 성공률을 보여준다. Heat Maps와 Action Zones도 있다. | [FM27 2D 엔진](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades), [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| 대시보드 | Data Hub는 경기 후 인사이트와 패스 맵을 제공한다. 사전 경기 핵심 발견 메시지도 있다. | [FM27 매치 기사](https://www.footballmanager.com/node/1108), [FM27 2D 엔진](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 2D 보기 | 2D 클래식 뷰가 유지되며 개선되었다. | [FM27 2D 엔진](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 경기 상황 | 피지컬 피로가 경기 후반의 스프린트에 영향을 준다. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |

## 3. FM26과 FM27의 변화

### 3.1 화면과 UI

| 화면·개념 | 버전 | 설명 | 출처 |
|---|---|---|---|
| Portal | FM26 도입 | Home과 Inbox 통합. 메시지, 뉴스, 결과, 일정, 2주 캘린더, 다음 상대 등. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface) |
| 상단 내비게이션 | FM26 도입, FM27 개편 | FM26은 상단 바에 카테고리와 드롭다운을 둔다. FM27은 Portal, Squad, Tactics, Recruitment, Training, Club로 정리. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface), [FM27 UI](https://www.footballmanager.com/nl/node/1099) |
| Tile / Card | FM26 | 화면은 타일로 구성되고, 타일을 누르면 카드가 열린다. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface) |
| Bookmarks | FM26 도입, FM27 개선 | 24개 중에서 고를 수 있다. FM27에서 설명 텍스트와 재배열 지원. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface), [FM27 UI](https://www.footballmanager.com/nl/node/1099) |
| Search·FMPedia | FM26 | 검색은 국가, 선수, 클럽과 메뉴, 메시지, 뉴스까지 찾는다. FMPedia는 인게임 용어집과 가이드. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface) |
| Control Panel | FM27 | 핵심 화면 상단 패널. Squad에는 팀 미팅, Recruitment에는 예산과 스태프 조언. | [FM27 UI](https://www.footballmanager.com/nl/node/1099) |
| Secondary Navigation Landing Spots | FM27 | 상단 메뉴를 누를 때 열릴 화면을 설정에서 정한다. | [FM27 UI](https://www.footballmanager.com/nl/node/1099) |
| Tile Swapping, Shortcut Remapping, 배율 | FM27 | 같은 크기의 타일 교체, 단축키 재설정, 기본·상세·간략 배율 및 울트라와이드 대응. | [FM27 UI](https://www.footballmanager.com/nl/node/1099) |
| Full-screen cards | FM27 | 많은 카드를 전체 화면으로 열어 창을 덜 닫게 한다. | [FM27 UI](https://www.footballmanager.com/nl/node/1099) |
| Tactics 4개 뷰 | FM26 | IP, OOP, Both, Combined. | [FM26 전술](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution) |
| Tactical Familiarity | FM27 | 새로운 익숙함 시스템. | [britbrief](https://britbrief.co.uk/entertainment/gaming/fm27-hands-on-back-to-familiar-tactics-board.html) |
| Tactical Tweaks | FM27 | 매치 중 전술 변경. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Continue Flow | FM27 | 게임 멈춤 빈도 설정. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| Cup Draw, Transfer Deadline Day | FM27 복귀 | FM26에서 빠졌던 기능이 돌아옴. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |

### 3.2 엔진과 콘텐츠

- **Unity:** FM26이 시리즈 최초의 Unity 기반 작품이다. 변화는 주로 시각 표현이고, 경기 AI와 전술 코드는 SI의 기존 코드라는 평가가 있다 ([검색 요약, finalboss 기사](https://finalboss.io/football-manager-26s-unity-era-big-leaps-bigger)). FM26 출시일은 2025-11-04로 보고되었다 ([finalboss](https://finalboss.io/football-manager-26-locks-in-november-date-unity)). FM27 공식 뉴스 내비게이션에 "FM27 Made with Unity"가 보인다 ([공식 뉴스](https://www.footballmanager.com/news/football-manager-27-launches-10-november)).
- **여자 축구:** FM26에서 여자 축구가 처음 들어왔다. WSL, NWSL, Frauen-Bundesliga, UEFA 여자 챔피언스리그 등이 언급되었다 ([검색 요약](https://www.engadget.com/gaming/football-manager-26-will-feature-womens-soccer-for-the-first-time-145658807.html)). FM27 신규 라이선스는 프랑스 Arkema Première Ligue와 ROSHN 사우디 리그다 ([공식 라이선스 페이지, 검색 요약](https://www.footballmanager.com/node/1121)). 여자 컵 추첨이나 여자 이적 처리 등 세부 동작은 **미확인**.
- **FM27 매치:** 2D 엔진 개선, 공 및 선수 표시 변경, 패스 세분화, 심판 응시, 시간대에 따른 조명 변화(출시 전 보도) 등 ([공식 FM27 2D 기사](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades), 시간대 변화는 [출시 전 보도](https://www.invenglobal.com/articles/26665/fm27-confirmed-for-november-10-release-ui-overhaul-and-enhanced-match-presentation-teased) 미확인).
- **FM27 이동과 체력:** Hawk-Eye 데이터로 가속과 속도를 조정했다. 수비수 jockeying, 드리블 동작 추가 ([FM27 매치 기사](https://www.footballmanager.com/node/1108)).
- **FM27 편의:** 이적 제안과 스카우트 리포트 결합, 메시지 색상 구분 ([FM27 UI](https://www.footballmanager.com/nl/node/1099)).

### 3.3 반응

- FM26의 새 UI는 많은 플레이어에게 답답하다는 평이 있었다. 내비게이션이 불편하고 버그가 있다는 리뷰가 있었다 ([Operation Sports](https://www.operationsports.com/how-to-better-navigate-the-new-ui-in-football-manager-26), [GosuGamers](https://www.gosugamers.net/entertainment/news/77565-review-football-manager-26-looks-good-but-its-buggy-interface-leaves-much-to-be-desired)).
- FM27 출시 전 체험기는 내비게이션이 FM26 이전 작품에 가까워졌다고 평했다. 다만 경기일 중에는 세계 탐색이 제한되고, 선수 클릭 시 일부 정보만 있는 타일이 열린다는 문제가 지적되었다 ([britbrief](https://britbrief.co.uk/entertainment/gaming/fm27-hands-on-back-to-familiar-tactics-board.html)). 출시 후 평가는 **미확인**.

## 4. 경기 전 데이터

| 항목 | 내용 | 버전 / 확실도 |
|---|---|---|
| 상대 기본 리포트 | 포메이션, 최근 결과, 요점 몇 개. 그 이상의 정보(압박 트리거, 풀백 습관 등)는 빠진다는 설명이 있다. | FM26 추정. [footballgpt](https://footballgpt.co/guides/fm26-away-games-master-your-tactics-dominate-on-the-road)는 자사 도구를 파는 사이트라 편향 가능. |
| 상대 팀 리포트 | 상대의 최근 홈 경기 패턴 확인을 권장. 메뉴 경로는 검색 요약. | FM26, 검색 요약 |
| 분석 담당 | Chief Scout와 Analyst가 상대 분석 리포트를 준비한다. | [FM26 스태프](https://www.footballmanager.com/node/1049) |
| 포털 | 다음 상대와 리그 순위를 Portal에서 빠르게 본다. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface) |
| 사전 핵심 발견 | Data Hub 메시지가 경기 전 핵심 내용을 준다. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades) |
| 예상 선발과 상대 전술 | 예상 라인업과 상대 전술 개요는 FM21 설명만 확보. FM26·27 화면 구성은 **미확인**. | [passion4fm 검색 요약](https://www.passion4fm.com/analyzing-the-next-opposition-in-football-manager/) |
| 주요 선수, 폼, 부상 | 전용 화면과 표시 방식은 확인하지 못함. 부상은 Medical Centre와 선수 상태 툴팁에 나온다는 설명만 있음. | [FM27](https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades), 세부 **미확인** |
| 상대 감독 변화 | 경기 중 상대 전술 변경은 스태프가 보고한다. 경기 전 예측은 **미확인**. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| AI 대응 예측 | 블로그 주장뿐이라 **미확인**. | [footballmanagerblog 2026-01](https://www.footballmanagerblog.org/2026/01/fm26-new-ai-coach-algorithm-forces.html) |

## 5. 용어집

| 용어 | 뜻 | 버전 / 출처 |
|---|---|---|
| CA (Current Ability) | 현재 능력치. 1~200 척도, 별로 표시. | [passion4fm](https://www.passion4fm.com/football-manager-player-attributes/) |
| PA (Potential Ability) | 잠재 능력. 산정 방식 **미확인**. | - |
| Morale (사기) | 선수 감정 상태. 폼, 훈련, 팀 역학에 영향. | [passion4fm 검색 요약](https://www.passion4fm.com/how-to-improve-players-morale-happiness-in-football-manager/) |
| Sharpness (경기 감각) | 휴식 후 떨어지고, 친선경기나 회복 훈련으로 유지. | [공식](https://www.footballmanager.com/de/node/494) (연도 미상) |
| Condition / Fitness | 현재 체력 상태. 스태미나가 손실과 회복 속도에 영향. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Stamina (스태미나) | 90분 컨디션 손실과 반복 스프린트에 큰 영향. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Familiarity (익숙함) | FM26: 역할 익숙함. FM27: 팀·선수별 전술 학습 수치. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/), [britbrief](https://britbrief.co.uk/entertainment/gaming/fm27-hands-on-back-to-familiar-tactics-board.html) |
| Role (역할) | IP와 OOP 두 단계로 나뉜다. | [FM26 전술](https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution) |
| Duty (의무) | Defend/Support/Attack. FM26에서 제거. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| Role star rating | 역할별 적합도 별점. Combined 뷰는 IP·OOP 별점의 평균. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| Team / Player Instructions | 팀 지시와 선수 지시. | [fmscout](https://www.fmscout.com/a-fm26-team-instructions-guide.html), [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Tempo / Time Wasting | 템포와 시간 끌기. 3단계. | [fmscout](https://www.fmscout.com/a-fm26-team-instructions-guide.html) |
| Mentality (멘탈리티) | 공격과 수비 성향. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| Tactical Tweak | FM27 경기 중 전술 조정. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Shout | 감정적 지시. FM27에서 정신 상태 효과로 재설계. | [FM27 매치 기사](https://www.footballmanager.com/node/1108) |
| Visualiser | 단계별 팀 형태와 선수 움직임을 보는 도구. | [passion4fm](https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/) |
| Dynamics / Hierarchy | 선수단 역학. 영향력 높은 선수 그룹. | [FM23 공식](https://footballmanager.com/node/722), [FM21 매뉴얼](https://community.sports-interactive.com/manual/football-manager-2021/your-squad-team-report-and-dynamics-r766) |
| Promise (약속) | 출전 시간 등. 어기면 사기와 역학이 나빠진다. | [sortitoutsi FM24](https://sortitoutsi.net/content/70873/fm24-guide-how-to-avoid-broken-promises-ruining-your-experience) |
| Portal / Tile / Card / Bookmark | FM26 이후 UI 단위. | [FM26 UI](https://www.footballmanager.com/features/total-football-total-control-fm26s-reimagined-user-interface) |
| Continue Flow | FM27 진행 흐름 설정. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| Chief Scout / Director of Football | 스카우팅과 계약 담당 스태프. | [FM26 스태프](https://www.footballmanager.com/node/1049) |
| Squad Cost Ratio | FM27 규칙. 세부 **미확인**. | [FM27](https://www.footballmanager.com/fm27/features/deeper-more-immersive-world) |
| Hidden attributes | 스카우팅 전에는 보이지 않는 숨은 속성. | [passion4fm](https://www.passion4fm.com/football-manager-player-attributes/) |

## 6. 미확인 및 한계

- FM27 출시 후 리뷰와 공식 매뉴얼은 확보하지 못했다. FM27 세부 동작은 출시 전 개발 빌드 기사에 근거한다.
- 협상, 계약 필드, PA 산정, 부상 확률, 예상 라인업 등은 확인하지 못했다.
- FM26 스태프, 이사회, 기자회견의 세부 규칙은 공식 페이지가 아니라 팬 가이드 요약에 기댄다.
- 팬 사이트 중 footballgpt는 자사 도구를 판매하므로 주장에 편향이 있을 수 있다.
- 일부 출처(passion4fm 속성 글, FM21 매뉴얼, FM23 공식 가이드)는 현재 버전과 척도가 다르다.
- 이 문서는 조사 결과를 정리한 것이며, 게임 코드 변경이나 커밋은 없다.
