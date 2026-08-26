# 🌦️ 날씨 대시보드 (Weather Dashboard)

[![CI](https://github.com/qkdrmawll/demo/actions/workflows/ci.yml/badge.svg)](https://github.com/qkdrmawll/demo/actions/workflows/ci.yml)

[Open-Meteo](https://open-meteo.com/) 무료 API(키 불필요)를 사용하는 .NET 8 Blazor Web App(Interactive Server) 기반 날씨 대시보드입니다. 도시 이름을 **한국어 또는 영어**로 검색하면 현재 날씨와 시간별·일별 예보를 보여줍니다.

## ✨ 기능

- **도시 검색**: 한/영 도시명 지원, 검색 버튼 및 Enter 키 지원 (예: `서울`, `Tokyo`, `London`)
- **현재 날씨 카드**: 기온, 체감온도, 습도, 풍속(m/s), 상태(이모지 + 한글 설명)
- **시간별 예보**: 현재 이후 8개 시점 (시각·이모지·기온·강수확률)
- **일별 예보**: 5일치 (요일·이모지·최고/최저 기온·강수확률)
- **로딩/에러 처리**: 조회 중 스피너, 실패 시 인라인 오류 메시지
- **접근성**: 시맨틱 마크업, `aria-label`/`aria-live`, 숫자 정렬용 `font-variant-numeric: tabular-nums`

## 🛠️ 기술 스택

- .NET 8 / Blazor Web App (Interactive Server 렌더링)
- 외부 의존성 최소화: `HttpClient` + `System.Text.Json` 만 사용
- xUnit 단위 테스트

## 🌐 사용 API (Open-Meteo, 키 불필요)

- Geocoding: `https://geocoding-api.open-meteo.com/v1/search?name={city}&count=1&language=ko`
- Forecast: `https://api.open-meteo.com/v1/forecast` (`timezone=auto`, `wind_speed_unit=ms`)

> 참고: Open-Meteo 지오코딩은 한국 광역시를 전체 명칭(예: `서울특별시`)으로 저장하므로, `서울`·`부산` 등 짧은 입력은 `Services/CityAliases.cs`의 별칭 매핑으로 보정합니다.

## 🚀 실행 방법

사전 요구사항: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
# 저장소 클론 후 루트에서
dotnet restore
dotnet run --project WeatherDashboard
```

실행 후 터미널에 표시되는 주소(예: `https://localhost:5001`)를 브라우저로 열고 `서울`, `Tokyo`, `London` 등을 검색하세요.

## 🧪 빌드 & 테스트

```bash
dotnet build -c Release
dotnet test -c Release
```

## 📁 프로젝트 구조

```
WeatherDashboard/                # Blazor Web App
  Components/Pages/Home.razor    # 대시보드 UI
  Models/                        # DTO, 도메인 모델, weather_code 매핑
  Services/                      # IWeatherService / WeatherService / CityAliases
WeatherDashboard.Tests/          # xUnit 단위 테스트
.github/workflows/ci.yml         # CI (build + test)
```

## ⚙️ CI

`.github/workflows/ci.yml`는 `main` 대상 Pull Request 및 `main` push 시 `dotnet restore → build (Release) → test`를 실행합니다.
