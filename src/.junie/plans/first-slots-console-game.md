---
sessionId: session-261212-151836-1j3m
---

# Requirements

### First iteration
- Automatically play one spin with a fixed **$1 bet**, then exit.
- Animate three visible reel columns and show their final symbols.
- Win only when all three symbols match: Cherry pays **$3**, Lemon **$5**, and Seven **$10**; otherwise display **$0**. Amounts are total payouts, not net profit.
- Keep symbols and payouts easy to change in code, with room to add rules later.
- No bankroll, user input, replay, configurable bets, or real-money functionality in this iteration.

# Technical Design

### Approach
`SlotsBasic/Program.cs` currently only prints a greeting. Replace it with orchestration that shows the bet, obtains one result, displays the reels, and prints its payout.

Keep game logic separate from console rendering. A central in-code paytable defines the initial symbols and amounts. Each of the three reels samples independently and uniformly from that table; the chosen result is fixed before animation starts. The payout evaluator compares all three symbols and returns the matching symbol’s payout or zero.

Render a short sequence of changing, aligned three-column frames, followed by the actual result. Use simple text and carriage returns rather than terminal-specific graphics. If output is redirected, skip the animation and print the final result normally so logs and automated checks remain readable.

### Key contracts
- `SlotSymbol`: symbol name and `decimal` payout.
- `SpinResult`: three selected symbols and the calculated `decimal` payout.
- `SlotGame.Spin(Random random)`: generate a result using the configured paytable; accept a random source for deterministic tests.
- `SlotGame.CalculatePayout(...)`: evaluate three selected symbols independently of console output.

### Files
- Update `SlotsBasic/Program.cs` to run a single game.
- Add `SlotsBasic/SlotGame.cs` for the paytable, spin generation, result, and payout calculation.
- Add `SlotsBasic/SlotConsole.cs` for three-column animation and redirected-output fallback.
- Add `SlotsBasic.Tests/SlotsBasic.Tests.csproj` and `SlotsBasic.Tests/SlotGameTests.cs` for automated rule tests; include the test project in `SlotsBasic.slnx`.

```mermaid
graph LR
    Program --> SlotGame
    SlotGame --> Paytable
    Program --> SlotConsole
    SlotConsole --> Terminal
```

# Testing

### Validation
- Use deterministic tests for each matching symbol’s payout, mixed symbols and matching pairs returning zero, and three independently selected reels.
- Run `dotnet test SlotsBasic.slnx` and a console smoke test.
- Check that an interactive terminal shows changing three-column frames and the final result agrees with the payout; check that redirected output remains readable and includes the bet, final symbols, and payout.

# Delivery Steps

### ✓ Step 1: Implement the symbol paytable and spin rules
The game can generate a three-reel result and calculate its symbol-specific payout without console dependencies.

- Add the symbol and spin-result models and the centralized Cherry, Lemon, and Seven paytable in `SlotsBasic/SlotGame.cs`.
- Implement independently sampled reels and the three-matching-symbol payout rule, accepting a random source for repeatable tests.
- Add a test project to `SlotsBasic.slnx` and cover every winning payout, non-winning outcomes, and deterministic reel selection.

### ✓ Step 2: Add the animated single-spin console flow
Running the app displays the $1 bet, animates three reels, and reports the final payout before exiting.

- Implement aligned reel frames and a final-result display in `SlotsBasic/SlotConsole.cs`, with a readable redirected-output fallback.
- Update `SlotsBasic/Program.cs` to generate the result before animation and print the corresponding total payout.
- Run the automated tests and smoke-test both interactive and redirected console output.