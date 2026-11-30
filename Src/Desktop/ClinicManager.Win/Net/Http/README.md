# NSwag OpenAPI client generation

`CMClient.cs` is generated from `Src/Server/Web/Web.json` by the NSwag MSBuild target when the WPF project builds. The source spec lives in `Src/Server/Web` in this repository.

To regenerate it independently, run `dotnet build Src/Desktop/ClinicManager.Win/ClinicManager.Win.csproj` from the repository root. The generated file is written to `Src/Desktop/ClinicManager.Win/Net/Http/CMClient.cs`.
