# O Hermes constroi a partir da raiz do repositorio: caminhos relativos a raiz.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY apps/backend/saudacao-api/SaudacaoApi.csproj .
RUN dotnet restore
COPY apps/backend/saudacao-api/ .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "SaudacaoApi.dll"]
