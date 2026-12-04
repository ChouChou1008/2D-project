# 히조이체 · HEEJOY

손으로 직접 쓴 글씨로 만든 한글·영문 무료 폰트입니다.
A free Hangul + Latin typeface made from real handwriting.

- 버전 / Version: 1.002
- 이름 / Name: 글꼴 목록에 **히조이체 HEEJOY** 로 표시 (한국어·영어 환경 공통) / listed as **히조이체 HEEJOY** in font menus
  웹 CSS에서는 `font-family: 'HEEJOY'` / on the web use `font-family: 'HEEJOY'`
- 굵기 / Weights: Thin 100 · ExtraLight 200 · Light 300 · Regular 400 · Medium 500 · SemiBold 600 · Bold 700 · ExtraBold 800 · Black 900
- 글자 / Coverage: 현대 한글 11,172자 전체, 한글 자모, 영문·숫자·기호, 서유럽 라틴 문자(스페인어·프랑스어·독일어·포르투갈어·이탈리아어 등), 일부 특수문자
  All 11,172 modern Hangul syllables, Hangul jamo, Basic Latin, Western European Latin (Spanish, French, German, Portuguese, Italian…), common symbols
- 라이선스 / License: SIL Open Font License 1.1 (`OFL.txt`)

## 파일 구성 / Contents

`HEEJOY-1.002.zip` — 설치용 / desktop

```
fonts/              PC·Mac 설치용 TTF 9종 / desktop fonts (TTF, works on Windows and macOS)
OFL.txt             라이선스 전문 / full license text
specimen/           견본 이미지 / specimen images
```

`HEEJOY-1.002-web.zip` — 웹사이트용 / web

```
web/
  heejoy-subset.css   웹폰트 CSS (글자 범위별로 나눠 필요한 부분만 내려받음)
  subset/             글자 범위별로 나눈 WOFF2 (굵기당 97조각)
  example.html        사용 예시
OFL.txt
```

## 설치 / Install

- Windows: `fonts` 폴더의 TTF 파일을 선택 → 우클릭 → "모든 사용자용으로 설치"
- macOS: TTF 파일을 더블클릭 → "서체 설치" (Font Book)
- 앱의 글꼴 목록에서 **히조이체 HEEJOY** 를 찾으세요 ("히조이체"나 "HEEJOY" 어느 쪽으로 검색해도 나옵니다).
- 이전 버전(1.000~1.001, 한글명 "히조이")을 설치했다면 먼저 제거한 뒤 설치하세요.

## 웹에서 쓰기 / Use on the web

`web` 폴더를 사이트에 올린 뒤:

```html
<link rel="stylesheet" href="/fonts/heejoy/heejoy-subset.css">
```

```css
body { font-family: 'HEEJOY', sans-serif; }
h1   { font-family: 'HEEJOY', sans-serif; font-weight: 700; }
```

`heejoy-subset.css`는 한글을 작은 조각(굵기당 97개)으로 나눠 두어서 브라우저가 페이지에 실제로 쓰인 글자가 든 조각만 받습니다.
조각 하나는 자주 쓰는 한글 약 49자(약 10KB) 또는 드문 한글 약 184자(약 34KB)이고, 영문·숫자·기호는 굵기당 약 45KB입니다.
`heejoy-subset.css` splits the font by character range, so browsers download only the pieces a page uses.

## 라이선스 요약 / License summary

SIL Open Font License 1.1 — 개인·상업적 용도 모두 무료로 쓰고, 수정하고, 다른 프로그램이나 웹사이트에 포함해 배포할 수 있습니다.
단, 폰트 파일 자체를 단독으로 판매할 수는 없고, 수정본도 같은 OFL 라이선스로 배포해야 합니다. 자세한 내용은 `OFL.txt`를 보세요.

Free for personal and commercial use, modification and redistribution. The fonts may not be sold by themselves,
and modified versions must stay under the OFL. See `OFL.txt`.

Copyright 2026 HEEJOY

## 변경 이력 / Changelog

- 1.002 (2026-11-03)
  - 글꼴 이름을 "히조이체 HEEJOY"로 변경 (한국어·영어 환경 공통, 웹 CSS 이름은 'HEEJOY' 그대로) / Font menus now show "히조이체 HEEJOY"; the CSS family name stays 'HEEJOY'
  - 가운데 부호(- – — · : ; ~ + = 등)를 한글·숫자 높이의 가운데에 맞춤. 영문 소문자 옆에서는 자동으로 소문자 높이로 내려감(e-mail, well-known)
    Middle punctuation now centred on Hangul/digits; next to Latin lowercase it automatically drops to lowercase height
  - ! ? 앞 간격을 넓히고 자동 커닝에서 제외, 넓은 한글 글자에 최소 여백 적용 / More room before ! and ?, no kerning on ! ? : ;, minimum side bearing for wide Hangul
  - 괄호를 한글 높이 가운데로 조정 / Brackets centred on the Hangul body
  - 서유럽 라틴 문자 추가: À–ÿ, Œ œ Š š Ž ž Ÿ ß, ¡ ¿ « » ‹ › ‚ „, € £ ¥ ¢ ° ® ™ § ‰ ª º ¹ ² ³ ¼ ½ ¾ 등
    Added Western European Latin letters, punctuation and symbols
  - 파일 크기 약 30% 축소(굵기당 6.3MB → 4.4MB), 웹폰트도 약 25% 축소 / ~30% smaller files

- 1.001 (2026-11-02) — 웹폰트를 더 작은 조각으로 나눠 웹페이지 로딩량을 줄임, 웹 패키지에서 중복된 굵기별 전체 WOFF2 제외. 글자 모양은 1.000 과 같음
  Finer web font subsets (smaller page loads); the web package drops the duplicate full WOFF2 files. Glyph outlines are unchanged.
- 1.000 (2026-11-02) — 첫 공개 / First public release
