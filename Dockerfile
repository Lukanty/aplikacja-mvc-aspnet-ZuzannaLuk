FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY App.csproj .
RUN dotnet restore App.csproj

COPY . .
RUN dotnet publish App.csproj -c Release -o /app/publish

FROM build AS migrate
RUN dotnet tool install --global dotnet-ef --version 10.0.9
ENV PATH="$PATH:/root/.dotnet/tools"
RUN mkdir -p /tmp/seed && \
    dotnet ef database update \
      --project App.csproj \
      --connection "DataSource=/tmp/seed/app.db;Cache=Shared"

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=migrate /tmp/seed/app.db ./seed/app.db
COPY docker-entrypoint.sh .
RUN chmod +x docker-entrypoint.sh

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["./docker-entrypoint.sh"]
CMD ["dotnet", "App.dll"]
