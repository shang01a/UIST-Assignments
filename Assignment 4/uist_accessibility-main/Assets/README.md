Assignment 4 Accessibility
Group Ctrl + Slay

Setup Instructions:

Open the Unity project in Unity Hub
1. Open OpeningScene to start the application
2. Set the Game view aspect ratio to 16:9
3. Press Play to start the game

Opening Scene Improvements:
The Opening Scene originally contained multiple accessibility barriers that made the application difficult or uncomfortable to use.

	1. Rapid Flashing
	The original red flashing animation was removed to avoid rapid visual stimulation. Now the scene 	starts without flashing, making it safer for users with photosensitivity.
	
	2. Restrictive Time Limit
	The 10 second countdown was changed into a timer that counts the elapsed time instead. Players can 	now enter the correct number sequence without failing automatically after the time restriction.

	3. Moving Interface Element
	The automatically moving Thesis element now stays in its designated place. This makes it easier to 	find and interact with, especially for users with motor impairments.

	4. Clear Error Feedback
	Now, an incorrect number input displays a readable error message instead of relying only on red 	highlighting. The error message also disappears when the player opens the Thesis information panel.

	5. Keyboard Navigation
	The Opening Scene can be navigated using the keyboard. An initial UI element is automatically 		selected, and keyboard focus is restored after returning from the Thesis panel.

Opening Scene Controls

- Arrow keys: Navigate between UI elements
- Enter / Space: Activate the selected button
- Number keys: Enter the number sequence after focusing the input field
- Backspace: Delete entered numbers

3D Scene Improvements:
The 3D Scene originally contained accessibility barriers that made the instructions, controls and interaction outcomes difficult to understand. 

1. Overlapping Start Button
The Start button was moved below the game rules so it no longer covers the instructions.

2. Correct Control Labels
The left and right rotation labels in the settings panel were corrected. They now match the actual controls: Q rotates left and E rotates right.

3. Visual Feedback and Score
A visible score and text feedback were added for successful actions, incorrect actions, missed targets and ghost timeouts. Players can now understand the results without relying on sound. The text is displayed in white on a dark background for readability.

4. Pause While Reading Settings
Opening settings with S now pauses ghost movement and gameplay timers. Rotation, photography and magic are disabled while paused. Pressing S again or clicking the close button resumes the game.

3D Scene Controls

- Q / E: Rotate left / right.
- P: Photograph a ghost without horns.
- M: Cast magic on a ghost with horns.
- S: Open or close settings and pause or resume the game.
- Close button: Close settings and resume the game.

3D Scene Testing Instructions

1. Open 3dScene, set the Game View aspect ratio to 16:9 and press Play.
2. Click Start and use Q/E to find ghosts.
3. Use P on a ghost without horns and M on a horned ghost. Check that the feedback and score reflect the result.
4. Try an incorrect action and a missed shot to check the error feedback.
5. Press S during gameplay and verify that movement, timers and gameplay controls pause.
6. Close settings using S or the close button and verify that gameplay resumes.

# Assignment 4 Accessibility
Group Ctrl + Slay

## Setup Instructions:

Open the Unity project in Unity Hub

1. Open OpeningScene to start the application
2. Set the Game view aspect ratio to 16:9
3. Press Play to start the game

## Opening Scene Improvements:

The Opening Scene originally contained multiple accessibility barriers that made the application difficult or uncomfortable to use.

**1. Rapid Flashing**

The original red flashing animation was removed to avoid rapid visual stimulation. Now the scene starts without flashing, making it safer for users with photosensitivity.

**2. Restrictive Time Limit**

The 10 second countdown was changed into a timer that counts the elapsed time instead. Players can now enter the correct number sequence without failing automatically after the time restriction.

**3. Moving Interface Element**

The automatically moving Thesis element now stays in its designated place. This makes it easier to find and interact with, especially for users with motor impairments.

**4. Clear Error Feedback**

Now, an incorrect number input displays a readable error message instead of relying only on red highlighting. The error message also disappears when the player opens the Thesis information panel.

**5. Keyboard Navigation**

The Opening Scene can be navigated using the keyboard. An initial UI element is automatically selected, and keyboard focus is restored after returning from the Thesis panel.

## Opening Scene Controls

- Arrow keys: Navigate between UI elements
- Enter / Space: Activate the selected button
- Number keys: Enter the number sequence after focusing the input field
- Backspace: Delete entered numbers

## 3D Scene Improvements:

The 3D Scene originally contained accessibility barriers that made the instructions, controls and interaction outcomes difficult to understand.

**1. Overlapping Start Button**

The Start button was moved below the game rules so it no longer covers the instructions.

**2. Correct Control Labels**

The left and right rotation labels in the settings panel were corrected. They now match the actual controls: Q rotates left and E rotates right.

**3. Visual Feedback and Score**

A visible score and text feedback were added for successful actions, incorrect actions, missed targets and ghost timeouts. Players can now understand the results without relying on sound. The text is displayed in white on a dark background for readability.

**4. Pause While Reading Settings**

Opening settings with S now pauses ghost movement and gameplay timers. Rotation, photography and magic are disabled while paused. Pressing S again or clicking the close button resumes the game.

## 3D Scene Controls

- Q / E: Rotate left / right.
- P: Photograph a ghost without horns.
- M: Cast magic on a ghost with horns.
- S: Open or close settings and pause or resume the game.
- Close button: Close settings and resume the game.

## 3D Scene Testing Instructions

1. Open 3dScene, set the Game View aspect ratio to 16:9 and press Play.
2. Click Start and use Q/E to find ghosts.
3. Use P on a ghost without horns and M on a horned ghost. Check that the feedback and score reflect the result.
4. Try an incorrect action and a missed shot to check the error feedback.
5. Press S during gameplay and verify that movement, timers and gameplay controls pause.
6. Close settings using S or the close button and verify that gameplay resumes.

## Accessibility Settings & Assistive Feature

For Task 3, we chose Liang from the Stanford Accessibility Design Personas, who experiences difficulties perceiving low-contrast text, buttons, icons and graphical information. To support his needs, we implemented a toggleable Visual Assistance Mode that improves visual contrast and highlights interactive elements across both scenes.

**1. High Contrast Mode**

The Opening Scene and the Settings Menu in the 3D Scene use a dark background, white text and dark grey UI elements when the Visual Assistance Mode is enabled. This improves the readability and visual distinction of interface elements.

**2. Dynamic UI Focus Highlighting**

The currently selected UI element is highlighted with a high contrast yellow border. The border dynamically follows the current selection when navigating between buttons, input fields and toggles using the keyboard or mouse.

**3. Ghost Highlighting**

Contrasting outlines help players distinguish ghosts from the dark environment. Ghosts without horns are highlighted in yellow, while ghosts with horns are highlighted in cyan.

**4. Contextual Action Indicators**

Additional text indicators appear above the ghosts and follow their movements. Ghosts without horns display "[P] Photograph", while ghosts with horns display "[M] Magic". This helps players identify the appropriate action without relying solely on color or small visual details.

**5. Persistent Accessibility Settings**

The Visual Assistance Mode can be enabled or disabled directly through the toggle in the Opening Scene or through the Settings Menu in the 3D Scene. The selected preference is stored using PlayerPrefs and persists across scene transitions and application restarts.

## Accessibility Controls

- Opening Scene: Use the Visual Assistance Mode toggle at the bottom right of the screen.
- 3D Scene: Press S to open the Settings Menu and access the Visual Assistance Mode toggle.
- Arrow keys: Navigate between interactive UI elements.
- Enter: Enable or disable the selected toggle.
- S or Close button: Close the Settings Menu and resume gameplay.

## Testing Instructions

**Visual Assistance Mode & Cross-Scene Persistence**

1. Open OpeningScene, set the Game View aspect ratio to 16:9 and press Play.
2. Enable the Visual Assistance Mode using the toggle at the bottom right of the screen.
3. Verify that the interface switches to a high-contrast dark theme.
4. Navigate between the UI elements using the keyboard or mouse and check that the yellow border follows the currently selected element.
5. Enter the correct number sequence and start the game.
6. Verify that the Visual Assistance Mode remains enabled when transitioning to the 3D Scene.
7. Use Q/E to locate both types of ghosts and check their contrasting outlines and corresponding action indicators.
8. Press S to open the Settings Menu and verify that the high-contrast theme and dynamic focus highlighting are also applied to the menu.
9. Disable the Visual Assistance Mode, resume gameplay and check that the additional ghost outlines and action indicators disappear.
10. Enable the mode again and verify that the visual assistance is restored.
11. Stop and restart the application to verify that the selected accessibility preference is preserved.

## Accessibility Audit

For Task 1, our detailed explanations are found in the AccessibilityAudit.pdf.
