FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ARG PROJECT
COPY SkipMaster.Strategy/SkipMaster.Strategy.csproj SkipMaster.Strategy/
COPY ${PROJECT}/${PROJECT}.csproj ${PROJECT}/
RUN dotnet restore "${PROJECT}/${PROJECT}.csproj"

COPY SkipMaster.Strategy/ SkipMaster.Strategy/
COPY ${PROJECT}/ ${PROJECT}/
RUN dotnet publish "${PROJECT}/${PROJECT}.csproj" --no-restore -c Release -o /out

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS tests
WORKDIR /src
COPY SkipMaster.Strategy/ SkipMaster.Strategy/
COPY SkipMaster.History/ SkipMaster.History/
COPY SkipMaster.Professor/ SkipMaster.Professor/
COPY SkipMaster.Student/ SkipMaster.Student/
COPY SkipMaster.Tests/ SkipMaster.Tests/
RUN dotnet restore SkipMaster.Tests/SkipMaster.Tests.csproj
ENTRYPOINT ["dotnet", "test", "SkipMaster.Tests/SkipMaster.Tests.csproj", "--no-restore"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
