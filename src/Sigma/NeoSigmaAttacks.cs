using System;

namespace MMXOnline;

public class SigmaClawWeapon : Weapon {
	public static SigmaClawWeapon netWeapon = new();

	public SigmaClawWeapon() : base() {
		index = (int)WeaponIds.Sigma2Claw;
		killFeedIndex = 132;
	}
}

public class SigmaClawState : CharState {
	CharState prevCharState;
	float slideVel;
	bool isAir;
	public Character neoSigma = null!;

	public SigmaClawState(CharState prevCharState, bool isAir) : base("attack") {
		this.prevCharState = prevCharState;
		this.isAir = isAir;
		useDashJumpSpeed = true;
		airMove = true;
	}

	public override void update() {
		base.update();

		if (!character.grounded) {
			landSprite = "attack";
		} else if (isAir && character.grounded) {
			once = true;
		}

		if (MathF.Abs(slideVel) > 0) {
			character.move(new Point(slideVel, 0));
			slideVel -= Global.spf * 750 * character.xDir;
			if (MathF.Abs(slideVel) < Global.spf * 1000) {
				slideVel = 0;
			}
		}

		/*
		if (!player.input.isAHeld(player))
		{
			shootHeldContinuously = false;
		}
		if (shootHeldContinuously && character.grounded && character.frameIndex >= 4)
		{
			character.changeToIdleOrFall();
			return;
		}
		*/

		if (player.input.isAPressed(player) &&
			character.grounded && character.frameIndex >= 4 &&
			sprite != "attack2" &&
			!once
		) {
			once = true;
			sprite = "attack2";
			defaultSprite = sprite;
		//	neoSigma.normalAttackCooldown = neoSigma.sigmaSaberMaxCooldown;
			character.changeSpriteFromName(sprite, true);
			character.playSound("sigma2slash", sendRpc: true);
			return;
		}

		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		neoSigma = character;
		if (oldState is Dash) {
			slideVel = character.xDir * character.getDashSpeed();
		}
		if (character.grounded) {
			sprite = "attack";
		} else {
			sprite = "attack_air";
		}
		if (!String.IsNullOrEmpty(prevCharState.attackSprite)) {
			sprite = prevCharState.attackSprite;
		}
		defaultSprite = sprite;
		character.changeSprite(sprite, true);
		character.playSound("sigma2slash", sendRpc: true);
	}
}

public class SigmaElectricBallWeapon : Weapon {
	public static SigmaElectricBallWeapon netWeapon = new();
	public SigmaElectricBallWeapon() : base() {
		index = (int)WeaponIds.Sigma2Ball;
		killFeedIndex = 135;
	}
}

public class SigmaElectricBallProj : Projectile {


	Actor? netowner;
	public SigmaElectricBallProj(
		Point pos, int xDir, float byteAngle, Actor owner, 
		Player player, ushort? netId, bool rpc = false
	) : base(
		pos, xDir, owner, "sigma2_ball", netId, player
	) {
		weapon = SigmaElectricBallWeapon.netWeapon;
		damager.damage = 3;
		damager.flinch = Global.defFlinch;
		damager.hitCooldown = 12;
		projId = (int)ProjIds.Sigma2Ball;
		destroyOnHit = false;
		netowner = owner;
		maxTime = 5f;
		byteAngle = byteAngle % 256;
		vel.x = 200 * Helpers.cosb(byteAngle);
		vel.y = 200 * Helpers.sinb(byteAngle);
		this.byteAngle = byteAngle;
		if (rpc) {
			rpcCreateByteAngle(pos, owner, ownerPlayer, netId, byteAngle);
		}
	}



public override void update() {
		base.update();

		if (time > 0.5f) {
			
			if (time > 1f) {
				if (time < 1.3f){
				vel.y = -300;
				} else {
				vel.y += 10 ;
				}
				
				
			} else {
			vel.y = 0;
			vel.x = 0;
			}
		}
		
	}
	


	public static Projectile rpcInvoke(ProjParameters args) {
		return new SigmaElectricBallProj(
			args.pos, args.xDir, args.byteAngle, args.owner, args.player, args.netId
		);
	}
}




public class SigmaViralHeadProj : Projectile {

	public SigmaViralHeadProj(
		Point pos, int xDir, float byteAngle, Actor owner, 
		Player player, ushort? netId, bool rpc = false
	) : base(
		pos, xDir, owner, "sigma_dark_inferno_proj", netId, player
	) {
		weapon = SigmaElectricBallWeapon.netWeapon;
		damager.damage = 3;
		damager.flinch = Global.defFlinch;
		damager.hitCooldown = 12;
		projId = (int)ProjIds.Sigma2Ball;
		destroyOnHit = false;

		maxTime = 2f;
		byteAngle = byteAngle % 256;
		vel.x = 0;
		vel.y = 0;
		this.byteAngle = byteAngle;
		if (rpc) {
			rpcCreateByteAngle(pos, owner, ownerPlayer, netId, byteAngle);
		}
	}

	public override void update() {
		base.update();
		vel.x += 3 * xDir;
	}
	public static Projectile rpcInvoke(ProjParameters args) {
		return new SigmaViralHeadProj(
			args.pos, args.xDir, args.byteAngle, args.owner, args.player, args.netId
		);
	}
}

public class SigmaElectricBallState : CharState {
	bool fired;
	public Character neoSigma = null!;
	public SigmaElectricBallState() : base("shoot") {
		enterSound = "sigma2shoot";
		invincible = true;
	}

	public override void update() {
		base.update();

		if (character.frameIndex > 0 && !fired) {
			fired = true;
			character.playSound("sigma2ball", sendRpc: true);
			Point pos = character.pos.addxy(0, -20);
			for (int i = 256; i >= 128; i -= 32) {
				new SigmaElectricBallProj(
					pos, 1, i, neoSigma, player, 
					player.getNextActorNetId(), rpc: true
				);
			}
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.clenaseDmgDebuffs();
		neoSigma = character;
	}
}





public class SigmaFatalRayState : CharState {
	bool fired;
	public Character neoSigma = null!;
	public SigmaFatalRayState() : base("shoot2") {
		enterSound = "sigma2shoot";
		superArmor = true;
	}

	public override void update() {
		base.update();

		if (character.frameIndex > 14 && !fired) {
			fired = true;
			character.playSound("sigma2ball", sendRpc: true);
			Point pos = character.pos.addxy(0, -20);
			character.playSound("overdriveoShoot2", sendRpc: true);
			for (int i = 0; i < 5; i++) {
				new SigmaDestructionRayProj(
					pos, 1, i, character, player,
					player.getNextActorNetId(), rpc: true
				);
		}}

		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.clenaseDmgDebuffs();
		neoSigma = character;
	}
}






public class SigmaDarkInferno : CharState {
	bool fired;

	bool fired2;
	public Character neoSigma = null!;
	public SigmaDarkInferno() : base("dark_inferno") {
		enterSound = "sigma2shoot";
		superArmor = true;
	}

	public override void update() {
		base.update();

		if (character.frameIndex > 9 && !fired) {
			fired = true;
			character.playSound("sigma2ball", sendRpc: true);
			Point pos = character.pos.addxy(0, -20);
			
				new SigmaViralHeadProj(
					pos.addxy(-20 * character.xDir , -5), character.xDir, 0, neoSigma, player, 
					player.getNextActorNetId(), rpc: true
				);
				
			
		}

		if (character.frameIndex > 12 && !fired2) {
			fired2 = true;
			character.playSound("sigma2ball", sendRpc: true);
			Point pos = character.pos.addxy(0, -20);
			
			
				new SigmaViralHeadProj(
					pos.addxy(-20 * character.xDir , -30), character.xDir, 0, neoSigma, player, 
					player.getNextActorNetId(), rpc: true
				);
			
		}


		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.clenaseDmgDebuffs();
		neoSigma = character;
	}
}






public class SigmaDarkInfernoOD : CharState {
	bool fired;

	bool fired2;
	public Character neoSigma = null!;
	public SigmaDarkInfernoOD() : base("dark_inferno") {
		enterSound = "sigma2shoot";
		superArmor = true;
	}

	public override void update() {
		base.update();

		if (character.frameIndex > 9 && !fired) {
			fired = true;
			character.playSound("sigma2ball", sendRpc: true);
			Point pos = character.pos.addxy(0, -20);
			
				new SigmaViralHeadProj(
					pos.addxy(-20 * character.xDir , -5), character.xDir, 0, neoSigma, player, 
					player.getNextActorNetId(), rpc: true
				);
				
			
		}

		if (character.frameIndex > 12 && !fired2) {
			fired2 = true;
			character.playSound("sigma2ball", sendRpc: true);
			Point pos = character.pos.addxy(0, -20);
			
			
				new SigmaViralHeadProj(
					pos.addxy(-20 * character.xDir , -30), character.xDir, 0, neoSigma, player, 
					player.getNextActorNetId(), rpc: true
				);
			
		}

		if (character.frameIndex > 13) {
			fired2 = false;
			fired = false;
			character.frameIndex = 9;
		}


		if (stateTime > 6) {
			character.changeToIdleOrFall();
		}
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.clenaseDmgDebuffs();
		neoSigma = character;
	}
}


public class NeoSigmaGigaAttackWeapon : Weapon {
	public static NeoSigmaGigaAttackWeapon netWeapon = new();
	public NeoSigmaGigaAttackWeapon() : base() {
		index = (int)WeaponIds.Sigma2Ball2;
		weaponBarBaseIndex = 51;
		weaponBarIndex = 40;
		killFeedIndex = 135;

		allowSmallBar = false;
		drawGrayOnLowAmmo = true;
		drawRoundedDown = true;

		maxAmmo = 28;
		ammo = 0;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 28;
	}
}

public class SigmaElectricBall2Proj : Projectile {
	public SigmaElectricBall2Proj(
		Point pos, int xDir, Actor owner, Player player, ushort? netId, bool rpc = false
	) : base(
		pos, xDir, owner, "sigma2_ball2", netId, player
	) {
		weapon = NeoSigmaGigaAttackWeapon.netWeapon;
		damager.damage = 6;
		damager.flinch = Global.superFlinch;
		damager.hitCooldown = 16;
		projId = (int)ProjIds.Sigma2Ball2;
		destroyOnHit = false;
		maxTime = 0.4f;
		vel = new Point(300 * xDir,0);
		if (rpc) {
			rpcCreate(pos, owner, ownerPlayer, netId, xDir);
		}
	}
	public static Projectile rpcInvoke(ProjParameters args) {
		return new SigmaElectricBall2Proj(
			args.pos, args.xDir, args.owner, args.player, args.netId
		);
	}
}
public class SigmaElectricBall2StateEX : CharState {
	public bool fired, soundFired;
	public SigmaElectricBall2Proj? SigmaBalls;
	public Character neoSigma = null!;
	public SigmaElectricBall2StateEX() : base("shoot2") {
		invincible = true;
	}
	public override void update() {
		character.turnToInput(player.input, player);

		if (character.frameIndex >= 13 && !soundFired) {
			soundFired = true;
			character.playSound("neoSigmaESpark", sendRpc: true);
		}

		Point shootPos = character.getCenterPos().addxy(52*character.xDir, -8);
		if (!fired)	{
			fired = true;
			
				new SigmaElectricBall2Proj(
					shootPos, 1, character, player,
					player.getNextActorNetId(), rpc: true
				);
		
		}

		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		base.update();
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.clenaseAllDebuffs();
		neoSigma = character;
	}
}

/*
public class SigmaElectricBall2State : CharState {
	bool fired;
	bool sound;
	public SigmaElectricBall2State(string transitionSprite = "") : base("shoot2", "", "", transitionSprite) {
		invincible = true;
	}

	public override void update() {
		base.update();

		character.turnToInput(player.input, player);

		if (!sound && character.frameIndex >= 13) {
			sound = true;
			character.playSound("neoSigmaESpark", sendRpc: true);
		}

		if (!fired) {
			fired = true;
			new SigmaElectricBall2Proj(
				new SigmaElectricBall2Weapon(), character.getCenterPos(),
				character.xDir, player, player.getNextActorNetId(), rpc: true
			);
		}

		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}
}
*/





public class SigmaDestructionRayProj : Projectile {
	public float displacent;
	public float offset;
	public Point dest;
	public bool fall;

	public SigmaDestructionRayProj(
		Point pos, int xDir, int num, Actor owner, Player player, ushort? netId, bool rpc = false
	) : base(
		pos, xDir, owner, "sigma_destruction_ray", netId, player
	) {
		weapon = OverdriveOstrich.getWeapon();
		damager.damage = 8;
		damager.hitCooldown = 15;
		damager.flinch = Global.defFlinch;
		fadeSprite = "sonicslicer_charged_fade";
		maxTime = 1;
		projId = (int)ProjIds.SigmaDestructionRayProj;
		destroyOnHit = false;
		fadeOnAutoDestroy = true;
		if (num == 0) dest = new Point(-150, -100);
		if (num == 1) dest = new Point(-100, -100);
		if (num == 2) dest = new Point(-0, -100);
		if (num == 3) dest = new Point(100, -100);
		if (num == 4) dest = new Point(150, -100);

		vel.y = -800;
		useGravity = true;

		if (rpc) {
			rpcCreate(pos, owner, ownerPlayer, netId, xDir, (byte)num);
		}
	}
	public static Projectile rpcInvoke(ProjParameters args) {
		return new SigmaDestructionRayProj(
			args.pos, args.xDir, args.extraData[0], args.owner, args.player, args.netId
		);
	}

	public override void update() {
		base.update();

		vel.y += Global.speedMul * getGravity();
		if (!fall) {
			displacent = Helpers.lerp(displacent, dest.x, Global.spf * 10);
			incPos(new Point(displacent - offset, 0));
			offset = displacent;

			if (vel.y > 0) {
				fall = true;
				yDir = -1;
			}
		}
	}
}






public class SigmaDestructionRayProj2 : Projectile {
	public float displacent;
	public float offset;
	public Point dest;
	public bool fall;

	public SigmaDestructionRayProj2(
		Point pos, int xDir, int num, Actor owner, Player player, ushort? netId, bool rpc = false
	) : base(
		pos, xDir, owner, "sigma_destruction_ray2", netId, player
	) {
		weapon = OverdriveOstrich.getWeapon();
		damager.damage = 6;
		damager.hitCooldown = 15;
		damager.flinch = Global.defFlinch;
		fadeSprite = "sonicslicer_charged_fade";
		maxTime = 1;
		projId = (int)ProjIds.SigmaDestructionRayProj2;
		destroyOnHit = false;
		fadeOnAutoDestroy = true;
		if (num == 0) dest = new Point(0, -100);
		if (num == 1) dest = new Point(0, -100);
		if (num == 2) dest = new Point(0, -100);
		if (num == 3) dest = new Point(0, -100);
		if (num == 4) dest = new Point(0, -100);

		vel.y = -100;
		useGravity = true;

		if (rpc) {
			rpcCreate(pos, owner, ownerPlayer, netId, xDir, (byte)num);
		}
	}
	public static Projectile rpcInvoke(ProjParameters args) {
		return new SigmaDestructionRayProj2(
			args.pos, args.xDir, args.extraData[0], args.owner, args.player, args.netId
		);
	}

	public override void update() {
		base.update();

		vel.y += Global.speedMul * getGravity();
		if (!fall) {
			displacent = Helpers.lerp(displacent, dest.x, Global.spf * 10);
			incPos(new Point(displacent - offset, 0));
			offset = displacent;

			if (vel.y > 0) {
				fall = true;
			}
		}
	}
}



public class SigmaCooldownState : CharState {
	public SigmaCooldownState(string sprite) : base(sprite) {
	}

	public override void update() {
		base.update();
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}
}







public class SigmaBossDash : CharState {


	public SigmaBossDash() : base("dash") {
		immuneToWind = true;
		enterSound = "GDash";
	}

	public override void update() {
		base.update();
		if (!character.sprite.name.Contains("end")) {
		character.move(new Point(character.xDir * 300, 0));
		}
		if (stateTime  > 0.3f) {
		character.changeState(new SigmaSlashStateGroundWC(), true);
		}
	
		


	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
	}
}





public class SigmaDestrucionRayState : CharState {
	int state;
	Point poi;
	public SigmaDestrucionRayState() : base("angry_thunder_start") {
		superArmor = true;
	
	}

	public override void update() {
		base.update();
		if (player == null) return;
		var maverick = character;
		if (state == 0 && maverick.getFirstPOI() != null) {
			state++;
			poi = maverick.getFirstPOIOrDefault();
			new WolfSigmaBeam(new TriadThunder(), poi.addxy(0, -130), maverick.xDir, 1, 1, player, player.getNextActorNetId(), rpc: true);
		}

		if (state == 1 && maverick.frameIndex == 5) {
			state++;
			var spawnPos = poi.addxy(50 * maverick.xDir, -120);
			var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 450);
			if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
			new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
		}

		if (state == 2 && maverick.frameIndex == 8) {
			state++;
			var spawnPos = poi.addxy(-50 * maverick.xDir, -120);
			var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 450);
			if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
			new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
		}

		if (maverick.isAnimOver()) {
			maverick.changeToIdleOrFall();
		}
	}
}




public class SigmaDestrucionRayStateXtreme : CharState {
	int state;
	Point poi;
	public SigmaDestrucionRayStateXtreme() : base("angry_thunder_start") {
		superArmor = true;
	
	}



	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.playSound("ching", sendRpc: true);
		new GigaCrushBackwall(character.pos, character);
		new HitStop(character.pos, player, player.getNextActorNetId(), 
		player.ownedByLocalPlayer, overrideTime: 0.3f, sendRpc: true);
	}

	public override void update() {
		base.update();
		if (player == null) return;
		var maverick = character;
		if (state == 0 && maverick.getFirstPOI() != null) {
			state++;
			poi = maverick.getFirstPOIOrDefault();
			new WolfSigmaBeam(new TriadThunder(), poi.addxy(0, -130), maverick.xDir, 1, 1, player, player.getNextActorNetId(), rpc: true);
		}

		if (state == 1 && maverick.frameIndex == 5) {
			state++;
			var spawnPos = poi.addxy(50 * maverick.xDir, -120);
			var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 1050);
			if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
			new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
		}

		if (state == 2 && maverick.frameIndex == 8) {
			state++;
			var spawnPos = poi.addxy(-50 * maverick.xDir, -120);
			var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 1000);
			if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
			character.playSound("overdriveoShoot2", sendRpc: true);
			new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
			Global.level.delayedActions.Add(new DelayedAction(() => {
				var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 450);
				if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
				character.playSound("overdriveoShoot2", sendRpc: true);
				new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
			
				}, 0.5f));
			Global.level.delayedActions.Add(new DelayedAction(() => {
				var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 450);
				if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
				character.playSound("overdriveoShoot2", sendRpc: true);
				new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
			
				}, 0.5f));
			Global.level.delayedActions.Add(new DelayedAction(() => {
				character.playSound("overdriveoShoot2", sendRpc: true);
				var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 450);
			if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
				new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
			
				}, 0.8f));
			Global.level.delayedActions.Add(new DelayedAction(() => {
				character.playSound("overdriveoShoot2", sendRpc: true);
				var closestTarget = Global.level.getClosestTarget(poi, player.alliance, true, aMaxDist: 450);
				if (closestTarget != null) spawnPos.x = closestTarget.pos.x;
				new SigmaDestructionRayProj2(
					spawnPos, 1, 0, character, player,
					player.getNextActorNetId(), rpc: true
				);
			
				}, 0.8f));
		}

		

		if (maverick.isAnimOver()) {
			maverick.changeToIdleOrFall();
		}
	}
}




public class SigmaUpDownSlashState : CharState {
	bool isUp;
	public SigmaUpDownSlashState(bool isUp) : base(isUp ? "upslash" : "downslash") {
		this.isUp = isUp;
		enterSound = "sigma2slash";
	}

	public override void update() {
		base.update();

		var moveAmount = new Point(0, isUp ? -1 : 1);

		float maxStateTime = isUp ? 0.35f : 0.5f;
		if (stateTime > maxStateTime ||
			Global.level.checkTerrainCollisionOnce(character, moveAmount.x, moveAmount.y, moveAmount) != null
		) {
			character.changeState(
				character.grounded ? new SigmaCooldownState("downslash_land") : character.getFallState(), true
			);
			return;
		}

		character.move(moveAmount.times(300));
	}

	public override bool canEnter(Character character) {
		if (!base.canEnter(character)) return false;
		if (isUp && character.dashedInAir > 0) return false;
		return true;
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
		character.stopMoving();
		if (isUp) {
			character.unstickFromGround();
			character.dashedInAir++;
		}
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
	}
}
public class Sigma2DashSlashState : CharState {
	public Character neoSigma = null!;
	public Sigma2DashSlashState() : base("attack_dash") {
		enterSound = "sigma2slash";
	}

	public override void update() {
		base.update();
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}
}