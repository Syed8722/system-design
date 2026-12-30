# System design

Learn how everyday apps work by building small versions of them in C#.
Each app starts tiny and gains one part per episode. The episodes go with short videos on [The Tech Sketch](https://youtube.com/@thetechsketch).

## Ride app

| # | Question | Idea | Read | Video | Code at that point |
|---|---|---|---|---|---|
| 1 | How does it find drivers near you? | Grid + hash map | [Episode 1](ride-app/episodes/01-nearby-drivers.md) | [Watch](https://youtube.com/shorts/hmf0ouqFJ4U) | tag `episode-01` |
| 2 | Why is the closest driver not always yours? | Heap, Strategy pattern | [Episode 2](ride-app/episodes/02-choosing-the-driver.md) | [Watch](https://youtube.com/shorts/2sVNgXVoOFU) | tag `episode-02` |

## Try it in your browser

**https://thetechsketch.pages.dev** (works on a phone too, nothing to install)

1. **Nearby drivers:** go from 40 drivers to 5,000 and watch the old way slow down while the new way hardly changes.
2. **Choosing the driver:** make drivers say no, and do the heap swaps yourself.

[![Demo: the old way and the new way side by side](ride-app/playground/screenshot.png)](https://thetechsketch.pages.dev)

To run it on your computer and use breakpoints, see [the playground folder](ride-app/playground).

## Run it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```
cd ride-app/src
dotnet run
```

## How it is organised

- `ride-app/src` is one app that grows. Each folder inside it is one part.
- `ride-app/playground` is the demo above. On your computer it uses the same `DriverGrid.cs` and `DriverHeap.cs` as the app.
- `ride-app/episodes` explains each part: the problem, the idea and something to try.
- Each episode has a tag, so you can see the app exactly as it was in that video:

```
git checkout episode-01
```

## Good to know

- These are simplified teaching examples, not how any specific company builds its app.
- The code and videos are made with the help of AI tools.
