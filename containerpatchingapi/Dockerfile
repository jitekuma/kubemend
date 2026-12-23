FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["clustercontainerpatchingapi.csproj", "./"]
RUN dotnet restore "clustercontainerpatchingapi.csproj"

COPY . .
RUN dotnet publish "clustercontainerpatchingapi.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080 8443
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "clustercontainerpatchingapi.dll"]
