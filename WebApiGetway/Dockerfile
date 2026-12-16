FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BackEnd/WebApiGetway/WebApiGetway.csproj", "BackEnd/WebApiGetway/"]
COPY ["Protos/", "Protos/"]
RUN dotnet restore "BackEnd/WebApiGetway/WebApiGetway.csproj"
COPY ["BackEnd/", "BackEnd/"]
WORKDIR "/src/BackEnd/WebApiGetway"
RUN dotnet build "WebApiGetway.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WebApiGetway.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebApiGetway.dll"]