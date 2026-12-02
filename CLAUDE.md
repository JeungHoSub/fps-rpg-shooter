# 역병의 마을 (PROJECT: HUNT) — 작업 안내

## 맥락 (2026-12-02 사용자 확정)
- **킹덤 느낌의 1인칭 FPS + RPG**, 한국 시골 컨셉 (비 오는 밤, 조선 역병 망자). 최종 목표는 **휴대폰 앱**.
- **핵심 목표 두 가지:** ① RPG 성장의 쾌감 — 스테이지를 깰수록 더 좋은 총을 얻는다. ② 더 좋은 타격감.
- 휴대폰은 PC보다 FPS 몰입도가 낮다 → 그 빈자리를 성장 쾌감과 타격감으로 채운다.
- **지금은 기능이 너무 많다 → 핵심만 남기고 줄인다.** 나머지는 지우지 말고 꺼 두었다가 나중에 하나씩 다시 켠다.

## 완료 기준
- 주기적으로 빌드업하되, **위 목적에 맞는 것만** 한다.
- **화면을 보지 않고 한 작업은 완료가 아니다.** 바꾼 뒤 유니티 스크린샷을 직접 찍어 스스로 확인(셀프 피드백)한다.
  - 사용자 PC 연결(Remote Control) → 유니티 실행 → 스크린샷 → 확인. (클라우드에선 유니티 실행 불가)
  - 자동 스크린샷: `Unity.exe -projectPath <폴더> -executeMethod Hunt.EditorTools.AutoShotRunner.Run [-autoshot-stage 1]`
    → 시작 화면 5장 + 게임 3장을 `Screenshots/`에 저장하고 에디터를 닫음 (`Core/AutoShot.cs`, `Editor/AutoShotRunner.cs`, 메뉴 Hunt → 자동 스크린샷).

## 검증
- 셀프 피드백(스크린샷) 후 **사용자에게 확인을 받는다.** 방향이 다르면 사용자가 새 목적을 준다 → 그것이 최우선.
- 크레딧을 아낀다: 작게 나눠 작업, 자동 예약 작업(`trig_01CsfMcvJFCBg6SvvCs8uaSu`)은 꺼 둠 (사용자 요청 없이 켜지 않음).
- 답은 항상 **한국어**, 비개발자 눈높이로. 커밋 메시지도 한국어.

## 기술 사실 (꼭 알아야 할 것만)
- Unity 6.6 · Built-in RP(Standard) · 구 Input Manager(입력은 전부 `Core/GameInput` 경유) · UI는 IMGUI(`UI/HUD.cs`).
- 씬·프리팹 없음: `Core/GameBootstrap`이 Play 때 전부 코드로 생성. 에셋은 `Assets/Resources/`.
- 망자 = Mixamo `Resources/Mixamo` (+ 괴이의 산 `Resources/Monsters`), 애니메이션은 Playables(`Monsters/ZombieRig.cs`).
- **MonoBehaviour 필드 초기화에서 유니티 오브젝트 생성·`Random.*`·`Time.*` 호출 금지** (예외 남).
- 쓸 수 있는 유니티 모듈은 `Packages/manifest.json`에 켜진 것만. 클라우드 컴파일 확인: scratchpad `ship.sh "메시지"`(오류 0일 때만 커밋·푸시).
- 사용자 PC: Windows, **Intel HD 630 내장 그래픽** → '하' 품질 기준. 업데이트는 `Docs/UPDATE_POWERSHELL.txt`.
- UI 톤: 먹 바탕 + 한지색 글씨, 붉은색은 낙관(도장)에만. 한자·금색·마름모 금지.

## 기록
- 지금까지의 모든 작업 기록·세부 위치: `Docs/HISTORY.md` (필요할 때만 찾아본다).
- 컨셉 `Docs/CONCEPT_KR_HORROR.md` · 에셋 출처 `Docs/CREDITS.md`.
