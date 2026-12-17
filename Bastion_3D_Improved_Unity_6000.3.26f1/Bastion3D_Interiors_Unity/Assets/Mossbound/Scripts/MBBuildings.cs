using UnityEngine;
namespace Mossbound {
public static class MBBuildings {
 public static readonly string[] Names={"Command Bunker","Workshop","Infirmary","Supply Depot","Barracks"};
 public static readonly string[] Scenes={"Bastion_Command","Bastion_Workshop","Bastion_Infirmary","Bastion_Depot","Bastion_Barracks"};
 public static readonly Vector2[] Doors={new Vector2(32,23.5f),new Vector2(22,23.5f),new Vector2(42,23.5f),new Vector2(32,31.5f),new Vector2(8,6.5f)};
 public static readonly string[] People={"Commander Vale","Engineer Ren","Medic Mira","Quartermaster Sol","Sergeant Ash"};
 public static readonly string[] Roles={"FIELD BRIEFING","WEAPON CALIBRATION","MEDICAL CHECK","SUPPLY ALLOCATION","SQUAD DRILL"};
 public static string Path(int id){return "Assets/Mossbound/Scenes/"+Scenes[id]+".unity";}
}
}
