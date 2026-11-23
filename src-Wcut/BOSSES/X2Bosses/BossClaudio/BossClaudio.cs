
// How to add a character?
// I highly Reccomend you Copy These two "kuromitos File's That you downloaded in the win rar
// And rename and edit for every single one of them


// I hightly advise you to put all of these in every new .CS file you add
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using SFML.Graphics;
// To make sure most things work without you having errors when you want to use Math for example

namespace MMXOnline;
//olá -RMS
//Saudações - Jakkus
//Minhas saudações - Kazen

public class BossClaudio : Character {

	

	
	public float ShikiYamiBaraiCD;
	public float stockedTime;

	public bool canSpecialCancel = false;


	public BossClaudio(
		Player player, float x, float y, int xDir, bool isVisible,
		ushort? netId, bool ownedByLocalPlayer, bool isWarpIn = false,
		bool isRevive = true, int? heartTanks = null, bool isATrans = false
		) : base( // Make sure it looks exactly like this
		player, x, y, xDir, isVisible, netId, ownedByLocalPlayer, isWarpIn, heartTanks, isATrans) {


		charId = CharIds.BossClaudio;
		ShouldExplode = true;


		if (charState is WarpIn) player.superAmmo = 0;

		spriteFrameToSounds["claudio_jump_start/2"] = "zerosaberx3";

		spriteFrameToSounds["claudio_trippleslash/1"] = "saber1";
		spriteFrameToSounds["claudio_trippleslash/8"] = "saber2";
		spriteFrameToSounds["claudio_trippleslash/17"] = "saber3";


		spriteFrameToSounds["claudio_air_raid/1"] = "saber1";
		spriteFrameToSounds["claudio_air_raid/8"] = "saber2";
		spriteFrameToSounds["claudio_air_raid/17"] = "saber3";
		spriteFrameToSounds["claudio_air_raid/27"] = "saber2";
		spriteFrameToSounds["claudio_air_raid/33"] = "saber3";
		spriteFrameToSounds["claudio_air_raid/36"] = "saber2";
		isWCUTBoss = true;
	}



	// NormalCTRL: is for you to add moves that your new Character that he can do while
	// He isn't Softlocked in a motion be it an attack or a Damage State
	public override bool normalCtrl() {

		if (player.input.isL2Held(player)){
			changeState(new BlockWCUT(), true);
		
		}
		

		return base.normalCtrl();
	}


	// AttackCtrl: is for you to add moves to your character that he can only perform
	// While the attackCtrl flag is active in a charstate and is conventionally where you add attacks
	public override bool attackCtrl() {

	
		

		return base.attackCtrl();
	}


	public override int getMaxHealth() {
		if (Options.main.Difficulty == 2) {
		return MathInt.Ceiling(Player.getModifiedHealth(52) * Player.getHpMod());
		} 
		if (Options.main.Difficulty == 1) {
		return MathInt.Ceiling(Player.getModifiedHealth(42) * Player.getHpMod());
		} 
		return MathInt.Ceiling(Player.getModifiedHealth(32) * Player.getHpMod());
	}

	public override CharState getJumpState() => new BossJumpStart();
	public override void update() {
		base.update();
		if (charState is Dash or AirDash && player.health < 10) {
			charState.specialId = SpecialStateIds.AxlRoll;
		}
	

		// Charge and release charge logic.
		chargeLogic(shoot);



		if (OverDrive) {
			stockedTime += Global.spf;
			if (stockedTime >= 61f / 60f) {
				stockedTime = 0;
				playSound("stockedSaber");
			}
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


	

	public override bool canDash() {
		return true;
	}

	public override bool canWallClimb() {
		return true;
	}

	public override string getSprite(string spriteName) {
		return "claudio_" + spriteName;
		// NOTE: your character needs at bare minimum
		// _idle.json, _warp_in.json and _warp_beam.json in order to
		// work or else the game will crash when he Spawns
	}


	// for the melee hitbox to work
	// This can run on both owners and non-owners. So data used must be in sync.
	public enum MeleeIds {
		None = -1,

		Blocking, // you add more and more and finish with "," always for each move you add

		Grab,

		TrippleSlash,
		Rising,
		FireWave,

		Launcher,

		DashSlash, 
		TrippleBusterSlash,

		airRaid
		
	}


	// these are where the sprites referenced with each melee
	// IDs are located
	public override int getHitboxMeleeId(Collider hitbox) {
		return (int)(sprite.name switch {
			"kr_block"  /*referenced sprite*/ => MeleeIds.Blocking, /*melee ID related to said sprite*/
			"claudio_chargeslash"  => MeleeIds.DashSlash,
			"claudio_trippleslash" => MeleeIds.TrippleSlash,
			"claudio_shoot2" => MeleeIds.TrippleBusterSlash,
			"claudio_air_raid" => MeleeIds.TrippleBusterSlash,
			"claudio_dash" => MeleeIds.Rising,
			"claudio_rising" => MeleeIds.Rising,
			 "claudio_jump" when bonusHealth <= 0  => MeleeIds.airRaid,
			"claudio_ground_punch" or "claudio_dash_end"  => MeleeIds.Launcher,

			_ => MeleeIds.None
		});
	}

	// this is where you effectively make the melee hitboxes trigger
	public override Projectile? getMeleeProjById(int id, Point projPos, bool addToLevel = true) {
		Projectile? proj = id switch {
			(int)MeleeIds.Blocking => new GenericMeleeProj(
				new KRMelee(), // referenced weapon to make it compatible with the
							   // Weakness system and also the killfeed
				projPos, // to make sure it's where the hitbox is placed
				ProjIds.BlockingProjID, // this is the projectile ID referenced to it
				/*
				NOTE: make sure you add every projectile ID to the "Enums.cs"'s "ProjIDs" section
				or else it won't work
				*/
				player, // means the player owns it
				damage: 0.0f, // how much dmg
				flinch: 0, // how many frames will the person be flinched or not at all
				hitCooldown: 0, // how many frames until that hitbox can be effective again
								// Ideally you shorten this if you want it to multihit
				isShield: false,// non piercing projectiles are destroyed on contact and can clang things 
								// with the "ShouldClang" propety On
				isReflectShield: false, // Projectiles are sent the opposite way when in contact and can clang
				isDeflectShield: true,// projectiles are sent up in the air when in contact and can clang stuff
				ShouldClang: false,// this propety makes it so your move clangs in contact shield type hitboxes
				isZSaberEffect: false,// adds the Zsaber slashing effect
				addToLevel: addToLevel // make sure this is always active like this or your projectile won't work
			),

			(int)MeleeIds.Launcher => new GenericMeleeProj(
				new KRMelee(), projPos, ProjIds.BurensenEND, player,
				 3,0,10, isReflectShield: false,
				ShouldClang: false, isZSaberEffect: false,
				addToLevel: addToLevel
			),

			(int)MeleeIds.airRaid => new GenericMeleeProj(
				new KRMelee(), projPos, ProjIds.VileAirRaidStart, player,
				 0,0,10, isReflectShield: false,
				ShouldClang: false, isZSaberEffect: false,
				addToLevel: addToLevel
			),

			(int)MeleeIds.TrippleSlash => new GenericMeleeProj(
				new KRMelee(), projPos, ProjIds.X6Saber, player,
				 3,30,10, isReflectShield: false,
				ShouldClang: false, isZSaberEffect: false,
				addToLevel: addToLevel
			),
			(int)MeleeIds.Rising => new GenericMeleeProj(
				new KRMelee(), projPos, ProjIds.BlockableLaunch, player,
				 2,30,10, isReflectShield: false,
				clashTier: ClashTier.Weak, isZSaberEffect: false,
				isJuggleProjectile:  true,
				addToLevel: addToLevel, hitspark : "empty"
			),
			(int)MeleeIds.TrippleBusterSlash => new GenericMeleeProj(
				new KRMelee(), projPos, ProjIds.X6Saber, player,
				 5,80,10, isReflectShield: false,
				ShouldClang: false, isZSaberEffect: false,
				addToLevel: addToLevel
			),

			(int)MeleeIds.DashSlash => new GenericMeleeProj(
				new KRMelee(), projPos, ProjIds.HeavyPush, player,
				 5,0,10, isReflectShield: false,
				ShouldClang: false, isZSaberEffect: false,
				addToLevel: addToLevel
			),
			_ => null
		};
		return proj;
	}



	// Ammo section
	public override void addAmmo(float amount) {
		weaponHealAmount += amount;
	}

	public override void addPercentAmmo(float amount) {
		weaponHealAmount += amount * 0.32f;
	}

	public override bool canAddAmmo() {
		return (player.superAmmo < player.superMaxAmmo);
	}



	// Name is self explanatory but this is for your character to be able to use 
	// The charge mechanic from the Megaman Games Just like megaman Games
	public override bool canCharge() {
		return !isInvulnerableAttack();
	}

	public override void chargeGfx() {
		if (ownedByLocalPlayer) {
			chargeEffect.stop();
		}
		if (isCharging()) {
			chargeSound.play();
			int chargeType = 0;
			chargeEffect.update(getChargeLevel(), chargeType);
		}
	}

	public override int getMaxChargeLevel() {
		return 4;
	}




	public override bool chargeButtonHeld() {
		return player.input.isR2Held(player);
	}

	public override void increaseCharge() {
		float factor = 1;
		if (OverDrive) factor = 1.5f; // this means during OverDrive he gets a chargespeed buff
		chargeTime += Global.speedMul * factor;
	}

	public override float getRunSpeed() {
		float runSpeed = 130;
		
		return runSpeed * getRunDebuffs();
	}




	// Shoots stuff.
	public void shoot(int chargeLevel) {


		if (chargeLevel == 0) {
			changeState(new KurumitosShikiYamiBaraiLv1(), true);
			stopCharge();
		} else if (chargeLevel == 1) {
			changeState(new KurumitosShikiYamiBaraiLv2(), true);
			stopCharge();
		} else if (chargeLevel == 2) {
			changeState(new KurumitosShikiYamiBaraiLv2(), true);
			stopCharge();
		} else if (chargeLevel == 3) {
			changeState(new KurumitosShikiYamiBaraiLv2(), true);
			stopCharge();
		} else if (chargeLevel >= 4) {
			changeState(new KurumitosOrochinagi(), true);
			stopCharge();
		}
		if (chargeLevel >= 1) {
			stopCharge();
		}
	}




	// For Shaders stuff
	public override List<ShaderWrapper> getShaders() {
		List<ShaderWrapper> baseShaders = base.getShaders();
		List<ShaderWrapper> shaders = new();
		ShaderWrapper? palette = null;


		
		if (player.skinSlot == 1) {
			palette = player.nightmareZeroShader;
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



	public override List<byte> getCustomActorNetData() {
		List<byte> customData = base.getCustomActorNetData();
		customData.Add(Helpers.boolArrayToByte([
			OverDrive,
		]));
		return customData;
	}
	public override void updateCustomActorNetData(byte[] data) {
		// Update base arguments.
		base.updateCustomActorNetData(data);
		data = data[data[0]..];
		bool[] flags = Helpers.byteToBoolArray(data[0]);
		OverDrive = flags[0];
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
		addRenderEffect(RenderEffectType.SpeedDevilTrail);
		// For drawing the growing aura that LastStand and Eigengrau Zero uses.
		if (visible && bonusHealth == 0) {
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
				player.omegaAuraShader
			);
			updateOmegaAura();
		}


	
		base.render(x, y);
	}

	public float AIHellBarrageCD;

	public bool AIStart;

	public bool isBoss;

	public override void aiAttack(Actor? target) {
		int Vattack = Helpers.randomRange(1, 7);
		Helpers.decrementFrames(ref AIHellBarrageCD);
		bool isTargetInAir = pos.y > target?.pos.y - 20;
		bool isTargetClose = target?.getCenterPos().distanceTo(getCenterPos()) < 50;
		bool isWishinRangedMoves = target?.getCenterPos().distanceTo(getCenterPos()) < 220;
		bool isFacingTarget = (pos.x < target?.pos.x && xDir == 1) || (pos.x >= target?.pos.x && xDir == -1);
		if (Global.level.is1v1()) {
			isBoss = true;
		}
		if (isBoss) {
			player.superAmmo = player.superMaxAmmo;
		}

		

			if (!charState.isGrabbedState && !player.isDead && !isInvulnerableAttack()
						&& aiAttackCooldown <= 0 && charState.attackCtrl) {

				if (isTargetClose && grounded) {
					switch (Vattack) {
						case 1 when isFacingTarget:
						changeState(new ClaudioTrppleSlash());					
							break;
						case 2 when isFacingTarget:
							changeState(new ClaudioTrppleSlash());	
							break;
						case 3 when isFacingTarget:
						if (bonusHealth <= 0){
							changeState(new ClaudioChargedSlash());	
						} else {
							changeState(new ClaudioGroundPunchState());	
						}
							break;
						case 4 when isFacingTarget:
							changeState(new ClaudioTrppleSlash());	
							break;
						case 5 when isFacingTarget:
							changeState(new ClaudioGroundPunchState());	
							break;
						case 6 when isFacingTarget:
							changeState(new ClaudioDashPrepare());	
							break;
						case 7 when isFacingTarget:
							changeState(new ClaudioGroundPunchState());	
							break;
					}
				}

				

				if (!isTargetClose && grounded && isWishinRangedMoves) {
					switch (Vattack) {
						case 1 when isFacingTarget:
						if (bonusHealth <= 0){
						changeState(new ClaudioShingetsurin());	
						} else {
							changeState(new ClaudioTrippleBuster());
						}				
							break;
						case 2 when isFacingTarget:
							changeState(new ClaudioTrippleBuster());	
							break;
						case 3 when isFacingTarget:
							changeState(new ClaudioGuardState());
							break;
						case 4 when isFacingTarget:
							changeState(new ClaudioTrippleBuster());	
							break;
						case 5 when isFacingTarget:
							changeState(new Taunt());
							if (bossIframes == 0)addHealth(5);
							break;
						case 6 when isFacingTarget:
							changeState(new ClaudioDashPrepare());	
							break;
						case 7 when isFacingTarget:
							changeState(new ClaudioTrippleBuster());	
							break;
					}
				}
				if (bonusHealth > 0){
				aiAttackCooldown = Helpers.randomRange(30, 60);
				} else {
				aiAttackCooldown = Helpers.randomRange(0, 30);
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









public class FishFangProj : Projectile, IDamagable {
	public Actor? target;
	public float smokeTime = 0;
	public float maxSpeed = 150;
	public FishFangProj(
		Point pos, int xDir, Actor owner, Player player, ushort? netId, float? angle = null, bool rpc = false
	) : base(
		pos, xDir, owner, "zarzo_fishfangproj", netId, player
	) {
		weapon = HomingTorpedo.netWeapon;
		netcodeOverride = NetcodeModel.FavorDefender;
		damager.damage = 2;
		damager.flinch = Global.superFlinch;
		vel = new Point(150 * xDir, 0);
		fadeSprite = "explosion";
		fadeSound = "explosion";
		maxTime = 2f;
		projId = (int)ProjIds.FishFangProj;
		fadeOnAutoDestroy = true;
		reflectableFBurner = true;
		customAngleRendering = true;
		this.angle = this.xDir == -1 ? 180 : 0;
		if (angle != null) {
			this.angle = angle.Value + (this.xDir == -1 ? 180 : 0);
		}
		if (rpc) {
			rpcCreate(pos, owner, ownerPlayer, netId, xDir);
		}
		canBeLocal = false;
	}
	public static Projectile rpcInvoke(ProjParameters args) {
		return new FishFangProj(
			args.pos, args.xDir, args.owner, args.player, args.netId
		);
	}
	bool homing = true;
	public void reflect(float reflectAngle) {
		angle = reflectAngle;
		target = null;
	}
	public override void preUpdate() {
		base.preUpdate();
		updateProjectileCooldown();
	}
	public override void update() {
		base.update();
		if (ownedByLocalPlayer && homing) {
			if (target != null) {
				if (!Global.level.gameObjects.Contains(target)) {
					target = null;
				}
			}
			if (target != null) {
				if (time < 3f) {
					var dTo = pos.directionTo(target.getCenterPos()).normalize();
					var destAngle = MathF.Atan2(dTo.y, dTo.x) * 180 / MathF.PI;
					destAngle = Helpers.to360(destAngle);
					angle = Helpers.lerpAngle(angle, destAngle, Global.spf * 3);
				}
			}
			if (time >= 0.15) {
				target = Global.level.getClosestTarget(pos, damager.owner.alliance, true, aMaxDist: Global.screenW * 0.75f);
			} else if (time < 0.15) {
				//this.vel.x += this.xDir * Global.spf * 300;
			}
			vel.x = Helpers.cosd(angle) * maxSpeed;
			vel.y = Helpers.sind(angle) * maxSpeed;
		}
		smokeTime += Global.spf;
		if (smokeTime > 0.2) {
			smokeTime = 0;
			if (homing) new Anim(pos, "torpedo_smoke", 1, null, true);
		}
	}
	public override void renderFromAngle(float x, float y) {
		var angle = this.angle;
		var xDir = 1;
		var yDir = 1;
		var frameIndex = 0;
		float normAngle = 0;
		if (angle < 90) {
			xDir = 1;
			//yDir = -1;
			normAngle = angle;
		}
		if (angle >= 90 && angle < 180) {
			xDir = -1;
			//yDir = -1;
			normAngle = 180 - angle;
		} else if (angle >= 180 && angle < 270) {
			xDir = -1;
			yDir = 1;
			normAngle = angle - 180;
		} else if (angle >= 270 && angle < 360) {
			xDir = 1;
			yDir = 1;
			normAngle = 360 - angle;
		}

		if (normAngle < 18) frameIndex = 0;
		else if (normAngle >= 18 && normAngle < 36) frameIndex = 1;
		else if (normAngle >= 36 && normAngle < 54) frameIndex = 2;
		else if (normAngle >= 54 && normAngle < 72) frameIndex = 3;
		else if (normAngle >= 72 && normAngle < 90) frameIndex = 4;

		sprite.draw(frameIndex, pos.x + x, pos.y + y, xDir, yDir, getRenderEffectSet(), 1, 1, 1, zIndex, actor: this);
	}
	public void applyDamage(float damage, Player? owner, Actor? actor, int? weaponIndex, int? projId) {
		if (damage > 0) {
			destroySelf();
		}
	}
	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId) {
		return damager.owner.alliance != damagerAlliance;
	}
	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}
	public bool canBeHealed(int healerAlliance) {
		return false;
	}
	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false) {
	}
	public bool isPlayableDamagable() {
		return false;
	}
}
