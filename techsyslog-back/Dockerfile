# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY techsyslog.sln ./
COPY global.json ./
COPY techsyslog-api/techsyslog-api.csproj techsyslog-api/
COPY techsyslog-application/techsyslog-application.csproj techsyslog-application/
COPY techsyslog-domain/techsyslog-domain.csproj techsyslog-domain/
COPY techsyslog-infra/techsyslog-infra.csproj techsyslog-infra/

RUN dotnet restore techsyslog-api/techsyslog-api.csproj

COPY techsyslog-api/ techsyslog-api/
COPY techsyslog-application/ techsyslog-application/
COPY techsyslog-domain/ techsyslog-domain/
COPY techsyslog-infra/ techsyslog-infra/

WORKDIR /src/techsyslog-api
RUN dotnet publish techsyslog-api.csproj \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "techsyslog-api.dll"]