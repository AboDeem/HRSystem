FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first so Docker can cache package restore.
# نسخ ملفات المشاريع أولا حتى يستفيد Docker من كاش استعادة الحزم.
COPY backend/Directory.Build.props backend/Directory.Packages.props backend/
COPY backend/Domain/SMIT.HR.Domain.csproj backend/Domain/
COPY backend/Application/SMIT.HR.Application.csproj backend/Application/
COPY backend/Infrastructure/SMIT.HR.Infrastructure.csproj backend/Infrastructure/
COPY backend/API/SMIT.HR.API.csproj backend/API/

RUN dotnet restore backend/API/SMIT.HR.API.csproj

COPY backend/ backend/
RUN dotnet publish backend/API/SMIT.HR.API.csproj -c Release -o /app/publish --no-restore

FROM runtime AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SMIT.HR.API.dll"]
