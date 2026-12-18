# Voxel Military RPG: Squad Operations

Mobile-first first-person voxel-inspired RPG prototype built with Three.js and Capacitor.

## Current prototype
- First-person movement and camera look
- Touch joystick and touch-look controls
- Keyboard controls for desktop browser testing
- Block-built military outpost and terrain
- Three squad followers
- Recon objective and XP reward
- Android APK build workflow through GitHub Actions

## Web preview
`npm install` then `npm run dev`.

## Android build
Install Node 20+, Java 21 and Android SDK/Studio:
`npm install && npm run build && npx cap add android && npx cap sync android`
Then run `cd android && ./gradlew assembleDebug`.
APK output: `android/app/build/outputs/apk/debug/app-debug.apk`.

## GitHub Actions
Every push to main and manual workflow dispatch builds a debug APK artifact. Push a tag such as `v0.1.0` to attach the APK to a GitHub Release.

This is an early prototype with placeholder block geometry and squad characters, not a finished production game.
