# 🎭 RPCommands

![EXILED](https://img.shields.io/badge/LABAPI-Supported-green?style=for-the-badge)
[![Version](https://img.shields.io/github/v/release/PiwnicaUwU/RPCommands?style=for-the-badge)](https://github.com/PiwnicaUwU/RPCommands/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/PiwnicaUwU/RPCommands/total?style=for-the-badge)](https://github.com/PiwnicaUwU/RPCommands/releases)

## 📜 Description
**RPCommands** is a plugin for **LabAPI** that adds narrative text commands, enabling players to enhance their roleplaying experience on SCP: Secret Laboratory servers.

With this plugin, you can create immersive descriptions of actions, thoughts, and surroundings that will be visible to nearby players.

## ⚠️ Warning: Common Issue with Incorrect Usage  

Some users download the Plugin but do not install or use it correctly on their server. If you downloaded the **Plugin** but do not have **HintServiceMeow** and **LabApiExtensions** installed, the plugin WILL NOT work properly. To avoid issues: 

If you want to use the **Plugin**, make sure you have both **HintServiceMeow** and **LabApiExtensions** installed on Your server. Remember that **LabApiExtensions** is a dependency, not a Plugin!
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
# Specifies how RP messages are displayed. Options: Hints, TextToys, Both
display_mode: Both
# The height at which the TextToy should appear above the player's head.
text_toy_height_offset: 1.10000002
# TextToy rotation smoothness. Lower value = greater smoothness at the cost of higher server load.
text_toy_tick_rate: 0.0670000017
# The font size for the TextToy.
text_toy_size: 3
# Enables or disables the in-game credit tag for the plugin's author.
is_credit_tag_enabled: true
# List of banned words. Messages containing any of these words will be blocked. It is recommended to not delete 'size'
banned_words:
- size
- <size>
# If false, SCPs will not be able to use RP Commands.
allow_scp_to_use_commands: false
# If true, sender will see a console message with the command they used if it's shown to others.
show_command_in_sender_console: true
# If true, spectators of players who are within range of the command will also see the hint.
show_hints_to_spectators_of_receivers: true
# Command settings, do not remove {0}, {1}, or {2}. For handler use: 'Client' for Player's Console, 'RemoteAdmin' for RA Text-Based.
me:
  range: 15
  duration: 5
  cooldown: 3
  format: '<color=green>「Me」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
do:
  range: 15
  duration: 5
  cooldown: 3
  format: '<color=green>「Do」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
look:
  range: 15
  duration: 5
  cooldown: 3
  format: '<color=green>「Look」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
ooc:
  range: 15
  duration: 5
  cooldown: 3
  format: '<color=green>「Ooc」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
try:
  range: 15
  duration: 5
  cooldown: 3
  format: '<color=green>「Try」</color><color=#FFFF00>{0}</color> : tried to {1} and {2} did it!'
  handler: Client
# The percentage chance (0-100) for the 'try' command to result in a success.
try_command_success_chance: 50
desc:
  range: 15
  duration: 5
  cooldown: 3
  format: '<color=green>「Desc」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
assist:
  range: 0
  duration: 0
  cooldown: 3
  format: '<color=red>[ASSIST]</color> <color=#ffcc00>{0}</color>: {1}'
  handler: Client
# Enable or disable sending notifications to a Discord webhook when the .assist command is used.
enable_assist_webhook: false
# If true, the SteamID will be hidden in the assist message for players with DNT enabled.
hide_user_id_for_dnt: true
# The Discord webhook URL to send notifications to.
assist_webhook_url: https://discord.com/api/webhooks/your_webhook_url_here
custom_info:
  range: 0
  duration: 0
  cooldown: 0
  format: ''
  handler: Client
# Maximum length of custom info
max_custom_info_length: 250
# A list of strings that will be preserved in Custom Info. Include your own separators like \n or ' | ' at the end of the string if needed.
preserved_custom_info_lines:
- Test |
- >
  Test2
unwear:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
radio:
  range: 0
  duration: 5
  cooldown: 3
  format: '<color=green>「Radio」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
wear:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
# Determines how the .wear command functions. Available options: RoleChange, ModelChange
wear_mode: RoleChange
# The format of the nickname when a player uses the .wear command. {0} = Dead person's nickname, {1} = player's original nickname.
wear_nickname_format: '{0} ({1})'
# Duration of the disguise from the .wear command in seconds. Set to -1 for infinite duration.
wear_duration: 180
punch:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
# Damage dealt by the .punch command.
punch_damage: 5
# Push force multiplier for the .punch command.
punch_push_force: 5
# Higher value - more resource usage, but smoother
iterations: 16
clean:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
heal:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
cuff:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
# Choose how cuffing affects a player's inventory. Options: SaveAndRestore, DropOnGround
cuff_behavior: SaveAndRestore
# Should cuffing/uncuffing (via command) be allowed only from behind?
only_cuff_from_behind: true
# Determines whether all SCPs can be cuffed.
can_cuff_all_scps: false
# A list of SCPs that are cuffable by default.
cuffable_scps:
- Scp049
# A list of items that can be used to cuff players.
cuffing_items:
- GunE11SR
- GunLogicer
un_cuff:
  range: 0
  duration: 5
  cooldown: 3
  format: ''
  handler: Client
name:
  range: 0
  duration: 0
  cooldown: 0
  format: ''
  handler: Client
# If you want to increase size of the zone, set Range to higher value.
zone:
  range: 5
  duration: 30
  cooldown: 10
  format: '<color=green>「Zone」</color><color=#FFFF00>{0}</color> : {1}'
  handler: Client
# Specifies how .Zone text is displayed. Options: Hint, TextToy
zone_activation_mode: TextToy
# The font size for the .Zone TextToy.
zone_text_toy_size: 5
zone_hint_tick_rate: 0.25
# If true, SCPs are allowed to use the .suicide command.
allow_scp_suicide: false
suicide:
  range: 0
  duration: 0
  cooldown: 0
  format: ''
  handler: Client
# Enable or disable specific commands
enabled_commands:
  me: true
  do: true
  look: true
  ooc: true
  try: true
  desc: true
  custom-info: true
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
translation:
# Message shown when .name command is used.
  name_response: Your name is {0} and your custom info is {1}
  # Message shown to the player after successfully creating a zone.
  zone_success: Zone successfully created. It will disappear in {0} seconds.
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
  # Message shown when target is not cuffed
  not_cuffed: '{0} is not cuffed'
  must_be_behind: You must be behind the target to do this!
  # Message shown when target is uncuffed
  decuff_hint_target: '{0} uncuffed you'
  # Message shown when player uncuff target
  decuff_success: you uncuffed {0}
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
  # Message shown when custom info is set.
  custom_info_set: Your custom info has been set!
  # Message shown when the set custom info is too long.
  custom_info_too_long: Custom info is too long!
  # Message shown when a command is disabled.
  command_disabled: This command is disabled.
  # Message shown when a player tries to use radio command without holding a radio.
  radio_required: You must have a radio in your inventory to use this command.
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
  # Message shown when there is no target in range for a command.
  no_target_in_range: No target in range.
  # Message for punch command cooldown.
  punch_cooldown: You can use this command again in {0} seconds.
  # Message for the player who successfully used the punch command.
  punch_success: You successfully punched <color=green>{0}</color>!
  # Hint message for the player who got punched.
  punch_hint_target: <color=red>You were punched by {0}</color>!
  # Message when no ragdoll is found nearby for the clean command.
  no_ragdoll_nearby: There is no body nearby to clean up.
  # Message for successfully cleaning a ragdoll.
  clean_success: The body has been cleaned up.
  # Message when a player tries to use the heal command without holding the required item.
  heal_item_required: You must be holding a Medkit to use this command.
  # Message for the player who successfully used the heal command.
  heal_success: You have healed <color=green>{0}</color>.
  # Message for players who healed a target using adrenaline.
  adrenaline_heal: <color=yellow>{0}</color> gave you an adrenaline shot!
  # Message for players who healed a target using painkillers.
  painkillers_heal: <color=yellow>{0}</color> gave you painkillers!
  # Hint message for the player who got healed.
  heal_hint_target: <color=green>You have been healed by {0}.</color>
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
  # Message shown when a player successfully uses the suicide command.
  suicide_success: You have taken your own life.
  # Message shown on player's body after using suicide command
  death_reason: Suicide
  # Dictionary of command names used in the system.
  command_names:
    me: me
    do: do
    look: look
    ooc: ooc
    try: try
    desc: desc
    custom-info: custom-info
    assist: assist
    radio: radio
    wear: wear
    punch: punch
    clean: clean
    heal: heal
    cuff: cuff
    uncuff: uncuff
    name: name
    zone: zone
    unwear: unwear
    suicide: suicide
  # Dictionary of command descriptions.
  commands:
    me: Narrative command 'Me'.
    do: Narrative command 'Do'.
    look: Narrative command 'Look'.
    ooc: Narrative command 'Ooc'.
    try: Narrative command 'Try'.
    desc: Narrative command 'Desc'.
    custom-info: Sets your custom info.
    assist: Sends a assist request to the staff chat.
    radio: Sends a radio message to other players holding radios.
    wear: allows to wear a dead body.
    punch: Punches a player
    clean: Cleans up the nearest ragdoll.
    heal: Use a Medkit to heal player.
    cuff: cuffs player.
    uncuff: uncuffs player.
    name: shows your name and custom info.
    zone: Creates a zone.
    unwear: allows player to wear off disguise
    suicide: kill your character
  # Dictionary of results for try command.
  try_result:
    success: successfully
    fail: unsuccessfully
```

## 📦 Installation
```plaintext
1. Download the `.dll` file from releases and place it in the `LabAPI/Plugins/{port} or global` folder.
2. Make sure you installed HSM and LabApiExtensions as well.
3. Start the server to generate the configuration file.
4. Customize the `config` according to your preferences.
5. Restart the server and enjoy the plugin.
```

## 🐾 HintServiceMeow (HSM) Integration
This plugin utilizes **HSM (HintServiceMeow)** for displaying hints.

HSM allows for more polished hint display and improved functionality, providing a smoother experience for players on the server.

## 🔗 Links
- 📖 [LabAPI](https://github.com/northwood-studios/LabAPI/)
- 🐾 [HintServiceMeow](https://github.com/MeowServer/HintServiceMeow)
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
* **External Dependencies:** I do not take responsibility for technical issues or errors generated by other plugins used as dependencies for this project (e.g., issues originating from `HintServiceMeow`).
