# KB18693_XamDataGrid_ClipboardCopying

Infragistics `XamDataGrid` の `ClipboardCopying` イベントを使用して、クリップボードへコピーする値を書式変換するサンプルです。

## 内容

- `XamDataGrid` に商品データ（ID・商品名・価格・在庫数）を表示します。
- セルをコピーする際、`ClipboardCopying` イベントで `Price`（`decimal`）の値を `N0` 書式（3桁区切り）に変換してからクリップボードへコピーします。
- 貼り付け確認用に、下部へ `TextBox`（複数行、Ctrl+V貼り付け対応）を配置しています。

## 動作環境

- .NET 10 (net10.0-windows)
- WPF
- Infragistics.WPF.DataGrids 26.1.21

## 構成

| ファイル | 役割 |
| --- | --- |
| [MainWindow.xaml](MainWindow.xaml) / [MainWindow.xaml.cs](MainWindow.xaml.cs) | `XamDataGrid` の定義と `ClipboardCopying` イベントハンドラー |
| [Model/Product.cs](Model/Product.cs) | 商品データモデル |
| [ViewModel/MainWindowViewModel.cs](ViewModel/MainWindowViewModel.cs) | ダミーデータを保持するビューモデル |
| [Infrastructure/BindableBase.cs](Infrastructure/BindableBase.cs) | `INotifyPropertyChanged` の基底クラス |

## 実行方法

```
dotnet run
```
