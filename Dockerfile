FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY CMDB.csproj ./
RUN dotnet restore CMDB.csproj
COPY . ./
RUN dotnet publish CMDB.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./
RUN chown "$APP_UID" /app /app/appsettings.json
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "CMDB.dll"]
