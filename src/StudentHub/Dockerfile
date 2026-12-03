# Build context is the repository root:  docker build -f src/StudentHub/Dockerfile -t studenthub-api .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props Directory.Packages.props ./
COPY src/StudentHub/StudentHub.csproj src/StudentHub/
RUN dotnet restore src/StudentHub/StudentHub.csproj
COPY src/StudentHub/ src/StudentHub/
RUN dotnet publish src/StudentHub/StudentHub.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "StudentHub.dll"]
