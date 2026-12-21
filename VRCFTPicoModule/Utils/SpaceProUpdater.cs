using System;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using VRCFaceTracking;
using VRCFaceTracking.Core.Params.Expressions;
using VRCFTPicoModule.Data;

namespace VRCFTPicoModule.Utils;

public class SpaceProUpdater : Updater
{
    public SpaceProUpdater(
        UdpClient udpClient,
        ILogger logger,
        bool isLegacy,
        ModuleConfig config)
        : base(udpClient, logger, isLegacy, config)
    {
    }
    private bool _tongueDetected;
    private bool _cheekPuffDetected;

    protected override void UpdateEye(float[] pShape)
    {
        var eye = UnifiedTracking.Data.Eye;
        // 目の開閉値を0.2～1.0の範囲に正規化して、0.2以下は閉じていると判定する（EyeWideに影響しそうなので要調整かも）
        var leftBlink = Math.Clamp((pShape[(int)BlendShape.Index.EyeBlink_L] - 0.2f) / 0.8f, 0f, 1f);
        var rightBlink = Math.Clamp((pShape[(int)BlendShape.Index.EyeBlink_R] - 0.2f) / 0.8f, 0f, 1f);
        var leftOpenness = 1f - leftBlink;
        var rightOpenness = 1f - rightBlink;

        // アイトラの精度が上がったことでQuest Proのようにウィンクしにくくなっているかもしれないと予想し、PICO 4 Proのように目を閉じやすいようにしてみる試み
        #region LeftEye
        if (leftOpenness <= 0.4f)
        {
            eye.Left.Openness = 0.4f * MathF.Pow(Math.Clamp((leftOpenness - 0.2f) / 0.2f, 0f, 1f), 6f);
        }
        else
        {
            eye.Left.Openness = leftOpenness;
        }
        eye.Left.Gaze.x = (pShape[(int)BlendShape.Index.EyeLookIn_L] - pShape[(int)BlendShape.Index.EyeLookOut_L]) * _config.EyeGainX;
        eye.Left.Gaze.y = (pShape[(int)BlendShape.Index.EyeLookUp_L] - pShape[(int)BlendShape.Index.EyeLookDown_L]) * _config.EyeGainY;
        #endregion

        #region RightEye
        if (rightOpenness <= 0.4f)
        {
            eye.Right.Openness = 0.4f * MathF.Pow(Math.Clamp((rightOpenness - 0.2f) / 0.2f, 0f, 1f), 6f);
        }
        else
        {
            eye.Right.Openness = rightOpenness;
        }
        eye.Right.Gaze.x = (pShape[(int)BlendShape.Index.EyeLookOut_R] - pShape[(int)BlendShape.Index.EyeLookIn_R]) * _config.EyeGainX;
        eye.Right.Gaze.y = (pShape[(int)BlendShape.Index.EyeLookUp_R] - pShape[(int)BlendShape.Index.EyeLookDown_R]) * _config.EyeGainY;
        #endregion

        #region Brow
        SetParam(pShape, BlendShape.Index.BrowInnerUp, UnifiedExpressions.BrowInnerUpLeft);
        SetParam(pShape, BlendShape.Index.BrowInnerUp, UnifiedExpressions.BrowInnerUpRight);
        SetParam(pShape, BlendShape.Index.BrowOuterUp_L, UnifiedExpressions.BrowOuterUpLeft);
        SetParam(pShape, BlendShape.Index.BrowOuterUp_R, UnifiedExpressions.BrowOuterUpRight);
        SetParam(pShape, BlendShape.Index.BrowDown_L, UnifiedExpressions.BrowLowererLeft);
        SetParam(pShape, BlendShape.Index.BrowDown_L, UnifiedExpressions.BrowPinchLeft);
        SetParam(pShape, BlendShape.Index.BrowDown_R, UnifiedExpressions.BrowLowererRight);
        SetParam(pShape, BlendShape.Index.BrowDown_R, UnifiedExpressions.BrowPinchRight);
        #endregion

        #region Eye
        SetParam(pShape, BlendShape.Index.EyeSquint_L, UnifiedExpressions.EyeSquintLeft);
        SetParam(pShape, BlendShape.Index.EyeSquint_R, UnifiedExpressions.EyeSquintRight);
        SetParam(pShape, BlendShape.Index.EyeWide_L, UnifiedExpressions.EyeWideLeft);
        SetParam(pShape, BlendShape.Index.EyeWide_R, UnifiedExpressions.EyeWideRight);
        #endregion
    }

    protected override void UpdateExpression(float[] pShape)
    {
        #region Values
        var jawOpen = pShape[(int)BlendShape.Index.JawOpen];
        var jawLeft = pShape[(int)BlendShape.Index.JawLeft];
        var jawRight = pShape[(int)BlendShape.Index.JawRight];
        var jawLeftRaw = pShape[(int)BlendShape.Index.JawLeft];
        var jawRightRaw = pShape[(int)BlendShape.Index.JawRight];
        var jawForward = pShape[(int)BlendShape.Index.JawForward];
        var mouthClose = pShape[(int)BlendShape.Index.MouthClose];

        var cheekSquintLeft = pShape[(int)BlendShape.Index.CheekSquint_L];
        var cheekSquintRight = pShape[(int)BlendShape.Index.CheekSquint_R];
        var cheekPuff = pShape[(int)BlendShape.Index.CheekPuff];

        var noseSneerLeft = pShape[(int)BlendShape.Index.NoseSneer_L];
        var noseSneerRight = pShape[(int)BlendShape.Index.NoseSneer_R];

        var mouthUpperUpLeft = pShape[(int)BlendShape.Index.MouthUpperUp_L];
        var mouthUpperUpRight = pShape[(int)BlendShape.Index.MouthUpperUp_R];
        var mouthLowerDownLeft = pShape[(int)BlendShape.Index.MouthLowerDown_L];
        var mouthLowerDownRight = pShape[(int)BlendShape.Index.MouthLowerDown_R];

        var mouthFrownLeft = pShape[(int)BlendShape.Index.MouthFrown_L];
        var mouthFrownRight = pShape[(int)BlendShape.Index.MouthFrown_R];

        var mouthDimpleLeft = pShape[(int)BlendShape.Index.MouthDimple_L];
        var mouthDimpleRight = pShape[(int)BlendShape.Index.MouthDimple_R];

        var mouthLeft = pShape[(int)BlendShape.Index.MouthLeft];
        var mouthRight = pShape[(int)BlendShape.Index.MouthRight];
        var mouthLR = Math.Max(mouthLeft, mouthRight);
        var mouthLeftRaw = pShape[(int)BlendShape.Index.MouthLeft];
        var mouthRightRaw = pShape[(int)BlendShape.Index.MouthRight];

        var mouthPressLeft = pShape[(int)BlendShape.Index.MouthPress_L];
        var mouthPressRight = pShape[(int)BlendShape.Index.MouthPress_R];
        var mouthShrugLower = pShape[(int)BlendShape.Index.MouthShrugLower];
        var mouthShrugUpper = pShape[(int)BlendShape.Index.MouthShrugUpper];

        var mouthSmileLeft = pShape[(int)BlendShape.Index.MouthSmile_L];
        var mouthSmileRight = pShape[(int)BlendShape.Index.MouthSmile_R];

        var mouthStretchLeft = pShape[(int)BlendShape.Index.MouthStretch_L];
        var mouthStretchRight = pShape[(int)BlendShape.Index.MouthStretch_R];

        var mouthFunnel = pShape[(int)BlendShape.Index.MouthFunnel];
        var mouthPucker = pShape[(int)BlendShape.Index.MouthPucker];
        var mouthFunnelRaw = pShape[(int)BlendShape.Index.MouthFunnel];
        var mouthPuckerRaw = pShape[(int)BlendShape.Index.MouthPucker];

        var mouthRollLower = pShape[(int)BlendShape.Index.MouthRollLower];
        var mouthRollUpper = pShape[(int)BlendShape.Index.MouthRollUpper];

        var tongueOut = pShape[(int)BlendShape.Index.TongueOut];
        var tongueLeft = MathF.Max(mouthLeftRaw, jawLeftRaw) * 1.25f;
        var tongueRight = MathF.Max(mouthRightRaw, jawRightRaw) * 1.25f;
        #endregion

        #region Fix
        // 各種補正セクション
        // 全体的にノイズゲートを入れつつ、ある程度動いたら動作するように補正
        // 左右差はできるだけ無くして、シンメトリー化する
        // ハンドトラッキングのついでに動かしているようなカメラの配置で相当鈍いと思われるので、特にPICO 4 Proでも弱かった値は1.5～2倍ぐらいに増幅してみる
        // PICO 4 Pro用の補正から流用できそうな物は暫定的にコードに追加、実機を入手次第調整（入手できるかは未定）

        // 実機の挙動が不明な為、無難に小さな値では動作しないようにしつつ補正
        jawOpen = MathF.Max(0f, (jawOpen - 0.1f) / 0.9f);
        jawLeft = MathF.Max(0f, (jawLeft - 0.15f) / 0.85f) * 1.5f;
        jawRight = MathF.Max(0f, (jawRight - 0.15f) / 0.85f) * 1.5f;
        jawForward = MathF.Max(0f, (jawForward - 0.15f) / 0.85f);
        mouthClose = MathF.Max(0f, (mouthClose - 0.1f) / 0.9f) * 8.0f;
        cheekSquintLeft = MathF.Max(0f, (cheekSquintLeft - 0.15f) / 0.85f);
        cheekSquintRight = MathF.Max(0f, (cheekSquintRight - 0.15f) / 0.85f);
        cheekPuff = MathF.Max(0f, (cheekPuff - 0.15f) / 0.85f);

        noseSneerLeft = MathF.Max(0f, (noseSneerLeft - 0.15f) / 0.85f);
        noseSneerRight = MathF.Max(0f, (noseSneerRight - 0.15f) / 0.85f);

        mouthUpperUpLeft = MathF.Max(0f, (mouthUpperUpLeft - 0.1f) / 0.9f);
        mouthUpperUpRight = MathF.Max(0f, (mouthUpperUpRight - 0.1f) / 0.9f);
        var mouthUpperUpSym = MathF.Max(mouthUpperUpLeft, mouthUpperUpRight);

        mouthLowerDownLeft = MathF.Max(0f, (mouthLowerDownLeft - 0.05f) / 0.95f);
        mouthLowerDownRight = MathF.Max(0f, (mouthLowerDownRight - 0.05f) / 0.95f);
        var mouthLowerDownSym = MathF.Max(mouthLowerDownLeft, mouthLowerDownRight) * 2f;

        mouthFrownLeft = MathF.Max(0f, (mouthFrownLeft - 0.05f) / 0.95f);
        mouthFrownRight = MathF.Max(0f, (mouthFrownRight - 0.05f) / 0.95f);
        var mouthFrownSym = MathF.Max(mouthFrownLeft, mouthFrownRight) * 1.5f;

        mouthDimpleLeft = MathF.Max(0f, (mouthDimpleLeft - 0.05f) / 0.95f) * 1.5f;
        mouthDimpleRight = MathF.Max(0f, (mouthDimpleRight - 0.05f) / 0.95f) * 1.5f;

        mouthSmileLeft = MathF.Max(0f, (mouthSmileLeft - 0.15f) / 0.85f);
        mouthSmileRight = MathF.Max(0f, (mouthSmileRight - 0.15f) / 0.85f);
        var mouthSmileSym = MathF.Pow((MathF.Max(mouthSmileLeft, mouthSmileRight) * 1.85f), 1.25f);
        var mouthStretchSym = MathF.Max(mouthStretchLeft, mouthStretchRight) * 1.25f;
        
        var mouthPressSym = MathF.Max(mouthPressLeft, mouthPressRight);
        var mouthPressSymRaw = mouthPressSym;

        mouthShrugLower = MathF.Max(0f, (mouthShrugLower - 0.15f) / 0.85f);
        mouthShrugUpper = MathF.Max(0f, (mouthShrugUpper - 0.15f) / 0.85f);

        mouthFunnel = MathF.Max(0f, (mouthFunnel - 0.15f) / 0.85f);
        mouthPucker = MathF.Max(0f, (mouthPucker - 0.15f) / 0.85f);

        mouthRollLower = MathF.Max(0f, (mouthRollLower - 0.15f) / 0.85f);
        mouthRollUpper = MathF.Max(0f, (mouthRollUpper - 0.15f) / 0.85f);

        // 口を開いているときはSmile補正を弱める
        if (jawOpen > 0.1f)
        {
            mouthSmileSym *= 0.85f;
        }
        // 明確なPucker時はmouthCloseを無効化
        if (mouthPucker > 0.5f)
        {
            mouthClose = 0f;
        }
        // 明確なmouthClose時はPuckerを無効化し、JawOpenを増幅
        if (mouthClose > 0.4f)
        {
            mouthPucker = 0f;
            jawOpen *= 2.0f;
            mouthClose = Math.Clamp(mouthClose, 0f, jawOpen);
        }
        // 明確なmouthShrugLower時はFunnelとPuckerを無効化し、Frownを減衰
        if (mouthShrugLower > 0.3f)
        {
            mouthFunnel = 0f;
            mouthPucker = 0f;
            mouthFrownSym *= 0.05f;
        }
        // Pucker、Funnel中はShrugやSmile、Press、NoseSneerを無効化
        var rollAmount = MathF.Max(mouthRollUpper,mouthRollLower);
        if (rollAmount > 0.3f ||
            mouthPucker > 0.4f ||
            mouthFunnel > 0.2f)
        {
            mouthShrugLower = 0f;
            mouthShrugUpper = 0f;
            mouthSmileSym = 0f;
            mouthPressSym = 0f;
            noseSneerLeft = 0f;
            noseSneerRight = 0f;
        }
        // 口を閉じたSmile中はFunnelとPuckerを無効化
        if (jawOpen < 0.1f &&mouthSmileSym > 0.1f)
        {
            mouthFunnel = 0f;
            mouthPucker = 0f;
        }
        // 明確なSmile時はFrownを無効化
        if (mouthSmileSym > 0.5f)
        {
            mouthFrownSym = 0f;
        }
        // 明確なStretch時はFrownを減衰
        if (mouthStretchSym > 0.6f)
        {
            mouthFrownSym *= 0.1f;
        }

        // MouthLeft/Rightが十分入るときにFrownとStretchを減衰
        if (mouthLR > 0.05f)
        {
            mouthFrownSym *= 1f - Math.Clamp((mouthLR - 0.025f) / 0.175f, 0f, 1f);
            mouthStretchSym *= 1f - Math.Clamp((mouthLR - 0.025f) / 0.175f, 0f, 1f);
        }

        // Slantを計算（とりあえずそのまま）
        var mouthSlantOutput = MathF.Max(0f, mouthSmileSym - mouthRollLower);

        // LipPuckerの25%をMouthTightenerに変換
        var mouthTightener = mouthPucker / 4.0f;

        // TongueOut関連
        // どれぐらい拾えるか分からないので、とりあえず4倍してみる
        tongueLeft = tongueLeft * 4f;
        tongueRight = tongueRight * 4f;
        // カメラが上からなので、舌を出しても隠れず映っているであろうmouthLowerDownを判定条件に追加
        if (tongueOut > 0.9f && mouthLowerDownSym > 0.5f)
        {
            _tongueDetected = true;
        }
        if (_tongueDetected)
        {
            tongueOut = 1.0f;
            mouthLeft = mouthLeft / 4.0f;
            mouthRight = mouthRight / 4.0f;
            jawLeft = jawLeft / 4.0f;
            jawRight = jawRight / 4.0f;
            mouthStretchLeft = 0f;
            mouthStretchRight = 0f;
            // 4倍した都合で舌が引っ込まなくなったら困るので判定条件を変更
            if (tongueLeft < 0.15f && tongueRight < 0.15f && jawOpen < 0.25f)
            {
                _tongueDetected = false;
            }
        }
        if (!_tongueDetected)
        {
            tongueOut = 0f;
            tongueLeft = 0f;
            tongueRight = 0f;
        }
        #endregion

        #region Jaw
        SetParam(jawOpen, UnifiedExpressions.JawOpen);
        SetParam(jawLeft, UnifiedExpressions.JawLeft);
        SetParam(jawRight, UnifiedExpressions.JawRight);
        SetParam(jawForward, UnifiedExpressions.JawForward);
        SetParam(mouthClose, UnifiedExpressions.MouthClosed);
        #endregion

        #region Cheek
        SetParam(cheekSquintLeft, UnifiedExpressions.CheekSquintLeft);
        SetParam(cheekSquintRight, UnifiedExpressions.CheekSquintRight);

        var cheekMouthLeft = SmoothValue(pShape[(int)BlendShape.Index.MouthLeft] * 4f, ref _lastMouthLeft);
        var cheekMouthRight = SmoothValue(pShape[(int)BlendShape.Index.MouthRight] * 4f, ref _lastMouthRight);

        const float diffThreshold = 0.15f;

        // CheekPuffを検出したらロック
        if (cheekPuff > 0.1f && jawOpen < 0.2f && mouthSmileSym < 0.2f)
        {
            _cheekPuffDetected = true;
        }

        // CheekPuffが弱くなっても左右の補正を継続
        if (_cheekPuffDetected)
        {
            if (cheekMouthLeft > cheekMouthRight + diffThreshold)
            {
                SetParam(cheekPuff, UnifiedExpressions.CheekPuffLeft);
                SetParam(cheekPuff * 4f + cheekMouthLeft, UnifiedExpressions.CheekPuffRight);
            }
            else if (cheekMouthRight > cheekMouthLeft + diffThreshold)
            {
                SetParam(cheekPuff, UnifiedExpressions.CheekPuffRight);
                SetParam(cheekPuff * 4f + cheekMouthRight, UnifiedExpressions.CheekPuffLeft);
            }
            else
            {
                SetParam(cheekPuff * 2f, UnifiedExpressions.CheekPuffLeft);
                SetParam(cheekPuff * 2f, UnifiedExpressions.CheekPuffRight);
            }

            // CheekPuffが解除されたらロック解除
            if (cheekPuff < 0.01f &&
                cheekMouthLeft < 0.1f &&
                cheekMouthRight < 0.1f)
            {
                _cheekPuffDetected = false;
            }
        }
        else
        {
            SetParam(0f, UnifiedExpressions.CheekPuffLeft);
            SetParam(0f, UnifiedExpressions.CheekPuffRight);
        }
        #endregion

        #region Nose
        SetParam(noseSneerLeft, UnifiedExpressions.NoseSneerLeft);
        SetParam(noseSneerRight, UnifiedExpressions.NoseSneerRight);
        #endregion

        #region Mouth
        SetParam(mouthUpperUpSym, UnifiedExpressions.MouthUpperUpLeft);
        SetParam(mouthUpperUpSym, UnifiedExpressions.MouthUpperUpRight);

        SetParam(mouthFrownSym, UnifiedExpressions.MouthFrownLeft);
        SetParam(mouthFrownSym, UnifiedExpressions.MouthFrownRight);

        SetParam(mouthShrugLower, UnifiedExpressions.MouthRaiserLower);
        SetParam(mouthShrugUpper, UnifiedExpressions.MouthRaiserUpper);
        
        SetParam(mouthStretchSym, UnifiedExpressions.MouthStretchLeft);
        SetParam(mouthStretchSym, UnifiedExpressions.MouthStretchRight);
        SetParam(mouthSmileSym, UnifiedExpressions.MouthCornerPullLeft);
        SetParam(mouthSlantOutput, UnifiedExpressions.MouthCornerSlantLeft);
        SetParam(mouthSmileSym, UnifiedExpressions.MouthCornerPullRight);
        SetParam(mouthSlantOutput, UnifiedExpressions.MouthCornerSlantRight);
        SetParam(mouthLowerDownSym, UnifiedExpressions.MouthLowerDownLeft);
        SetParam(mouthLowerDownSym, UnifiedExpressions.MouthLowerDownRight);
        SetParam(mouthDimpleLeft, UnifiedExpressions.MouthDimpleLeft);
        SetParam(mouthDimpleRight, UnifiedExpressions.MouthDimpleRight);
        SetParam(mouthLeft, UnifiedExpressions.MouthUpperLeft);
        SetParam(mouthLeft, UnifiedExpressions.MouthLowerLeft);
        SetParam(mouthRight, UnifiedExpressions.MouthUpperRight);
        SetParam(mouthRight, UnifiedExpressions.MouthLowerRight);
        SetParam(mouthPressSym, UnifiedExpressions.MouthPressLeft);
        SetParam(mouthPressSym, UnifiedExpressions.MouthPressRight);
        SetParam(mouthTightener, UnifiedExpressions.MouthTightenerLeft);
        SetParam(mouthTightener, UnifiedExpressions.MouthTightenerRight);
        #endregion

        #region Lip
        SetParam(mouthFunnel, UnifiedExpressions.LipFunnelUpperLeft);
        SetParam(mouthFunnel, UnifiedExpressions.LipFunnelUpperRight);
        SetParam(mouthFunnel, UnifiedExpressions.LipFunnelLowerLeft);
        SetParam(mouthFunnel, UnifiedExpressions.LipFunnelLowerRight);
        SetParam(mouthPucker, UnifiedExpressions.LipPuckerUpperLeft);
        SetParam(mouthPucker, UnifiedExpressions.LipPuckerUpperRight);
        SetParam(mouthPucker, UnifiedExpressions.LipPuckerLowerLeft);
        SetParam(mouthPucker, UnifiedExpressions.LipPuckerLowerRight);
        SetParam(pShape, BlendShape.Index.MouthRollUpper, UnifiedExpressions.LipSuckUpperLeft);
        SetParam(pShape, BlendShape.Index.MouthRollUpper, UnifiedExpressions.LipSuckUpperRight);
        SetParam(pShape, BlendShape.Index.MouthRollLower, UnifiedExpressions.LipSuckLowerLeft);
        SetParam(pShape, BlendShape.Index.MouthRollLower, UnifiedExpressions.LipSuckLowerRight);
        #endregion

        #region Tongue
        SetParam(tongueOut, UnifiedExpressions.TongueOut);
        SetParam(tongueLeft, UnifiedExpressions.TongueLeft);
        SetParam(tongueRight, UnifiedExpressions.TongueRight);
        #endregion
    }

    private static float SmoothValue(float newValue, ref float lastValue)
    {
        lastValue += (newValue - lastValue) * SmoothingFactor;
        return lastValue;
    }

    protected override void SetParam(float[] pShape, BlendShape.Index index, UnifiedExpressions outputType)
    {
        UnifiedTracking.Data.Shapes[(int)outputType].Weight = pShape[(int)index];
    }

    protected override void SetParam(float param, UnifiedExpressions outputType)
    {
        UnifiedTracking.Data.Shapes[(int)outputType].Weight = param;
    }
}