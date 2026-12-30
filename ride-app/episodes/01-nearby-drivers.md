# Episode 1: How does a ride app find drivers near you?

[Watch the video](https://youtube.com/shorts/hmf0ouqFJ4U) · Code: [`src/NearbyDrivers`](../src/NearbyDrivers)

## The problem

There are 5,000 free drivers in the city. Measuring the distance to all of them for every booking is wasteful, because almost all of them are too far away.

## The idea

Split the city into 1 km squares. Keep a dictionary where the key is the square and the value is the drivers inside it. Look only near the rider.

**The trap:** the closest driver may be just across the line. So check the rider's square and the eight around it.

## Run it

```
cd ride-app/src
dotnet run                  # a rider in the middle of the city
dotnet run -- 12.5 8        # a rider somewhere else
dotnet run -- experiment    # the test behind the numbers below
```

## See it

The [demo](https://thetechsketch.pages.dev/nearby-drivers/) compares both ways, one step at a time, and shows what each main object holds.

## Result

5,000 simulated drivers in a 30 x 30 km city (first run of the experiment):

| Search | Checks per booking | Closest driver missed |
|---|---|---|
| Every driver | 5,000 | 0% |
| Rider's square only | about 6 | 26.2% |
| Rider's square + eight around it | 50 | 0% |

## Try it

- Change `SquareKm` to 0.5 in `Experiment.cs`. Why are nine squares no longer always enough?
- Put most drivers in the city centre. What happens to the number of checks?

## Limits

- Drivers are spread evenly here. Real cities are not even.
- The map is flat. For real latitude and longitude, use a library such as [H3](https://h3geo.org).
- If nobody is within 1 km, the search returns an empty list. What the app should do then is episode 4.

**Next:** several drivers are nearby. Which one gets the ride?
