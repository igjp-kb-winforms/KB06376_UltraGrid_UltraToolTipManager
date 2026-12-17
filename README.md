# UltraGridでUltraTooltipManagerを使用する

UltraGrid で、UltraToolTipManager を使ってセルのツールチップを表示するサンプルです。
UltraGrid 既定のセルのツールチップを無効にして、マウスがセルに入ったとき (`MouseEnterElement`) に UltraToolTipManager でツールチップを設定して表示し、出たとき (`MouseLeaveElement`) に非表示にしています。

## ポイント

- [Form1.cs](KB6376-SampleApp1/Form1.cs): `ultraGrid1_InitializeLayout` で `TipStyleCell` を `TipStyle.Hide` にしています。`ultraGrid1_MouseEnterElement` では、セルの値を書式付きテキストで `UltraToolTipInfo` に設定して表示し、`ultraGrid1_MouseLeaveElement` で `HideToolTip` を呼んでいます。

詳しい解説は、KB 記事「[UltraGridでUltraTooltipManagerを使用する](https://kb.jp.infragistics.com/?p=6376)」を参照してください。

## 実行方法

Visual Studio でソリューション `KB6376-SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics Windows Forms の 20.2 (`Infragistics4.*.v20.2`) を参照します。Infragistics 製品のライセンスと、該当バージョンのアセンブリが必要です。
このサンプルは、作成時点の版のまま保存しています。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
