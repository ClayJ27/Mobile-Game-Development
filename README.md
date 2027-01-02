
**Installation Instructions**

(The following instructions are made for iPhone devices only)

**Developer Mode Installation Instructions (All Builds)**

To download Tadpole Trouble your iPhone must first have developer mode enabled. If it is already enabled you may skip ahead to step 11. 
Developer mode may not be accessible on your iPhone unless it has been paired with a Mac running Xcode. If you have already done this, you may skip to step 5

1. Download Xcode from the App Store for free on a Mac, usage of the app is free with an apple account with a paid subscription only being needed to publish apps
2. Connect your iPhone to the Mac with a USB, you should get a prompt asking if you would like to trust the computer, click the trust the computer option.
3. Open Xcode and select Open Developer Tool and then open the Device Hub
4. Select your iPhone on the device hub, developer mode should now be available on your iPhone
5. Open the Settings app on your iPhone and click onto the Privacy & Security tab
6. Scroll towards the bottom of the page. Towards the bottom there should be a section named Security with the top option being Developer Mode
7. Open the Developer Mode tab and enable the switch for Developer Mode
8. Restart your iPhone when prompted
9. When your iPhone reboots you will be asked if you are ready to enable Developer Mode, simply enter in your passcode to enable it
10. Developer Mode should now be active but if you would like to be certain, open the Settings app and scroll to the very bottom of the page, if the very last item on the page is Developer than Developer Mode is enabled
11. Open the following link if you are reading on the device you intend to download the game to or scan the following QR code with the camera of the iPhone you plan to install to if you are reading on a different device:
https://builds.rdsoftware.uk/i/wil-DT4RZckW5JP81pMdlOp-
<img width="101" height="101" alt="image" src="https://github.com/user-attachments/assets/bb092a2e-3741-4fe7-bf91-2fa409707816" />



(The link and QR code will be updated as new builds are created)

12. Click the blue install button on the page and allow the the site to open another application
    
13. Finally, when asked if you would like to allow the site click install
    
14. The app should now appear on your Homescreen
    
15. If the app can't be launched this could be due to potential problems with the Apple servers, look to see if the Apple developer portal is having any issues and, if it is, attempt to reinstall after the problems are resolved

**TestFlight Installation Instructions (Apple Approved Builds Only)**

1. Go to the iPhone app store and download the free Apple app 'TestFlight'
2. On the app you intend to play the game, use the link https://testflight.apple.com/join/NE85Gsmz
3. Click the Install button when prompted
Note: TestFlight builds only last for 90 days after being approved, if no build is available when you try the link, it's possible no build has been uploaded to Apple within the last 90 days.





**Testing Table**

| **Device/OS**                 | **Test Case**                              | **Expected**                                                                                                     | **Actual**                                                         | **Fault**                    | **Action**            |
|-------------------------------|--------------------------------------------|------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------|------------------------------|-----------------------|
| iPhone 13, iOS 27.2.1         | Rotate device                              | Locked to portrait mode                                                                                          | As expected                                                        | None                         | Pass, 12 Nov          |
| iPhone 18 Pro Max, iOS 27.2.1 | Return to home screen during gameplay      | Game enters pause state when app is reopened, can be manually resumed as normal                                  | As expected                                                        | None                         | Pass, 8 Dec           |
| iPhone 18 Pro Max, iOS 27.2.1 | Set target frame rate                      | The game aims for this frame rate across the whole app, not just the scene it was set                            | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | App frame rate in menus (30fps cap)        | The game stays locked at this frame rate not dropping a single frame                                             | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | App frame rate in menus (60fps cap)        | The game stays locked at this frame rate not dropping a single frame                                             | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | Phone call recieved during active gameplay | Game enters pause state as soon as call is recieved, can be manually resumed as normal                           | App continues playing, only pauses if player goes on the call menu | Focus not recognised as lost | Open, medium priority |
| iPhone 18 Pro Max, iOS 27.2.1 | Control lost when paused                   | Control and pause buttons dissapear and the player can only interact with the pause menu                         | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | Control lost when dead                     | Control and pause buttons dissapear and the player can only interact with the pause menu                         | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | Control lost when level completed          | Control and pause buttons dissapear and the player can only interact with the pause menu                         | Buttons still active, player can move and can pause                | Overlapping UI               | Open, high priority   |
| iPhone 18 Pro Max, iOS 27.2.1 | Save data is retained when app closed      | Level select screen will only present unlocked levels when the app is launched                                   | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | Save data is retained when app deleted     | Level select screen will only present unlocked levels when the app is launched                                   | Only level 1 is available                                          | Data loss                    | Open, high priority   |
| iPhone 18 Pro Max, iOS 27.2.1 | Data can be deleted in settings            | Regardless of progress made, only level 1 will be available after deletion                                       | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | Levels can't lose completion status        | If a level is unlocked and then the previous level is replayed and not beaten, the new level is still available  | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | App frame rate in gameplay (30fps cap)     | The game stays locked at this frame rate not dropping a single frame                                             | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | App frame rate in gameplay (60fps cap)     | The game stays locked at this frame rate not dropping a single frame                                             | As expected                                                        | None                         | Pass, 10 Dec          |
| iPhone 18 Pro Max, iOS 27.2.1 | Saves persist between updates              | All unlocked levels from the previous build are unlocked in the newest build                                     | As expected                                                        | None                         | Pass, 10 Dec          |


**Asset Credits**

Level 1 Music - https://freesound.org/people/Migfus20/sounds/560468/ by Migfus20

Level 2 Music - https://freesound.org/people/sunbnu/sounds/781718/ by sunbnu

Level 3 Music - https://freesound.org/people/AlgoTunes/sounds/423322/ by AlgoTunes

Level 4 Music - https://freesound.org/people/Migfus20/sounds/560450/ by Migfus20

Level 5 Music - https://freesound.org/people/eardeer/sounds/427454/ by eardeer

Level 6 Music - https://freesound.org/people/AudioCoffee/sounds/722837/ by Audio Coffee

Level 7 Music - https://freesound.org/people/AndreyPsyche/sounds/561547/ by AndreyPsyche

Level 8 Music - https://freesound.org/people/TheoJT/sounds/511437/ by TheoJT

Level 9 Music - https://freesound.org/people/shortiefoeva2/sounds/405219/ by shortiefoeva2

Level 10 Music - https://freesound.org/people/SieuAmThanh/sounds/431801/ by SieuAmThanh

Title Music - https://freesound.org/people/Fission9/sounds/504641/ by Fission09

Level Select Music - https://freesound.org/people/AudioCoffee/sounds/725019/ by AudioCoffee 

Death SFX - https://freesound.org/people/harrietniamh/sounds/415079/ by harrietniamh

Victory SFX - https://freesound.org/people/Qvantor/sounds/878610/ by Qvantor

Underwater Assets - https://fethalis.itch.io/underwater-game-assets by fethalis

Fish Asset Pack - https://kenney.nl/assets/fish-pack

Bubble font - https://assetstore.unity.com/packages/2d/fonts/bubble-font-free-version-24987 by Jazz Create Games

Sun & Sea: Beach Materials Pack - https://assetstore.unity.com/packages/2d/textures-materials/nature/sun-sea-beach-materials-pack-321530 by Shaded Spectrum
