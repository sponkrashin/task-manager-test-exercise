FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
WORKDIR /src/TaskManager.Web
RUN dotnet restore "TaskManager.Web.csproj"
RUN dotnet build "TaskManager.Web.csproj" -c Release -o /app/build
RUN dotnet publish "TaskManager.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskManager.Web.dll"]
