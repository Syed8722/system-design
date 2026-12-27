# Playground: old way and new way, side by side

A small web page for episode 1. Search for drivers one step at a time and see what each main object holds.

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

## Try this

1. Press **Find drivers**. The old way checks all 40 drivers. The new way reads only the highlighted squares.
2. Untick the box at the top and search again. The new way misses drivers 1, 7 and 22. Driver 7 is the closest of all, just across the line.
3. Point at any car, square or row. The same driver lights up in every object.
4. Drag a car inside its own square, then across a line. See when `_squares` changes.
5. Move **Drivers** up to 5,000 and search again. The city grows, the old way reads everyone, and the new way still reads only a few.
6. Press **Let cars drive** and watch the updates happen live.
7. Press **Try an empty area** and search. Nobody is within 1 km. What should the app do now?

## How the website works

`wwwroot` is also the public website. Cloudflare Pages publishes it after every push to `main`. Each demo is a folder and one line in `demos.js`, which makes the tabs.

On the website there is no C# server, so the page runs a JavaScript copy of the same logic. On `localhost` it calls the real C#.

Locally it compiles the same `DriverGrid.cs` as the ride app, so breakpoints there work from the page.
More drivers means a bigger city here, with about one driver in each square. In a more crowded city the new way checks more drivers, because each square holds more. The [episode 1 test](../episodes/01-nearby-drivers.md) has about five or six in each square, so it needs about 50 checks.
