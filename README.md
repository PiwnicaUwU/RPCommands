# 🎭 RPCommands

![EXILED](https://img.shields.io/badge/LABAPI-Supported-green?style=for-the-badge)
[![Version](https://img.shields.io/github/v/release/PiwnicaUwU/RPCommands?style=for-the-badge)](https://github.com/PiwnicaUwU/RPCommands/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/PiwnicaUwU/RPCommands/total?style=for-the-badge)](https://github.com/PiwnicaUwU/RPCommands/releases)

## 📜 Description
**RPCommands** is a plugin for **LabAPI** that adds narrative text commands, enabling players to enhance their roleplaying experience on SCP: Secret Laboratory servers.

With this plugin, you can create immersive descriptions of actions, thoughts, and surroundings that will be visible to nearby players.

## ⚠️ Warning: Common Issue with Incorrect Usage  

Some users download the Plugin but do not install or use it correctly on their server. If you downloaded the **Plugin** but do not have **DisplayKit.LabAPI** and **LabApiExtensions** installed, the plugin WILL NOT work properly. To avoid issues: 

If you want to use the **Plugin**, make sure you have both **DisplayKit.LabAPI** and **LabApiExtensions** installed on Your server. Remember that **LabApiExtensions** is a dependency, not a Plugin!
If you encounter any problems, check your server logs or console and ensure the plugin is configured correctly.

More info here: [click me](https://github.com/PiwnicaUwU/RPCommands?tab=readme-ov-file#support-and-bug-reporting-disclaimer)

## 🛠️ Features
✅ **.me**
✅ **.do**
✅ **.look**
✅ **.ooc** 
✅ **.try**
✅ **.desc**
✅ **.custom-info**
✅ **.assist**
✅ **.radio**
✅ **.wear**
✅ **.unwear**
✅ **.punch**
✅ **.heal**
✅ **.clean**
✅ **.zone**
✅ **.cuff**
✅ **.uncuff**
✅ **.suicide**


## ⚙️ Configuration
The `RPCommands.yml` file allows you to customize the plugin, such as the message visibility range and text formatting.

```yaml
# Debug Logs if needed
debug_logs: false
# Enables or disables the in-game credit tag for the plugin's author.
is_credit_tag_enabled: true
# Specifies how RP messages are displayed. Options: Hints, TextToys, Both
display_mode: Both
# Specifies the type of hints to use from HSM. Options: Dynamic, Normal
hint_type: Dynamic
# The height at which the TextToy should appear above the player's head.
text_toy_height_offset: 1.10000002
# TextToy rotation smoothness. Lower value = greater smoothness at the cost of higher server load.
text_toy_tick_rate: 0.0670000017
# The font size for the TextToy.
text_toy_size: 3
# List of banned words. Messages containing any of these words will be blocked. It is recommended to not delete 'size'
banned_words:
- size
- <size>
# If false, SCPs will not be able to use RPCommands.
allow_scp_to_use_commands: false
# If true, sender will see a console message with the command they used if it's shown to others.
show_command_in_sender_console: true
# If true, spectators of players who are within range of the command will also see the hint.
show_hints_to_spectators_of_receivers: true
# Position and appearance settings for DK.
display:
# Screen anchor point for hints: TopLeft, TopCenter, TopRight, MiddleLeft, MiddleCenter, MiddleRight, BottomLeft, BottomCenter, BottomRight.
  anchor: BottomLeft
  # Horizontal offset relative to the anchor point (in pixels, or percentage if UsePercentOffsets is true).
  offset_x: 24
  # Vertical offset relative to the anchor point (in pixels, or percentage if UsePercentOffsets is true).
  offset_y: 200
  # If true, OffsetX and OffsetY are treated as screen percentages (0-100) instead of pixels.
  use_percent_offsets: false
  # Maximum width of the hints container in pixels.
  max_width: 480
  # Default font size for RP hints.
  font_size: 15
  # Maximum number of simultaneous hints in Dynamic mode.
  max_dynamic_messages: 6
  # Background opacity of message boxes (0.0 - 1.0).
  background_opacity: 0.550000012
  # Canvas sort order (higher values render above lower ones).
  sort_order: 50
  # Whether to show an animated cooldown bar in the HUD when using a command on cooldown.
  show_cooldown_hint: true
# Enable or disable specific commands
enabled_commands:
  me: true
  do: true
  look: true
  ooc: true
  try: true
  desc: true
  custom_info: true
  assist: true
  radio: true
  wear: true
  punch: true
  clean: true
  heal: true
  cuff: true
  uncuff: true
  name: true
  zone: true
  unwear: true
  suicide: true
# Command specific settings
commands:
# Command settings. For handler use: 'Client' for Player's Console, 'RemoteAdmin' for RA Text-Based. You can override 'command_name' to change command's name
  me:
    command_name: me
    command_description: Expresses a physical action or state of your character.
    range: 15
    duration: 5
    cooldown: 3
    format: '<color=green>「Me」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
  do:
    command_name: do
    command_description: Describes an event, action, or element in the environment around your character.
    range: 15
    duration: 5
    cooldown: 3
    format: '<color=green>「Do」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
  look:
    command_name: look
    command_description: Examines a targeted player or surrounding area to gather details.
    range: 15
    duration: 5
    cooldown: 3
    format: '<color=green>「Look」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
  ooc:
    command_name: ooc
    command_description: Sends an Out-Of-Character message to nearby players.
    range: 15
    duration: 5
    cooldown: 3
    format: '<color=green>「Ooc」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
  try:
    command_name: try
    command_description: Attempts a specific action.
    range: 15
    duration: 5
    cooldown: 3
    format: '<color=green>「Try」</color><color=#FFFF00>{0}</color> : tried to {1} and {2} did it!'
    handler: Client
    # Determines the probability (in percent, 0-100) of the '.try' command succeeding.
    success_chance: 50
    # Text shown when try command is successful.
    try_success: successfully
    # Text shown when try command fails.
    try_fail: unsuccessfully
  desc:
    command_name: desc
    command_description: Displays or modifies the physical description of your character or a scene.
    range: 15
    duration: 5
    cooldown: 3
    format: '<color=green>「Desc」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
  assist:
    command_name: assist
    command_description: Alerts online staff members and requests immediate administrative assistance.
    range: 0
    duration: 0
    cooldown: 3
    format: '<color=red>[ASSIST]</color> <color=#ffcc00>{0}</color>: {1}'
    handler: Client
    # Toggles the forwarding of player assist requests to a specified Discord webhook.
    enable_webhook: false
    # Obscures the SteamID in assist Loggers for players with Do Not Track (DNT) enabled to ensure privacy.
    hide_user_id_for_dnt: true
    # The endpoint URL for the Discord webhook designated to receive assist requests.
    webhook_url: https://discord.com/api/webhooks/your_webhook_url_here
    # Message shown when a assist request is sent.
    help_request_sent: Your assist request has been sent to the staff.
    # The format of the message sent to the webhook for the .assist command. {0} = Player Nickname, {1} = Player UserId, {2} = Player ID, {3} = Message
    assist_webhook_message_format: >-
      🚨 **Assist Request** 🚨


      **Player:** {0} ({1}) [ID: {2}]

      **Message:**

      ```

      {3}

      ```
  custom_info:
    command_name: custom-info
    command_description: Updates your character's custom info.
    range: 0
    duration: 0
    cooldown: 0
    format: ''
    handler: Client
    # The absolute maximum character limit allowed for a player's custom info.
    max_length: 250
    # Specific text lines or formatting tags that remain intact when custom info is updated. Ensure proper line breaks (e.g., \n) or spacing are included.
    preserved_lines:
    - Test |
    - >
      Test2
    # Message shown when custom info is set.
    custom_info_set: Your custom info has been set!
    # Message shown when the set custom info is too long.
    custom_info_too_long: Custom info is too long!
  unwear:
    command_name: unwear
    command_description: Removes your current disguise, reverting to your original appearance and identity.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # Message shown when player is scp and try use unwear command.
    scp_cant_unwear: You can't use this command as Scp.
    # Message shown when you are not disguised.
    not_disguised: You are not disguised.
    # Message shown in result when player use unwear command.
    unwore: Disguise was worn off.
    # Message shown in result of command usage failure.
    unwore_failure: Discguise cannot be worn off.
    # Hint message shown in result of command usage sucess.
    disguise_removed: Disguise was sucessfully worn off.
  radio:
    command_name: radio
    command_description: Transmits a text-based message over the radio channel.
    range: 0
    duration: 5
    cooldown: 3
    format: '<color=green>「Radio」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
    # Message shown when a player tries to use radio command without having a radio in inventory.
    radio_required: You must have a radio in your inventory to use this command.
  wear:
    command_name: wear
    command_description: Equips the clothing and identity of a deceased character from their ragdoll.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # Defines the disguise behavior. 'RoleChange' fully alters the player's role, while 'ModelChange' merely swaps the visual appearance.
    mode: RoleChange
    # Name formatting template for disguised players. {0} represents the deceased player's name, {1} is the disguiser's original name.
    nickname_format: '{0} ({1})'
    # The total duration (in seconds) the disguise remains active. Set to -1 for a permanent disguise until manually removed.
    wear_duration: 180
    # Message shown when the player tries to use the .wear command with no ragdolls in range.
    no_dead_body_found: No dead body found.
    # Message shown when the player fails to put on the clothes for an unspecified reason.
    wore_failure: You cannot put on these clothes.
    # Success message displayed to the player after successfully using the .wear command.
    wore: You put on the clothes of the deceased.
    # Message shown when the player attempts to wear the ragdoll of an SCP.
    scp_clothes_not_allowed: You can't wear SCP ragdolls.
    # Message displayed when an SCP player tries to use the .wear command.
    scp_cantwear: SCPs cannot wear clothes.
    # Message shown to the player when their disguise from the .wear command expires.
    disguise_worn_off: Your disguise has worn off.
  punch:
    command_name: punch
    command_description: Strikes another player, dealing physical damage and applying knockback.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # The amount of health deducted from the target when successfully struck.
    damage: 5
    # The force multiplier applied to the knockback effect upon punching.
    push_force: 0.75
    # Higher value - more resource usage, but smoother
    iterations: 16
    # Message for punch command cooldown.
    punch_cooldown_message: You can use this command again in {0} seconds.
    # Message for the player who successfully used the punch command.
    punch_success: You successfully punched <color=green>{0}</color>!
    # Hint message for the player who got punched.
    punch_hint_target: <color=red>You were punched by {0}</color>!
  clean:
    command_name: clean
    command_description: Removes nearby ragdolls to tidy up the surrounding area.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # Message when no ragdoll is found nearby for the clean command.
    no_ragdoll_nearby: There is no body nearby to clean up.
    # Message for successfully cleaning a ragdoll.
    clean_success: The body has been cleaned up.
  heal:
    command_name: heal
    command_description: Applies medical treatment to a targeted player using an appropriate medical item.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # Message when a player tries to use the heal command without holding the required item.
    heal_item_required: You must be holding a Medkit to use this command.
    # Message when a player's inventory is full upon healing
    inventory_full: Player's inventory is full!
    # Message for the player who successfully used the heal command.
    heal_success: You have healed <color=green>{0}</color>.
    # Message for players who healed a target using adrenaline.
    adrenaline_heal: <color=yellow>{0}</color> gave you an adrenaline shot!
    # Message for players who healed a target using painkillers.
    painkillers_heal: <color=yellow>{0}</color> gave you painkillers!
    # Hint message for the player who got healed.
    heal_hint_target: <color=green>You have been healed by {0}.</color>
  cuff:
    command_name: cuff
    command_description: Restrains a targeted player, preventing them from taking physical actions.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # Determines how a player's inventory is managed when restrained. 'SaveAndRestore' hides their items safely, whereas 'DropOnGround' spills them.
    behavior: SaveAndRestore
    # Restricts the usage of cuffing and uncuffing (command only!) so that it can only be performed when standing behind the target.
    only_cuff_from_behind: true
    # Toggles whether all SCPs are universally vulnerable to being cuffed.
    can_cuff_all_scps: false
    # A specific list of SCP roles that are allowed to be restrained by default.
    cuffable_scps:
    - Scp049
    # A list of required items that must be held in the player's hand to successfully cuff via command.
    cuffing_items:
    - GunE11SR
    - GunLogicer
    # Message shown when you try to cuff player without holding a weapon.
    weapon_required_message: You must be holding a weapon to use this command!
    # Message shown when player/scp is cuffed
    already_cuffed: '{0} is already cuffed!'
    # Message shown if you cannot cuff scp
    cannot_cuff_scp: you cannot cuff this scp!
    # Hint shown if you get cuffed
    cuff_hint_target: you got cuffed by {0}
    # Message shown when you cuff someone
    cuff_success: you cuffed {0}
    must_be_behind: You must be behind the target to do this!
  uncuff:
    command_name: uncuff
    command_description: Frees a restrained player from their cuffs.
    range: 0
    duration: 5
    cooldown: 3
    format: ''
    handler: Client
    # Message shown when target is not cuffed
    not_cuffed: '{0} is not cuffed'
    # Message shown when target is uncuffed
    decuff_hint_target: '{0} uncuffed you'
    # Message shown when player uncuff target
    decuff_success: you uncuffed {0}
  name:
    command_name: name
    command_description: Displays your current character name alongside your custom info.
    range: 0
    duration: 0
    cooldown: 0
    format: ''
    handler: Client
    # Message shown when .name command is used.
    name_response: Your name is {0} and your custom info is {1}
  zone:
    command_name: zone
    command_description: Establishes a temporary zone with defined boundaries and notifications.
    range: 5
    duration: 30
    cooldown: 10
    format: '<color=green>「Zone」</color><color=#FFFF00>{0}</color> : {1}'
    handler: Client
    # Defines the visual indicator used for zone notifications. Valid options are 'Hint' or 'TextToy'.
    activation_mode: TextToy
    # The structural scale of the TextToy object representing the zone when 'TextToy' activation mode is selected.
    text_toy_size: 5
    # Determines how often (in seconds) the zone hint is refreshed for players inside it.
    hint_tick_rate: 0.25
    # Message shown to the player after successfully creating a zone.
    zone_success: Zone successfully created. It will disappear in {0} seconds.
  suicide:
    command_name: suicide
    command_description: Instantly eliminates your character.
    range: 0
    duration: 0
    cooldown: 0
    format: ''
    handler: Client
    # Grants SCPs the capability to use the '.suicide' command to eliminate themselves.
    allow_scp_suicide: false
    # Message shown when a player successfully uses the suicide command.
    suicide_success: You have taken your own life.
    # Message shown on player's body after using suicide command
    death_reason: Suicide
translation:
# Message shown when the round has not started.
  round_not_started: You cannot use this command because the round has not started yet.
  # Usage message for commands.
  usage: 'Usage: .{0} <message>'
  # Message shown when banned word is detected.
  banned_word_detected: Your message contains a banned word and has been blocked.
  # Message shown when a non-player tries to use a command.
  only_players: Only players can use this command.
  # Message shown when a non-human tries to use a command.
  only_humans: Only humans can use this command.
  # Message shown when Command Sender is not alive.
  only_alive: You must be alive to use this command.
  # Cooldown message when a player tries to use a command too quickly.
  command_cooldown: You must wait {0} seconds before using the command again.
  # Message shown when a command is successfully sent.
  message_sent: Message has been sent.
  # Message shown when a command is disabled.
  command_disabled: This command is disabled.
  # Message shown when there is no target in range for a command.
  no_target_in_range: No target in range.
  # Message shown when command execution is not canceled.
  command_execution_is_canceled: Command cancelled by an external plugin.
```

## 📦 Installation
```plaintext
1. Download the `.dll` file from releases and place it in the `LabAPI/Plugins/{port} or global` folder.
2. Make sure you installed DK.LabAPI and LabApiExtensions as well.
3. Start the server to generate the configuration file.
4. Customize the `config` according to your preferences.
5. Restart the server and enjoy the plugin.
```

## 🔗 Links
- 📖 [LabAPI](https://github.com/northwood-studios/LabAPI/)
- 🐾 [DisplayKit.LabAPI](https://github.com/PiwnicaUwU/DisplayKit.LabAPI)
- 🐈 [LabApiExtensions](https://github.com/KadavasKingdom/LabApiExtensions)


## 👥 Author
```plaintext
👤 .Piwnica  
📧 Contact: Discord -> .piwnica2137
```
---

## Support and Bug Reporting (Disclaimer)

This plugin is provided under the MIT License, which means there is no warranty for its functionality in every environment. 

* **Testing Environment:** This plugin was tested exclusively on a clean (vanilla) SCP: Secret Laboratory server without any additional modifications. 
* **Plugin Conflicts:** As the creator, I am not responsible for any bugs, errors, or crashes resulting from interactions with other plugins installed on your server.
