namespace MMXOnline;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using SFML.Graphics;
using SFML.Window;


public class BossDynamoEX : Character {
	public BossDynamoEX(
	Player player, float x, float y, int xDir,
		bool isVisible, ushort? netId, bool ownedByLocalPlayer,
		bool isWarpIn = true, int? heartTanks = null, bool isATrans = false
	) : base(
		player, x, y, xDir, isVisible, netId, ownedByLocalPlayer, isWarpIn, heartTanks, isATrans
	) {
		charId = CharIds.Dynamo;
		spriteFrameToSounds["dynamo_run/4"] = "run2";
		spriteFrameToSounds["dynamo_run/9"] = "run2";
		spriteToCollider["slide*"] = getCrouchingCollider();
		isWCUTBoss = true;
	}

	private float ItemThrowCooldown;

	private float CrouchTime;

	private float SlashCooldown;

	public int backFlipCount = 0;

	public int uppercutCount = 0;

	public int airShotCount = 0;

	public int DaggerCount = 0;

	private float AxeCoolDown;

	private float waterCooldown;

	private float DaggerCooldown;




	
	public override int getMaxHealth() {
		if (Options.main.Difficulty == 2) {
		return MathInt.Ceiling(Player.getModifiedHealth(52) * Player.getHpMod());
		} 
		if (Options.main.Difficulty == 1) {
		return MathInt.Ceiling(Player.getModifiedHealth(42) * Player.getHpMod());
		} 
		return MathInt.Ceiling(Player.getModifiedHealth(32) * Player.getHpMod());
	}

	

	public override bool normalCtrl() {
		if (player.input.isL2Held(player) &&
			!isAttacking() &&
			charState is not BlockWCUT and not WcutGenericDodgeF
		) {
			if (GenericDodgeCD == 0) {
			changeState(new WcutGenericDodgeF(), true);	
			GenericDodgeCD = 0.3f;
			}
			return true;
		}
		if (player.input.isL2Held(player) && player.input.isPressed(Control.Dash, player)) {
			if (GenericDodgeCD == 0) {
			changeState(new WcutGenericDodgeF(), true);	
			GenericDodgeCD = 0.3f;
			}
			return true;
		}
		if (player.input.isAPressed(player) &&
			player.input.isL2Held(player)
		) {
			changeState(new DynamoGPChargeState(), true);
			return true;
		}
		int iyDir = player.input.getYDir(player);
		if (grounded && canDash() && player.input.isPressed(Control.Dash, player) && iyDir == 1) {
			playSound("dash", sendRpc: true);
			changeState(new DynamoSlide());
			return true;
		}


		if (player.input.isPressed(Control.Jump, player) && !grounded
		&& charState is not Jump && backFlipCount == 0) {
			changeState(new DynamoBackFlip());
			backFlipCount = 1;
			return true;
		}
		return base.normalCtrl();
	}


	
	

	public override bool spcCancel() {
		bool hadokenCheck = player.input.checkHadoken(player, xDir, Control.Shoot);
		int iyDir = player.input.getYDir(player);
		int ixDir = player.input.getXDir(player);


		// JumpCancel
		if (player.input.isPressed(Control.Jump, player) && canJump() && grounded) {
				vel.y = -getJumpPower();
				isDashing = true;
				changeState(getJumpState());
				return true;
		} 


		if (player.input.isPressed(Control.Special1, player) &&
			iyDir == 1 && !grounded && airShotCount == 0
		) {
			changeState(new DynamoAirShotState(), true);
			airShotCount = 1;
			return true;
		}

		if (hadokenCheck && SlashCooldown == 0) {
			changeState(new DynamoBladeDash(), true);
			SlashCooldown = 1.5f;
			return true;
		}


		return base.spcCancel();
	}


	public override bool attackCtrl() {
		bool hadokenCheck = player.input.checkHadoken(player, xDir, Control.Shoot);
		int iyDir = player.input.getYDir(player);
		int ixDir = player.input.getXDir(player);

		if (hadokenCheck && SlashCooldown == 0) {
			changeState(new DynamoBladeDash(), true);
			SlashCooldown = 1.5f;
			return true;
		}
		if (player.input.isPressed(Control.Shoot, player) && downPressedTimes > 0 &&
			uppercutCount == 0 && iyDir == -1
		) {
			changeState(new DynamoUpperCut(), true);
			return true;
		}
		if (player.input.isPressed(Control.WeaponLeft, player)) {
			if (iyDir != -1 && DaggerCooldown == 0 ) {
				changeState(new DynamoDaggerLV1(), true);
				DaggerCount += 1;
				if (DaggerCount > 5) {
					DaggerCooldown = 1.5f;

					Global.level.delayedActions.Add(new DelayedAction(() => {
					DaggerCount = 0;
					}, 1.5f));
					
				}
				return true;
			}
			if (iyDir == -1 && player.superAmmo > 5) {
				changeState(new DynamoDaggerLV2(), true);
				player.superAmmo -= 6;
				return true;
			}
		}
		if (player.input.isR2Pressed(player) && iyDir == -1) {
            if (player.superAmmo >= 32) {
               player.superAmmo -= 32;
				changeState(new DynamoHydroStorm(), true);
				return true;
            }
        }
		if (player.input.isPressed(Control.Special1, player) &&
			iyDir == 1 && !grounded && airShotCount == 0
		) {
			changeState(new DynamoAirShotState(), true);
			airShotCount = 1;
			return true;
		}
		if (ixDir != 0 && iyDir == 0 && ItemThrowCooldown == 0 &&
			player.input.isPressed(Control.Special1, player)
		) {
			changeState(new DynamoCross(), true);
			ItemThrowCooldown = 1.2f;
			return true;
		}
		if (player.input.isPressed(Control.Special1, player) && iyDir == -1 && AxeCoolDown == 0) {
			changeState(new DynamoAxe(), true);
			AxeCoolDown = 1.2f;
			return true;
		}
		if (player.input.isPressed(Control.Special1, player) && iyDir == 1 && waterCooldown == 0) {
			changeState(new DynamoWater(), true);
			waterCooldown = 2f;
			return true;
		}
		if (ixDir == 0 && (iyDir == 0 || iyDir != -1 && grounded) &&
			player.input.isPressed(Control.Special1, player)
		) {
			changeState(new DynamoBoomerang(), true);
			return true;
		}
		if (player.input.isPressed(Control.Shoot, player) && iyDir == 1) {
			if (!grounded) {
				changeState(new DynamoBladeSlashAir(), true);
				return true;
			}
			changeState(new DynamoBladeSlash(), true);
			return true;
		}
		if (player.input.isPressed(Control.Shoot, player) && iyDir != 1) {
			changeState(new DynamoWhippAttack(), true);
			return true;
		}

		return base.attackCtrl();
	}



	public override int baselineMaxHealth() {

		return 25;
	}


	public override void update() {
		base.update();
		var subtanks = player.subtanks;
		if (charState is Taunt && subtanks.Count > 0 && health < maxHealth) {
						subtanks[1 - 1].use(this);			
		}
		// Hypermode music.
		

		if (charState is Dash && player.input.isHeld(Control.Down, player)) {
			changeState(new DynamoSlide());
		}

		

		if ((OverDrive && player.superAmmo > 15 || !OverDrive && player.superAmmo > 31)
		
		 && player.input.isHeld(Control.Up, player)
		&& player.input.isPressed(Control.Special2, player) && !isInDamageSprite()) {
			
			initiateDynamoTimeStop();
		}

		if (player.superAmmo > 15 
		
		 && player.input.isHeld(Control.Down, player)
		&& player.input.isPressed(Control.Special2, player) && !isInDamageSprite()) {
			player.superAmmo -= 16;
			if (!grounded) {
				
				changeState(new DynamoMegaSlash(), true);
			}
			else {
				changeState(new DynamoGroundMax(new ElectricSpark()), true);
			}
		}




		//Cooldowns
		Helpers.decrementTime(ref DaggerCooldown);
		Helpers.decrementTime(ref ItemThrowCooldown);
		Helpers.decrementTime(ref SlashCooldown);
		Helpers.decrementTime(ref AxeCoolDown);
		Helpers.decrementTime(ref waterCooldown);


		if (grounded || charState is Idle or WallSlide) {
			backFlipCount = 0;
			uppercutCount = 0;
			airShotCount = 0;
		}

		if (bonusHealth == 0 && charState is not WarpIn and not WarpIdle and not BossWait and not BossWaitOver) {
			overDriveTimer = 999;
		}
		// MicroDash
		if ((charState is Dash || charState is AirDash)
		&& (player.input.isPressed(Control.Shoot, player)
		|| player.input.isPressed(Control.Special1, player))) {
			slideVel = xDir * getDashSpeed();
		}



		
		if (player.superAmmo >= player.superMaxAmmo) {
			weaponHealAmount = 0;
		}
		if (weaponHealAmount > 0 && player.health > 0) {
			weaponHealTime += Global.spf;
			if (weaponHealTime > 0.05) {
				weaponHealTime = 0;
				weaponHealAmount--;
				player.superAmmo = Helpers.clampMax(player.superAmmo + 1, player.superMaxAmmo);
				playSound("healX3", forcePlay: true, true);

			}
		}


	}


	public void initiateDynamoTimeStop() {
			
			new DarkHoldDProj(new DarkHoldWeapon(), pos, xDir, player, player.getNextActorNetId(), rpc: true);
			playSound("dynamoting", forcePlay: false, sendRpc: true);
			changeState(new Idle());
			playSound("dynamoUltraCross1", forcePlay: false, sendRpc: true);

			if (OverDrive) {
			player.superAmmo -= 16;
			} else {
			player.superAmmo -= 32;
			}
	}


	// This can run on both owners and non-owners. So data used must be in sync
	public override Projectile getProjFromHitbox(Collider collider, Point centerPoint) {

		if (sprite.name.Contains("_block")) {
			return new GenericMeleeProj(
				new SonicSlicer(), centerPoint, ProjIds.DynamoBlockSlash,
				player, 3f, 25, 50, isDeflectShield: true, addToLevel: true, hitSound : "htsnd_slash1"
			);
		}

		if (sprite.name.Contains("blade_attack") && !sprite.name.Contains("air")) {
			return new GenericMeleeProj(new SonicSlicer(), centerPoint,
			 ProjIds.ZSaber2, player, 4f, 30, 15, clashTier: ClashTier.Weak, addToLevel: true,
			 hitspark: "hitspark_slashx4_2", hitSound : "htsnd_slash_deep1"
			 );
		}

		if (sprite.name.Contains("blade_attack_air")) {
			return new GenericMeleeProj(new SonicSlicer(), centerPoint,
			 ProjIds.DynamoDropSlash, player, 3f, 30, 15f, clashTier: ClashTier.Weak,
			  addToLevel: true, hitspark: "hitspark_slashx4_1", hitSound : "htsnd_slash_deep2"
			 );
		}

		if (sprite.name.Contains("whipattack")) {
			return new GenericMeleeProj(new StrikeChain(), centerPoint,
			 ProjIds.ZSaber1, player, 3f, 20, 15f, clashTier: ClashTier.Weak
			 , isJuggleProjectile: true, addToLevel: true, hitspark: "hitspark_2", hitSound : "mugenhtsnd_hit2"
			 );
		}


		if (sprite.name.Contains("slide") && !sprite.name.Contains("jump")) {
			return new GenericMeleeProj(new SpinningBlade(), centerPoint,
			 ProjIds.HeavyPush, player, 3f, 20, 10f, clashTier: ClashTier.Weak, addToLevel: true, hitSound : "kofhtsnd_punch1"
			 );
		}

		if (sprite.name.Contains("uppercut")) {
			return new GenericMeleeProj(new StrikeChain(), centerPoint,
			 ProjIds.BlockableLaunch, player, 2f, 0, 10f, clashTier: ClashTier.Weak, hitSound : "htsnd_slash_deep3"
			, hitspark: "hitspark_slashx4_2" , isJuggleProjectile: true, addToLevel: true, isLiftProjectile : true);
		}

		if (sprite.name.Contains("slide_jump")) {
			return new GenericMeleeProj(new ShotgunIce(), centerPoint,
			 ProjIds.GBDKick, player, 2f, 35, 15f, clashTier: ClashTier.Weak
			 , isJuggleProjectile: true, addToLevel: true, hitSound : "kofhtsnd_punch3"
			 );
		}

		if (!sprite.name.Contains("charge") && sprite.name.Contains("groundpunch")) {
			return new GenericMeleeProj(new ShotgunIce(), centerPoint,
			 ProjIds.HeavyPush, player, 3f, 0, 15f, clashTier: ClashTier.Weak, hitSound : "kofhtsnd_knock1"
			 , hitspark: "hitspark_big", isJuggleProjectile: true, addToLevel: true);
		}
		if (sprite.name.Contains("charge") && sprite.name.Contains("groundpunch")) {
			return new GenericMeleeProj(new ShotgunIce(), centerPoint,
			 ProjIds.ForceGrabState, player, 0f, 0, 15f, addToLevel: true, hitSound : "kofhtsnd_grab2"
			);
		}

		if (sprite.name.Contains("bladedash")) {
			return new GenericMeleeProj(new ShotgunIce(), centerPoint,
			 ProjIds.BurensenEND, player, 2f, 0, 15f, clashTier: ClashTier.Weak, addToLevel: true,
			  hitspark: "hitspark_slashx4_2",
			  hitSound : "htsnd_slash_deep2"
			);
		}


			if (sprite.name.Contains("megaswing"))
		{

			return new GenericMeleeProj(new FireWave(), centerPoint,
			 ProjIds.DropSlide, player, 6, 0, 6, ShouldClang : true,
			  isJuggleProjectile : true , addToLevel: true, hitSound : "htsnd_slash_deep2", isLiftProjectile : true
			);
		}
		


		return null;
	}


	// Ammo section
	public override void addAmmo(float amount) {
		weaponHealAmount += amount;
	}

	public override void addPercentAmmo(float amount) {
		weaponHealAmount += amount * 0.32f;
	}

	public override bool canAddAmmo() {
		return player.superAmmo < player.superMaxAmmo;
	}


	public override bool canDash() {
		return flag == null;
	}

	public override bool canWallClimb() {
		return true;
	}

	public override string getSprite(string spriteName) {
		//if ((Options.main.enableSkins == true)
		//	&& Global.sprites.ContainsKey("dynamoalt_" + spriteName)){		
		//	return "dynamoalt_" + spriteName;
		//	}
		return "dynamo_" + spriteName;
	}




	// For Shaders stuff
	public override List<ShaderWrapper> getShaders() {
		List<ShaderWrapper> baseShaders = base.getShaders();
		List<ShaderWrapper> shaders = new();
		ShaderWrapper? palette = null;



		if (player.skinSlot == 1) {
			palette = player.dynamoPal1;
		}
		if (player.skinSlot == 2) {
			palette = player.dynamoPal2;
		}

		if (palette != null) {
			shaders.Add(palette);
		}
		if (shaders.Count == 0) {
			return baseShaders;
		}
		shaders.AddRange(baseShaders);
		return shaders;
	}





	(float twitch, float grow, int time) omegaAura = new(0.015f, 0, 0);

	void updateOmegaAura() {
		omegaAura.twitch -= 0.05f;
		if (omegaAura.twitch < 0.05)
			omegaAura.twitch = 0.15f;

		if (omegaAura.time >= 0 && omegaAura.time < 50)
			omegaAura.grow += 0.0025f;
		else if (omegaAura.time >= 55 && omegaAura.time < 105)
			omegaAura.grow -= 0.0025f;

		omegaAura.time++;
		if (omegaAura.time > 110) {
			omegaAura.time = 0;
		}
	}

	public override void render(float x, float y) {



		// For drawing the growing aura that LastStand and Eigengrau Zero uses.
		if (visible && OverDrive) {
			// Position to draw the sprite to.
			float auraSize = 1 + omegaAura.twitch + omegaAura.grow;
			float drawX = pos.x + x + (float)xDir * currentFrame.offset.x * auraSize;
			float drawY = pos.y + y + (float)yDir * currentFrame.offset.y * auraSize + 1;

			float auraAlpha = 0.75f;

			// Draw aura.
			Global.sprites[sprite.name].draw(
				sprite.frameIndex,
				drawX, drawY,
				xDir, yDir,
				null, auraAlpha,
				auraSize,
				auraSize,
				zIndex - 1,
				player.omegaAuraShaderPurple
			);
			updateOmegaAura();
		}


		if (player.isMainPlayer && overDriveTimer > 0) {
			float healthPct = Helpers.clamp01((12 - overDriveTimer) / 12);
			float sy = -27;
			float sx = 20;
			if (xDir == -1) sx = 90 - 20;
			drawFuelMeter(healthPct, sx, sy);
		}
		base.render(x, y);
	}





		

	public float AIHellBarrageCD;

	public bool AIStart;

	public bool isBoss;


	public bool usedSubTankONce;
	public override void aiAttack(Actor? target) {
		int Vattack = Helpers.randomRange(1, 7);
		Helpers.decrementFrames(ref AIHellBarrageCD);
		bool isTargetInAir = pos.y < target?.pos.y - 20;
		bool isTargetClose = target?.getCenterPos().distanceTo(getCenterPos()) < 50;
		bool isWishinRangedMoves = target?.getCenterPos().distanceTo(getCenterPos()) < 220;
		bool isFacingTarget = (pos.x < target?.pos.x && xDir == 1) || (pos.x >= target?.pos.x && xDir == -1);


		

			if (!charState.isGrabbedState && !player.isDead && !isInvulnerableAttack()
						&& aiAttackCooldown <= 0 && charState.attackCtrl) {

				if (isTargetClose && grounded) {
					switch (Vattack) {
						case 1 when isFacingTarget:
						if (bonusHealth <= 0){
						changeState(new DynamoAxe());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoBladeDash());
						}, 0.3f));
						} else {
								changeState(new DynamoSlide());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoSlideKick());
						}, 0.3f));
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoBladeDash());
						}, 0.7f));
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoBladeDash());
						}, 1.4f));
						}					
							break;
						case 2 when isFacingTarget:
							if (Helpers.randomRange(0,1) == 1){
							changeState(new DynamoBladeSlash());
							} else {
							changeState(new DynamoGPStateLV1());
							}	
							break;
						case 3 when isFacingTarget:
						if (Helpers.randomRange(0,1) == 1){
							changeState(new DynamoWater());	
							Global.level.delayedActions.Add(new DelayedAction(() => {
							changeState(new DynamoBladeDash());
							}, 0.3f));
						} else {
							changeState(new DynamoCross());	
							Global.level.delayedActions.Add(new DelayedAction(() => {
							changeState(new DynamoBladeDash());
							}, 0.3f));
						}
							break;
						case 4 when isFacingTarget:
							changeState(new DynamoDaggerLV2());	
							break;
						case 5 when isFacingTarget:
							changeState(new DynamoCross());	
							break;
						case 6 when isFacingTarget:
							changeState(new BossJumpStart());	
							Global.level.delayedActions.Add(new DelayedAction(() => {
							changeState(new DynamoMegaSlash());	
							}, 0.5f));
							break;
						case 7 when isFacingTarget:
							changeState(new BossJumpStart());	
							Global.level.delayedActions.Add(new DelayedAction(() => {
							changeState(new DynamoAirShotState());	
							}, 0.5f));
							break;
					}
				}

				

				if (!isTargetClose && grounded && isWishinRangedMoves) {
					switch (Vattack) {
						case 1 when isFacingTarget:
							

							if (Helpers.randomRange(0,1) == 1){
							changeState(new DynamoGPChargeStateAI());
							} else {
							changeState(new DynamoGroundMax(new ElectricSpark()), true);
							}
										
							break;
						case 2 when isFacingTarget:
							if (bonusHealth > 0){
							changeState(new DynamoDaggerLV1());	
							
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV1());
						}, 0.1f));	
						changeState(new DynamoDaggerLV1());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV1());
						}, 0.2f));
						changeState(new DynamoDaggerLV1());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV1());
						}, 0.3f));
						changeState(new DynamoDaggerLV1());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV1());
						}, 0.4f));
						changeState(new DynamoDaggerLV1());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV1());
						}, 0.5f));
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoBladeDash());
						}, 0.8f));
							} else {
								changeState(new DynamoDaggerLV1());	
							
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV2());
						}, 0.1f));	
						changeState(new DynamoDaggerLV2());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV2());
						}, 0.2f));
						changeState(new DynamoDaggerLV2());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV2());
						}, 0.3f));
						changeState(new DynamoDaggerLV2());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV2());
						}, 0.4f));
						changeState(new DynamoDaggerLV2());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoDaggerLV2());
						}, 0.5f));
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoBladeDash());
						}, 0.8f));
						}
							break;
						case 3 when isFacingTarget:
							changeState(new DynamoAxe());
							break;
						case 4 when isFacingTarget:
							changeState(new DynamoDaggerLV2());	
							break;
						case 5 when isFacingTarget:
							changeState(new Taunt());
							if (player.superAmmo > 31) {
							new DarkHoldDProj(new DarkHoldWeapon(), pos, xDir, player, player.getNextActorNetId(), rpc: true);
							playSound("dynamoting", forcePlay: false, sendRpc: true);
							playSound("dynamoUltraCross1", forcePlay: false, sendRpc: true);
							player.superAmmo = 0;
							}
							if (health < 15 && !usedSubTankONce) {
							addHealth(maxHealth);
							netSubtankHealAmount = 32;
							usedSubTankONce = true;
							drawSubtankHealingInner(netSubtankHealAmount);
							} else {
							if (bossIframes == 0)addHealth(5);
							}
							break;
						case 6 when isFacingTarget:
							changeState(new DynamoCross());	
							break;
						case 7 when isFacingTarget:


							changeState(new DynamoSlideKick());	
						Global.level.delayedActions.Add(new DelayedAction(() => {
						changeState(new DynamoAirShotState());	
						}, 0.5f));	
							break;
					}
				}
				if (Options.main.Difficulty > 0){
					if (bonusHealth > 0){
					aiAttackCooldown = Helpers.randomRange(30, 60);
					} else {
					aiAttackCooldown = Helpers.randomRange(0, 30);
					}
				} else {
				if (bonusHealth > 0){
					aiAttackCooldown = Helpers.randomRange(60, 120);
					} else {
					aiAttackCooldown = 50;
					}
				}
			}

			
	
		base.aiAttack(target);
	}

	public float aiBlocktime;

	public float aiDodgeCD;
	public override void aiDodge(Actor? target) {
		Helpers.decrementFrames(ref aiBlocktime);
		Helpers.decrementFrames(ref aiDodgeCD);
		foreach (GameObject gameObject in getCloseActors(64, true, false, false)) {
			if (gameObject is Projectile proj && proj.damager.owner.alliance != player.alliance &&
			(charState.attackCtrl || charState is ShoulderCannon or PopcornHell)) {
				//Projectile is not 
				if (!(proj.projId == (int)ProjIds.RollingShieldCharged || proj.projId == (int)ProjIds.RollingShield
					|| proj.projId == (int)ProjIds.MagnetMine || proj.projId == (int)ProjIds.FrostShield || proj.projId == (int)ProjIds.FrostShieldCharged
					|| proj.projId == (int)ProjIds.FrostShieldAir || proj.projId == (int)ProjIds.FrostShieldChargedPlatform || proj.projId == (int)ProjIds.FrostShieldPlatform)
				) {
					if (grounded) {
						if (aiDodgeCD == 0 && !isDashing) {
							changeState(new BossGuard());	
								aiDodgeCD = 300;
							
						}
					} 
				}
			}
		}
	
		base.aiDodge(target);
	}
	
}










