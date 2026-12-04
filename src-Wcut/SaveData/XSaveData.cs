using System;
using Newtonsoft.Json;
using ProtoBuf;
using System.Collections.Generic;

namespace MMXOnline;

public class XSaveData {
	public XData DataSave;
	
	public string configName;

	public XSaveData() {
		DataSave = new XData();

	}

	public static XSaveData createMatchSettingsFromFile(string fileName) {
		string text = Helpers.ReadFromFile(fileName + ".json");
		if (string.IsNullOrEmpty(text)) {
			return new XSaveData() {
				configName = fileName
			};
		} else {
			try {
				var result = JsonConvert.DeserializeObject<XSaveData>(text);
				result.configName = fileName;
				return result;
			} catch {
				throw new Exception("Your XSaveData.json file is corrupted, or does no longer work with this version. Please delete it and launch the game again.");
			}
		}
	}

	
	private static XSaveData _SaveData;
	public static XSaveData SaveData {
		get {
			if (_SaveData == null) {
				_SaveData = createMatchSettingsFromFile("XSaveData");
			}
			return _SaveData;
		}
	}

	public void saveToFile() {
		string text = JsonConvert.SerializeObject(this, Formatting.Indented);
		Helpers.WriteToFile(configName + ".json", text);
	}
}


[ProtoContract]

	public class XData() {

	[ProtoMember(1)] public bool IntroStageClearX1;

	// 8 Mavericks
	[ProtoMember(2)] public bool MammothStageClearX1;
	[ProtoMember(3)] public bool KuwangerStageClearX1;
	[ProtoMember(4)] public bool EagleStageClearX1;
	[ProtoMember(5)] public bool PenguinStageClarX1;
	[ProtoMember(6)] public bool MandrilStageClearX1;
	[ProtoMember(7)] public bool ArmadilloStageClearX1;
	[ProtoMember(8)] public bool OctopusStageClearX1;
	[ProtoMember(9)] public bool ChameleonStageClearX1;
	

	// EtraLives

	[ProtoMember(10)] public int extraLives;
	
	[ProtoMember(11)] public bool LightArmorBoots;
	[ProtoMember(12)] public bool LightArmorHelmet;
	[ProtoMember(13)] public bool LightArmorBuster;
	[ProtoMember(14)] public bool LightArmorChest;

	[ProtoMember(15)] public int metals;

	[ProtoMember(16)] public bool recievedZbuster;

	[ProtoMember(17)] public bool hadoukenLearned;
	

	//

	[ProtoMember(25)] public bool FortressStage1ClearX1;
	[ProtoMember(26)] public bool FortressStage2ClearX1;
	[ProtoMember(27)] public bool FortressStage3ClearX1;
	[ProtoMember(28)] public bool FortressStage4ClearX1;

	[ProtoMember(29)] public bool badEndingTriggerX1;
	

	// X2

	[ProtoMember(100)] public bool IntroStageClearX2;
	[ProtoMember(101)] public bool OstrichStageClearX2;

	[ProtoMember(102)] public bool GatorStageClearX2;

	[ProtoMember(103)] public bool CrabStageClearX2;

	[ProtoMember(104)] public bool CentipedeStageClearX2;

	[ProtoMember(105)] public bool MothStageClearX2;

	[ProtoMember(106)] public bool StagStageClearX2;
	
	[ProtoMember(107)] public bool SpongeStageClearX2;
	
	[ProtoMember(108)] public bool SnailStageClearX2;

	[ProtoMember(109)] public bool Fortress1StageClearX2;
	
	[ProtoMember(110)] public bool Fortress2StageClearX2;

	[ProtoMember(111)] public bool Fortress3StageClearX2;

	[ProtoMember(112)] public bool Fortress4StageClearX2;

	[ProtoMember(113)] public bool BeatenViolenX2;

	[ProtoMember(114)] public bool BeatenAgileX2;

	[ProtoMember(115)] public bool BeatenSergesX2;

	[ProtoMember(116)] public bool ZeroRecoveredX2;

	[ProtoMember(117)] public bool BadEndingTriggerX2;

	[ProtoMember(118)] public bool GigaArmorBoots;

	[ProtoMember(119)] public bool GigaArmorChest;

	[ProtoMember(120)] public bool GigaArmorArms;

	[ProtoMember(121)] public bool GigaArmorHelmet;

	[ProtoMember(122)] public bool ShoryukenLearned;


	public static XData getDefaults() {
		return new XData {

			//X1
			IntroStageClearX1 = false,

	        MammothStageClearX1 = false,
	        KuwangerStageClearX1 = false,
	        EagleStageClearX1 = false,
	        PenguinStageClarX1 = false,
	        MandrilStageClearX1 = false,
	        ArmadilloStageClearX1 = false,
	        OctopusStageClearX1 = false,
	        ChameleonStageClearX1 = false,
	
	   		extraLives = 0,
	        LightArmorBoots = false,
	        LightArmorHelmet = false,
	        LightArmorBuster = false,
	        LightArmorChest = false,
			metals = 0,
			hadoukenLearned = false,
			recievedZbuster = false,

	        FortressStage1ClearX1 = false,
	        FortressStage2ClearX1 = false,
	        FortressStage3ClearX1 = false,
	        FortressStage4ClearX1 = false,

	        badEndingTriggerX1 = false,
			//X2
			IntroStageClearX2 = false,
			OstrichStageClearX2 = false,
			GatorStageClearX2 = false,
			CrabStageClearX2 = false,
			CentipedeStageClearX2 = false,
			MothStageClearX2 = false,
			StagStageClearX2 = false,
			SpongeStageClearX2 = false,
			SnailStageClearX2 = false,
			Fortress1StageClearX2 = false,
			Fortress2StageClearX2 = false,
			Fortress3StageClearX2 = false,
			Fortress4StageClearX2 = false,
			BeatenViolenX2 = false,
			BeatenAgileX2 = false,
			BeatenSergesX2 = false,
			ZeroRecoveredX2 = false,
			BadEndingTriggerX2 = false,
			GigaArmorBoots = false,
			GigaArmorChest = false,
			GigaArmorArms = false,
			GigaArmorHelmet = false,
			ShoryukenLearned = false
		};
	}
}
