# 1️. Build stage（建置階段）
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# 一次複製整個專案目錄，確保所有相依專案都在
COPY . ./

# 還原 NuGet 套件（確保 nuget.config 存在）
RUN dotnet restore Poker.CMS.Report.Api.sln --configfile nuget.config

# 建置並加入 Git commit hash 到版本資訊
RUN dotnet publish Poker.CMS.Report.Api.sln -c Release -o /app/publish --no-restore \
    -p:ContinuousIntegrationBuild=true

# 2️. Runtime stage（運行階段）
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# 安裝字型相關套件
RUN apt-get update && apt-get install -y \
    fontconfig \
    fonts-noto-cjk \
    && rm -rf /var/lib/apt/lists/*

# 更新字型快取確保字型可用
RUN fc-cache -fv

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Poker.CMS.Report.Api.dll"]

