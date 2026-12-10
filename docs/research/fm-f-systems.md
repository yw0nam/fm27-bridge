# Football Manager 보조 시스템 리서치 (훈련 · 의무 · 스태프 · 세트피스 · 경기 읽기 · 선수 · 미디어)

- 목적: 사람이 FM을 플레이할 때 옆에서 해설하는 AI 컴패니언이 이해해야 할 "보조 시스템"과 숙련 플레이어의 사용 방식 정리
- 작성일 기준: 2026-11-13 (FM27 출시 2026-11-10 이후)
- 범위 제외: 전술 스타일, 클럽 규모 맥락, 머니/이적, 장기 세이브 · 유소년, 입문 워크스루 (다른 에이전트 담당)

## 0. 읽은 소스 목록 (본문에서 [S#]로 인용)

본문에서 읽은 페이지 25개 (실제 fetch로 본문을 확인한 것만 집계). 검색 스니펫만 본 주장은 본문에서 "(스니펫, 미검증)"으로 표시.

| ID | URL | FM 버전 | 성격 / 비고 |
|----|-----|---------|-------------|
| S1 | https://www.footballmanager.com/node/1111 | FM27 | 공식. Training & Tactical Effectiveness |
| S2 | https://realsport101.com/article/football-manager-27-overhauls-training-new-ui-tactical-effectiveness-complexity | FM27 | 언론 프리뷰 (SI 발표 기반) |
| S3 | https://www.footballgpt.co/fm/fm27/training | FM27 | 서드파티. 검증 시점/개발 빌드 명시 |
| S4 | https://www.footballmanager.com/node/1120 | FM27 | 공식. 2D 엔진, IGE, 뇌진탕 프로토콜 |
| S5 | https://www.footballmanager.com/node/1108 | FM27 | 공식. Tactical Tweaks, 셔우트 개편 |
| S6 | https://realsport101.com/article/football-manager-27-deep-dive-reveals-major-match-engine-and-tactical-overhaul | FM27 | 언론 프리뷰. 스태미나, 멘탈 속성 |
| S7 | https://www.footballmanager.com/the-dugout/delegating-success-football-manager-26 | FM26 | 공식 The Dugout. 책임 위임 |
| S8 | https://www.fmscout.com/a-fm26-training-guide-and-schedules-by-jonasmorais.html | FM26 | 커뮤니티 가이드 (일부 본문만 확인) |
| S9 | https://www.operationsports.com/fm26-players-report-massive-injury-clusters-is-training-too-punishing-this-year/ | FM26 | 언론. 부상 군집 불만 |
| S10 | https://www.fmscout.com/a-more-realistic-injuries-fm26.html | FM26 | 커뮤니티 부상 모드 토론 |
| S11 | https://realsport101.com/football-manager/football-manager-21-condition-fatigue-sharpness-changes-tooltip-injury-risk/ | FM21 | 언론. condition/fatigue/sharpness 정의 |
| S12 | https://www.fmscout.com/a-fm-guide-keeping-injuries-under-control.html?pg=2 | FM15 | 커뮤니티. 매우 오래된 가이드 |
| S13 | https://www.passion4fm.com/football-manager-staff-responsibilities-backroom-advices-explained/ | FM20 | 커뮤니티. 스태프 역할, 조언 시스템 |
| S14 | https://realsport101.com/article/football-manager-26-shouts-are-back-in-content-update-1-full-details-and-release-date | FM26 (CU1 전) | 언론. 셔우트 제거/복귀 |
| S15 | https://www.footballmanager.com/fm26/features/where-storytelling-evolves-fm26s-match-day-experience | FM26 (2025-09 프리뷰) | 공식 기능 글. 경기 당일 |
| S16 | https://www.fmscout.com/a-fm26-match-day-experience.html | FM26 (프리뷰) | 커뮤니티 요약 |
| S17 | https://www.passion4fm.com/analyzing-the-next-opposition-in-football-manager/ | FM24 스크린 (2026-02 게시) | 커뮤니티. 상대 분석 Data Hub |
| S18 | https://www.fmscout.com/a-team-talks-guide-managing-morale-and-confidence.html | 2014 (FM14급) | 커뮤니티. 팀 토크 가이드 |
| S19 | https://www.fmscout.com/a-guide-to-player-personalities-football-manager.html | 버전 미기재 (2022-05 갱신) | 커뮤니티. 성격 유형 |
| S20 | https://www.fmscout.com/a-fm26-first-season-tips.html | FM26 (2025-10) | 커뮤니티. 첫 시즌 팁 |
| S21 | https://ingenuityfantasy.com/feature-articles/the-best-fm26-corner-tactic-the-complete-guides/ | FM26 | 커뮤니티. 코너 루틴 |
| S22 | https://www.fmscout.com/a-football-manager-2026-new-features.html | FM26 (2025-10, 출시 전) | 프리 릴리스 기능 요약. 일부 내용은 이후 변경됨 |
| S23 | https://www.fmscout.com/a-morale-and-relationships-in-football-manager.html | FM22 | 커뮤니티. 사기/관계 |
| S24 | https://www.fmscout.com/a-football-manager-2026-press-previews.html | FM26 (프리뷰) | 언론/커뮤니티. 기자회견 |
| S25 | https://www.passion4fm.com/how-to-improve-players-morale-happiness-in-football-manager/ | FM22 | 커뮤니티. 사기 레버, 수치 |

접근 실패 (본문 미확인, 403/404): footballmanager.com/node/474 (홈페이지 반환), footballmanager.com/node/569, /node/576, /node/130, /node/668 (The Dugout 목록 페이지만 반환), operationsports "understanding shouts in FM26" (403), sortitoutsi FM26 personality guide (403), sortitoutsi FM26 press guide (403), sortitoutsi FM26 CA/PA guide (403), sortitoutsi FM24 injuries guide (403), fminside Technical Director / Sports Scientist (403), footballmanagerblog FM27 training (403), fm-arena find-comment/53164 (404), fm-arena thread 18466 (404). 아래 fm-arena · 메디컬 · 세트피스 일부 주장은 이 실패한 페이지들의 검색 스니펫에만 근거하므로 전부 "미검증"으로 취급.

**버전 주의**: 리서치 소스의 상당수가 FM20~FM24 시절 글이다. 특히 임계값 숫자(예: 평점 7.5 vs 7.9, 컨디션 85%)는 버전마다 다르고 서드파티 주장이라 그대로 쓰면 안 된다.

---

## 1. 훈련 (Training)

### 1.1 FM27에서 바뀐 구조

| 항목 | 내용 | 출처 | 버전 | 확정도 |
|------|------|------|------|--------|
| 유닛 시스템 교체 | 기존 Units(주로 선수 속성 향상용)이 "다음 경기와 상대를 위한 옵션/셋업"으로 교체됨 | [S1] | FM27 | 공식 (단, 개발 빌드 기반 프리뷰) |
| 세션 예시 | "intense pressing unit", "build-up phase", "sit in a low block" 등 팀 효과성 목표 세션 | [S1], [S2] "ball progression" 추가 언급 | FM27 | 공식 예시 |
| 세션 이름/숫자/강도 단계 | 공식적으로 공개되지 않음 (S3는 "session names, numbers or a schedule template" 미공개로 명시) | [S3] | FM27 | 확인됨: 미공개 |
| 스케줄 복사 | 훈련 계획 복사/붙여넣기 복귀 | [S1] | FM27 | 공식 |
| 부하 표시 | 스케줄 화면에 이번 주와 앞으로 몇 주간의 "physical load" 시각 표시 (다음 경기만이 아님) | [S1] | FM27 | 공식 |
| 세션 예상 효과 | "Sessions show their expected effects on fatigue and injury risk" | [S2] | FM27 | 언론 해석 (S1은 load 표시만 언급, 두 소스 간 차이 있음 — 확인 필요) |
| 개인 훈련 | 개인 훈련 유지. 젊은 선수는 장기 개발 vs 단기 성적 균형 | [S1], [S2] | FM27 | 공식 |
| 국가대표 캠프 훈련 계획 | 국가대표 팀 캠프에도 훈련 계획 적용 가능 | [S1] | FM27 | 공식 |
| 개발 빌드 주의 | 영상/동작은 개발 빌드, "subject to change" | [S1], [S3], [S6] | FM27 | 공식 주의문 |

관련 설계 메모:
- 시즌 중에는 "다음 경기 준비"가 중심, 개인 훈련은 성장 용도.
- FM27 이전 Tactical Familiarity 시스템을 대체/확장하는 Tactical Effectiveness 시스템과 연결됨 ([S1], [S2]).

### 1.2 Tactical Effectiveness (FM27 핵심 신규, 훈련·전술·스카우팅 연결)

| 축 | 설명 | 출처 | 버전 |
|----|------|------|------|
| Tactical Understanding | 선수들이 지시를 얼마나 이해하는지 | [S1], [S2] | FM27 |
| Player Ability | 선수 능력이 철학을 실행할 만큼 되는지 | [S1], [S2] | FM27 |
| Player Buy-In | 선수들이 접근법을 받아들이는 정도 | [S1], [S2] | FM27 |
| Next Match Information | 다음 경기 준비 맥락 | [S1], [S2] | FM27 |
| Tactical Complexity | 팀/선수/상대 지시의 양. 복잡한 계획은 시작이 느리지만 나중에 강해짐. 하위 리그에선 선수 능력이 안 받쳐 줄 수 있음 | [S1 (스니펫 상 존재), S2] | FM27 |
| 게이지 | Tactics, Training, Recruitment 화면과 스카우트 리포트에 표시. 이적 대상이 전술에 맞는지 힌트 | [S1] | FM27 |

숫자/임계값: 공개된 수치 없음 (S1 기준). 게이지 범위 미확인.

### 1.3 FM26 훈련 (숙련자 권장값, 커뮤니티)

| 항목 | 권장 | 출처 | 버전 | 비고 |
|------|------|------|------|------|
| 팀 훈련 강도 상한 | Medium 이하 유지 | [S8] | FM26 | 부상 위험 억제 목적. 서드파티 |
| 개인 강도 | Automatic 권장 | [S8] | FM26 | |
| 강도 피크 타이밍 | 경기 2일 후 피크, 이후 점진 감소 | [S8] | FM26 | |
| 훈련 워크로드 | Light 또는 Average 권장 (Heavy는 세션 품질 저하, 성장 둔화) | [S8] | FM26 | |
| 컨디션 낮은 선수 | 풀 컨디션 아닌 선수는 피치/헬스 작업 금지 권장 (fm-arena 스니펫) | 스니펫 (미검증) | FM26 | |
| 프리시즌 | 주 1회 친선경기 (토요일) 권장, 시작 45~60분 메인 11명 | [S8] | FM26 | |
| 고강도 6주 연속 | 프리시즌 고강도 6주 연속 → 근육 부상 위험 | [S3] (스니펫 포함) | FM26 | 서드파티, 미검증 수치 |
| 연전 | 살인적 일정 기간에는 회복/경기 준비로 전환 | [S3], [S8] | FM26 | |
| 훈련 평점 기반 칭찬/질책 | 월 1회, 7.5 이상 칭찬 / 6.5 이하 질책 | [S8] | FM26 | |
| 훈련 평점 기준 (구버전) | 주 1회, 7.9 이상 칭찬 / 6.5 미만 질책 | [S25] | FM22 | 버전 다름 |
| 시즌 말 강도 | 마지막 주 강도 낮추기 (회복이 성장보다 중요) | [S20] | FM26 | |
| 시즌 전 강도 | 고강도 프리시즌은 시즌 2주 전까지, 프리시즌은 충분히 길게 | [S12] | FM15 | 오래된 가이드 |

체크 포인트 (커뮤니티 공통 합의): 강도를 높이면 성장은 빨라질 수 있으나 부상 위험과 컨디션 하락이 함께 온다는 것. "더블 강도가 80% 컨디션에서도 성장을 높이는가"는 논쟁 있음 (fm-arena 스니펫, 미검증).

### 1.4 훈련이 Familiarity · Sharpness · 부상 · 성장에 주는 영향

| 축 | 확인 결과 | 출처 | 버전 |
|----|----------|------|------|
| Familiarity (전술 친숙도) | FM27에서는 Tactical Effectiveness의 Understanding 축과 연결. FM26까지는 Tactical Familiarity. 훈련으로 올린다는 설명은 있으나 구체 메커니즘 미확인 | [S1] (FM27), [S12] (구버전 언급) | FM27/FM15 |
| Match sharpness | 훈련이 아니라 실제 경기 출전/친선으로 유지. 휴식은 컨디션과 함께 sharpness도 떨어뜨림 (Recover/Rest 옵션 설명) | [S11] 설명은 FM21 | FM21 (범용 메커니즘 추정, 미검증 현행) |
| 부상 위험 | 강도, 워크로드, 부상 이력, 감독 Medical 스태프 영향 | [S8], [S12], [S10] | FM26/FM15 |
| 성장 | 훈련 강도가 과하면 성장 둔화 주장 (Heavy 워크로드) | [S8] | FM26 |
| 사기 | 과도한 강도와 추가 요청이 불만을 만듦. 비어있는 코치 역할이 불만을 만듦 (각 훈련 카테고리 담당자 필요) | [S25] | FM22 |

### 1.5 숙련자들이 실제로 만지는 빈도 (추정 + 근거)

- 주간 스케줄은 시즌 초에 세팅하고, 전술/부상 변화 시 조정. 반복 세팅 유지를 위해 FM27은 복사 기능이 돌아옴 ([S1]).
- 월 1회 선수별 칭찬/질책을 하는 식이 가이드에서 자주 보임 ([S8], [S25]). 즉 훈련 탭은 "주간 편집이 아니라 월간 점검"이 권장 패턴.
- 연전 주간 · 시즌 말 · 경기 2일 후 조정이 공통 패턴 (S8, S20). 실제 빈도에 대한 정량 데이터는 찾지 못함 (미검증).

---

## 2. 의무 (Medical), 피로, 부상

### 2.1 Condition / Fatigue / Match Sharpness 정의 (FM21 기준, 현행 확인 필요)

| 개념 | 정의 | 출처 | 버전 |
|------|------|------|------|
| Condition | 경기일 신체 준비도. 원정/국제 경기 이동이 많으면 빨리 떨어짐 | [S11] | FM21 |
| Fatigue | 누적 부하. Sports Scientist 화면에서 확인. 부상 위험 외에도 실력 저하 신호 | [S11] | FM21 |
| Match Sharpness | 숨겨진 속성. 실제 경기 감각. 커뮤니티 테스트에서 condition보다 영향이 큼 (비공식) | [S11] (커뮤니티 해석, 스니펫) | FM21 |
| Sharpness 표시 | 퍼센트 대신 "Excellent", "Great" 같은 서술형 등급 | [S11] | FM21 |
| 툴팁 항목 | Overall Risk of Injury, Match Load, Training Load, Injury Susceptibility, Fatigue | [S11] | FM21 |
| 휴식 옵션 | "Recover (drop a little)" vs "Rest (drop more)": 둘 다 condition과 sharpness를 떨어뜨림 | 스니펫 (realsport 계열, 미검증) | FM21+ |
| 컨디션 85% 이하 | 부상/저조 위험 기준 제시 | [S20] (서드파티 FM26, 숫자 미검증) | FM26 |

FM27 변화 (확정):
- 스태미나 시스템 개편. 활동 거리, 반복 스프린트, 회복 시간, 후반 피로 영향. 교체의 중요성 상승 ([S5], [S6]).
- 신체 정보 표시: 스케줄 화면에서 주간 부하 시각화 ([S1]).
- 개발 빌드 기준 수치는 없음.

### 2.2 부상 · 군집 (FM26 불만)

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 군집 현상 | "부상이 한 명씩이 아니라 2~3명씩 묶여서 온다"는 관찰. 과거엔 드물었다는 주장 | [S9] | FM26 |
| 사례 | 같은 훈련 세션에서 주전 4명 부상 스크린샷 | [S9] | FM26 |
| 기타 사례 | 독감으로 스쿼드 절반, 체육관 사고, 휴식일 부상 | [S9] | FM26 |
| 원인 가설 | 운, 훈련 로직 가혹화, 고강도 스케줄, 시설 품질, 코치 과부하, 스태프 부재 | [S9] | FM26 |
| 공식 대응 | 패치노트에서 훈련 부상 문제 미언급 (기사 시점). 이후 패치 효과는 미확인 | [S9] | FM26 |
| 커뮤니티 모드 | 부상 약 30% 증가 모드. 저자 주장: 원본 게임이 부상을 약 30% 낮게 잡음. 로테이션/스쿼드 두께가 필요하다는 결론 | [S10] | FM26 (모드) |
| 모드 평가 | "부상 너무 적다" vs "과하다" 의견 갈림 | [S10] | FM26 |
| AI 팀 부상율 | 하드코딩이라 바꿀 수 없다는 주장 (커뮤니티, 미검증) | [S10] | FM26 |

### 2.3 Medical Centre · Physio · Sports Scientist

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 역할 분담 | Physio = 회복 · 치료, Sports Scientist = 예방 · 컨디셔닝 | 스니펫 (FM17~21 가이드, 미검증 현행) | FM17-21 |
| 핵심 속성 | Physio = Physiotherapy, Sports Scientist = Sports Science | 스니펫 (PCGamesN FM24) | FM24 |
| 부상 위험 요소 | 부상 민감도(susceptibility), 훈련·경기 워크로드, 부상 이력, 컨디션, sharpness | 스니펫 (FM18 가이드, 미검증) | FM18 |
| 메디컬 리포트 | 선수 프로필 > Reports > Medical Report에서 Match Load, Training Load, Injury Susceptibility 확인 | 스니펫 (FM17-21, 미검증) | FM17-21 |
| 실무 팁 | 부상 민감한 선수 영입 회피, 물리치료 슬롯 채우기 | [S8] (physio 슬롯 언급), 스니펫 | FM26 |
| FM27 Medical Centre | 부상 진행 상황이 Medical Centre, 피트니스 리포트, 복귀 훈련 메시지, 선수 상태 툴팁에 표시. 피트니스 테스트 결과는 한 표로 정리 | [S4] | FM27 |

### 2.4 FM27 뇌진탕 (Concussion) 프로토콜

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 도입 | 머리/얼굴 부상 처리를 재설계. 전직 선수 의료진 자문 | [S4] | FM27 |
| 복귀 조건 | 뇌진탕 회복 프로토콜. 복귀하려면 **신경과 의사의 명시적 승인** 필요 | [S4] (PFA 의료팀과 개발) | FM27 |
| 미확인 | 회복 기간, 경기 내 영향, 교체 규칙 등 수치/세부 메커니즘 없음 | [S4] | FM27 |

### 2.5 로테이션 · 워크로드 관리 (숙련자 패턴)

| 패턴 | 출처 | 버전 |
|------|------|------|
| 성적이 좋아도 정기적으로 로테이션 (피로 · 부상 예방) | [S20] | FM26 |
| 연말 연휴 일정에는 로테이션 집중 | [S20] | FM26 |
| 큰 경기 직전이 아니라 직전 경기가 아닌 "큰 경기 전에 쉬게 하기" | [S20] | FM26 |
| 연전 후 다음 날은 회복 전용 | [S3] | FM26 |
| 기록적으로 부상이 많을 때: 스쿼드 깊이 확보 | [S10] | FM26 |
| 1월 6개월 임대로 수비 등 핵심 포지션 부상 공백 메우기 | [S20] | FM26 |

---

## 3. 스태프 (Staff)

### 3.1 중요한 역할과 속성 (FM20 기준 → 기본 구조는 유지된다고 판단, FM26 세부는 검증 필요)

| 역할 | 주된 일 | 우선 속성 | 출처 | 버전 |
|------|--------|-----------|------|------|
| Assistant Manager | 팀 선택, 팀토크, 기자회견, 친선, 훈련 대행 | Coaching, Judging Player Ability/Potential, Tactical Knowledge, Man Management | [S13] | FM20 |
| Director of Football | 이적, 계약 협상, 스카우팅 | Judging Ability/Potential, Negotiating, Reputation | [S13], [S7] | FM20/FM26 |
| Technical Director | 스태프 영입/방출, 스태프 계약 | Judging Staff Ability, Negotiating | [S7] (FM26 공식 소개 문구), [S13] | FM26 |
| Chief Scout | 스카우팅 배정, 상대 분석 보고서 | Judging Player Ability/Potential | [S7] | FM26 |
| Physio | 치료 · 회복 | Physiotherapy | [S13] | FM20 |
| Sports Scientist | 부상 예방 · 컨디셔닝 | Sports Science | 스니펫 (미검증) | FM24 |
| Data Analyst | 팀/선수 데이터 해석 · 보고 | Judging Team/Player Data, Presenting Data | [S13] | FM20 |
| Head of Youth Development | 유스 육성, 뉴젠 | (미확인) | [S13] | FM20 |
| Set Piece Coach | 코너/프리킥 루틴 | Set Pieces | 스니펫 (미검증 FM26) | FM24/26 |

채용 원칙:
- 스태프 채용 시 Judging Staff Ability가 핵심, Negotiating과 Reputation 보조 (S13, 스니펫).
- 조언의 신뢰도는 조언자 속성에 따라 다름. 신규/저평점 스태프 조언은 "pinch of salt"로 받아들이라는 권고 ([S13]).

### 3.2 조언/미팅 시스템

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 조언 전달 | 받은 편지함 이메일, 뉴스 티커. 클릭 시 조언자의 지식 수준 표시 | [S13] | FM20 |
| 미팅 주기 | 주간, 격주, 월간, 3~6개월, 경기 전 | [S13] | FM20 |
| FM26 Advice 메뉴 | Coaching, Recruitment, Development, Staffing 조언 드롭다운 (포털) | [S22] | FM26 (프리 릴리스) |
| FM26 Assistant 매치 조언 | 경기 중 조언이 xG, xA를 반영. 리드 시 템포 낮추기 제안 | [S15], [S16] | FM26 |
| 팀토크 피드백 | 스쿼드 화면 Team Report 탭에서 "last match"로 팀토크 효과 확인 | [S18] | 2014 |

### 3.3 책임 위임 (Delegation)

FM26 메뉴 경로: Club > Staff > Responsibilities > Delegation ([S7] 및 검색 스니펫). 약 120개 책임이 9개 업무 영역으로 나뉨 (스니펫, 미검증).

| 책임 | 숙련자 권장 | 출처 | 버전 |
|------|------------|------|------|
| 친선 경기 | Assistant Manager에게 위임 가능 | [S7] | FM26 |
| 기자회견 | 다른 스태프에게 위임 가능. 단 대외 이미지 통제 감소 우려 | [S7], [S13] | FM26 / FM20 |
| 세트피스 | Set Pieces + Tactical Knowledge가 높은 코치 또는 AM | [S7] | FM26 |
| 스카우팅 | Chief Scout가 배정~상대 보고서 대부분 관리. DoF가 대행 가능 | [S7] | FM26 |
| 계약 협상 | DoF에게 위임 (Judging Player Ability/Potential + Negotiating). 단 "재계약은 DoF/TD에게 맡기지 말라"는 의견도 있음 | [S7] vs [S13] | FM26 vs FM20 (의견 충돌) |
| 스태프 영입 | TD (Negotiating, Judging Staff Ability) | [S7] | FM26 |
| 팀토크 | 본문 미언급 (S7). 수동 유지가 일반적이라는 점은 S13/S20 기준 | [S13], [S20] | FM20/FM26 |
| 개인 면담 | 본문 미언급. 핵심 선수 정기 점검 권장 | [S20] | FM26 |

Director of Football 모드: 공식 DoF 모드는 없고, 책임 위임으로 근접하게 구성 가능 (Staff > Responsibilities에서 본인 이적/계약 제외) ([S7] 스니펫 + 커뮤니티).

---

## 4. 세트피스 (Set pieces)

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 중요도 | 경기 엔진에서 세트피스가 얼마나 중요한지 정량 데이터 미발견 | (미확인) | — |
| 코너 루틴 구조 | 짧은 코너 오버로드 (짧은 패스 후 컷백), 파 포스트 오버로드 (2~3명이 파 포스트, 중앙 미드 늦은 침투), 긴 크로스 + 디코이 런, 백 포스트 (본문 설명 빈약) | [S21] | FM26 |
| 역할 | 키커: Technique, Composure, Crossing, Set Piece skill. 타깃: Jumping/Heading. 러너: Off the ball, Decisions | [S21] | FM26 |
| 타깃 존 설정 | "Attack Near Post", "Attack Far Post", "Go Forward", "Short corner" 등 | [S21] | FM26 |
| 수비 | FM27에서 코너 수비 근포스트 및 헤더 수비 개선 언급 | [S22] (프리 릴리스) | FM27 (프리뷰) |
| 세트피스 코치 | Set Pieces 속성이 핵심 (스니펫). FM24 기준 질문 6개로 루틴 초기 생성, 이후 수정 가능 | 스니펫 (FM24, 미검증 FM26) | FM24 |
| 루틴 저장 | 세트피스는 전술 파일에 저장되지 않음 (FM24 이후), 별도 로드 필요 | 스니펫 (FM Scout 커뮤니티) | FM24+ |
| 골키퍼 세트피스 참여 | FM27 전술 조정 예시로 "send the goalkeeper up for a set piece" | [S5], [S6] | FM27 |
| 프리킥 제스처 | FM27 프리킥 전 세트피스 제스처 추가 | [S4] | FM27 |
| 상대 분석 | 상대 세트피스 루틴(인스윙/아웃스윙, 노리는 포스트), 존 맵으로 첫 접촉 확인 | [S17] | FM24 화면 |

경험자 판단: 세트피스는 "루틴 세팅 한 번 + 위임 + 정기 점검" 패턴. 경기 중 직접 개입은 적음. 엔진 내 가중치는 미확인.

---

## 5. 경기 읽기 (Reading a match)

### 5.1 경기 중 보는 화면과 통계

| 화면/지표 | 용도 | 출처 | 버전 |
|----------|------|------|------|
| 2D 피치 뷰 (Match Overview) | 경기 중 전반 흐름, 중간 화면 | [S15], [S16] | FM26 |
| Match Overview의 데이터 카드 | 확장형 카드, 전술 조정 근거 | [S15], [S16] | FM26 |
| 어시스턴트 조언 (xG, xA 반영) | 경기 중 템포/전술 제안 | [S15], [S16] | FM26 |
| Heat Map, Action Zones | 경기 중 복귀 | [S6] | FM27 |
| Pass Map | 경기 후 표시 | [S6] | FM27 |
| 하이라이트 중 타일 교체 | 적응형 레이아웃 | [S6] | FM27 |
| Data Hub 상대 분석 5개 화면 | Overview, Scout Report, Analyst Report, Next Opposition's Performance, Stat Pack | [S17] | FM24 |
| Team Report Card / Squad Comparison / Zone map / Scatter / Match momentum | 상대 분석 및 팀 평가 | [S17] | FM24 |
| Analyst Report | 최근 5경기 긍정/부정 경향 | [S17] | FM24 |
| 포메이션 통계 | 최근 최대 20경기 | [S17] | FM24 |

### 5.2 xG / xGOT (일반 개념, FM 특화 검증 부족)

- xG = 슈팅 전 득점 확률. xGOT = 유효 슈팅 후 득점 확률 (골키퍼가 상대하는 슛 품질). 두 수치 차이는 마무리 품질을 나타냄 (스니펫 일반 해설, 미검증 FM 적용).
- 한 경기 샘플은 작다. 과/저 득점 이월은 여러 경기로 판단 (스니펫).
- FM 내 xG 데이터는 매치 분석 도구에서 계산 (FM21 Passion4FM 스니펫, 미검증).

### 5.3 하이라이트 모드 (Key / Extended / Comprehensive / Full)

| 모드 | 내용 | 출처 | 버전 |
|------|------|------|------|
| Key (기본) | 핵심 장면만. 나머지는 빠르게 지나감 | 스니펫 (GGRecon, WhatCulture) | FM24 |
| Comprehensive | 경기 흐름을 더 잘 파악 | 스니펫 | FM24 |
| Extended | 시즌 초 흐름 파악용 권장 | 스니펫 (FM Scout, FM21) | FM21 |
| Full | 전체 재생 | 스니펫 | FM24 |
| Dynamic Highlights | 경기 드라마에 따라 장면 수 증감 (접전은 많음, 큰 차이는 적음) | [S15], [S16], [S22] | FM26 |
| Highlight 속도 | 하이라이트 해설 속도 슬라이더 | 스니펫 | FM24+ |
| Past match 재생 속도 | FM27 과거 경기 재생 속도 옵션 | [S4] | FM27 |

### 5.4 개입 시점 (숙련자 패턴, 근거 있는 것만)

- 경기 중: FM26은 어시스턴트가 리드 시 템포를 낮추도록 제안 ([S15]). FM27은 Tactical Tweaks로 경기 중 개별/팀 조정 가능 (선수 측면 교체, 골키퍼 상승, 압박 강도 줄이기 등) ([S5], [S6]).
- Tweak은 켜 두면 유지되고 개수 제한 없음 (일부 충돌). 스태프가 시작/중단 시점 제안 ([S5]).
- 셔우트: FM27에서 정신 상태에 영향을 주도록 재설계, 반응은 성격 유형에 따라 다름. 효과는 dugout 피드에 요약 ([S5]).
- FM26 셔우트는 출시 때 제거됐다가 Content Update 1에서 복귀 (예정일 12월 초). 복귀 후에도 경기 결과/선수 경기력 직접 영향은 없다는 기사 주장 있음 (미검증) ([S14]).
- 팀토크 반응 확인: 2014 가이드 기준 "last match" 리액션 확인 ([S18]). 숙련자는 리액션을 보고 다음 토크 톤을 정한다.
- 개입하지 않는 경우: 경기 시작 직후 전술 대규모 변경, 평소 세팅과 이유 없는 차이 (미확인 — 커뮤니티 일반 패턴, 출처 부족).

### 5.5 Team talk 반응 요인 (구버전 가이드 기준)

| 요인 | 출처 | 버전 |
|------|------|------|
| 평판, 성격, 현재 사기, 최근 결과, 재임 기간 | 스니펫 (FM16 가이드) | FM16 |
| 개인 압박 속성 (Pressure): 낮으면 과한 압박에 상처 | [S18] | 2014 |
| 팀 상태에 따른 톤: 승리 팀 자신감 vs 패배 팀 긴장. 짧은 기간 메시지 반복 금지 | [S18] | 2014 |
| 하프타임 칭찬/질책 기준: 전반 평점 7 이상 칭찬, 6.7 미만 질책 (구버전) | [S18] | 2014 |
| FM27 리액션은 성격/맥락에 따라 다름 | [S5], [S6] | FM27 |

---

## 6. 선수 속성, 역할, 성격, CA/PA

### 6.1 속성 중요도 (fm-arena 커뮤니티 테스트 스니펫, 전부 미검증 원문 확인 불가)

| 주장 | 출처 | 버전 | 상태 |
|------|------|------|------|
| Pace, Acceleration이 가장 중요, 다른 속성 대비 약 3배 | fm-arena 스니펫 (테스터가 60개 속성 무작위 ~16,000경기) | FM26 추정 (버전 불명확) | 미검증 |
| 숨은/성격 속성은 CA를 소모하지 않음 | 같은 스니펫 | 미확인 | 미검증 |
| FM26 엔진 업데이트 26.2 (2월 11일), 이전 테스트 결과는 이관 불가 가능성 | fm-arena 스니펫 | FM26 | 미검증 |
| Composure 강화 (2배, FM24 비교) | fm-arena 스니펫 | FM24 | 미검증 (FM26 적용 불명확) |
| 포지션 숙련도 (with-ball/without-ball) 일치 중요, 두 값 20일 때 46.4% 승률 vs without-ball 4일 때 40.9% | fm-arena 스니펫 | 버전 불명 | 미검증 |
| 포지션별 가중치 test: 측정치 0.392 vs 포지션 가중치 0.329 | fm-arena 스니펫 | 버전 불명 | 미검증 |
| 측면 수비/측면 미드 포지션이 로테이션 민감 | fm-arena 스니펫 | FM26 | 미검증 |

FM27 공식 변화 (확정 + 개발 빌드):
- Anticipation, Off The Ball이 더 똑똑한 런을 만듦 ([S5]).
- 수비: Marking, Anticipation 비중 증가 ([S5]).
- 드리블링 기술 동작: Flair, Dribbling이 스킬 무브 가능 여부 결정 ([S5]).
- 멘탈 속성이 위치 선정과 판단에 더 큰 영향. 오프 더 볼이 낮은 선수는 잘못된 런으로 공간을 깨뜨림 ([S6]).

### 6.2 CA/PA/스타 (개념은 안정적, FM26 수치 미검증)

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| CA | 현재 능력, 훈련/출전으로 변동, 나이/부상/출전 부족으로 하락 가능 | 스니펫 (FM Scout CA/PA 가이드) | 범용 |
| PA | 잠재 상한. 범위는 실제로 ±기준 | 스니펫 | 범용 |
| 스타 등급 | 스태프 평가 기반 추정. 스태프 판단 능력에 따라 부정확 | 스니펫 | 범용 |
| 네거티브 PA 대역 (FM26 리스트) | PA -10 = 170~200, PA -9 = 150~180 등 | 스니펫 (FM Scout FM2026 리스트) | FM26 | 미검증 |

### 6.3 성격 (Personality)

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 분류 | Positive/Negative/Neutral 등급 + 미디어 대응 스타일(Confrontational, Evasive, Level-Headed, Media-Friendly, Outspoken, Reserved, Short-Tempered, Unflappable, Volatile) | [S19] | 2022 (버전 미기재) |
| 훈련 | Ambition, Professionalism이 높으면 훈련 성장과 노력 증가. Controversy가 높으면 훈련 지시 무시 | [S19] | 버전 미기재 |
| 사기/감정 | Pressure, Professionalism이 부정 감정 저항. Loyalty 높으면 낮은 임금 수용 | [S19] | 버전 미기재 |
| 경기력 | Pressure가 큰 경기에 도움. Temperament는 역경 시 침착. Sportsmanship 낮으면 더러운 플레이 기여 적음 | [S19] | 버전 미기재 |
| 매니저/미디어 상호작용 | Ambition 높으면 장래 긍정적 언급 원함. Controversy 높으면 팀토크/기자회견에서 비판 가능성 | [S19] | 버전 미기재 |
| FM27 셔우트 반응 | 성격과 맥락에 따라 반응이 다름 | [S5], [S6] | FM27 |
| 개발 상관관계 | Determination, Ambition, Professionalism이 성공률과 강하게 상관 (스니펫, 주장) | 스니펫 | 미검증 |

### 6.4 역할 (Roles)

- 역할 관련 상세 수치는 찾지 못함 (미확인). FM27 공식은 역할보다 "Mental attributes" 기반 판단 강조 ([S6]).

---

## 7. 미디어, 기자회견, 개별 대화, 팀 미팅

### 7.1 기자회견

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 현재 느낌 | "tedious", 같은 질문 은행 재사용 | [S24] | FM26 (프리뷰) |
| 제스처 | FM26에서 제스처 제거 (스니펫, sortitoutsi 가이드 403 → 미검증) | 스니펫 | FM26 |
| 영향 (보드, 팬, 미디어, 선수) | 선수 사기, 보드 인식, 클럽 이미지 등에 영향 (커뮤니티, 구버전 중심) | [S13], 스니펫 | FM20~24 |
| 칭찬 기준 | 선수 칭찬은 공개 칭찬 가능, 공개 비판은 필요 시에만 | [S20] | FM26 |
| 위임 | 어시스턴트에게 위임 가능. 공적 이미지 통제는 줄어듦 | [S7], [S13] | FM26/FM20 |
| 자신감 조절 | 팀 상태(자신감 vs 긴장)에 맞춰 답 | [S18] | 2014 |
| 무시 | 선수 사기에 영향 없으면 부정 기사는 무시 | [S20] | FM26 |

### 7.2 개별 대화 (Individual talks)

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 방식 | 칭찬/질책, 폼/결과 기준 | [S25] | FM22 |
| 훈련 평점 기준 | 7.9 이상 칭찬, 6.5 미만 질책 (주간, FM22 기준) | [S25] | FM22 |
| 폼 기준 | 최근 5경기 폼과 품행 | [S25] | FM22 |
| 월 1회 (FM26 가이드) | 훈련 평점 7.5 이상 칭찬, 6.5 이하 질책 | [S8] | FM26 |
| 공통 | 핵심 선수 정기 점검, 좋은 폼 칭찬, 발전 논의 | [S20] | FM26 |
| 사기 원인 | 출전 시간, 훈련 행복, 폼, 계약/임금, 이적 등 | [S23] | FM22 |
| 가치 | 소통이 핵심 관계 형성 요소 | [S23] | FM22 |

### 7.3 팀 미팅 · 팀토크

| 항목 | 내용 | 출처 | 버전 |
|------|------|------|------|
| 초기 미팅 | 클럽 분위기와 기대치를 크게 정함 | [S25] | FM22 |
| 경기 전 미팅 | 자기 신뢰 올릴 수 있으나 잘못 받아들여지면 역효과 | [S25] | FM22 |
| 팀토크 톤 | 승리 팀은 경계, 패배 팀은 자신감, 균형 팀은 침묵 | [S18] | 2014 |
| 셔우트 | FM26 셔우트 제거 → 복귀, FM27 재설계 | [S14], [S5] | FM26/27 |
| 사기 계기 | 출전 약속 (Promises) 파기, 주전 상태 변경 급변 | [S25] | FM22 |
| 출전 상태 (Playing time) | Star Player, Important Player, Regular Starter, Squad Player 등 11개 상태 (선수 수 기준 예시) | [S25] | FM22 |

---

## 8. 숙련 플레이어 vs 입문자 차이 (요약, 근거 있는 것만)

| 주제 | 숙련자 | 입문자 (추정) | 근거 |
|------|--------|--------------|------|
| 훈련 강도 | 상한 Medium, 경기 후 피크 | 최대 강도 | [S8], [S12] |
| 상태 관리 | 연전과 큰 경기 전 로테이션 | 주전 고정 | [S20] |
| 기자회견 | 위임 또는 짧은 답변 | 전부 직접 | [S7], [S24] |
| 경기 보기 | Extended 이상, xG와 맵 확인 | Key 하이라이트만 | 스니펫 |
| 부상 대응 | 스쿼드 깊이와 물리치료 | 주전 1명 의존 | [S10], [S20] |

---

## 9. 한계 · 미확인 목록 (중요)

1. FM27 훈련 세션 명칭, 강도 단계, 피로/부상 효과 수치는 공개 소스에 없음. 개발 빌드 기준 프리뷰만 존재.
2. FM27 뇌진탕: 신경과 승인만 확인. 회복 기간/경기 영향 미확인.
3. FM26 셔우트 현재 동작과 CU1 이후 실제 효과 미확인 (S14 기사는 CU1 직전).
4. 세트피스가 경기 엔진에서 차지하는 비중, 루틴 역할 가중치: 공개 자료 없음.
5. 속성 중요도 수치: fm-arena 원문 접근 실패 (404/검색 스니펫만). 전부 미검증.
6. 기자회견 세부 (FM26 제스처 제거, 질문 은행): sortitoutsi 가이드 403 → 스니펫과 프리뷰 기준.
7. 스태프 책임 위임 목록 (약 120개, 9개 영역): 검색 스니펫 기준, 미검증.
8. 많은 가이드가 FM20~24 기준. 임계값과 메커니즘 변경 가능성 큼.
9. Reddit 직접 접근 결과 없음 (검색 결과 중 FM27 훈련 관련 Reddit 스레드 못 찾음).

---

## 10. 경험자 친구가 옆에서 볼 때 하는 말 (관찰 → 발화 예시 톤)

- 훈련 화면을 열었을 때: "강도가 Medium 넘어가 있네. 경기 이틀 뒤에 피크 맞추는 게 보통이야."
- 연전 직전: "이번 주 로테이션 짜놨어? 연말 일정이면 주전 두 명은 쉬게 하는 게 나아."
- 부상이 한꺼번에 나왔을 때: "같은 세션에서 두세 명 나오면 강도랑 물리치료 슬롯부터 보자."
- 컨디션이 낮은 선수를 선발했을 때: "이 선수 컨디션이 낮은데 sharpness도 떨어져 있어. 한 경기 쉬는 게 낫다."
- 전반 후 셔우트/팀토크: "지금 팀이 긴장돼 보여. 자신감 메시지로 가는 게 맞아."
- 기자회견 질문 나왔을 때: "이거 어시스턴트한테 넘길 수도 있어. 다만 선수 사기 떨어질 말은 피하자."
- 세트피스 실점 후: "코너에서 근포스트 비면 상대가 거기만 본다. 루틴 타깃 다시 봐."
- 하이라이트를 Key로만 보고 있을 때: "Comprehensive로 봐야 흐름이 보여. 2~3경기 연속 이긴 뒤엔 특히."
- 선수 부상 복귀 직후: "뇌진탕이면 신경과 승인 없이는 못 나와. 메디컬 센터 확인."

---

## 11. 컴패니언 훅 (Companion hooks)

| 순간 / 신호 | 컴패니언 반응 아이디어 | 필요한 게임 데이터 | 확인 상태 |
|-------------|----------------------|-------------------|-----------|
| 훈련 강도가 팀 기준 (Medium) 초과 | 강도 조정 권고 | 팀 훈련 강도 값, 날짜, 경기 간격 | 권장값은 서드파티 (S8), FM26 |
| 경기 후 2일 피크 규칙 위반 | 피크 타이밍 지적 | 경기 날짜, 훈련 강도 기록 | 서드파티 |
| 주간 부하(load) 인디케이터 상승 | "다음 3주 부하가 쌓인다" | FM27 훈련 스케줄 부하 표시값 | FM27 공식 존재, 수치 미공개 |
| 한 세션에서 2명 이상 부상 (군집) | 강도/시설/스태프 확인 제안 | 부상 이벤트 목록, 날짜, 세션 종류 | FM26 커뮤니티 불만 (S9) |
| 연전/연말 일정 | 로테이션 제안 | 일정 목록, 선수 컨디션, 출전 시간 | S20 |
| 컨디션 85% 이하 선발 | 휴식 권고 | 선수 컨디션, sharpness 등급 | 85% 수치는 미검증 |
| sharpness 낮음 + 친선 없음 | 친선 권고 | sharpness 등급, 친선 일정 | FM21 정의 기반 |
| 뇌진탕 판정 | 복귀 승인 상태 알림 | 부상 유형, Medical Centre 상태, 신경과 승인 여부 | FM27 공식 (S4) |
| 팀토크 후 선수 반응 | 반응 요약 (긍정/부정) | 팀토크 종류, 선수 성격, 리액션 기록 | FM27 셔우트 반응 (S5) |
| 셔우트 적용 | "지금 셔우트가 잘 먹혔다" | 셔우트 종류, dugout 피드 | FM27 (S5) |
| 기자회견 질문 | 답변 톤 제안 | 질문 종류, 팀 상태, 선수 사기 | 기본 구조 미검증 |
| 개인 면담 필요 선수 | "A선수 최근 폼 떨어짐, 면담 해" | 선수 폼 (최근 5경기), 평점, 출전 상태 | FM22 기준 (S25) |
| 선수 출전 상태 불만 | 출전 약속 파기 경고 | Promises 목록, 출전 기대치 | FM22 기준 (S25) |
| 세트피스 실점 (근포스트) | 루틴 타깃 재검토 | 실점 위치, 루틴 설정 | 구조 FM26 (S21) |
| 경기 중 리드 + 후반 | 템포 낮추기 권고 | 점수, 시간, 팀 템포 | FM26 (S15) |
| 상대 세트피스 패턴 | 상대 코너 대비 | 상대 세트피스 기록 | FM24 화면 (S17) |
| xG와 실제 득점 차이 | "마무리 운 좋았다/나빴다" | xG, xGOT, 실점 | 일반 개념 (스니펫) |
| 하이라이트 모드 | "Comprehensive로 보라" | 하이라이트 설정 | 메뉴 존재 확인 |
| 성격 Controversy 높은 선수 | 훈련 지시 무시 가능 | 선수 성격 | FM 가이드 (S19), 버전 미기재 |
| 신인/유망주 CA/PA 대비 | 스타 등급 신뢰도 언급 | CA, PA, 스카우트 판정 | 미검증 |

데이터 요구 요약:
- 필수 상태: 훈련 강도 (팀/개인), 주간 부하 표시, 선수 컨디션, sharpness 등급, 부상 목록과 상태, Medical Centre 복귀 상태, 경기 일정, 팀토크/셔우트 기록과 리액션, 선수 성격, 최근 5경기 폼, 출전 상태와 약속, 세트피스 루틴과 실점 위치, xG/xGOT, 하이라이트 설정.
- 확인 필요: FM27 실제 게임에서 위 값들의 노출 방식 (프리뷰는 개발 빌드 기준).
