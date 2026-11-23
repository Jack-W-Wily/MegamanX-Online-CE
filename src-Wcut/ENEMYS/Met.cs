using System;
using System.Collections.Generic;

namespace MMXOnline;

public class MetClassic : Maverick {
	public VelGMeleeWeapon meleeWeapon = new();

	public MetClassic(
		Player player, Point pos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false
	) : base(
		player, pos, xDir, netId, ownedByLocalPlayer
	) {
		stateCooldowns = new() {
			{ typeof(MShoot), new(45, true) }
		};
		canClimbWall = true;
		maxHealth = 6;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		dismantleTypeDeath = true;
		shouldDealColisionDmg = true;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);

		netActorCreateId = NetActorCreateId.MetClassic;
		netOwner = player;
		if (sendRpc) {
			createActorRpc(player.id);
		}

		armorClass = ArmorClass.Light;
		height = 24;
	}

	public bool healthvalueOnce = false;


	
	
	public override void creditMaverickKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			if (Helpers.randomRange(0,5) == 0) {
				new SmallHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 1) {
				new LargeHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 2) {
				new SmallAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}  else if (Helpers.randomRange(0,5) == 3) {
				new LargeAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}    else if (Helpers.randomRange(0,5) == 4) {
				
			}  	else {
			killer.awardCurrency();
			}

			if (Global.level.gameMode is Arena) {
				killer.addKill();
			}
		}
	}

	public override void update() {
		base.update();


		if (!healthvalueOnce) {
			healthvalueOnce = true;
			health = 2;
		}


		if (state is MIdle) {
			state.invincible = true;
		}
		if (aiBehavior == MaverickAIBehavior.Control) {

		}
	}

	public override string getMaverickPrefix() {
		return "met";
	}

	public override float getRunSpeed() {
		return 135f * getRunDebuffs();
	}

	public MaverickState getShootState(bool isAI) {
		var mshoot = new MShoot((Point pos, int xDir) => {
			new FakeZeroBusterProj(
				pos, xDir, this, player.getNextActorNetId(), sendRpc: true
			);
		}, "busterX2");
		if (isAI) {
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.001f);
		}
		return mshoot;
	}

	public MaverickState getShootState2() {
		return new MTaunt();
	}


	public override MaverickState[] aiAttackStates() {
		float enemyDist = 199;
		if (target != null && attackgeneralCooldown == 0) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (attackgeneralCooldown == 0){
			if (Options.main.Difficulty == 0) {
				attackgeneralCooldown = 2;
			}
			if (Options.main.Difficulty == 1) {
				attackgeneralCooldown = 0.6f;
			}
		}
	
		return [
			getShootState(true),
			new GenericDashStateMaverick()
		];
	}

	// Melee IDs for attacks.
	public enum MeleeIds {
		None = -1,
		Pounce,
	}



	// This can be called from a RPC, so make sure there is no character conditionals here.
	public override Projectile? getMeleeProjById(int id, Point pos, bool addToLevel = true) {
		return (MeleeIds)id switch {
			MeleeIds.Pounce => new GenericMeleeProj(
				meleeWeapon, pos, ProjIds.VelGMelee, player,
				3, Global.defFlinch, addToLevel: addToLevel
			),
			_ => null
		};
	}

}























public class ScrapRobo : Maverick {
	public VelGMeleeWeapon meleeWeapon = new();

	public ScrapRobo(
		Player player, Point pos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false
	) : base(
		player, pos, xDir, netId, ownedByLocalPlayer
	) {
		stateCooldowns = new() {
			{ typeof(MShoot), new(45, true) }
		};
		canClimbWall = true;
		maxHealth = 6;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		dismantleTypeDeath = true;
		shouldDealColisionDmg = true;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);

		netActorCreateId = NetActorCreateId.ScrapRobo;
		netOwner = player;
		if (sendRpc) {
			createActorRpc(player.id);
		}

		armorClass = ArmorClass.Light;
		height = 24;
	}

	public bool healthvalueOnce = false;


	
	
	public override void creditMaverickKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			if (Helpers.randomRange(0,5) == 0) {
				new SmallHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 1) {
				new LargeHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 2) {
				new SmallAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}  else if (Helpers.randomRange(0,5) == 3) {
				new LargeAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}    else if (Helpers.randomRange(0,5) == 4) {
				
			}  	else {
			killer.awardCurrency();
			}

			if (Global.level.gameMode is Arena) {
				killer.addKill();
			}
		}
	}

	public override void update() {
		base.update();


		if (!healthvalueOnce) {
			healthvalueOnce = true;
			health = 2;
		}


	
		if (aiBehavior == MaverickAIBehavior.Control) {

		}
	}

	public override string getMaverickPrefix() {
		return "enemy_scrap_robo";
	}

	public override float getRunSpeed() {
		return 135f * getRunDebuffs();
	}

	public MaverickState getShootState(bool isAI) {
		var mshoot = new MShoot((Point pos, int xDir) => {
			new FakeZeroBuster2Proj(
				pos, xDir, this, player.getNextActorNetId(), sendRpc: true
			);
		}, "busterX2");
		if (isAI) {
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.001f);
		}
		return mshoot;
	}

	public MaverickState getShootState2() {
		return new MTaunt();
	}


	public override MaverickState[] aiAttackStates() {
		float enemyDist = 199;
		if (target != null && attackgeneralCooldown == 0) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (attackgeneralCooldown == 0){
			if (Options.main.Difficulty == 0) {
				attackgeneralCooldown = 2;
			}
			if (Options.main.Difficulty == 1) {
				attackgeneralCooldown = 0.6f;
			}
		}
	
		return [
			getShootState(false),
			new GenericWCUTRunStateM()
		];
	}

	// Melee IDs for attacks.
	public enum MeleeIds {
		None = -1,
		Pounce,
	}



	// This can be called from a RPC, so make sure there is no character conditionals here.
	public override Projectile? getMeleeProjById(int id, Point pos, bool addToLevel = true) {
		return (MeleeIds)id switch {
			MeleeIds.Pounce => new GenericMeleeProj(
				meleeWeapon, pos, ProjIds.VelGMelee, player,
				3, Global.defFlinch, addToLevel: addToLevel
			),
			_ => null
		};
	}

}









public class AlarmShooter : Maverick {
	public VelGMeleeWeapon meleeWeapon = new();

	public AlarmShooter(
		Player player, Point pos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false
	) : base(
		player, pos, xDir, netId, ownedByLocalPlayer
	) {
		stateCooldowns = new() {
			{ typeof(MShoot), new(45, true) }
		};
		canClimbWall = true;
		maxHealth = 6;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		dismantleTypeDeath = true;
		shouldDealColisionDmg = true;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);

		netActorCreateId = NetActorCreateId.AlarmShooter;
		netOwner = player;
		if (sendRpc) {
			createActorRpc(player.id);
		}

		armorClass = ArmorClass.Light;
		height = 24;
	}

	public bool healthvalueOnce = false;


	
	
	public override void creditMaverickKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			if (Helpers.randomRange(0,5) == 0) {
				new SmallHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 1) {
				new LargeHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 2) {
				new SmallAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}  else if (Helpers.randomRange(0,5) == 3) {
				new LargeAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}    else if (Helpers.randomRange(0,5) == 4) {
				
			}  	else {
			killer.awardCurrency();
			}

			if (Global.level.gameMode is Arena) {
				killer.addKill();
			}
		}
	}

	public override void update() {
		base.update();


		if (!healthvalueOnce) {
			healthvalueOnce = true;
			health = 2;
		}


		state.superArmor = true;
		grounded = true;
		vel.y = 0;
		vel.x = 0;


		if (aiBehavior == MaverickAIBehavior.Control) {

		}
	}

	public override string getMaverickPrefix() {
		return "enemy_alarm_shooter";
	}

	public override float getRunSpeed() {
		return 0;
	}

	public MaverickState getShootState(bool isAI) {
		var mshoot = new MShoot((Point pos, int xDir) => {
			new FakeZeroBuster2Proj(
				pos, xDir, this, player.getNextActorNetId(), sendRpc: true
			);

			new VileBombProj(
			pos, xDir, 0, this, player,
				player.getNextActorNetId(), rpc: true);
			new TorpedoProjMech2(pos, xDir, this, player, player.getNextActorNetId(), rpc: true);



		}, "busterX2");
		if (isAI) {
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.001f);
		}
		return mshoot;
	}

	public MaverickState getShootState2() {
		return new MTaunt();
	}


	public override MaverickState[] aiAttackStates() {
		float enemyDist = 199;
		if (target != null && attackgeneralCooldown == 0) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (attackgeneralCooldown == 0){
			if (Options.main.Difficulty == 0) {
				attackgeneralCooldown = 2;
			}
			if (Options.main.Difficulty == 1) {
				attackgeneralCooldown = 0.6f;
			}
		}
	
		return [
			getShootState(false),
		];
	}

	// Melee IDs for attacks.
	public enum MeleeIds {
		None = -1,
		Pounce,
	}



	// This can be called from a RPC, so make sure there is no character conditionals here.
	public override Projectile? getMeleeProjById(int id, Point pos, bool addToLevel = true) {
		return (MeleeIds)id switch {
			MeleeIds.Pounce => new GenericMeleeProj(
				meleeWeapon, pos, ProjIds.VelGMelee, player,
				3, Global.defFlinch, addToLevel: addToLevel
			),
			_ => null
		};
	}

}






public class Digger : Maverick {
	public VelGMeleeWeapon meleeWeapon = new();

	public Digger(
		Player player, Point pos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false
	) : base(
		player, pos, xDir, netId, ownedByLocalPlayer
	) {
		stateCooldowns = new() {
			{ typeof(MShoot), new(45, true) }
		};
		canClimbWall = true;
		maxHealth = 6;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		dismantleTypeDeath = true;
		shouldDealColisionDmg = true;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);

		netActorCreateId = NetActorCreateId.Digger;
		netOwner = player;
		if (sendRpc) {
			createActorRpc(player.id);
		}

		armorClass = ArmorClass.Light;
		height = 24;
	}

	public bool healthvalueOnce = false;


	
	
	public override void creditMaverickKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			if (Helpers.randomRange(0,5) == 0) {
				new SmallHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 1) {
				new LargeHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 2) {
				new SmallAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}  else if (Helpers.randomRange(0,5) == 3) {
				new LargeAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}    else if (Helpers.randomRange(0,5) == 4) {
				
			}  	else {
			killer.awardCurrency();
			}

			if (Global.level.gameMode is Arena) {
				killer.addKill();
			}
		}
	}

	public override void update() {
		base.update();


		if (!healthvalueOnce) {
			healthvalueOnce = true;
			health = 10;
		}


		if (state is MIdle) {
			state.invincible = true;
		}
		if (aiBehavior == MaverickAIBehavior.Control) {

		}
	}

	public override string getMaverickPrefix() {
		return "enemy_digger";
	}

	public override float getRunSpeed() {
		return 0 * getRunDebuffs();
	}

	public MaverickState getShootState(bool isAI) {
		var mshoot = new MShoot((Point pos, int xDir) => {
		new DiggerPick(
				pos.addxy(5 * xDir, -16), xDir,
				this, player.getNextActorNetId(), sendRpc: true
			);

		


		}, "throwAxe");
		if (isAI) {
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.001f);
		}
		return mshoot;
	}

	public MaverickState getShootState2() {
		return new MTaunt();
	}


	public override MaverickState[] aiAttackStates() {
		float enemyDist = 199;
		if (target != null && attackgeneralCooldown == 0) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (attackgeneralCooldown == 0){
			if (Options.main.Difficulty == 0) {
				attackgeneralCooldown = 2;
			}
			if (Options.main.Difficulty == 1) {
				attackgeneralCooldown = 0.6f;
			}
		}
	
		return [
			getShootState(false),
			new MTaunt()
		];
	}

	// Melee IDs for attacks.
	public enum MeleeIds {
		None = -1,
		Pounce,
	}



	// This can be called from a RPC, so make sure there is no character conditionals here.
	public override Projectile? getMeleeProjById(int id, Point pos, bool addToLevel = true) {
		return (MeleeIds)id switch {
			MeleeIds.Pounce => new GenericMeleeProj(
				meleeWeapon, pos, ProjIds.VelGMelee, player,
				3, Global.defFlinch, addToLevel: addToLevel
			),
			_ => null
		};
	}

}



public class DiggerPick : Projectile {
	public float angleDist;

	public DiggerPick(
		Point pos, int xDir, Actor owner, ushort? netId,
		bool sendRpc = false, Player? altPlayer = null
	) : base(
		pos, xDir, owner, "enemy_digger_proj", netId, altPlayer
	) {
		weapon = SonicSlicer.netWeapon;
		damager.damage = 3;
		damager.flinch = Global.defFlinch + 5;
		damager.hitCooldown = 60;
		vel = new Point(200 * xDir, -350);

		fadeSprite = "explosion";
		maxTime = 1f;
		fadeOnAutoDestroy = true;
		hitSound = "htsnd_slash1";
		projId = (int)ProjIds.DiggerPick;
		destroyOnHit = false;
		useGravity = false;

		if (sendRpc) {
			rpcCreate(pos, owner, ownerPlayer, netId, xDir);
		}
	}

	public static Projectile rpcInvoke(ProjParameters args) {
		return new DiggerPick(
			args.pos, args.xDir, args.owner, args.netId, altPlayer: args.player
		);
	}

	public override void update() {
		base.update();

		angleDist += 16 * speedMul;
		byteAngle = MathF.Round(xDir * angleDist / 32) * 32;

		vel.x = Helpers.lerp(vel.x, 0, 1 * Global.spf);
		if (vel.y < Physics.MaxFallSpeed) {
			vel.y += Physics.Gravity;
		}
	}
}









public class FlameTurret : Maverick {
	public VelGMeleeWeapon meleeWeapon = new();

	public FlameTurret(
		Player player, Point pos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false
	) : base(
		player, pos, xDir, netId, ownedByLocalPlayer
	) {
		stateCooldowns = new() {
			{ typeof(MShoot), new(45, true) }
		};
		canClimbWall = true;
		maxHealth = 6;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		dismantleTypeDeath = true;
		shouldDealColisionDmg = true;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);

		netActorCreateId = NetActorCreateId.FlameTurret;
		netOwner = player;
		if (sendRpc) {
			createActorRpc(player.id);
		}

		armorClass = ArmorClass.Light;
		height = 24;
	}

	public bool healthvalueOnce = false;


	
	
	public override void creditMaverickKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			if (Helpers.randomRange(0,5) == 0) {
				new SmallHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 1) {
				new LargeHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 2) {
				new SmallAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}  else if (Helpers.randomRange(0,5) == 3) {
				new LargeAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}    else if (Helpers.randomRange(0,5) == 4) {
				
			}  	else {
			killer.awardCurrency();
			}

			if (Global.level.gameMode is Arena) {
				killer.addKill();
			}
		}
	}

	public override void update() {
		base.update();


		if (!healthvalueOnce) {
			healthvalueOnce = true;
			health = 10;
		}

		if (aiBehavior == MaverickAIBehavior.Control) {

		}
	}

	public override string getMaverickPrefix() {
		return "enemy_flameturret";
	}

	public override float getRunSpeed() {
		return 0 * getRunDebuffs();
	}

	public MaverickState getShootState(bool isAI) {
		var mshoot = new MShoot((Point pos, int xDir) => {
		new MeleeFireAttack(
				pos, xDir, 0,
				this, player.getNextActorNetId(), sendRpc: true
			);

		


		}, "flamemOilBurn");
		if (isAI) {
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.001f);
		}
		return mshoot;
	}

	public MaverickState getShootState2() {
		return new MTaunt();
	}



	

	public override MaverickState[] aiAttackStates() {
		float enemyDist = 199;
		if (target != null && attackgeneralCooldown == 0) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (attackgeneralCooldown == 0){
			if (Options.main.Difficulty == 0) {
				attackgeneralCooldown = 2;
			}
			if (Options.main.Difficulty == 1) {
				attackgeneralCooldown = 0.6f;
			}
		}
	
		return [
			getShootState(false),
			new FlameThrowerStateM(),
			new MTaunt(),
		];
	}

	// Melee IDs for attacks.
	public enum MeleeIds {
		None = -1,
		Shield,
	}


// This can run on both owners and non-owners. So data used must be in sync.
	public override int getHitboxMeleeId(Collider hitbox) {
		return (int)(sprite.name switch {
			"enemy_flameturret_idle" or "enemy_flameturret_shoot" or "enemy_flameturret_taunt"  => MeleeIds.Shield,
			_ => MeleeIds.None
		});
	}


	// This can be called from a RPC, so make sure there is no character conditionals here.
	public override Projectile? getMeleeProjById(int id, Point pos, bool addToLevel = true) {
		return (MeleeIds)id switch {
			MeleeIds.Shield => new GenericMeleeProj(
				meleeWeapon, pos, ProjIds.VelGMelee, player,
				0, 0, addToLevel: addToLevel, isShield: true
			),
			_ => null
		};
	}

}


public class FlameThrowerStateM : MaverickState {
	float shootTime;
	public FlameThrowerStateM() : base("shoot") {

	}

	public override void update() {
		base.update();
		//if (velguader == null) return;

		if (maverick.frameIndex >= 1) {
			var poi = maverick.getFirstPOIOrDefault();
			shootTime += Global.spf;
			if (shootTime > 0.05f) {
				shootTime = 0;
				maverick.playSound("fireWave", sendRpc: true);
				new VelGFireProj(
					poi, maverick.xDir, maverick,
					player, player.getNextActorNetId(), rpc: true
				);
			}
		}

		if (maverick.isAnimOver()) {
			maverick.changeState(new MIdle());
		}
	}
}




public class MeleeFireAttack : Projectile {
	public MeleeFireAttack(
		Point pos, int xDir, int type, Actor owner,
		ushort? netId, bool sendRpc = false, Player? altPlayer = null
	) : base(
		pos, xDir, owner, "enemy_flameturret_proj", netId, altPlayer
	) {
		weapon = SigmaSlashWeapon.netWeapon;
		damager.damage = 2;
		//damager.flinch = Global.defFlinch;
		damager.hitCooldown = 30;
		clashTier = ClashTier.Strong;
		if (type == 1) {
			damager.damage = 3;
			damager.flinch = Global.halfFlinch;
		}
		if (type == 2) {
			damager.damage = 4;
			clashTier = ClashTier.None;
		}
		reflectable = false;
		setIndestructableProperties();
		maxTime = 10f / 60f;
		projId = (int)ProjIds.MeleeFireAttack;
		isMelee = true;

		if (sendRpc) {
			rpcCreate(pos, owner, ownerPlayer, netId, xDir, [(byte)type]);
		}
	}
	public static Projectile rpcInvoke(ProjParameters args) {
		return new SigmaSlashProj(
			args.pos, args.xDir, args.extraData[0], args.owner, args.netId, altPlayer: args.player
		);
	}

	public override void preUpdate() {
		base.preUpdate();
		if (frameIndex % 2 == 1) {
			alpha = 0.125f;
		} else {
			alpha = 1f;
		}
	}

	public override void postUpdate() {
		base.postUpdate();
		if (owner?.character != null) {
			incPos(owner.character.deltaPos);
		}
	}
}
