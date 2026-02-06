// Fill out your copyright notice in the Description page of Project Settings.


#include "Content/Classes/Character/BP_PlayerBase.h"

// Sets default values
ABP_PlayerBase::ABP_PlayerBase()
{
 	// Set this character to call Tick() every frame.  You can turn this off to improve performance if you don't need it.
	PrimaryActorTick.bCanEverTick = true;

}

// Called when the game starts or when spawned
void ABP_PlayerBase::BeginPlay()
{
	Super::BeginPlay();
	
}

// Called every frame
void ABP_PlayerBase::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);

}

// Called to bind functionality to input
void ABP_PlayerBase::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
	Super::SetupPlayerInputComponent(PlayerInputComponent);

}

