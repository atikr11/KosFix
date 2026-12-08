# KosFix

A prototype for reporting local infrastructure problems in Kosovo. In the current demo, a resident selects a municipality and saves a report to that municipality's **Mock Inbox**. Updating a status there also updates **My Reports**. Everything stays in memory and resets when the app process restarts. No report, photo, or status is sent to a municipality.

## Interface update

Tap **Enter demo** on the KosFix welcome screen to explore without credentials. The main tabs now have icons, and the screens share the original blue palette, larger headings, and roomier report cards. Category, municipality, and status selectors have a blue outline and a downward arrow.

Pages slide into place over 150 ms with a built-in MAUI animation that stops when the page disappears. While an app-initiated route change is underway, further navigation taps are ignored, including repeat taps on Save. The project currently targets Android. The shared transition also checks Reduce Motion when compiled for iOS.

## Build an Android test APK

Install the .NET 10 SDK, the .NET MAUI Android workload, and the Android SDK/JDK required by the workload. Open `KosFix.csproj` in Visual Studio with the .NET MAUI workload installed, or run these commands from this folder:

```sh
dotnet workload restore KosFix.csproj
dotnet build KosFix.csproj -c Debug -p:RuntimeIdentifier=android-arm64
```

The signed test APK ends in `-Signed.apk` under `bin/Debug/net10.0-android/` (check the `android-arm64` subfolder). Copy the APK to your Android phone and open it, or use `adb install -r <path-to-Signed.apk>` with your own phone connected and authorized. This is a private debug build, not a Play Store release.

## Manual smoke test

Open KosFix on an Android phone and tap **Enter demo**. Then run these checks:

1. Open **Home → Report a problem**. Choose a category, leave the municipality blank, and try saving. Expect a validation message and no new report.
2. Choose **Mitrovica e Jugut**, enter a fictional location (e.g. Test Street), and save. Expect a demo report ID, the municipality, and confirmation that nothing was sent.
3. In **Mock Inbox**, select **Pejë**. The new report ID should not appear. Select **Mitrovica e Jugut**; the report should appear with status **Submitted**.
4. Change the status to **In progress** in the inbox. In **My Reports**, find that same ID, including under the **In progress** filter. Open its details and confirm the selected status and municipality.
5. Fully stop and relaunch the app. The new report and status change should be gone; the seeded reports are still present.
6. Switch rapidly among the four tabs, then double-tap a report. Check that only one detail page opens and Back returns to a responsive list.
