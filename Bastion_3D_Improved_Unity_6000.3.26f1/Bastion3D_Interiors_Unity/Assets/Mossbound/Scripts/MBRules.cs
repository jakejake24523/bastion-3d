using System;
namespace Mossbound {
public enum MBMode { Easy, Normal, Hard, Extreme, Endless }
/// <summary>Single source of truth for mode limits and progression.</summary>
public static class MBRules {
 public static int Limit(MBMode mode){return mode==MBMode.Easy?5:mode==MBMode.Normal?10:mode==MBMode.Hard?15:mode==MBMode.Extreme?20:0;}
 public static float Toughness(MBMode mode){return mode==MBMode.Easy?.82f:mode==MBMode.Normal?1f:mode==MBMode.Hard?1.18f:mode==MBMode.Extreme?1.4f:1.05f;}
 public static float HealthScale(MBMode mode,int stage){double s=Math.Max(0,stage-1);return (float)Math.Min(1e12,(1+.18*s+.006*s*s)*Toughness(mode));}
 public static float DamageScale(MBMode mode,int stage){return Toughness(mode)*(1+.045f*Math.Max(0,stage-1));}
 public static int StartingCoins(MBMode mode){return mode==MBMode.Easy?180:mode==MBMode.Hard?130:mode==MBMode.Extreme?110:140;}
 public static int WaveCount(int stage){return 6+2*Math.Min(stage,22)+(stage%5==0?1:0);}
 public static bool Complete(MBMode mode,int clearedStage){return Limit(mode)>0&&clearedStage>=Limit(mode);}
 public static string BestKey(MBMode mode){return "Bastion3D_Best_"+mode;}
}
}
