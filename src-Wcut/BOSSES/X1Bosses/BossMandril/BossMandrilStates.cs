using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using SFML.Graphics;
using ProtoBuf.Serializers;

namespace MMXOnline;








public class BossMandrilRise : CharState {
	public BossMandrilRise() : base("rise") {
		specialId = SpecialStateIds.HyorogaStart;
	}

	public override void update() {
		base.update();
		if (stateTime > 2f) {
			character.changeToIdleOrFall();
		}
		
			for (int i = 1; i <= 4; i++) {
				CollideData collideData = Global.level.checkTerrainCollisionOnce(character, 0, -10 * i, autoVel: true);
				if (!character.grounded && collideData != null && collideData.gameObject is Wall wall
					&& !wall.isMoving && !wall.topWall && collideData.isCeilingHit()) {
					float x = character.pos.x;
					float y = character.pos.y - 50;
					character.shakeCamera(sendRpc: true);
					new TriadThunderProjCharged(new Point(x, y), -1, 1, character, player, player.getNextActorNetId(), rpc: true);
					new TriadThunderProjCharged(new Point(x, y), 1, 1, character, player, player.getNextActorNetId(), rpc: true);
					new TriadThunderQuake(new Point(x, y), 1, character, player, player.getNextActorNetId(), rpc: true);
					character.playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
				character.changeSpriteFromName("climb_idle", true);
				character.changeState(new BossMandrilCeilingState(), true);
				character.gravityModifier = -1;
				character.useGravity = true;
				
				}
			}
		
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel.y = -character.getJumpPower();
		character.useGravity = false;
		character.dashedInAir = 0;

	}

	public override void onExit(CharState? newState) {
		character.useGravity = true;
		character.gravityModifier = 1;
		base.onExit(newState);
	}
}

public class BossMandrilCeilingState : CharState {
	Zero? zero;
	public BossMandrilCeilingState() : base("climb_idle") {
		normalCtrl = true;
	}
	public override void update() {
		base.update();
		if (player.input.isBPressed(player)) {
			character.changeState(new BossMandrilCeilingStateA(), true);
		}
		
		if (player.input.isPressed(Control.Jump, player)) {
			character.changeState(character.getFallState(), true);
		}
		character.turnToInput(player.input, player);
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel = new Point(0, 0);
		character.useGravity = false;
		character.gravityModifier = 0;
		zero = character as Zero;
	}
	public override void onExit(CharState? newState) {
		character.useGravity = true;
		character.gravityModifier = 1;
		base.onExit(newState);
	}
}
public class BossMandrilCeilingStateA : CharState {
	public BossMandrilCeilingStateA() : base("climb_shoot") {
	}
	public override void update() {
		character.vel = new Point(0, 0);
		character.useGravity = false;
		character.gravityModifier = 0;
		base.update();
		var pois = character.sprite.getCurrentFrame().POIs;
		if (pois != null && pois.Length > 0 && !once) {
			once = true;
			var poi = character.getFirstPOIOrDefault();
			new HyorogaProj(
				poi, 0, 1, character,
				player, player.getNextActorNetId(), sendRpc: true
			);
			new HyorogaProj(
				poi, 1, 1, character,
				player, player.getNextActorNetId(), sendRpc: true
			);
			new HyorogaProj(
				poi, -1, 1, character,
				player, player.getNextActorNetId(), sendRpc: true
			);
		}
		if (character.isAnimOver()) {
			character.changeState(new HyorogaState(), true);
		}
	}
}



public class BossSparkMESparkState : CharState {
	bool fired = false;
	bool groundedOnce;
	
	public BossSparkMESparkState(bool grounded) : base(!grounded ? "fall" : "shoot") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) return;
		if (!groundedOnce) {
			if (!character.grounded) {
				stateTime = 0;
				return;
			} else {
				groundedOnce = true;
				sprite = "shoot";
				character.changeSpriteFromName("shoot", true);
			}
		}
		if (character.frameIndex >= 2 && !fired) {
			fired = true;
			float x = character.pos.x;
			float y = character.pos.y;
			character.shakeCamera(sendRpc: true);
			new TriadThunderProjCharged(new Point(x, y), -1, 1, character, player, player.getNextActorNetId(), rpc: true);
			new TriadThunderProjCharged(new Point(x, y), 1, 1, character, player, player.getNextActorNetId(), rpc: true);
			new TriadThunderQuake(new Point(x, y), 1, character, player, player.getNextActorNetId(), rpc: true);
			character.playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (character.vel.y < 0) character.vel.y = 0;
	}
}




public class BossSparkMDesperation : CharState {
	bool fired = false;
	bool groundedOnce;
	
	public BossSparkMDesperation(bool grounded) : base(!grounded ? "drill_fall" : "desperation") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) return;
		if (!groundedOnce) {
			if (!character.grounded) {
				stateTime = 0;
				return;
			} else {
				groundedOnce = true;
				sprite = "desperation";
				character.changeSpriteFromName("desperation", true);
			}
		}

		if (groundedOnce && character.frameIndex < 8) {
			character.frameIndex = 8;
		}
		if (character.frameIndex > 12) {
			fired=false;
		}

		if (character.frameIndex == 12 && !fired) {
			fired = true;
			float x = character.pos.x;
			float y = character.pos.y;
			character.shakeCamera(sendRpc: true);
			 new DragoonSpark(new SpeedBurner(), character.pos.addxy(30 * character.xDir,0), character.xDir, player,  
				 player.getNextActorNetId(), rpc : true);
			if (Helpers.randomRange(0,1) == 1) {
			var proj =	new PeaceOutRollerProj(
			character.pos.addxy(-5 * character.xDir,-30), -character.xDir, 1, character, player,
			player.getNextActorNetId(), rpc: true
			);
			}
			else {
			var proj = new PeaceOutRollerProj(
			character.pos.addxy(-5 * character.xDir,-30), character.xDir, 1, character, player,
			player.getNextActorNetId(), rpc: true
			);
			}
			character.playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
		}
		if (stateTime > 10) {
			character.changeToIdleOrFall();
		}
		
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (character.vel.y < 0) character.vel.y = 0;
	}
}





public class BossSparkMESparkPalm : CharState {
	bool fired = false;
	bool groundedOnce;
	
	public BossSparkMESparkPalm(bool grounded) : base(!grounded ? "fall" : "palm") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) return;
		if (!groundedOnce) {
			if (!character.grounded) {
				stateTime = 0;
				return;
			} else {
				groundedOnce = true;
				sprite = "palm";
				character.changeSpriteFromName("palm", true);
			}
		}
		if (character.frameIndex >= 2 && !fired) {
			fired = true;
			float x = character.pos.x + 30 * character.xDir;
			float y = character.pos.y - 30;
			character.shakeCamera(sendRpc: true);
			new ElectricSparkProjChargedStart(new Point(x, y), character.xDir, character, player, player.getNextActorNetId(), true);
		
			character.playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (character.vel.y < 0) character.vel.y = 0;
	}
}




public class BossSparkMESpark : CharState {
	bool fired = false;
	bool groundedOnce;
	
	public BossSparkMESpark(bool grounded) : base(!grounded ? "fall" : "shoot2") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) return;
		if (!groundedOnce) {
			if (!character.grounded) {
				stateTime = 0;
				return;
			} else {
				groundedOnce = true;
				sprite = "shoot2";
				character.changeSpriteFromName("shoot2", true);
			}
		}
		if (character.frameIndex >= 2 && !fired) {
			fired = true;
			character.shakeCamera(sendRpc: true);
			new PeaceOutRollerProj(
			character.pos.addxy(30 * character.xDir , -40), character.xDir, 1, character, player,
			player.getNextActorNetId(), rpc: true
			);
			character.playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (character.vel.y < 0) character.vel.y = 0;
	}
}





public class BossSparkMPunchState : CharState {
	public float dustTime;
	public BossSparkMPunchState() : base("punch") {
	}

	public override void update() {
		base.update();
		if (player == null) return;

		if (character.isAnimOver()) {
			character.changeState(new Idle());
		}
	}


	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.sprite.name.Contains("punch")) {
			character.changeSpriteFromName("attack", true);
		}
		}

}



public class BossSparkMDashPunchState : CharState {
	public float dustTime;
	public BossSparkMDashPunchState() : base("dash_punch") {
	}



	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.sprite.name.Contains("punch")) {
			character.changeSpriteFromName("attack_dash", true);
		}
		}


	public override void update() {
		base.update();
		if (player == null) return;

		var move = new Point(250 * character.xDir, 0);

		var hitGround = Global.level.checkTerrainCollisionOnce(character, move.x * Global.spf * 5, 20);
		if (hitGround == null) {
			character.changeState(new Idle());
			return;
		}

		var hitWall = Global.level.checkTerrainCollisionOnce(character, move.x * Global.spf * 2, -5);
		if (hitWall?.isSideWallHit() == true) {
			character.playSound("crash", sendRpc: true);
			character.shakeCamera(sendRpc: true);
			character.changeState(new Idle());
			return;
		}

		character.move(move);

		if (stateTime > 0.6) {
			character.changeState(new Idle());
			return;
		}

		dustTime += Global.spf;
		if (dustTime > 0.1) {
			dustTime = 0;
			new Anim(character.pos.addxy(0, -4), "dust", character.xDir, player.getNextActorNetId(), true, sendRpc: true);
		}
	}
}






public class BossSparkMGiganticPressure : CharState {
	public float dustTime;
	public BossSparkMGiganticPressure() : base("godpress") {
	}



	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.sprite.name.Contains("punch")) {
			character.changeSpriteFromName("attack_dash", true);
		}
		}


	public override void update() {
		base.update();
		if (player == null) return;

		var move = new Point(250 * character.xDir, 0);

		var hitGround = Global.level.checkTerrainCollisionOnce(character, move.x * Global.spf * 5, 20);
		if (hitGround == null) {
			character.changeState(new Idle());
			return;
		}

		var hitWall = Global.level.checkTerrainCollisionOnce(character, move.x * Global.spf * 2, -5);
		if (hitWall?.isSideWallHit() == true) {
			character.playSound("crash", sendRpc: true);
			character.shakeCamera(sendRpc: true);
			character.changeState(new Idle());
			new ElectricSparkProjChargedStart(character.pos.addxy(0,-50), character.xDir, character, player, player.getNextActorNetId(), true);
		
			character.playSound("sparkmSparkX1", forcePlay: false, sendRpc: true);
			return;
		}

		character.move(move);

		if (stateTime > 6) {
			character.changeState(new Idle());
			return;
		}

		dustTime += Global.spf;
		if (dustTime > 0.1) {
			dustTime = 0;
			new Anim(character.pos.addxy(0, -4), "dust", character.xDir, player.getNextActorNetId(), true, sendRpc: true);
		}
	}
}







public class BossSparkMDrillPunchState : CharState {
	public float dustTime;
	public BossSparkMDrillPunchState() : base("drill_punch") {
	}



	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.sprite.name.Contains("punch")) {
			character.changeSpriteFromName("attack_dash", true);
		}
		character.useGravity = false;
		}


	public override void update() {
		base.update();
		if (player == null) return;

		var move = new Point(250 * character.xDir, 0);

		var hitGround = Global.level.checkTerrainCollisionOnce(character, move.x * Global.spf * 5, 20);
		if (hitGround == null) {
			character.changeState(new Idle());
			return;
		}

		var hitWall = Global.level.checkTerrainCollisionOnce(character, move.x * Global.spf * 2, -5);
		if (hitWall?.isSideWallHit() == true) {
			character.move(new Point(-80 * character.xDir, 0));
			character.playSound("crash", sendRpc: true);
			character.shakeCamera(sendRpc: true);
			
			if (Helpers.randomRange(0,1) == 1){
			new PeaceOutRollerProj(
			character.pos.addxy(-5 * character.xDir,-40), -character.xDir, 1, character, player,
			player.getNextActorNetId(), rpc: true

			);
			new PeaceOutRollerProj(
			character.pos.addxy(-5 * character.xDir,-40), -character.xDir, 0, character, player,
			player.getNextActorNetId(), rpc: true

			);
			} else {
			new PeaceOutRollerProj(
			character.pos.addxy(-5 * character.xDir,-40), character.xDir, 1, character, player,
			player.getNextActorNetId(), rpc: true

			);	
			}
			
			return;
		}

		character.move(move);

		if (stateTime > 5) {
			character.changeState(new Idle());
			return;
		}

		dustTime += Global.spf;
		if (dustTime > 0.1) {
			dustTime = 0;
			new Anim(character.pos.addxy(0, -4), "dust", character.xDir, player.getNextActorNetId(), true, sendRpc: true);
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.useGravity = true;
	}
}



public class BossSparkMClimbState : CharState {
	Point hitPoint;
	float climbSpeed = 100;
	public BossSparkMClimbState(Point hitPoint) : base("climb") {
		this.hitPoint = hitPoint;
	}

	public override void update() {
		base.update();
		if (player == null) return;

		if (player.input.isPressed(Control.Jump, player) || player.input.isPressed(Control.Down, player)) {
			character.changeState(new Fall());
			return;
		}

		bool leftHeld = player.input.isHeld(Control.Left, player);
		bool rightHeld = player.input.isHeld(Control.Right, player);

		Point moveAmount = new Point();
		if (leftHeld) {
			character.xDir = -1;
			moveAmount.x = -climbSpeed * Global.spf;
		} else if (rightHeld) {
			character.xDir = 1;
			moveAmount.x = climbSpeed * Global.spf;
		}

		if (moveAmount.x != 0) {
			character.move(moveAmount, useDeltaTime: false);

			// Get amount to snap up to ceiling
			Point origin = character.pos.addxy(0, 0);
			Point dest = origin.addxy(0, -50 - 5);
			var ceiling = Global.level.raycast(origin, dest, new List<Type> { typeof(Wall) });
			if (ceiling?.gameObject is Wall wall && !wall.topWall) {
				float newY = ceiling.getHitPointSafe().y + 50;
				if (MathF.Abs(newY - character.pos.y) > 1) {
					character.changePos(new Point(character.pos.x, newY));
				}
			} else {
				character.changeState(new Fall());
				return;
			}

			character.frameSpeed = 1;
		} else {
			character.frameSpeed = 0;
			character.frameIndex = 0;
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
		character.stopMovingS();
		character.changePos(new Point(character.pos.x, hitPoint.y + 50));
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.useGravity = true;
	}
}

public class BossSparkMFrozenState : CharState {
	public BossSparkMFrozenState() : base("freeze") {
		
	}

	public override void update() {
		base.update();
		if (player == null) return;

		if (character.frameIndex >= 1 && !once) {
			once = true;
			character.breakFreeze(player, character.getCenterPos(), sendRpc: true);
		}

		if (character.isAnimOver()) {
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopMoving();
	}
}

