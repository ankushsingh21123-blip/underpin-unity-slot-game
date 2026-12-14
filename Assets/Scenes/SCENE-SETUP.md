# Scene setup (2 minutes in Unity Editor)

The assignment's asset pack is on Google Drive; drop its symbol sprites in
and wire the scene as follows. All gameplay code is complete — this is
only UI wiring.

1. Create a Canvas (Screen Space – Overlay) with a background panel.
2. Add three reel panels side by side. On each, add:
   - an `Image` for the symbol,
   - a `ReelController` component; assign the Image and the 7 symbol
     sprites **in enum order**: Cherry, Lemon, Bell, Star, Diamond, Seven, Wild.
3. Add Text elements for Balance, Bet and Message; Buttons for
   Spin, Bet −, Bet +.
4. Add an empty GameObject `SlotMachine` with `SlotMachineController`.
   Assign the 3 ReelControllers (left to right), the 3 Texts and the
   Spin Button in the Inspector.
5. Wire Bet − / Bet + buttons to `SlotMachineController.ChangeBet(-1 / +1)`.
6. Press Play. Starting balance 1000, bets 10/25/50/100 (editable in Inspector).

No scene file is committed because a hand-written `.unity` YAML without
the provided asset GUIDs would open broken; the wiring above is exact.
The `web/` build is the same game, playable instantly in a browser.
