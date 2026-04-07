## Что включить сейчас (без реального AOT)

В файл проекта воркера (`.csproj`) добавь:

```xml
<PropertyGroup>
  <!-- Анализ совместимости с trimming/AOT, но без AOT-публикации -->
  <IsAotCompatible>true</IsAotCompatible>
  <EnableTrimAnalyzer>true</EnableTrimAnalyzer>
  <IsTrimmable>true</IsTrimmable>

  <!-- Пока НЕ включаем -->
  <PublishAot>false</PublishAot>
  <PublishTrimmed>false</PublishTrimmed>
</PropertyGroup>
```

### Сделать предупреждения “блокирующими” (рекомендуется)

Чтобы не пропускать проблемы, добавь:

```xml
<PropertyGroup>
  <WarningsAsErrors>$(WarningsAsErrors);IL2026;IL2027;IL2029;IL2055;IL3050;IL3053;IL3056</WarningsAsErrors>
</PropertyGroup>
```

Это наиболее частые коды по trim/AOT-рискам.  
(Если будет слишком “жестко”, временно убери `WarningsAsErrors`, но лучше оставить.)

---

## Как проверять в CI/локально

Гони сборку с анализом:

```bash
dotnet build -c Release
```

И периодически проверяй реальную publish-проверку (без включения в проде):

```bash
dotnet publish -c Release -r linux-x64 /p:PublishAot=true
```

Если publish падает — исправляешь заранее, пока проект еще не в AOT.

---

## Когда решишь реально перейти на AOT

Просто поменяешь:

```xml
<PublishAot>true</PublishAot>
```

и оставишь остальной “гигиенический” набор как есть.
