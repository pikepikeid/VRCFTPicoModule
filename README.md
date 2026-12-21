# VRCFTPicoModule (modified)
<img width="865" height="313" alt="VRCFTPicoModule modified-image" src="https://github.com/user-attachments/assets/75003c3a-9f6f-477e-bb95-3d202c2d322a" />

PICO 4 Pro/Enterprise向けの非公式なVRCFaceTrackingモジュール（PICO Space Proは仮対応・動作未確認）

> [!CAUTION]
> **このモジュールは、元のリポジトリを独自に改変したものですので、動作保証はありません。自己責任でご利用ください。**  
> **This module is an independently modified fork of the original repository. As such, operation is not guaranteed. Please use it at your own risk.**  

> [!TIP]
> アップデートをする際は一度モジュールをアンインストールするか、 `%AppData%\VRCFaceTracking\CustomLibs\f5454ac2-37e6-4798-a023-b13b17508f99` の中身を手動で置き換えてください。  
> When updating, please either uninstall the module once or manually replace the contents of `%AppData%\VRCFaceTracking\CustomLibs\f5454ac2-37e6-4798-a023-b13b17508f99` 

## VRCFTPicoModule
改変元のオリジナル版は[こちら](https://github.com/lonelyicer/VRCFTPicoModule)


## 使い方
### 1.ダウンロード  
最新のモジュール(VRCFTPicoModule.modified.zip)を[ここ](https://github.com/pikepikeid/VRCFTPicoModule/releases/latest)からダウンロードしてください。

### 2.PICO Connectのプロトコルを切り替える
> [!IMPORTANT]  
> `settings.json`を編集して、`faceTrackingTransferProtocol: 2,`に変更する必要があります。  
> ここが適切に変更されていないと動作しません。念の為、再確認を推奨します。

> [!NOTE]
> PICO Connect 20.x.xの場合は、「VRCFT互換モード」にすると`faceTrackingTransferProtocol: 2,`と同様の設定になるようです。

設定ファイルは`%USERPROFILE%\AppData\Roaming\PICO Connect\settings.json` `%USERPROFILE%\AppData\Roaming\PICO Connect TMP\settings.json`または`%AppData%\PICO Connect\settings.json` `%AppData%\PICO Connect TMP\settings.json`にあります。  

```
"lab": {
　"quic": true,
　"faceTrackingMode": 1,　←1は顔のみ 4はハイブリッド
　"faceTrackingTransferProtocol": 2,　←ここを変更
　"bodyTracking": false,
　"controllerSensitivity": 50,
　"superResolution": false,
　"gamma": 1
}
```

> [!NOTE]
> フェイストラッキングモードも設定ファイル内で変更できます。
> **「顔のみ」となる1のままにしておくことを推奨します。** 「ハイブリッド」の4にする場合、ARKit用のリップシンクアニメーションなどを用意する必要があり、それらがないと声を出したときに口が閉じるようになってしまいます。VRChat側のVisemeが用意されている都合上、ハイブリッドモードでの動作は恐らく考慮されていないはずなので、変更せずにそのままにしておきましょう。

> “faceTrackingMode”: 0 -> オフ  
> “faceTrackingMode”: 1 -> 顔のみ（フェイストラッキングのみ）【推奨】  
> “faceTrackingMode”: 4 -> ハイブリッド（フェイストラッキングとリップシンク）

### 3.VRCFTにモジュールをインストールする
`VRCFaceTracking`を起動して、`モジュール管理`タブを開きます。  
＋ボタン（`Install Module from .zip`）を押して、`VRCFTPicoModule.modified.zip`を選択してください。  
<img width="795" height="187" alt="2026-12-05 175219" src="https://github.com/user-attachments/assets/eea98039-007c-4a55-95de-9e0cb84bc2a4" />

## Virtual Desktopなどで使用する
PicoFacialBridgeを使用すると動作します。Virtual Desktopとは無関係なので、**本モジュールやBridgeアプリについてVirtual Desktopに使い方やトラブルの問い合わせをしないでください。**  
> [!NOTE]
> PICO Connect以外での利用は想定していなかったので、現在は [PicoFacialBridge v0.2.0](https://github.com/WolalaQAQ/PicoFacialBridge/releases/tag/v0.2.0) だけをサポートします。
> Since support for platforms other than PICO Connect was not originally planned, only  [PicoFacialBridge v0.2.0](https://github.com/WolalaQAQ/PicoFacialBridge/releases/tag/v0.2.0) is currently supported.

## モジュールの設定  

`config.ini`を開いて、各種設定が可能です。  
```
# ===== Tracking =====
eye-tracking:enable
expression-tracking:enable

# ===== Eye Gain =====
eye_gain:1.0,1.0

# ===== Mode =====
# === 0:Test-Mode ======================
# === 1:VRCFTPicoModule-Mode ===========
# === 2:Extended-Mode (EXPERIMENTAL) ===
# === 3:SpacePro-Mode (MAYBE BROKEN) ===
mode:2

# ===== Auto Detect =====
auto-detect : enable
```
1. モジュールのインストール先を開いてください`%AppData%\VRCFaceTracking\CustomLibs\f5454ac2-37e6-4798-a023-b13b17508f99`  
2. `config.ini`を開いて編集・保存します  
3. 変更を適用するにはVRCFTの再起動または`Module Configuration > Reload modules`の実行が必要です  
### Tracking  
アイトラッキングまたはフェイストラッキングの有効・無効を切り替えます。  
デフォルトで有効`enable`となっています。無効にするには`disable`に変更してください。  

### Eye Gain  
目の可動域を調整できます。  
デフォルトで等倍`1.0,1.0`になっています。それぞれ`x,y`に対応します。  
視線をより大きく動かしたい場合は、`1.2,1.2`などに変更してみてください。 

https://github.com/user-attachments/assets/c2471a69-c00b-4eae-aeea-7837e4e342de

### Mode  
モジュールのモード変更が行えます。  
> mode:0 -> テストモード（PICOからの生のデータを使用します）  
> mode:1 -> VRCFTPicoModuleモード（VRCFTPicoModuleの以前の仕様で動作します）  
> mode:2 -> PICO 4 Pro拡張モード （デフォルトではこれになります）  
> mode:3 -> PICO Space Proモード（実験的）

`mode:0`はPICO本体からのデータをそのまま使うので、あくまでも動作テスト用です。[Pico4SAFTextTrackingModule](https://github.com/regzo2/PicoStreamingAssistantFTUDP/tree/vrcfacetracking-module)や[VRCFT-ALVR](https://github.com/alvr-org/VRCFT-ALVR)などに近い動作です。  
`mode:1`これはVRCFTPicoModule本来の動作に近いものです。オリジナル版から多少の変更が入っています。  
`mode:2`がデフォルト値です。PICO 4 Pro向けの拡張モードとなります。眉や口、舌の補正や追加機能を搭載し、できる限り多くの表情を出せるようにしてあります。  
`mode:3`はPICO Space Pro用ですが、動作未確認です。かなりノイズが酷い状況を想定して、とりあえず汎用的なノイズゲートと倍率補正を中心に補正を入れてあります。PICO 4 Pro拡張モードと同様に、頬や舌の左右を出せるような試みが入っています。今のところ眉の補正はありません。

### Auto Detect
`PICO Connect TMP.exe`が起動しているかどうかだけを判断してモード変更を行う簡易的な実装です。  
日頃からPICO 4 ProとPICO Space Proを交互に使用するような場合に有用かもしれません。実際に接続されたかどうかまでは確認しません。  
デフォルトで有効`enable`となっています。モード変更を手動で行いたい場合は`disable`に変更してください。  

## PICO 4 Proでの動作例

https://github.com/user-attachments/assets/0ab726e2-bab5-43ac-af19-46ad53117ec3
