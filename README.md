# demo

[![CI](https://github.com/qkdrmawll/demo/actions/workflows/ci.yml/badge.svg)](https://github.com/qkdrmawll/demo/actions/workflows/ci.yml)

Blazor weather dashboard (Open-Meteo)

## 실행 방법

.NET 8 SDK가 필요합니다.

```bash
# 복원 & 실행
dotnet run --project WeatherDashboard
```

기본적으로 `http://localhost:5000` (또는 콘솔에 표시되는 주소)에서 접속할 수 있습니다.

## 빌드 & 테스트

```bash
dotnet restore
dotnet build --no-restore -c Release
dotnet test --no-build -c Release
```

### 통합 테스트 제외 (오프라인)

Open-Meteo API를 실제로 호출하는 통합 테스트는 `Category=Integration`으로 표시되어 있습니다.
네트워크 없이 단위 테스트만 실행하려면:

```bash
dotnet test --filter "Category!=Integration"
```

CI(`.github/workflows/ci.yml`)는 PR(대상 `main`)과 `main` 브랜치 push 시
build/test를 자동 실행하며, 안정성을 위해 통합 테스트는 제외합니다.
