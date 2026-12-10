# Unity local multiplayer — practical programming assignment

**Project:** Bird racing game · Unity 6 · 1 or 2 local players  
**Level:** Beginner C# / Unity  
**Approach:** Complete the existing TODOs yourself, one small exercise at a time.

## 1. What are we building?

Two Xbox Adaptive Controllers can navigate the same main menu. The first controller used becomes Player 1; the next distinct controller becomes Player 2. There is no Join button. Selecting Play opens a player-count panel in the same scene. Selecting 1 Player creates one Bird; selecting 2 Players creates two Birds. If the second controller is connected but has not been used, assign it automatically. If it is missing, stay in the menu and let the user connect it and retry.

Every Bird must receive its own controller. The players remain completely stationary for five seconds, then start together at GO. A required controller disconnecting pauses the race (including the countdown); reconnecting restores the original pairing. Returning to the main menu clears assignments; restarting the race preserves them.

**Do not change `SplitScreenManager.cs`.** It already supports the shared camera, splitting when the Birds move apart and merging when they come close. Continue registering players through its existing `SetPlayer` method.

## 2. Before starting

This is an incomplete learning assignment, not a drop-in working multiplayer system. Some old joining functionality was removed in the starter, so spawning will not work until Exercise 3 is complete. Work on a separate Git branch or a backup. Keep the original `.meta` files when replacing existing scripts; Unity uses their GUIDs to preserve component references. Do not copy duplicate classes into Assets. Only `RaceCountdownManager.cs` is a new script; the other six already existed in the project.

The test scenes are `MainMenu_addon_test` and `Ellies`. The player prefab is `Bird`. Use these scenes before moving the changes into the final scenes. Add both to File > Build Profiles > Scene List. Start Play Mode from the menu unless an exercise explicitly says otherwise.

The supplied assignment archive contains:

| File (under Scripts/) | Role | Exercises |
|---|---|---|
| `Player/ControllerAssignmentManager.cs` | Remember devices and selected count across scenes | 1, 2, 7 |
| `UI/MenuManager.cs` | Open panels, validate mode, load scene | 2 |
| `Player/PlayerSpawner.cs` | Instantiate and pair Birds | 3, 4 |
| `Player/PlayerMovement.cs` | Lock movement and physics | 4 |
| `Player/RaceCountdownManager.cs` | Count down and release players | 4 |
| `Player/PlayerBoost.cs` | Block boost while locked or paused | 5 |
| `UI/GameMenus.cs` | Pause, resume, restart and return | 6, 7 |

Do not replace unrelated scripts, scenes, prefabs or the Input Actions asset with anything from this archive. There are no scene or prefab modifications included.

## 3. Understand the puzzle

```text
Main Menu scene
  Controller button press --> ControllerAssignmentManager (remembers device)
  Play --> mode panel --> MenuManager (asks manager to prepare 1 or 2 players)
                                 |
                          Load Game scene
                                 |
  ControllerAssignmentManager survives scene change
                                 |
  PlayerSpawner reads devices + count, creates Bird instances
                |                                |
     SplitScreenManager.SetPlayer          Lock each Bird
     (existing code unchanged)                   |
                                         RaceCountdownManager
                                                 |
                                               GO!
                                                 |
                                     PlayerMovement + PlayerBoost
                                                 |
                              GameMenus: pause / reconnect / restart
                                                 |
                           Return to main menu --> reset assignments
```

A device is the physical controller; a player is the spawned character. Remembering a device in the menu is **assignment**, not actual Unity `PlayerInput` pairing. Pairing happens when the Bird is instantiated in the Game scene. UI input remains shared and independent of that pairing.

### C# vocabulary you will encounter

| Term | Meaning in this project |
|---|---|
| `InputDevice` | Reference to a physical input device |
| `InputControl` | A particular button, key or other control on a device |
| `null` | No object/reference has been assigned |
| `=` / `==` / `!=` | Assign a value / compare equality / compare inequality |
| `&&` / `\|\|` / `!` | AND / OR / NOT |
| `if`, `else if` | Choose which instructions to execute |
| `return` | Leave a method; a method returning `bool` must return true or false |
| `foreach` | Visit each item in a collection, such as connected gamepads |
| `[SerializeField]` | Expose a private field in the Unity Inspector |
| `{ get; private set; }` | Other scripts can read the property, but only its own class can assign it |
| `static Instance` | Shared reference to the one persistent manager |
| `Awake` / `Start` | Unity initialization callbacks; Awake happens before Start on the same object |
| `OnEnable` / `OnDisable` | Start and stop listening when a component becomes active/inactive |
| `Update` / `FixedUpdate` | Frame update / physics-step update |
| `Coroutine` | A method that can yield and continue later across frames |

Player numbers are for humans; indices are for code. Player 1 uses index 0 and Player 2 uses index 1. The spawn point array uses those same indices.

## 4. Exercise 0 — Configure Unity before writing logic

**Goal:** both controllers can navigate the menu and Unity can distinguish them.

1. Connect the two Adaptive Controllers. Open Window > Analysis > Input Debugger. Find each device, test A, B and D-pad, and record its layout and device ID. Identical names are fine; IDs distinguish currently registered devices. IDs are not permanent hardware identities.
2. Open the existing Input Actions asset. Preserve `Player/Fly` and `Player/Boost`. Configure the following suggested bindings (verify actual hardware):

| Map/action | Action type / control | Gamepad binding | Keyboard alternative |
|---|---|---|---|
| UI/Navigate | Pass Through / Vector2 | `<Gamepad>/dpad` | Arrow keys, 2D Vector composite |
| UI/Submit | Button / Button | `<Gamepad>/buttonSouth` | Space |
| UI/Cancel | Button / Button | `<Gamepad>/buttonEast` | Escape |
| Player/Fly | Button / Button | `<Gamepad>/buttonSouth` | Space |
| Player/Boost | Button / Button | `<Gamepad>/buttonEast` | Left Shift (example) |

The entire D-pad is a Vector2; no need to bind every direction individually for a gamepad. Keep keyboard as an alternative device; do not make a single keyboard fill both player slots. The automatic second-device fallback in this starter is specifically for gamepads. Keyboard eligibility is a proposed fallback policy, not a requirement to use it in your normal two-controller setup.

3. On the Main Menu EventSystem, use `InputSystemUIInputModule`. Assign the appropriate UI actions to Move, Submit and Cancel. Set First Selected GameObject to a selectable main-menu button. The shared UI asset must not be restricted to one player's paired devices. Assigning Cancel alone does not automatically implement Back: wire a cancel handler or use a selectable Back button.
4. Check Bird's `PlayerInput`: correct gameplay asset, default action map `Player`, and disable automatic control scheme switching (Never Auto-Switch Control Schemes). If you use control schemes, ensure the selected scheme can work with the supplied device and does not require unrelated devices. Verify actual pairing after spawning.
5. The previously supplied Bird prefab had two enabled PlayerBoost components. Inspect the current prefab and ask your team which one to keep if both are still present. Do not remove one blindly.
6. Remove `JoinPlayer1` / `JoinPlayer2` only once no old script references remain. Keep the built-in `PlayerInputManager` disabled in Ellies; your custom spawner is responsible for spawning.

**Checkpoint:** both D-pads move the same selection; A submits; the Input Debugger shows two distinct devices. No race needs to start yet.

## 5. Exercise 1 — Detect and assign controllers

**File:** `ControllerAssignmentManager.cs` · **TODO 1A–1C**

### Set up the object

Create an empty root GameObject named ControllerAssignmentManager in `MainMenu_addon_test` and attach the existing script. Do not attach it to the Canvas or the spawner. Do not create another copy of the C# class. The existing `Awake` uses `DontDestroyOnLoad` and rejects duplicate manager instances. The listener is started in `OnEnable` and disposed in `OnDisable`.

### Read the starter

`OnButtonPressed(InputControl control)` is called by the listener. `control.device` identifies the device; `displayName` and `deviceId` help you debug it. The starter currently logs gamepad and keyboard presses, but does not assign either player. `acceptingAssignments` determines whether the manager is accepting new devices.

### Your tasks

- **1A:** Compare the incoming device with both stored references. If it is already assigned, leave the method.
- **1B:** If Player 1 has no device, store the incoming device in Player1Device.
- **1C:** Otherwise, if Player 2 has no device, store it in Player2Device. Do not replace an occupied slot.

Use an `if` / `else if` chain so one press fills at most one slot. After verifying basic detection, only count intentional menu controls (A, B, D-pad or the relevant keyboard bindings); avoid unrelated keys. Add a log when an assignment changes, not just when a button is pressed.

### Small example (not the solution)

```csharp
if (score == 0)
{
    Debug.Log("First point has not been scored yet");
}
```

The condition determines whether the block runs. Here, you will check whether an object reference is empty or equal to an existing reference, instead of checking a score.

| Input sequence | Expected P1 | Expected P2 |
|---|---|---|
| A presses first | A | empty |
| A presses again | A | empty |
| B presses | A | B |
| B presses first in a fresh session | B | empty |
| Third device presses with both slots full | unchanged | unchanged |

**Checkpoint:** Console confirms the order, and neither device can occupy both slots. If D-pad presses do not register, inspect the device controls; `onAnyButtonPress` handles button controls, not arbitrary analog movement. Do not move on until this works.

## 6. Exercise 2 — Select game mode and keep information between scenes

**Files:** `ControllerAssignmentManager.cs` and `MenuManager.cs` · **TODO 2A–2I**

### Part A: Prepare the session (manager)

The starter method `TryPrepareGame(int playerCount)` returns false deliberately. A boolean return value is useful: true tells the menu it is safe to load the race, false tells it to stay put.

| TODO | Your task | Hint |
|---|---|---|
| 2A | Accept only 1 or 2 | Reject invalid arguments early |
| 2B | Require a connected P1 | Check null before reading `.added` |
| 2C | Find an unused gamepad if mode is 2 and P2 has never been assigned | `foreach` over `Gamepad.all`; skip P1 and incompatible devices |
| 2D | Validate P2 for mode 2 | It must be connected and distinct from P1 |
| 2E | Store count, stop assignments, return true only on success | Keep accepting input on failure; remove the unconditional starter warning/false return when the method is finished |

Do not silently replace a previously assigned but disconnected device. The player assignment is meant to stay fixed for the session. If no second gamepad is available, show a warning and let the user connect it and retry. A dedicated waiting panel with automatic retry can be a later extension. If more than two gamepads are available, the simple fallback is the first eligible unused gamepad, not a guaranteed connection-order preference.

### Part B: Connect the UI (menu)

On the existing MenuManager component, preserve the resolution and settings references. Set `sceneName` to `Ellies`. Assign `playModePanel`, `firstPlayModeButton`, and `firstMainMenuButton` to the corresponding objects. The play-mode panel should be hidden initially. If the scene has a missing or renamed script reference, repair it and reconnect the existing settings fields.

| Button | On Click() target method |
|---|---|
| Play | `MenuManager.StartGame()` |
| 1 Player | `MenuManager.ChooseOnePlayer()` |
| 2 Players | `MenuManager.ChooseTwoPlayers()` |
| Back in mode panel | `MenuManager.BackFromPlayMode()` |

To wire a button, select it, find Button > On Click(), add a callback, drag the GameObject with MenuManager into the object slot, then select the method. Remove obsolete callbacks that load the game directly. Do not change the Settings Back button unnecessarily.

- **2F:** After opening the play-mode panel, select its first button using `EventSystem.current` and `SetSelectedGameObject`. Add the appropriate namespace if needed. If the panel shares the disabled `mainMenu` Canvas, disabling that Canvas hides both panels; toggle the relevant panels instead, or use separate canvases.
- **2G:** In `ChooseMode`, obtain the persistent manager and check it exists.
- **2H:** Pass the requested count to `TryPrepareGame`. Load `sceneName` only if it returns true. Otherwise stay in the menu and give feedback. Avoid multiple scene loads on repeated submits.
- **2I:** Hide the mode panel, restore the main menu and select its initial button. Do not reset device assignments when switching panels.

**Checkpoint:** one controller can select 1 Player; two connected controllers can select 2 Players even if only one was used; missing P2 prevents loading. On entering Ellies, the persistent manager still holds the count and device references. No Birds are expected yet because Exercise 3 is unfinished.

## 7. Exercise 3 — Spawn and pair the Birds

**File:** `PlayerSpawner.cs` · **TODO 3A–3F**

The existing `SpawnPlayer` method already checks player counts, creates a Bird with `PlayerInput.Instantiate`, sets its position, names it and registers its transform with the camera manager. Keep that code. The old join callbacks were removed because the menu should choose the number of players before the Game scene loads.

### Inspector setup in Ellies

Select InputManager (the object with PlayerSpawner). Verify Player Prefab = Bird, Spawn Points has two entries in the correct order, Max Players = 2, and Split Screen Manager refers to the existing component. The old Input Actions field is retained for serialization but is no longer used for joining. Leave the countdown reference for Exercise 4.

| TODO | Your task |
|---|---|
| 3A | Obtain the manager in Start; log an error and return if it is missing |
| 3B | Validate count, distinct connected devices, prefab, required components, spawn point references/indices and camera before creating any player |
| 3C | Spawn P1 using device slot 1 and index 0 |
| 3D | Only if count is 2, spawn P2 with index 1 |
| 3E | Add safety checks in SpawnPlayer for null/disconnected devices and invalid indices |
| 3F | Prevent device takeover from automatic scheme switching and verify the actual paired devices |

The method currently returns `void`. A useful small refactor is to make it return the created `PlayerInput`, or null on failure; then the caller can verify success. Do not start a partial race if a spawn fails. You can also check the actual player indices after spawning. Do not add a new camera system; keep `splitScreenManager.SetPlayer` unchanged.

**Checkpoint:** run through the menu. In the Hierarchy, 1 Player creates only Player 1; 2 Players creates both. In Input Debugger > Users, inspect which device is paired with each player. A and B affect only their own Bird. In single-player mode the unused controller does not control the Bird. The Birds may start moving immediately at this stage — Exercise 4 fixes that.

## 8. Exercise 4 — Freeze the Birds and count down

**Files:** `PlayerMovement.cs`, `PlayerSpawner.cs`, `RaceCountdownManager.cs` · **TODO 4A–4G**

The original Bird moves forward automatically in FixedUpdate, even if nobody presses a button. Simply disabling controller input is therefore not enough. Normal gravity can also make it fall. We need both a scripted movement lock and a physics lock.

### Part A: Movement lock (PlayerMovement)

The starter already exposes `RaceLocked`, and FixedUpdate and OnCollisionEnter return early while it is true. `SetRaceLocked` currently only changes that flag. Complete the missing physics behaviour:

- **4A:** If the requested state is already the current state, return; do not save physics settings twice.
- **4B:** When locking, remember the Rigidbody's original `isKinematic` value. If it is dynamic, clear its linear and angular velocity before making it kinematic. A kinematic body is not moved by normal physics forces or gravity. Keep the existing movement calculations unchanged.
- **4C:** When unlocking, restore the original kinematic value. Set the flag consistently. Check that external ability/obstacle scripts do not move, stun or finish a locked Bird unexpectedly; guard those interactions if tests reveal a problem.

Use the existing Rigidbody reference initialized in Awake. Lock before the first physics tick. Do not write dynamic velocity while the Rigidbody is kinematic.

### Part B: Countdown UI and spawner

Create an empty GameObject in Ellies called RaceCountdownManager; attach the new script. On a visible UI Canvas, create a TextMeshPro UI Text object in the centre of the screen and assign it to Countdown Text. Use Countdown Seconds = 5. Drag the manager into the spawner's Countdown field. Use a Canvas that stays visible during the countdown, not a camera canvas that the existing camera manager disables.

- **4D:** In SpawnPlayer, call `SetRaceLocked(true)` on the newly created player's movement component before the first physics update.
- **4E:** In Start, call `BeginCountdown()` once, only after every required player is spawned, paired and locked. Validate the countdown reference before proceeding. No timer should start if the spawn is incomplete.
- **4F:** In the countdown manager, validate the text and all required players before counting. The starter already uses a coroutine and a loop to display numbers. `WaitForSeconds(1f)` uses scaled time; it will stop advancing while the game is paused via timeScale.
- **4G:** At GO, confirm the required players/devices are available and no pause is active, then unlock the expected players in the same frame. Display GO!, start race timing if applicable, and hide the text after a short delay. Remove the starter TODO warning after implementing it. Do not unlock an unrelated PlayerInput object.

The countdown starts after successful scene initialization/spawning, not during loading. This gives five playable seconds of countdown; exact wall-clock timing can vary slightly with frame timing.

**Checkpoint:** both Birds' positions stay constant for five seconds, including their Y positions. At GO both start moving on the same physics step. A cannot fly before GO. Complete Exercise 5 before testing B during the countdown.

## 9. Exercise 5 — Prevent premature boost

**File:** `PlayerBoost.cs` · **ASSIGNMENT 5 comment in Update**

The starter gets a PlayerMovement reference in Start, but has not used it yet. Update still runs when `Time.timeScale` is zero. Therefore a button press can consume boosts even while physics is frozen.

Your task is to add an early return **before** the existing boost condition when movement is missing or locked, or the game is paused. Preserve the existing boost count, cooldown, duration and bonus calculations. Check the duplicate-component issue from Exercise 0.

**Checkpoint:** press B repeatedly during countdown and pause; boost count does not decrease. After GO, B activates one normal boost on the correct Bird. Verify that holding or releasing buttons across the GO boundary behaves as intended (the current boost uses a press-this-frame check).

## 10. Exercise 6 — Pause and reconnect

**File:** `GameMenus.cs` · **TODO 6A–6C**

Reuse the existing pause, restart and game-over code rather than introducing another manager. The starter has a new `waitingForController` flag, but it does not yet update it.

### Setup

Verify a GameMenus component exists in Ellies and assign its Pause Menu, Win Menu and Winner Text. The supplied scene did not clearly contain a directly serialized GameMenus component; if missing, add it to a suitable active manager object. Assign FinishPoint's existing menusScript reference if necessary. Keep the pause UI usable and select an initial button when it opens. Input should update in Dynamic Update while timeScale is zero; test this with the actual project settings.

### Tasks

- **6A:** Check the required player indices only (0 in one-player, 0 and 1 in two-player). Use PlayerInput device-loss/regained notifications, or start with a simple per-frame check of the actual paired devices and the session's references. On loss, set `waitingForController`, display feedback and pause time. On regain, confirm the original pairing before clearing the flag. Test whether Unity actually restores the same device reference; identical hardware can be ambiguous. Do not silently substitute another controller. If it cannot be recognized safely, remain paused and offer a way back to the menu or explicit recovery.
- **6B:** Keep manual pause, device-loss pause and game over distinct. The existing ResumeGame guard already rejects resuming while waiting or after game over. Add UI feedback and make sure automatic reconnection does not override an existing manual pause. A reconnect should not unpause a finished race.
- **6C:** Block Restart while required devices are missing; otherwise restart the same scene with the same assignments and a fresh countdown.

| Manual pause | Device missing | Game over | Simulation |
|---|---|---|---|
| No | No | No | Running (or counting down) |
| Yes | No | No | Paused |
| No | Yes | No | Paused |
| Yes | Yes | No | Paused |
| Any | Any | Yes | Ended |

**Checkpoint:** disconnect P1 during countdown; number stops and Birds remain still. Reconnect and verify countdown continues. Disconnect P2 during a two-player race; both pause. Reconnect and verify each retains their own controller. Disconnect unused P2 during single-player; nothing pauses. Test manual pause plus disconnection together.

## 11. Exercise 7 — Reset and repeat

**Files:** `ControllerAssignmentManager.cs`, `GameMenus.cs` · **TODO 7A–7B**

- **7A:** Implement `ResetAssignments`: clear both device references, reset the selected count to its default and allow new assignments. If you added any other session state, reset it too.
- **7B:** In ReturnToMain, reset the persistent manager, restore normal timeScale and load the configured menu scene. Set Main Menu Scene Name to `MainMenu_addon_test` in the Inspector. Avoid accepting new device assignments during the old scene's unloading; if necessary separate resetting values from enabling the listener until the menu is active. The duplicate manager created when the menu reloads must be destroyed, leaving one live instance.

Going back from the mode panel is **not** a session reset. Restarting a race is **not** a session reset either.

**Checkpoint:** race with A as P1, return to menu, then press B first; B is now P1. Restart from the game scene and verify the devices do not swap. Repeat several times and check that only one persistent manager exists.

## 12. Final acceptance checklist

- [ ] Both Adaptive Controllers appear as separate devices and navigate the same menu.
- [ ] First interaction determines P1 regardless of connection order.
- [ ] Repeated presses cannot fill both player slots.
- [ ] 1 Player works with one or two connected gamepads.
- [ ] 2 Players works with two assigned gamepads.
- [ ] An unused second connected gamepad is assigned automatically.
- [ ] Missing required device prevents the race from loading.
- [ ] Each Bird receives only its own gameplay inputs; keyboard fallback is tested.
- [ ] Birds stay fully stationary during the countdown; no boosts are consumed.
- [ ] Both start at GO; race timing/progress does not advance prematurely.
- [ ] Existing shared/split camera behaviour still works without camera code changes.
- [ ] Required controller loss pauses the entire race; reconnection restores the pairing.
- [ ] Countdown pauses and resumes correctly; unused P2 loss does not pause single player.
- [ ] Manual pause and game over cannot be overridden by reconnection.
- [ ] Restart preserves assignments; returning to menu and restarting the app clear them.
- [ ] No duplicate managers, player instances, exceptions or unexpected Unity warnings.

## 13. Troubleshooting guide

| Symptom | First thing to inspect |
|---|---|
| No input logs | Manager enabled, Input System package, device layout in Input Debugger |
| D-pad works but A does not | UI Submit binding and UI module action reference |
| UI buttons not selectable after opening a panel | EventSystem selected object and active Canvas/panel |
| Play opens panel but 1/2 Player only prints a log | TODO 2G–2H not complete, or TryPrepareGame still returns false |
| Scene cannot load | Exact scene name and active Build Profiles scene list |
| Manager missing in Ellies | Start from menu; root object persistence and duplicate handling |
| No Birds appear | TODO 3A–3F, device checks, spawn point array, maxPlayers, prefab reference |
| Both controllers move one Bird | Actual PlayerInput paired devices, control schemes, auto switching, use of per-player actions |
| Bird falls during countdown | RaceLocked only stops script; complete Rigidbody kinematic lock |
| Bird never starts | Countdown release TODO 4G, timeScale, original Rigidbody state |
| Boost count decreases while paused | Update guard in Exercise 5, duplicate PlayerBoost components |
| Countdown never changes | BeginCountdown not called, missing TMP reference, timeScale zero |
| Reconnect never resumes | Original pairing not regained, waiting flag still set, manual pause/game over |
| NullReferenceException | Open first relevant Console stack trace; inspect the field/object on that line |

Change one thing at a time. Stop Play Mode before editing Inspector values that must be saved. If a stage fails, fix that stage before adding the next one.

## 14. Official documentation — read when you reach the exercise

The Input System package version is separate from the Unity editor version. These package links use 1.14 as a reference; select the version actually installed in Window > Package Manager. API names are provided as search terms so you can find their signatures and examples without copying an entire solution.

| Exercise | Read / search |
|---|---|
| 0 | [Input Actions](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/Actions.html), [Bindings](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/ActionBindings.html), [UI Support](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/UISupport.html) |
| 1 | [InputSystem API](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/api/UnityEngine.InputSystem.InputSystem.html) — onAnyButtonPress; [Input Debugger](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/Debugging.html) |
| 2 | [Gamepad](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/Gamepad.html), [DontDestroyOnLoad](https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html), [SceneManager.LoadScene](https://docs.unity3d.com/ScriptReference/SceneManagement.SceneManager.LoadScene.html), [EventSystem.SetSelectedGameObject](https://docs.unity3d.com/2018.4/Documentation/ScriptReference/EventSystems.EventSystem.SetSelectedGameObject.html) (API reference; select current version if available) |
| 3 | [PlayerInput](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/PlayerInput.html), [PlayerInput API](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/api/UnityEngine.InputSystem.PlayerInput.html) — Instantiate, devices, neverAutoSwitchControlSchemes |
| 4 | [Coroutines](https://docs.unity3d.com/Manual/Coroutines.html), [WaitForSeconds](https://docs.unity3d.com/ScriptReference/WaitForSeconds.html), [Rigidbody.isKinematic](https://docs.unity3d.com/ScriptReference/Rigidbody-isKinematic.html), [FixedUpdate](https://docs.unity3d.com/ScriptReference/MonoBehaviour.FixedUpdate.html) |
| 5–7 | [Time.timeScale](https://docs.unity3d.com/ScriptReference/Time-timeScale.html), [Devices](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/Devices.html), [User Management](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/UserManagement.html) |

## 15. What is already done, and what is deliberately unfinished?

The starter provides input logging, persistent manager setup, mode-panel opening, mode-button methods, the original SpawnPlayer method, movement flag and early returns, a boost reference, basic pause safeguards and a countdown loop. It does NOT implement actual device assignment, successful mode preparation, automatic spawning, full physics freezing, boost blocking, GO release, reconnection or reset. Complete the exercises before treating it as playable.

Existing unrelated code is preserved, including the duplicate collision impulse in PlayerMovement; review it separately with your team. The current Input Actions asset, installed package version, full project dependencies and live controller behaviour have not been verified. This workbook is a static guide aligned with the assignment archive, not evidence that the project compiles or runs. No new C# changes are made by this README revision.
