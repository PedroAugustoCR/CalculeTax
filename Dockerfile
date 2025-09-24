# ===== runtime (executar app console) =====
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

# ===== build (SDK) =====
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY CalculaTaxa.sln ./
COPY src/CalculaTaxa/CalculaTaxa.csproj src/CalculaTaxa/
COPY tests/CalculaTaxa.Tests/CalculaTaxa.Tests.csproj tests/CalculaTaxa.Tests/
RUN dotnet restore
COPY . .
RUN dotnet build -c Release

# ===== testes (rodados no build quando quiser) =====
FROM build AS test
RUN dotnet test -c Release --logger "trx;LogFileName=test_results.trx"

# ===== publish do app (só após testes se você quiser encadear) =====
FROM test AS publish
RUN dotnet publish src/CalculaTaxa/CalculaTaxa.csproj -c Release -o /app/publish /p:UseAppHost=false

# ===== imagem final =====
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet","CalculaTaxa.dll"]

# ===== testrunner (imagem dedicada p/ executar testes e gerar .trx) =====
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS testrunner
WORKDIR /src
COPY . .
# grava o .trx em /out (volume que você monta ao rodar)
ENTRYPOINT ["dotnet","test","tests/CalculaTaxa.Tests","-c","Release","--logger","trx;LogFileName=/out/test_results.txt"]
