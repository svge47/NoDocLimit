# NoDocLimit (SPT 5.0.0)

A lightweight server mod for **SPT 5.0.0** that removes the daily Battle Pass document limit by setting `totalLimit` to `9999` in memory without triggering file integrity check errors.

## Installation
1. Download the archive from the **Releases** page (or SP-Forge).
2. Extract the `NoDocLimit` folder into your `SPT/SPT_Runtime/user/mods/` directory.
   - Final path: `SPT/SPT_Runtime/user/mods/NoDocLimit/NoDocLimit.dll`
3. Start the SPT server.

## Note for Existing Profiles
If your profile was created before installing this mod, your current daily counter (`remainingLimit`) will update automatically after the next 23-hour reset timer, or you can manually set `"remainingLimit": 9999` in your profile JSON file (`user/profiles/<your_id>.json`).
