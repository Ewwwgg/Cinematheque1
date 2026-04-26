FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Cinematheque.csproj", "."]
RUN dotnet restore "./Cinematheque.csproj"
COPY . .
RUN dotnet publish "Cinematheque.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Cinematheque.dll"]