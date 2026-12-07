# FTUE, rewards and timers

## Contents

- [First-time user experience](#first-time-user-experience)
- [Funnel events](#funnel-events)
- [Daily rewards](#daily-rewards)
- [Energy and offline timers](#energy-and-offline-timers)
- [Local notifications](#local-notifications)
- [Testing time](#testing-time)
- [Sources](#sources)

## First-time user experience

- The first session is where most players decide to stay or leave. Get to the core loop fast: no account creation, no long story, no settings screen first.
- One step per core-loop verb from the GDD. Each step: show the target (highlight, hand pointer), let the player do it, confirm with feedback. Avoid text walls; one short line per step at most.
- Block only what would confuse: during a step, dim and disable other UI, but never trap the player with no way forward.
- Unlock features gradually (shop after the first level, upgrades after the first reward), gated by progress, not time.
- Save FTUE progress per step, so a player who quits in step 3 resumes there, not at step 1.
- Returning players and reinstalls with a cloud save skip the FTUE. Offer "replay tutorial" in settings.

## Funnel events

Send one analytics event per FTUE step (`ftue_step_1`, `ftue_step_2`, ... `ftue_complete`) through the project's analytics wrapper. The drop between steps shows which step loses players. Name and count steps before launch and never reuse a name for a different step.

## Daily rewards

[DailyRewardCalendar.cs](../scripts/DailyRewardCalendar.cs) implements these rules:

- **Day boundary:** a reward day starts at a fixed reset time. The script uses UTC plus an offset captured at first launch (the player's local offset then), so travel and time-zone changes don't create extra days.
- **One claim per reward day.** The next claim opens at the next boundary.
- **Clock moved back** (now is earlier than the last claim): no claim and no streak loss; the calendar waits until the clock passes the last claim again.
- **Missed days:** a configurable grace (default 1 missed day keeps the streak); beyond it the streak restarts at day 1. Show this rule in the UI.
- **Cycle:** a 7-day cycle that repeats, with a bigger reward on day 7, is common. Rewards come from `IRemoteSettings`, so they can be tuned.
- Show the calendar with the claimed, today and future rewards visible.

## Energy and offline timers

- Store the **UTC time stamp** when a timer started or when energy was last full, not a countdown. Compute the current value from the clock when needed.
- Cap offline accumulation (for example 8 hours of production) and clamp negative elapsed time to zero.
- Resuming from background (`OnApplicationPause(false)`) recomputes timers.
- Server time from a backend is the only defence against clock manipulation for valuable timers. Without a backend, accept that players can skip timers by changing the clock, and design rewards so that this is not worth much.

## Local notifications

- Use the Mobile Notifications package (`com.unity.mobile.notifications`). On Android 13+ the app must request the notification permission at runtime; on iOS, request authorization. Check the package's current API for permission requests.
- Ask only after the player has a reason ("Get a reminder when your energy is full?"), never at first launch.
- Schedule from game state (energy full, daily reward ready), cancel and reschedule on every save, and provide an in-game off switch.
- Android 8+: create a notification channel per kind (rewards, events) so players can mute one kind.

## Testing time

- Every time-based system reads an `IClock` (UTC `DateTime`). Edit-mode tests use a fake clock that the test moves forward, backward and across time zones.
- Test cases: claim, claim twice in a day, next day, skip one day, skip three days, clock back one day, time-zone change of +10 h, daylight-saving change.

## Sources

- Unity: [Mobile Notifications package](https://docs.unity3d.com/Packages/com.unity.mobile.notifications@2.4/manual/index.html), [Test Framework (edit-mode tests)](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/index.html), [Retention in early concept (Unity Learn)](https://learn.unity.com/tutorial/how-to-build-in-retention-and-player-engagement-as-part-of-your-early-concept)
- Android: [Notification runtime permission](https://developer.android.com/develop/ui/views/notifications/notification-permission), [Notification channels](https://developer.android.com/develop/ui/views/notifications/channels)
- Apple: [Asking permission to use notifications](https://developer.apple.com/documentation/usernotifications/asking-permission-to-use-notifications)
- The FTUE structure, reward-day rules and offline cap are common practice in casual games, not platform rules.
