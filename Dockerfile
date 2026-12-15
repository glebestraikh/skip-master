FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ARG PROJECT
COPY SkipMaster.Strategy/SkipMaster.Strategy.csproj SkipMaster.Strategy/
COPY ${PROJECT}/${PROJECT}.csproj ${PROJECT}/
RUN dotnet restore "${PROJECT}/${PROJECT}.csproj"

COPY SkipMaster.Strategy/ SkipMaster.Strategy/
COPY ${PROJECT}/ ${PROJECT}/
RUN dotnet publish "${PROJECT}/${PROJECT}.csproj" --no-restore -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
