FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY EventLogManagement/*.csproj ./EventLogManagement/
RUN dotnet restore ./EventLogManagement/*.csproj

COPY . .
RUN dotnet publish ./EventLogManagement/EventLogManagement.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "EventLogManagement.dll"]