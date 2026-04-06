# DotNetCapicomWebSample

`CAPICOM` を利用した暗号化処理のサンプル Web アプリケーションです。

## 構成

- `.NET Framework 4.8`
- `ASP.NET Web API`
- `CAPICOM` COM コンポーネント
- Docker 対応 (`DotNetCapicomWebSample.Web/Dockerfile`)

## 前提条件

### ローカル実行

- Visual Studio
- `.NET Framework 4.8` 開発環境
- `CAPICOM` が利用可能な Windows 環境
- `IIS Express` は 32-bit で実行

### Docker 実行

- Windows コンテナー対応 Docker
- `Windows Server Core / .NET Framework 4.8` イメージが実行可能な環境

## ビルド

### Visual Studio

ソリューションを開いて `Debug` または `Release` でビルドします。

### コマンドライン

```powershell
msbuild .\DotNetCapicomWebSample.Web\DotNetCapicomWebSample.Web.csproj /p:Configuration=Release /p:Platform=x86
```

> このプロジェクトは `x86` 構成でビルドします。

## Docker

ルート フォルダーで実行します。

```powershell
docker build . -f .\DotNetCapicomWebSample.Web\Dockerfile
```

必要に応じてタグを付ける場合:

```powershell
docker build . -f .\DotNetCapicomWebSample.Web\Dockerfile -t dotnet-capicom-web-sample
```

## 注意事項

### CAPICOM について

`CAPICOM` は古い Microsoft 提供 COM コンポーネントであり、現在は**非推奨**です。

- 新規開発での利用は推奨されません
- 将来的な保守性、互換性、セキュリティの観点で注意が必要です
- 可能であれば、Windows のより新しい暗号 API や .NET 標準の暗号ライブラリへの移行を検討してください

このリポジトリは、既存資産の検証や互換性確認を目的としたサンプルとして扱うのが適切です。
