// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Phased : ModuleRules
{
	public Phased(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Phased",
			"Phased/Variant_Platforming",
			"Phased/Variant_Platforming/Animation",
			"Phased/Variant_Combat",
			"Phased/Variant_Combat/AI",
			"Phased/Variant_Combat/Animation",
			"Phased/Variant_Combat/Gameplay",
			"Phased/Variant_Combat/Interfaces",
			"Phased/Variant_Combat/UI",
			"Phased/Variant_SideScrolling",
			"Phased/Variant_SideScrolling/AI",
			"Phased/Variant_SideScrolling/Gameplay",
			"Phased/Variant_SideScrolling/Interfaces",
			"Phased/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
