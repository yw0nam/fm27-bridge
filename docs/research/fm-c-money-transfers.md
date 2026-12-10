# Football Manager 돈·이적·계약·스쿼드 경제 리서치 (C 주제)

작성 기준일: 2026-11-13. FM27 정식 출시일은 2026-11-10이다.

## 0. 읽는 법과 신뢰도

- 태그: **[FM27]**, **[FM26]**, **[FM24 이하]**, **[실제 규정]**(현실 축구 규정, 게임 메커니즘 아님), **[미검증]**(검색 스니펫만 확인).
- "읽음"은 WebFetch로 본문 요약을 실제로 받은 출처다. 아래 표 S1~S25가 그것이다. 403/404/리다이렉트로 못 읽은 출처와 검색 결과 스니펫만 본 출처는 §10에 따로 적었다.
- WebFetch 결과는 요약 모델이 만든 것이므로, 수치나 문장 단위 인용은 원문으로 한 번 더 확인해야 한다. 특히 FM27 공식 기능 페이지는 요약 기준이다.
- **정정**: 초기 검색 스니펫은 "FM27에 Squad Cost Ratio가 없다"고 보였으나, FM27 공식 기능 페이지 요약([S1])에 "Squad Cost Ratio rules: New rules introduced in FM27" 항목이 있다. 즉 게임에 존재한다고 공식 발표되었다. 다만 임계치와 작동 방식은 공개 출처에서 확인하지 못했다(§2 참고).

## 1. 출처 목록 (읽은 것)

| ID | 출처 URL | 버전 | 주요 내용 |
|---|---|---|---|
| S1 | https://www.footballmanager.com/fm27/features/deeper-more-immersive-world | [FM27] 공식 | Transfer Deadline Day 복귀, Agent Offers가 창 전체에 걸쳐 Recruitment 화면에 노출, 판매 연동 fee(sell-on) Scout Report 표시, "Squad Cost Ratio rules" 신설, Global spending 재조정, AI 디렉터의 경험·리더십 가중 |
| S2 | https://www.fifplay.com/football-manager-27-tips-financial-management/ | [FM27] 가이드 | 이적예산/임금예산/잔고 3축, 분할지급(instalment) 미래 지출 누적, 계약 만료 직전 매각 경고, 무이적료 영입 시 에이전트·사이닝온 비용, 예비 예산 |
| S3 | https://www.fifplay.com/football-manager-27-features/ | [FM27] 공식 요약 | Tactical Effectiveness가 리크루팅·훈련과 연결, Scouting/Transfers UI 개선, Deadline Day 연출 |
| S4 | https://www.destructoid.com/football-manager-27-clubs-with-the-highest-transfer-budgets/ | [FM27] 시작 예산 | 시작 이적예산 상위 클럽 표 (아래 §1-1) |
| S5 | https://theprideoflondon.com/everything-you-need-to-know-when-starting-as-chelsea-on-fm27 | [FM27] 팬 가이드 | 첼시 시작 이적예산 £54m, 예산 조정 시 £63m, 다음 시즌 최소 £42m 보장 언급, 이사회 목표(유로파/챔피언스리그) |
| S6 | https://footballgpt.co/fm/fm26-free-agents | [FM26] 가이드 | 자유계약 비용 구조: 사이닝온 fee+주급×계약기간 합산, 에이전트 수수료, 보너스 비용 |
| S7 | https://footballgpt.co/fm/fm-finances | [FM26] 가이드 | 예산 3축, 슬라이더, 임금 상한 40~60%/10~20% 룰, 분할지급 매도 시 프리미엄, 스폰서, 이사회 요청 타이밍, FFP 제재 |
| S8 | https://sortitoutsi.net/football-manager-2026-club-transfer-budgets | [FM26] 시작 예산 | 클럽별 TB/WB 표 (아래 §1-1). 0원 예산 클럽 존재 |
| S9 | https://www.footballmanager.com/node/1052 | [FM26] 공식 | 시즌 전 팁: 예산 슬라이더, 이적 조항(clause) 판매, Recruitment Focus, TransferRoom 요구사항 게시 |
| S10 | https://www.footballmanager.com/node/1060 | [FM26] 공식 | 패닉 바이 금지, Loan Listed 필터, 계약 6개월 이하 선수 사전계약, 릴리스 조항, 자유계약·트라이얼 |
| S11 | https://www.footballmanager.com/node/980 | [FM26] 공식 | TransferRoom 리크루팅 개편: Requirements/Pitch Opportunities, 계약 기간 타일(12개월 미만 경고), 대출의 미래 fee·바이백 조항 증가, FFP가 AI 영입에 더 영향 |
| S12 | https://www.fmscout.com/a-fm26-recruitment-revamp.html | [FM26] 커뮤니티 요약 | S11과 동일 내용 교차 확인, AI 루머/대출 회수 개선 |
| S13 | https://www.footballmanager.com/the-dugout/delegating-success-football-manager-26 | [FM26] 공식 | 위임 메뉴, DoF가 선수 계약 협상(Judging Player/Potential + Negotiating), 스태프 계약 협상 |
| S14 | https://ingenuityfantasy.com/?p=11116 | [FM26] 커뮤니티 | FM26에 DoF 전용 모드 없음, 어시스턴트 매니저 위임 방식, 계약·이적은 여전히 플레이어 담당 |
| S15 | https://www.passion4fm.com/?p=23217 | [FM26] 도구 | FM Value Scout: 가치 점수(성적 55%, 가치/임금 33%, 나이·리그 12%), 저평가 탐색, 최소 출전 1,200분 페널티 |
| S16 | https://www.passion4fm.com/player-recruitment-guide-signing-perfect-players-on-football-manager/ | [FM24 이하] 2024-09 | 스카우트 보고서(일관성, 부상, 성격), 등급 F~A+, 분석가 보고서(5경기 이상), 역할 기준 검색 |
| S17 | https://www.passion4fm.com/football-manager-guide-squad-analysis/ | [FM20 예시, 2024-08] | 팀 리포트 → Squad DNA → Squad Depth, 임금 원가 비교(Comparison), 대출 월 250K 예시 |
| S18 | https://www.footballmanager.com/node/1108 (nl) | [FM27] 공식 | Tactical Effectiveness는 다음 심층 기사 예고만 있음. Tactical Tweaks 설명 |
| S19 | https://www.footballmanager.com/features/introducing-intermediaries-and-offloading-players | [FM24] 공식 | 중개인(intermediary) 수수료 최대 이적료의 10%, 빠른 속도는 비용 상승, 마감일에는 능력 낮은 중개인 실패 가능 |
| S20 | https://www.fmscout.com/a-fm24-new-transfer-and-finance-systems.html | [FM24] | 음수 이적예산(마이너스 허용), 이사회 개입, 임금예산 잠김(FFP 근접), 관리 체제(administration), 대출 수입·지출 분리 |
| S21 | https://www.realsport101.com/article/football-manager-2024-transfer-guide | [FM24] | 이적료 분할지급의 시즌 단위 차감, 애드온(출장·득점·경쟁 보너스), 미래 fee 비율 vs 이익 비율, 매각 시 50% 미래 fee 권장, 대출 매각(옵션 fee) |
| S22 | https://fmprojects.substack.com/p/handling-lowball-loan-offers | [FM24 추정, 2024-03] 개인 블로그 | 대출 제안이 극단적으로 낮다는 불만. 해결책은 본문 잘림으로 미확인 |
| S23 | https://www.fmscout.com/q-34644-FM26-Transfer-Market.html | [FM26] 포럼 | 릴리스 조항이 시장가보다 낮으면 헐값 입찰 유발, 계약 갱신 후 조항 제거/상향 권장, 오퍼 거부 후 '사기 유지용' 수락 사례(미확인 버그 가능성) |
| S24 | https://www.fmscout.com/q-21345-Directors-of-Football-and-how-I-underestimated-them.html | [FM20] 유저 기록 | DoF 협상 능력 차이(17 vs 13)에 따라 계약 비용·조항 구조가 달라짐, 주급 조정 |
| S25 | https://www.premierleague.com/en/news/4467022/new-premier-league-financial-system-explained | [실제 규정] 공식 | SCR 85%/115%, 레벨리, 승점 공제, SSR 3대 테스트. **FM 메커니즘 아님** |

§10에 적은 것은 읽지 못한 출처다(403/404/리다이렉트/스니펫만).

### 1-1. 시작 예산 참고 (게임 데이터가 아닌 출처 기준)

| 클럽 | 리그 | 이적예산 | 출처·버전 |
|---|---|---|---|
| Arsenal | PL | £152.7m | S4 [FM27] |
| Brighton | PL | £67.7m | S4 [FM27] |
| Bournemouth | PL | £54.5m | S4 [FM27] |
| Chelsea | PL | £52.1m (S5는 £54m로 표기, 차이 미확인) | S4 / S5 [FM27] |
| Manchester City | PL | £48.9m | S4 [FM27] |
| Liverpool | PL | £43.3m | S4 [FM27] |
| Real Madrid | LaLiga | £42.95m | S4 [FM27] |
| Barcelona | LaLiga | £21.5m | S4 [FM27] |
| Burnley | PL | TB £1m / WB £1.3m | S8 [FM26] |
| Rangers | SPFL | TB £0 / WB £0.57m | S8 [FM26] |

FM26 표(S8)에는 Brighton TB £100m/WB £1.5m, Man City TB £47.3m/WB £5.3m, Liverpool TB £41.2m/WB £5m, Sporting CP TB £51.9m/WB £0.87m 등이 있다. **단위는 파운드 스털링 백만(£m)이다. 임금예산(WB)이 주간인지 연간인지는 출처에 명시되지 않았다**(S8 "remaining wage budget"). 시작 예산은 FM26과 FM27이 다르다(예: Brighton TB 100 → 67.7). 원 출처가 "현재 가능한 예산"인지 "기본값"인지도 표마다 다르다. 버전 간 직접 비교는 하지 말 것.

## 2. 질문 1: 예산 구조

| 항목 | 설명 | 버전 | 출처 |
|---|---|---|---|
| 이적예산(Transfer budget) | 일회성 영입 자금. 판매·분할지급 차감도 여기에 영향 | [FM26][FM27] | S2, S7, S9 |
| 임금예산(Wage budget) | 주간 임금 총액. 반복 지출 | [FM26][FM27] | S2, S7, S8 |
| 예산 슬라이더 | 이적예산과 임금예산 사이를 옮김. 임금 쪽으로 옮기는 것이 "안전한" 방향이라는 가이드 | [FM26] | S7, S9 |
| 잔고(Balance) | 현금 여력. 이적예산과 별개 | [FM26][FM27] | S8(분리 언급), S2 |
| 예산 상향 요청(Board request) | 이사회에 이적예산 증액 요청. 성적과 이사회 신뢰가 성공률에 영향 | [FM26] | S7(요약). 세부 원문은 §10 미확인 |
| 마이너스 이적예산 | 과지출 시 예산이 음수가 됨. 선수 매각이나 조항 판매로 메워야 함. 기한 내 회수 못하면 이사회가 예산을 통제하고 매각을 강행 | [FM24] | S20 |
| 임금예산 잠금 | FFP 위반 근접 시 임금예산이 잠김. 임금을 못 주면 선수협회 개입과 이적 금지 | [FM24] | S20 |
| 재무 보고서(Finances) | 수입·지출, 장기 약정(분할지급) 누계, 대출 수입·지출 별도 집계 | [FM24] 기능 존재, [FM26][FM27] 정확한 화면명은 미확인 | S20, S2 |
| 미래 약정(분할지급) | 분할 지급은 현재 예산이 여유로워 보여도 이후 시즌 예산을 잠식 | [FM27] | S2 (예: 5m × 3 = 15m 약정) |

**"Balance / Projected balance / 부채" 의미**: 공개 출처에서 "projected balance"의 정확한 계산식은 찾지 못했다(미검증). S7은 "Projected Finances" 화면을 분기마다 확인해 손실 추세가 보이면 일찍 줄이라고 권한다. 과지출이 장기화하면 이적 금지, 관리 체제(administration), 청산까지 갈 수 있다고 적었다(S7, FM26). 부채(debt)의 구체적 메커니즘과 이사회 긴급 자금 지원 조건은 FM26·FM27 원문에서 확인하지 못했다. 긴급 자금은 "최후의 수단"으로만 언급됨(S7).

**수입원**: 스폰서십과 굿즈는 성적, 트로피, 대형 영입, 평판에 따라 오른다(S7, FM26). 승격·강등 후 티켓·스폰서 변동 뉴스(S20, FM24). FM27 수입 항목은 미확인.

## 3. 질문 2: FM27 규정

| 규칙 | 게임 내 정보 | 출처·상태 |
|---|---|---|
| **Squad Cost Ratio (FM27)** | 공식 기능 페이지 요약에 "Squad Cost Ratio rules, New rules introduced in FM27"과 "Global spending readjusted"가 있음. **임계치, 계산식, 위반 시 제재는 찾지 못함** | [FM27] S1 (요약). 세부 **미검증** |
| 실제 PL SCR 참고치 | 스쿼드 비용/수익 ≥85% 녹색 임계, 115% 적색 임계, 초과 시 레비와 승점 공제 (6점 + 6.5m당 1점) 등. 게임 수치가 이와 같은지는 **미검증** | [실제 규정] S25 |
| FFP (FM24) | 위반 시 스쿼드 규모·이적 지출 제한, 벌금, 대회 수입 보류. 청산 시 이적 자금 회수 | [FM24] S20 |
| FFP (FM26) | "FFP가 AI 영입에 더 큰 영향" (S11). 구체 기준은 없음 | [FM26] S11 |
| 유소년 매각 | 유소년 판매는 FFP상 순이익으로 계산, 보유 선수 판매는 장부가 초과분만 이익 (FM26 가이드) | [FM26] S7 |
| 상각(Amortisation) | 이적료는 계약 기간 동안 나눠 비용 처리. FFP 계산에 영향 | [FM26] S7 |
| 취업허가(Work permit) / ESC | FM26에서 외국인 영입 시 허가 신청, 실패 시 거래 무산 가능 | [FM26] 간접 출처 Operation Sports(403, 미독) 스니펫 [미검증]. FM24 가이드 기준 자동 신청·항소 가능 [FM24] (Twinfinite 스니펫, 미독) |
| 홈그로운/등록 | FM26 가이드는 "등록 규칙은 세이브 설정에 따름"이라고만 함 | [FM26] S6 |

**권고**: FM27에서 SCR 수치를 가정하고 조언하지 말 것. 컴패니언은 "지금 SCR/예산 한계에 걸렸다"는 상태를 게임 데이터에서 읽는 방식으로만 말해야 한다(§8 참고).

## 4. 질문 3: 리치 클럽 플레이

| 주제 | 가이드 요지 | 출처 |
|---|---|---|
| 임금 구조 | 최고 연봉자가 천장이 된다. 주력은 최고 연봉자의 40~60%, 유스는 10~20% 선에 맞춘다. 최소 수용 금액 제시, 보너스(출장·득점·클린시트)로 보상 | S7 [FM26] |
| 임금 총액 계산 | 주급 £30k면 연 약 £1.56m (보너스 제외). 사이닝온·에이전트·보너스·인상 조항까지 합산 | S2 [FM27] |
| 불필요한 벤치 연봉 | 벤치 자원에게 주전급 임금을 주지 말 것. 임금 분포는 Comparison 탭의 유닛별 원가로 확인 | S2 [FM27], S17 [2024] |
| 스쿼드 비대 | 뚜렷한 기준은 미확인. 실무 체크: 같은 포지션 경쟁자 수, 고임금 저품질 MF를 매각 후보로 삼는 방식 | S17 [2024] |
| 매각으로 재원 | 계약 만료 직전 매각보다 여유 있을 때 매각. 전술에 맞지 않거나 임금 대비 기여가 낮은 선수 우선 | S2 [FM27] |
| 대형 영입 전 자문 | "이번 시즌 목표를 놓쳐도 감당 가능한가?" 질문을 먼저 던지라는 가이드 | S2 [FM27] |
| 이사회 목표 | 이적예산과 함께 이사회 목표가 정해짐. 챔피언스리그 목표를 올리면 압박도 같이 올라감 | S5 [FM27] |
| 이사회 요청 | 성적과 관계가 좋을 때 성공률이 높고, 자주 요청하면 불편해함. 목표 약속을 신중히 할 것 | S7 [FM26] |

## 5. 질문 4: 푸어 클럽 플레이

| 수단 | 요지 | 버전·출처 |
|---|---|---|
| 자유계약(Free agents) | 사이닝온 fee, 에이전트 수수료, 임금 요구를 합산해 비교. 낮은 주급에 큰 사이닝온은 싸지 않을 수 있음. 하부 리그·예산 0 세이브에 유용 | [FM26] S6, S10 |
| 트라이얼 | 능력치 빠른 확인용. 세이브 설정에 따라 가능 여부 다름 | [FM26] S6, S10 |
| 대출-in | 대출료와 월 임금 분담을 함께 확인. 대출 수수료는 월 단위로 발생 가능 | [FM26] S2; S17 (€250K/월 예시) [2024] |
| 대출-out | 어린 선수에게 출전 기회. 대출 조건에서 미래 fee·바이백 옵션을 붙일 수 있음 (FM26 증가) | [FM26] S9, S11 |
| 대출 제안 | 낮은 제안이 반복된다는 불만. 해결법은 원문이 잘려 미확인 | [FM24 추정] S22 |
| 대출-to-buy | 구매 의무(mandatory) 대신 선택(optional) 옵션이 리스크가 낮음 | [FM24][FM26] S21, S10 |
| 보스만(Bosman)/사전계약 | 만료 6개월 이내 선수는 이적료 없이 협상 가능. 유럽 계약은 보통 6월 만료 | [FM26] S10. 세부 규칙 미검증 |
| 이적료 분할 지급 | 예산 현금흐름을 살리지만, 판매측이 총액을 올리거나 프리미엄 요구 | [FM26] S7; [FM24] S21 |
| 판매 연동 fee (sell-on) | 미래 fee 비율 vs 이익 비율. 이익 비율이 안전. 신인은 50% 권장 (커뮤니티) | [FM24] S21 (커뮤니티 권장). [FM27] S1: 판매 연동 fee가 Scout Report에 보이고 클럽이 더 요구 |
| 바이백 조항 | 대출 계약에 미래 fee/바이백이 붙는 경우가 늘었음 | [FM26] S11 |
| 애드온 조항 | 출장·득점·경쟁 보너스로 지급 지연. 주전급 영입에는 출장 조항 회피 권고 | [FM24] S21 |
| 중개인 | 최대 이적료 10%. 빠르지만 비용 증가. 마감일엔 능력 낮은 중개인 실패 가능 | [FM24] S19 |
| 유소년 매출 | 유소년 판매가 순이익. 아카데미 선수 판매가 재원 | [FM26] S7 |
| 저평가 발굴(Moneyball) | FM Value Scout: 가치 점수 성적 55%, 가치·임금 33%, 나이·리그 12%. CSV 내보내기 후 웹에서 순위화 | [FM26] S15 (외부 도구, 게임 데이터 추출 필요) |
| 릴리스 조항 | 시장가보다 낮은 조항은 헐값 입찰 유도. 계약 갱신 후 조항 상향 또는 제거 | [FM26] S23 |

**스카우팅 기법(Moneyball)**: 평판·별점보다 비용 대비 산출을 본다. 출전 분 수가 적은 고득점은 과대평가 위험(S15). 어린 선수 가치 보너스, 고령 선수 감점(S15).

## 6. 질문 5: 계약

| 주제 | 게임 내 메커니즘(출처 요지) | 버전 |
|---|---|---|
| 만료 임박 | 계약 6개월 이하 선수는 타 클럽과 사전 협상 가능. 이적료 없이 영입. 재계약을 미리 해야 자유이적을 막음. Recruitment Overview의 계약 상태에서 확인 | [FM26] S4(node/1060), S11(12개월 미만 타일) |
| 재계약 위임 | DoF 또는 어시스턴트가 재계약 처리. 제안은 예산과 선수 요구 기반으로 자동 제안 가능 | [FM26] S13, 커뮤니티 확인 |
| 약속(Promises) | 계약 협상 전 약속을 정해야 함. 약속 파기는 선수 불만 | [FM26] 검색 요약 (미독) |
| 임금 요구와 보너스 | 보너스(출장·득점·클린시트)를 기본급 대신 쓰는 것이 권장. 기본급 올림 대신 보너스 | [FM26] S7 |
| 인상 조항 | 승격·계약 기간 인상 조항 등으로 미래 비용 증가 | [FM27] S2 |
| 릴리스 조항 | 높으면 보호, 낮으면 헐값 공격 대상 | [FM26] S23 |
| 감봉 조항 | 강등 시 임금 삭감 조항 | [FM26] S7 |
| 선수 계약 기간 | 나이별 기준은 출처에서 찾지 못함 | 미검증 |
| DoF 협상 능력 | 협상(Negotiating)이 높을수록 계약 비용과 조항 구조가 좋아짐. 가장 강하게 영향 받는 능력은 Judging Player/Potential과 Negotiating | [FM26] S13; [FM20] S24 |
| 에이전트 수수료 | 계약 비용 항목. 고정 금액은 미확인 | [FM26] S6 |
| FM27 젊은 선수 | 계약·이적 협상에서 출전 시간을 더 중요하게 봄 ("스텝핑스톤" 약속) | [FM27] S1 |

## 7. 질문 6: 이적 창과 AI 입찰

| 주제 | 내용 | 출처·버전 |
|---|---|---|
| 여름 창 vs 1월 창 | 여름이 기본. 1월은 부상·정체 대응 중심. 시즌 중 창 특성 차이에 대한 상세 자료는 미확인 | 미검증 |
| 마감일(Transfer Deadline Day) | FM26에서 빠졌다가 FM27에 복귀. 마감 연출 강화 | [FM27] S1, S3 |
| 에이전트 제안(Agent Offers) | FM27: 창 전체에 걸쳐 Recruitment 화면에 상시 노출, 마감에 가까울수록 증가 | [FM27] S1 |
| AI 입찰 행태 | FM24: 폼과 평판 가중, 감독 전술 빈틈 메우기, 백업은 잠재력 가중 | [FM24] S19 (관련 기능 공식 블로그) |
| AI 과대 요구 | FM26 포럼: 클럽이 과도한 가격을 요구한다는 불만. 공식 근거는 없음 | [FM26] S23 (유저 사례, 미확인) |
| 입찰 평가 | 가치, 임금 요구, 조항(릴리스), 분할지급 여부를 함께 봐야 함 | [FM27] S2 |
| 이적 조항 | 개인 수상 조항 (발롱도르, 득점왕) 추가 | [FM26] S11 |
| 팀 필요 | 강등권 클럽이 자산을 팔 가능성. 부상 테이블로 필요 포지션 파악 | [FM26] 간접 (footballmanager.com 검색 요약, 미독) |

**흔한 실수** (여러 출처 공통): 패닉 바이(부진·부상 직후 급하게 영입), 임금 과다, 분할지급 누적 무시, 자유계약 과지불, 계약 만료 직전 갱신(S2, S10). 전술에 맞지 않는 선수 영입(S2, S16).

## 8. 질문 7: 리크루팅 과정

| 요소 | 내용 | 버전·출처 |
|---|---|---|
| 리크루팅 허브 | 스카우팅과 이적을 한 메뉴로 통합. 리크루팅 목표 타일(이사회·팬 기대), Immediate Needs(스쿼드 플래너 연동), 계약 타일 | [FM26] S11 |
| 리크루팅 포커스 | 포지션, 리그, 나이 조건을 스카우트에 지정. 우선순위 설정. In/Out of Possession 역할 지정 가능 | [FM26] S9, S11 |
| 스카우트 보고서 | 등급 F~A+, 전술 적합(자연 적합 여부) 표시(FM26). 일관성, 부상 성향, 성격 정보 | [FM26] S11 (적합 표시), [FM24 이하] S16 (등급 체계) |
| 전술 적합(Tactical Fit) | FM26 스카우트 보고서가 현재 포메이션에 "자연 적합" 여부를 표시. FM27 세부 표시 방식은 미확인 | [FM26] S11. [FM27] 미검증 |
| Tactical Effectiveness | FM27 신기능. 스쿼드의 전술 적합도를 평가. 스카우팅·이적에도 연결된다는 발표. 상세는 FM27 공식 심층 기사 예고 상태 | [FM27] S3, S18 (예고만), 미검증 세부 |
| 속성 마스킹 | 출처에서 확인 못함 | 미검증 |
| 쇼트리스트 | 포지션·나이·역할별 분리 가능. 시즌별 활약 추적 | [FM24 이하] S16 |
| 분석가 보고서 | 5경기 이상 출전 후 생성 | [FM24 이하] S16 |
| 스카우트 능력 | Judging Player/Potential, Adaptability. 분석가는 Judging, Data Analysis, Tactical Knowledge | [FM24 이하] S16 |
| 스카우트 복수 관찰 | 등급 신뢰도를 위해 여러 번 관찰 | [FM24 이하] S16 |
| 스쿼드 분석 | 팀 리포트, 스쿼드 DNA(강점 속성으로 플레이 스타일 추정), 스쿼드 깊이 | [FM24 이하] S17 |
| 대출 제안 | 메시지 스팸 대신 Loan Listed 필터 | [FM26] S10 |
| 레코멘드 | DoF가 Requirements 응답을 추천 | [FM26] S11 |

## 9. 질문 8: 옆에서 보는 친구가 할 말

- "이번 시즌 목표를 놓쳐도 이 영입이 감당 가능해?" (S2)
- "분할지급이 세 시즌 쌓이면 다음 시즌 예산이 얼마나 남지?" (S2, S7)
- "주전급 임금이 최고 연봉자의 40% 밑으로 떨어지나, 벤치 선수에게 주전급 임금을 주고 있나?" (S7)
- "계약이 6개월 안에 끝나는 선수가 있는데 재계약 안 하고 있어." (S10, S11)
- "이 선수는 릴리스 조항이 시장가보다 낮다. 다른 클럽이 싸게 노릴 수 있어." (S23)
- "지금 패닉 바이 같아. 부상 한 명 때문에 사는 건 아닌지?" (S10)
- "이 선수 전술 적합도가 낮다고 나오는데 그래도 살 거야?" (S11, S18)
- "매각 가격이 판매 연동 fee 때문에 올라간 거야. 이 선수를 파는 건 수익이 적을 수 있어." (S1)
- "예산이 음수로 가고 있어. 이사회가 선수를 팔 수 있어." (S20, FM24. FM26/27 재현은 미확인)

## 10. 못 읽은 출처와 한계

| 출처 | 상태 |
|---|---|
| https://www.footballmanagerblog.org/database/fm27/recruitment | 403 |
| https://www.footballmanagerblog.org/2026/09/fm27-deeper-world-deep-dive.html | 403 |
| https://sortitoutsi.net/content/76366/fm26-guide-how-to-make-a-board-request | 403 (검색 스니펫만: 이사회 요청은 클럽 재무 안정 시 유리, 거절 시 축소 타협안 가능) [미검증] |
| https://sortitoutsi.net/content/77801/fm27-what-we-learned-from-chris-ama | 403 |
| https://sortitoutsi.net/football-manager-2027-richest-clubs | 403 |
| https://www.fminside.net/guides/staff-guides/56-director-of-football | 403 |
| https://www.passion4fm.com/football-manager-guide-to-buying-selling-players-transfer-contract-tips/ | 403 |
| https://www.operationsports.com/how-to-get-a-work-permit-in-football-manager-26 | 403 |
| https://www.videogamer.com/features/football-manager-brilliant-new-contract-calculator-save-your-club-millions | 404 |
| https://www.afkgaming.com/... (FM24 계약 협상) | 리다이렉트 |
| https://www.reddit.com/r/footballmanagergames | 접근 차단. 원시 커뮤니티 의견은 확보 못함 |
| https://www.fmscout.com/a-fm24-... / realsport101 FM26 recruitment hub | 403/404 |

**공백 목록 (미검증 항목)**: FM27 Squad Cost Ratio의 실제 임계치와 제재, FM27 Tactical Effectiveness의 스카우트 노출 방식, 이사회 부채·긴급 자금 메커니즘, 계약 기간의 나이별 기준, 속성 마스킹, FM26/27의 음수 이적예산 재현 여부, 사이닝온·에이전트 수수료 금액, 여름·겨울 창의 AI 차이.

**출처 수 정직하게 기록**: 본문 요약을 읽은 출처 25개(S1~S25, 공식·커뮤니티 혼합, 일부 FM20/FM24 기준)와 검색 스니펫만 본 출처 약 15개. 25개 이상이라는 목표는 읽은 기준으로 맞췄다. 다만 FM26·FM27 1차 자료(공식·최근 가이드)는 약 15개뿐이라 FM24 이하 자료 비중이 크다.

## 11. 컴패니언 훅 (Companion hooks)

| 순간·신호 | 반응 예시 | 필요한 게임 데이터 |
|---|---|---|
| 이적 입찰 수락 직전 | 임금 대비 가격, 분할지급 누계 질문 | 이적료, 분할지급 잔여 합계, 주급, 임금예산 잔여, 이번 시즌 목표 |
| 음수 또는 낮은 이적예산 | 매각 또는 조항 판매 고려 제안 | 이적예산 잔액, 음수 여부, 이사회 통제 상태 (FM24 기준 확인) |
| 임금예산 잠금 표시 | FFP 근접 경고 | 잠금 상태 플래그, 임금 총액, 임금예산 한도 |
| Squad Cost Ratio 근접 | 임금·상각 비중 설명 (수치는 게임 표시만 사용) | SCR 수치와 임계치 (FM27 게임 UI에서 읽기 필요, 미검증) |
| 계약 6개월 이하 핵심 선수 | 재계약 또는 사전 협상 권고 | 계약 만료일, 주전 여부, 선수 가치 |
| 릴리스 조항이 시장가 대비 낮음 | 헐값 공격 위험 알림 | 릴리스 조항 금액, 선수 시장가, 조항 상태 |
| 주급이 최고 연봉자 대비 과도 | 임금 체계 점검 제안 | 선수별 주급, 최고 주급, 출전 시간 |
| 대출 제안 금액 | 낮은 제안 항의 또는 옵션 제안 | 대출 제안 금액, 대출료, 월 임금 분담, 바이백·미래 fee 조건 |
| 패닉 바이 패턴 (직전 경기 부진 후 영입 시도) | 충동 영입 경고 | 최근 경기 결과, 부상 목록, 영입 시도 시각 |
| 판매 연동 fee가 있는 매각 후보 | 매각 가격이 올라가는 이유 설명 | Scout Report의 sell-on 필드 (FM27) |
| 전술 적합도 낮은 영입 | 포메이션 맞춤 경고 | 스카우트 보고서 자연 적합 여부 (FM26), Tactical Effectiveness 점수 (FM27, 미확인) |
| 보스만/사전계약 대상 | 만료 6개월 이내 협상 기회 알림 | 계약 만료일, 선수 소속 상태 |
| 이사회 목표 상향 | 목표 대비 예산 충분성 질문 | 이사회 목표, 이적예산, 성적 |
| 자유계약 선수 제안 | 사이닝온, 에이전트, 임금을 합산한 총비용 | 사이닝온, 에이전트 수수료, 임금 요구액, 계약 기간 |
| 청소년 매각 | 순이익으로 잡힌다는 재정 언급 | 매각 대상 유스 여부, 매각 금액 |

**우선순위 제안**: (1) 분할지급 누계와 음수 예산 감지, (2) 계약 만료 임박 선수, (3) 릴리스 조항 낮음, (4) 패닉 바이 패턴. FM27 SCR과 Tactical Effectiveness는 게임 UI를 실제로 확인한 뒤 훅을 만들 것.
