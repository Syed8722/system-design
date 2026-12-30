# Episode 2: Why is the closest driver not always yours?

[Watch the video](https://youtube.com/shorts/2sVNgXVoOFU) · Code: [`src/ChoosingDriver`](../src/ChoosingDriver) · [Try the demo](https://thetechsketch.pages.dev/choosing-the-driver/)

## The problem

Episode 1 gave us the drivers near the rider. Only one of them gets the ride. The closest one can be across a river, with the bridge far away: 0.49 km, but nine minutes.

And drivers say no. Each time, we need the next best driver quickly.

## The idea

1. **Compare the time to reach the rider, not the distance.**
2. **Keep the drivers in a heap.** It is a tree with one rule: every parent is better than its children. So the best driver is always at the top.

When the top driver says no, move the last driver to the top and swap down until the rule is true again. When a driver comes online, add them at the bottom and let them climb.

## The design pattern

"Better" can mean closest, fastest or something else. [`IDriverRanking`](../src/ChoosingDriver/DriverRanking.cs) holds that rule on its own, so we can change it without touching the heap. This is the **Strategy** pattern.

## Run it

```
cd ride-app/src
dotnet run            # find drivers, then ask the fastest first
dotnet run -- heap    # the test behind the numbers below
```

## Result

How many drivers we look at to find the next one after a "no". This is the average when up to 100 drivers say no, one after another:

| Drivers waiting | Plain list | Heap |
|---|---|---|
| 9 | 4 | 2.6 |
| 100 | 50 | 8.5 |
| 1,000 | 950 | 17.6 |
| 10,000 | 9,950 | 24.6 |

With nine drivers a list is fine. The heap matters when many are waiting.

## Try it

- In `Program.cs`, change `FastestPickupFirst` to `ClosestFirst`. Who gets asked first now?
- Write a ranking that also counts the driver's rating. What changes in `DriverHeap`? (Nothing should.)
- Replace `DriverHeap` with .NET's own `PriorityQueue`.

## Limits

- The pickup times are made up. Working them out from real roads is a later episode.
- We choose for one rider at a time, and the heap is our teaching example. Uber says it [waits a few seconds and matches many riders and drivers together](https://www.uber.com/us/en/marketplace/matching/).

**Next:** two people book the same driver at the same moment. Who wins?
