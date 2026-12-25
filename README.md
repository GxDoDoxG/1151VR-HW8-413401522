# 1151VR-HW8-413401522-陳馨宇

使用 Unity 3D Physics 製作的小遊戲：操作角色踩著雲朵往上跳，碰到終點旗就過關。

- Unity 版本：6000.3.25f1（URP）
- GitHub：（待補）
- YouTube：（待補）

## 專案截圖

| 遊戲開始 | 往上跳 | 過關畫面 |
| --- | --- | --- |
| ![遊戲開始](Docs/01-start.png) | ![往上跳](Docs/02-climb.png) | ![過關畫面](Docs/03-clear.png) |

## 操作方式

| 按鍵 | 功能 |
| --- | --- |
| ← / → | 左右移動 |
| Space | 跳躍（站在雲上才能跳） |
| 滑鼠左鍵 | 在過關畫面回到遊戲 |

執行方式：用 Unity 開啟專案，開啟 `Assets/Scenes/GameScene.unity`，按下 Play。

## 製作流程

1. **場景**：在 3D（URP）專案中使用透視相機、Directional Light 與程式化天空，雲朵與旗子由 Unity 基本 3D 物件組成。
2. **玩家物理**：身體用 `Rigidbody`（鎖定旋轉與 Z 軸）與 `CapsuleCollider`；腳底子物件 `GroundCheck` 是 Trigger 的 `BoxCollider`，只有碰到 Tag 為 `Cloud` 的物件才算著地。3D 的 `Rigidbody` 沒有 Gravity Scale，所以在程式中補上 3 倍重力。
3. **雲朵平台**：做成 `Assets/Prefabs/Cloud.prefab` 重複擺放，含 Kinematic `Rigidbody` 與 `BoxCollider`。`CloudPlatform.cs` 在玩家低於雲時忽略碰撞，做出單向平台。
4. **PlayerController.cs**：方向鍵以 `AddForce` 移動並限制最高速度，Space 以 `AddForce` 跳躍，依方向旋轉角色模型；掉出場景會重新開始。
5. **角色與動畫**：角色模型與動畫來自 Mixamo，FBX 的 Rig 設為 Humanoid。
   - `PlayerAnimator` 有 `Idle`、`Walk`、`JumpUp`、`JumpDown` 四個狀態，由 `Walking`、`Grounded`、`VelocityY` 三個參數切換。
   - `JumpUp` 取自 `Jumping Up.fbx`，`JumpDown` 取自 `Jumping Down.fbx`；`Walk` 是用同一副骨架另外製作的循環動畫。
   - 過關畫面播放 `Bboy Hip Hop Move.fbx` 的舞蹈動畫。
6. **CameraController.cs**：在 `LateUpdate` 讓相機的 y 座標等於玩家的 y 座標。
7. **過關**：旗子的 Collider 勾選 Is Trigger，玩家碰到時於 `OnTriggerEnter` 載入 `ClearScene`。
8. **ClearDirector.cs**：在過關畫面按滑鼠左鍵載入 `GameScene`。
9. **音效**：跳躍與落地由玩家的 `AudioSource` 播放，過關音效在 `ClearScene` 開始時播放。
10. **Build 設定**：`GameScene` 與 `ClearScene` 都加入場景清單。
