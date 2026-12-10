# FM27 참견 플레이북 (리서치 노트)

- 작성일: 2026-11-11
- 대상: Football Manager 27 (FM27). 출시일은 2026-11-10 (PC/콘솔/모바일, 일부 지역 11-11). 출처: [Gematsu](https://www.gematsu.com/2026/09/football-manager-27-launches-november-10-for-ps5-xbox-series-pc-ios-and-android), [PlayNews](https://www.playnews.gg/en/release-dates/football-manager-27-release-date-10-november-2026-on-pc-ps5-xbox-series-and-mobile)
- 목적: 경기 전·경기 중·토크·경기 사이·스쿼드 구성 순서로, 전문가가 확인하는 항목, 위험 신호, 제안할 행동, 그리고 게임 플러그인이 노출해야 할 데이터를 정리한다.

## 0. 조사 범위와 신뢰도 표기

| 표기 | 의미 |
|---|---|
| [공식] | SI/SEGA 공식 페이지를 직접 읽어 확인 |
| [전문가] | 경험 많은 플레이어나 매체 글. 검색 요약 수준만 확인한 경우 명시 |
| [커뮤니티] | 포럼, 댓글, 단일 블로그. 수치는 패치마다 바뀔 수 있음 |
| [구버전] | FM14~FM24 기준. FM27에 그대로 적용된다고 볼 수 없음 |
| [미확인] | 출처에서 확인하지 못함 |

- 직접 읽은 공식 페이지: [FM27 시작 팁](https://www.footballmanager.com/node/1128), [FM27 훈련과 전술 효과](https://www.footballmanager.com/node/1111), [FM27 전술 조정과 매치 엔진](https://www.footballmanager.com/node/1108), [FM26 공격·수비 전술 체계](https://www.footballmanager.com/node/976).
- 접근이 403으로 막혀 검색 요약만 사용한 글: SortItOutSI FM26 로테이션 가이드와 FM24 부상 가이드, FM Blog FM27 훈련 글, Operation Sports 샤우트 글.
- Zealand: 채널과 FM26 영상 제목만 확인했다. FM27 조언 내용은 [미확인]. 출처: [Recapio 요약](https://recapio.com/digest/i-finally-played-the-new-football-manager-by-zealand).
- r/footballmanagergames: 최근 FM26/27 상위 스레드를 찾지 못했다. [미확인].
- 전반적 한계: 공식 수치 공개가 적다. 샤프니스 증가율, 부상 위험 계산식 등은 커뮤니티 측정값이다.

## 1. 경기 전

### 1.1 상대 파악
- [공식] FM27 Tactical Effectiveness 게이지는 Tactics, Training, Recruitment 화면과 Scout Report에 표시된다. 지시 실행 가능성을 보여 준다 ([출처](https://www.footballmanager.com/node/1111)).
- [공식] FM27에는 상대 감독의 변화에 경기 중 대응하는 Tactical Tweaks가 있다 ([출처](https://www.footballmanager.com/node/1108)). 따라서 경기 전에 상대 포메이션과 역할을 확인하는 것이 기본이다.
- 상대 리포트에서 공격 경로나 세트피스 약점을 읽는 구체 기준: [미확인]. 공식 매뉴얼 확인이 필요하다.

### 1.2 라인업: 컨디션, 샤프니스, 폼
- [커뮤니티] 샤프니스는 정규 출전으로 오르며, 로테이션 선수와 교체 자원에게 가장 중요하다. 샤프니스가 부족하면 부상과 저조한 경기력 위험이 커진다는 주장이 있다 ([검색 요약: fm-arena 포럼, FM26 로테이션 가이드](https://sortitoutsi.net/content/74657/fm26-guide-mastering-squad-rotation)).
- [커뮤니티, 미확인 수치] 한 포럼 글은 경쟁 경기 한 번에 샤프니스 약 9%(50~65% 구간) 상승, 80%에서 약 6%라고 주장한다. 친선 경기는 훨씬 적다. 주당 2경기가 이상적이라는 주장도 있다 ([출처](https://fm-arena.com/find-comment/44775/)). 측정 조건이 불명확하므로 참고만 한다.
- [커뮤니티] 샤프니스는 숨겨진 속성이라는 포럼 주장이 있다 [미확인].
- 제안: 컨디션이 낮은 주전을 기계적으로 선발하지 않는다. 로테이션은 Squad Planner에서 계획한다 ([검색 요약: SortItOutSI FM26 로테이션 가이드](https://sortitoutsi.net/content/74657/fm26-guide-mastering-squad-rotation)).

### 1.3 전술 선택과 상대 맞춤
- [공식] FM26부터 Duties가 사라졌고, 공격 시 포메이션을 고르면 수비 시 포메이션 3개가 제안된다. 전술 화면은 In Possession, Out of Possession, Both, Combined 보기를 갖는다 ([출처](https://www.footballmanager.com/node/976)).
- [공식] 역할 적합도는 선수 리포트에서 별 5개 체계로 표시된다. 적합도는 포지션 익숙함과 핵심 속성에 달려 있다 ([출처](https://www.footballmanager.com/node/976)).
- [공식] FM27 Tactical Complexity는 팀·선수·상대 지시의 양을 측정한다. 하위 리그 선수단은 복잡한 계획을 제대로 실행하지 못할 수 있다 ([출처](https://www.footballmanager.com/node/1111)).
- [전문가, 검색 요약] 전술을 너무 자주 바꾸는 것과 선수에 맞지 않는 전술을 쓰는 것을 초보 실수로 꼽는다 ([VideoGamer](https://www.videogamer.com/?p=1124515)).

### 1.4 세트피스
- [공식] FM27 선수 지시에서 박스 진입 방식(늦게 도착, 수비 라인 공략)과 목표 지역(니어 포스트, 파 포스트, 중앙)을 고를 수 있다 ([출처](https://www.footballmanager.com/node/1108)).
- 세트피스 키커와 헤더 능력을 확인하는 원칙은 일반적이지만 출처를 찾지 못했다 [미확인].

## 2. 경기 중

### 2.1 읽을 신호

| 신호 | 해석 | 근거 등급 |
|---|---|---|
| xG는 높은데 득점이 적다 | 마무리 문제. 찬스 질은 괜찮다 | [전문가/3자 사이트, 미확인 신뢰도]([footballgpt](https://footballgpt.co/fm/tactics)) |
| xG가 낮고 드리블 성공도 낮다 | 찬스를 만들지 못한다. 선수 교체나 역할 조정을 고려 | [커뮤니티] 팬 글 요약만 확인, 원문 URL 특정 불가 [미확인] |
| 점유율은 높은데 슈팅이 적다 | 공간이 막혔거나 전진 패스가 부족하다 | [미확인] |
| 선수 평점 저하 | 역할 또는 컨디션 문제 가능. 평점 체계 신뢰도는 논쟁 중 | [공식] 별점 체계는 있음. 평점 산출 방식은 [미확인] |
| 후반 컨디션 하락 | FM27은 스태미나가 후반 컨디션 하락과 반복 스프린트에 영향 | [공식](https://www.footballmanager.com/node/1108) |
| 상대 포메이션 변화 | 상대 감독의 변화를 실시간으로 반응 | [공식](https://www.footballmanager.com/node/1108) |
| 옐로카드 누적 | 수비 강도 조정 신호 | [미확인] |
| 히트맵, 액션 존 | 경기 중 공간 사용 확인 (하이라이트 화면) | [공식](https://www.footballmanager.com/node/1108) |

### 2.2 Tactical Tweaks
- [공식] 터치라인에서 전술 화면을 열지 않고 조정한다. 개수 제한은 없다. 일부 조정은 서로 충돌한다. 스태프가 조정을 언제 시작하고 멈출지 조언한다 ([출처](https://www.footballmanager.com/node/1108)).
- 팀 단위 조정: 긴급도(urgency), 긴 패스, 측면 활용, 압박 축소. 개별 조정: 측면 교체, 골키퍼 전진 ([출처](https://www.footballmanager.com/node/1108)).
- 제안 원칙: 충돌하는 조정을 동시에 켜지 않는다. 이 원칙은 공식의 "일부 충돌" 설명에서 추론했다. 명시적 지침은 아니다.
- 언제 켤지 구체 기준(골 차, 시간, xG 격차): [미확인].

### 2.3 샤우트
- [공식] FM27 샤우트는 재설계됐다. 선수의 정신 상태에 영향을 준다. 단순 속성 소폭 상승이 아니다. 독아웃 피드에 효과 요약이 나오고, 스쿼드 바에 선수 반응이 애니메이션으로 표시된다 ([출처](https://www.footballmanager.com/node/1108)).
- [매체] FM26은 출시 때 샤우트가 빠졌다가 26.1.0 업데이트에서 돌아왔다 ([출처](https://www.thesixthaxis.com/?p=466696)).
- [구버전] FM24 가이드는 샤우트 후 몇 초의 쿨다운이 있어 남발할 수 없다고 설명한다 (검색 요약, 원문 URL 특정 불가). FM27 쿨다운은 [미확인].
- 제안: 집중 저하나 사기 저하 신호가 있을 때 쓰고, 과다 사용하지 않는다. 기준 수치는 [미확인].

### 2.4 교체 타이밍
- [공식] 교체 선수가 결과에 더 큰 영향을 줄 수 있다는 언급만 있다 ([출처](https://www.footballmanager.com/node/1108)).
- [커뮤니티] 컨디션이 낮은 선수를 먼저 교체하고, 샤프니스가 낮은 교체 자원을 투입하면 부상 위험이 커진다는 주장이 있다 [미확인 수치].

### 2.5 리드 지키기, 추격, 퇴장
- 리드 지키기: 압박 축소와 긴급도 낮추기 조정이 있다 ([공식](https://www.footballmanager.com/node/1108)). 정확한 효과는 [미확인].
- 추격: 긴급도를 올리는 조정이 있다 ([공식](https://www.footballmanager.com/node/1108)). 라인을 올리는 시점 기준은 [미확인].
- 퇴장: 10명 대응 전략에 대한 공식·전문가 출처를 찾지 못했다 [미확인]. 일반 원칙으로 압박 축소와 블록 축소를 제안할 수 있으나 검증되지 않았다.

## 3. 하프타임과 풀타임 토크

- [구버전, 매뉴얼] FM2022 매뉴얼은 토크 톤을 6가지로 정의하고 평온(calm)을 기본으로 둔다. 어시스턴트 감독이 추천 토크를 제시한다 ([검색 요약: SI 매뉴얼](https://community.sigames.com/manual/football-manager-2022/matchday-r989/)). FM27 톤 체계는 [미확인].
- [구버전, 2014] 상황별 톤 원칙: 우세 시 도전 자극, 동등하면 격려, 약체면 자유롭게. 상대 기대치와 팀 사기에 따라 조정한다. 하프타임은 전반 평점을 기준으로 한다. 7 이상 선수는 칭찬, 6.7 미만 선수는 질책이 원칙이다 ([FM Scout, 2014](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html)). FM26/27에서도 같은지 [미확인].
- [3자 사이트, FM26 대상] 다수 선수가 불만이나 분노 반응을 보이면 톤이 잘못된 것이다. 경기 중에는 바꿀 수 없다 ([FootballGPT](https://footballgpt.co/fm/tactics)). 출처 신뢰도는 낮다.
- 반응 신호: 작업량이 높으면 집중, 낮으면 자만이나 두려움 ([구버전, 2014](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html)).
- 주의: 압박 속성이 낮은 선수는 과한 압박에 역효과가 난다 ([구버전, 2014](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html)).
- 풀타임: 경기 전 기대치와 결과를 함께 본다 ([구버전](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html)).

## 4. 경기 사이

### 4.1 훈련 부하와 부상
- [공식] FM27 훈련은 주간 물리 부하 지표를 보여 주고, 계획 복사·붙여넣기가 돌아왔다. 개별 훈련 단위는 다음 경기와 상대 준비 세션(압박, 낮은 블록 등)으로 대체됐다 ([출처](https://www.footballmanager.com/node/1111)).
- [공식] FM27 공식 글은 피로와 샤프니스, 부상 메커니즘을 다루지 않는다 ([출처](https://www.footballmanager.com/node/1111)).
- [구버전, FM24 검색 요약] 매치 부하, 훈련 부하, 피로, 샤프니스가 부상 위험을 만든다. 의료진과 스포츠 과학자가 위험을 보여 준다 ([SortItOutSI FM24](https://sortitoutsi.net/content/67669/guide-fm24-how-to-reduce-injuries)).
- [매체, FM26] 부상이 군집으로 일어나고, 훈련이 지나치게 가혹하다는 불만이 있었다 ([Operation Sports](https://www.operationsports.com/fm26-players-report-massive-injury-clusters-is-training-too-punishing-this-year/)).
- [커뮤니티] 연전이 이어질 때 훈련 강도를 낮추고, 위험이 높은 선수를 쉬게 한다.
- [커뮤니티, 검색 요약] 의료센터의 위험 평가는 매치 피로와 샤프니스를 결합한다 [미확인, 출처 버전 불명]. ([FM Inside](https://fminside.net/guides/basic-guides/25-medical-centre-in-football-manager))

### 4.2 사기와 관계
- [공식] FM27 Tactical Effectiveness의 네 축 중 하나는 Player Buy-In이다. 선수가 전술을 받아들이는 정도를 뜻한다 ([출처](https://www.footballmanager.com/node/1111)).
- [구버전] 사기는 폼(승점), 작업량, 팀토크 보고서로 읽는다 ([FM Scout, 2014](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html)).
- FM26/27 사기와 불만 체계의 세부 항목은 [미확인].

### 4.3 선수 약속과 계약 갱신
- 선수 약속(Promises)에 대한 공식 또는 전문가 원칙은 찾지 못했다 [미확인].
- [구버전, 2022 가이드 요약] 만료 6개월 전에 갱신을 제안하는 편이 낫다. 출처 사이트 특정은 [미확인].
- 계약 기간은 나이, 능력, 구단 재정, 장기 계획에 따라 정한다 (검색 요약, 출처 특정 불가). 세부 기준은 [미확인].

### 4.4 기자회견
- [구버전, 2014] 팀이 자신감이 있으면 상대를 상기시키고 기대를 낮춘다. 팀이 부진하면 압박을 줄이고 조금씩 자신감을 회복시킨다. 중요한 라이벌 경기 전에는 긴장을 낮추지 않는다 ([FM Scout, 2014](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html)).
- FM27 기자회견 세부는 [미확인].

## 5. 스쿼드 구성

- [공식] FM27 Scout Report는 영입 대상의 전술 적합도를 보여 준다. 이 값으로 즉시 적응 가능한지, 시간이 필요한지 판단한다 ([출처](https://www.footballmanager.com/node/1111)).
- [공식] FM27 시작 시 Add Key Staff 옵션으로 비어 있는 핵심 스태프 자리를 채울 수 있다 ([출처](https://www.footballmanager.com/node/1128)).
- [전문가] 스카우팅 지연(네트워크가 새 선수를 보고하는 데 걸리는 시간)이 원더키드 발굴의 병목이라는 분석 ([FM Blog, 2026-03](https://www.footballmanagerblog.org/2026/03/fm26-how-to-find-wonderkids-scouting-guide.html)).
- [전문가] 영입 포커스(recruitment focus)를 지역별로 설정하고 성과 지표로 본다 ([RealSport101](https://realsport101.com/article/fm-26-scouting-guide-create-the-ideal-scouting-network)).
- [커뮤니티] 원더키드 정의: 20세 이하, 잠재력 150 이상. 공식 규칙이 아니다 ([Recharge](https://www.recharge.com/blog/en-gb?p=32721)).
- 이적 예산, 임금 예산, 매각 판단, 유스 승격, 임대 기준: 근거 있는 출처를 찾지 못했다 [미확인].

## 6. 초보 실수와 경고 신호

| 실수 | 경고 신호 (companion이 볼 것) | 근거 |
|---|---|---|
| 전술을 자주 바꾼다 | 최근 경기마다 전술 설정이 바뀜 | [VideoGamer](https://www.videogamer.com/?p=1124515) |
| 선수에 맞지 않는 전술 | 낮은 Tactical Effectiveness, 낮은 역할 별점 | [공식 1111](https://www.footballmanager.com/node/1111), [공식 976](https://www.footballmanager.com/node/976) |
| 너무 복잡한 전술을 하위 리그에서 씀 | Tactical Complexity가 스쿼드 수준보다 높음 | [공식 1111](https://www.footballmanager.com/node/1111) |
| 로테이션 없이 주전 혹사 | 주전 컨디션 하락, 물리 부하 지표 상승, 부상 증가 | [커뮤니티](https://sortitoutsi.net/content/74657/fm26-guide-mastering-squad-rotation) (검색 요약) |
| 샤우트나 조정을 남발 | 한 경기 안에서 많은 조정 활성화, 상충 조정 | [공식 1108](https://www.footballmanager.com/node/1108) |
| 경기 기대치를 무시한 토크 | 다수 선수의 불만 반응 | [FootballGPT](https://footballgpt.co/fm/tactics), [구버전](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html) |
| 튜토리얼 건너뜀 | 새 게임 설정에서 No Experience 미선택 | [검색 요약: FM26 초보 가이드](https://www.fmscout.com/a-beginners-guide-to-football-manager-2026.html) |
| 한 번에 모든 것을 처리하려 함 | 첫 시즌에 전술, 영입, 재정을 동시에 바꿈 | [검색 요약: 초보 가이드 다수](https://www.gaming.net/football-manager-26-best-tips-for-beginners) (원문 미접근, 세부 [미확인]) |

- FM27 시작 시 고급 설정은 세이브 생성 후 바꿀 수 없다 ([공식 1128](https://www.footballmanager.com/node/1128)). 이 경고는 초기 설정 단계에서 중요하다.

## 7. 모먼트별 조언과 필요 데이터

[공식] 표시 항목은 공식 글에 근거가 있다. [미확인] 항목은 게임 화면에 노출되는지, 플러그인이 읽을 수 있는지 검증해야 한다.

| 모먼트 | 조언 | 필요 데이터 |
|---|---|---|
| 경기 전: 상대 분석 | 상대 포메이션과 역할에 맞춰 OOP 설정 | 상대 IP/OOP 포메이션, 상대 주요 선수, 팀 Tactical Effectiveness 게이지 |
| 경기 전: 라인업 | 컨디션과 샤프니스가 낮은 주전 교체 | 선수별 컨디션, 샤프니스, 피트니스, 부상 위험, 부상 여부, 최근 출전 수 |
| 경기 전: 전술 적합도 | 지시 복잡도가 스쿼드 수준을 넘지 않도록 | 팀 Tactical Complexity, 화면별 Tactical Effectiveness 게이지, 선수별 역할 별점 |
| 경기 전: 로테이션 | 샤프니스 부족 선수를 주전에 바로 넣지 않음 | 선수별 샤프니스, 최근 N경기 출전 부하, 다음 N경기 일정 |
| 경기 중: 찬스 질 | xG는 높은데 득점 없음 → 마무리. 낮으면 찬스 창출 문제 | 팀과 선수별 xG, 슈팅 목록(각 슈팅 xG), 점유율, 유효 슈팅 |
| 경기 중: 공간 | 점유율 높고 슈팅 적음 → 전진 방식 조정 | 점유율, 슈팅 수, 히트맵·액션 존 데이터 [미확인: 실시간 노출 여부] |
| 경기 중: 선수 평점 | 평점 저하 선수 확인 | 선수별 실시간 평점 [미확인] |
| 경기 중: 컨디션 하락 | 교체 권고 | 선수별 실시간 컨디션, 스프린트 수 [미확인] |
| 경기 중: 상대 변화 | 상대 포메이션 변화 시 트윅 대응 | 상대 포메이션 변경 이벤트, 경기 분·초 |
| 경기 중: 카드 | 수비 강도 조정 | 선수별 옐로카드, 레드카드 이벤트 |
| 경기 중: 트윅 상태 | 충돌하는 트윅 경고, 중복 경고 | 활성 트윅 목록, 사용 가능 트윅 목록, 스태프 조언 메시지 |
| 경기 중: 샤우트 | 쿨다운 중 샤우트 시도 방지 | 샤우트 쿨다운 잔여 시간 [미확인], 샤우트 이력 |
| 하프타임: 토크 톤 | 점수와 기대치에 맞춰 톤 선택 | 점수, 경기 시간, 팀 사기 집계, 선수별 전반 평점, 작업량 [미확인] |
| 풀타임: 결과 대화 | 결과와 기대치에 맞춘 톤 | 최종 결과, 이사회 기대치, 경기 전 예상 [미확인] |
| 훈련 부하 | 연전 전 물리 부하 낮추기 | 주간 물리 부하 지표, 다음 경기 일정, 선수별 피트니스 |
| 부상 | 위험 선수 휴식 | 선수별 부상 위험, 부상 이력, 복귀 예정일 |
| 사기와 관계 | 불만 선수 조기 발견 | 선수별 사기, Player Buy-In, 불만 이벤트 [미확인] |
| 계약 | 만료 임박 선수 알림 | 계약 만료일, 연봉, 현재 능력과 잠재력, 구단 임금 예산 잔여 |
| 재정 | 임금 예산 초과 경고 | 임금 예산, 임금 총액, 이적 예산 잔여 |
| 영입 | 전술 적합도로 영입 판단 | Scout Report의 전술 적합도, 선수 속성 |
| 스태프 | 비어 있는 핵심 직책 알림 | 핵심 스태프 직책 공석 여부 |
| 기자회견 | 메시지 선택 | 다음 상대, 최근 5경기 폼, 이사회 기대치 |

## 8. 미확인 목록 (다음 조사 우선순위)

1. FM27 팀 토크 톤 체계와 반응 표시 방식. 공식 매뉴얼 또는 FM27 전용 가이드 필요.
2. FM27 샤프니스, 피트니스, 부상 계산식. 현재는 커뮤니티 수치뿐이다.
3. FM27 평점 산출 방식과 경기 중 노출 여부.
4. 옐로카드와 퇴장 대응의 구체 기준.
5. 선수 약속, 사기 불만 이벤트, 계약 협상 규칙.
6. FM27 기자회견 메시지 체계.
7. Zealand와 r/footballmanagergames의 FM27 조언 확인 (현재 미확보).
8. 403으로 막힌 SortItOutSI FM26 로테이션, FM24 부상 글의 원문 확인.

## 참고 출처 요약

- 공식: [FM27 시작 팁](https://www.footballmanager.com/node/1128), [FM27 훈련과 전술 효과](https://www.footballmanager.com/node/1111), [FM27 전술 조정과 매치 엔진](https://www.footballmanager.com/node/1108), [FM26 공격·수비 전술](https://www.footballmanager.com/node/976)
- 매체: [Operation Sports FM26 부상 군집](https://www.operationsports.com/fm26-players-report-massive-injury-clusters-is-training-too-punishing-this-year/), [The Sixth Axis FM26 샤우트 복귀](https://www.thesixthaxis.com/?p=466696), [RealSport101 FM26 스카우팅](https://realsport101.com/article/fm-26-scouting-guide-create-the-ideal-scouting-network), [VideoGamer FM 실수](https://www.videogamer.com/?p=1124515)
- 전문가·커뮤니티: [FM Scout 2014 팀 토크](https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html), [SortItOutSI FM26 로테이션](https://sortitoutsi.net/content/74657/fm26-guide-mastering-squad-rotation), [SortItOutSI FM24 부상](https://sortitoutsi.net/content/67669/guide-fm24-how-to-reduce-injuries), [FM Blog FM26 스카우팅](https://www.footballmanagerblog.org/2026/03/fm26-how-to-find-wonderkids-scouting-guide.html)
- 3자 사이트 (신뢰도 낮음): [FootballGPT FM 전술](https://footballgpt.co/fm/tactics)
