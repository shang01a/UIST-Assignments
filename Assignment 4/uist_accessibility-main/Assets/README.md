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

Accessibility Settings & Assistive Feature
// To be completed by Person 3.

Testing Instructions
Final testing instructions will be completed after all three parts have been integrated.

Accessibility Audit
For Task 1, our detailed explanations are found in the  AccessibilityAudit.pdf.

