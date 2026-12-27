# Playground: old way and new way, side by side

Small web pages for the episodes, one tab each. See what each main object holds, one step at a time.

## 1. Nearby drivers

| Object | Where | What it holds |
| --- | --- | --- |
| `_drivers` | `DriverList.cs` (old way) | driver → exact location |
| `_squares` | `DriverGrid.cs` (new way) | square → which drivers are inside it |
| `_positions` | `DriverGrid.cs` (new way) | driver → exact location |

**Try it in your browser:** https://thetechsketch.pages.dev (works on a phone too)

To run it on your computer and use breakpoints:

```
cd ride-app/playground
dotnet run
```

Then open http://localhost:5080

### Try this

1. Press **Find drivers**. The old way checks all 40 drivers. The new way reads only the highlighted squares.
2. Untick the box at the top and search again. The new way misses drivers 1, 7 and 22. Driver 7 is the closest of all, just across the line.
3. Point at any car, square or row. The same driver lights up in every object.
4. Drag a car inside its own square, then across a line. See when `_squares` changes.
5. Move **Drivers** up to 5,000 and search again. The city grows, the old way reads everyone, and the new way still reads only a few.
6. Press **Let cars drive** and watch the updates happen live.
7. Press **Try an empty area** and search. Nobody is within 1 km. What should the app do now?

## 2. Choosing the driver

| Object | Where | What it holds |
| --- | --- | --- |
| `_heap` | `DriverHeap.cs` | a tree stored in a list, with the best driver at position 0 |

### Try this

1. Switch **Best means** to **closest**. Fatima is on top, but she is across the river. Switch back to **fastest pickup**.
2. Press **Driver says no**. The last driver takes the empty place on top and sinks until the rule is true again.
3. Tick **Let me do the swaps**, press **Driver says no** again and tap who should move up.
4. Press **New driver** and watch them climb.
5. Race the heap against a plain list. Try 9 drivers, then 10,000. With few drivers, a list is fine.

Breakpoints: `RemoveBest` and `Add` in `src/ChoosingDriver/DriverHeap.cs`.

## How the website works

`wwwroot` is also the public website. Cloudflare Pages publishes it after every push to `main`. Each demo is a folder and one line in `demos.js`, which makes the tabs.

On the website there is no C# server, so the page runs a JavaScript copy of the same logic. On `localhost` it calls the real C#.

Locally it compiles the same `DriverGrid.cs` and `DriverHeap.cs` as the ride app, so breakpoints there work from the page.

In demo 1, more drivers means a bigger city, with about one driver in each square. In a more crowded city the new way checks more drivers, because each square holds more. The [episode 1 test](../episodes/01-nearby-drivers.md) has about five or six in each square, so it needs about 50 checks.
